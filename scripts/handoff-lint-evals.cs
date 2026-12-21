// The eval run for handoff-lint: its hard EC, H1 to H12 of docs/skills/handoff-lint/ec.md, each as a check.
// Run at the repo root, in Git Bash or on Linux, since H1 runs awk: dotnet run scripts/handoff-lint-evals.cs
// Its cases are data, in docs/skills/handoff-lint/evals.json: the handoffs by commit and path, the seeded faults as
// edits, and the known findings.
// Exit code: 0 when every hard EC passes, 1 when one fails, 2 when the run cannot start.
// It changes nothing in the repo: it builds the tool and writes each faulted copy in a temporary folder, then deletes it.

using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

const string Tool = "scripts/handoff-lint.cs";
const string Skill = ".claude/skills/handoff-lint/SKILL.md";
const string Criteria = "docs/skills/handoff-lint/ec.md";
const string Cases = "docs/skills/handoff-lint/evals.json";
const string Rulings = "docs/rulings.md";

Console.OutputEncoding = new UTF8Encoding(false);
foreach (var file in new[] { Criteria, Cases, Rulings, Tool, Skill })
    if (!File.Exists(file))
    {
        Console.Error.WriteLine($"The eval run cannot start: there is no {file}.");
        return 2;
    }

var temp = Directory.CreateTempSubdirectory("handoff-lint-evals-").FullName;
try
{
    var build = Run("dotnet", ".", "build", Tool, "-o", Path.Combine(temp, "tool"));
    if (build.Exit != 0)
    {
        Console.Error.WriteLine($"The eval run cannot start: {Tool} does not build.\n{build.Text}");
        return 2;
    }
    var before = State();

    var source = File.ReadAllText(Tool);
    using var json = JsonDocument.Parse(File.ReadAllText(Cases));
    var cases = json.RootElement;
    var handoffs = cases.GetProperty("handoffs").EnumerateArray().Select(h => new Handoff(
        Text(h, "path"), Text(h, "base"), h.TryGetProperty("templateAt", out var at) ? at.GetString() : null)).ToList();
    var known = cases.GetProperty("knownFindings").EnumerateArray().ToList();
    var outputs = new List<string>();
    var results = new List<(string Id, string Says, List<string> Wrong)>();

    // One run of the tool on each handoff in scope, which H2, H6 and H8 read. Runs on many files go side by side.
    var texts = handoffs.ToDictionary(h => h, h => Encoding.UTF8.GetString(Blob(h.Base, h.Path)));
    var runs = handoffs.AsParallel().ToDictionary(h => h, h => Lint(h.Arguments));

    // H1. The awk line itself, taken from each handoff, against the tool's own reading.
    {
        var read = handoffs.AsParallel().AsOrdered().Select(h =>
        {
            var copy = Write(Path.Combine("awk", Path.GetFileName(h.Path)), texts[h]);
            var program = Regex.Match(texts[h], "^awk -v h=\"## Appendix X \" '(.+)' ", RegexOptions.Multiline).Groups[1].Value;
            var placed = new List<string>();
            foreach (var (letter, path) in RowsOf(texts[h]))
                placed.Add($"{Sha(Run("awk", ".", "-v", $"h=## Appendix {letter} ", program, copy).Bytes)}  {path}");
            var own = Lines(Run(ToolPath(), ".", [.. h.Arguments, "--hashes"]).Text);
            return (placed.Count, Wrong: placed.Except(own).Concat(own.Except(placed)).Select(l => $"{h.Path}: {l}").ToList());
        }).ToList();
        var count = read.Sum(r => r.Count);
        var wrong = read.SelectMany(r => r.Wrong).ToList();
        var expected = cases.GetProperty("appendices").GetInt32();
        if (count != expected) wrong.Add($"{count} appendices were placed, not {expected}");
        results.Add(("H1", $"{count} appendices in {handoffs.Count} handoffs are what the awk line places", wrong));
    }

    // H2. Every hash agrees with its appendix or is noted, with no path excused in the source.
    {
        var wrong = new List<string>();
        var (agree, noted) = (0, 0);
        foreach (var h in handoffs)
        {
            var paths = RowsOf(texts[h]).Select(r => r.Path).ToHashSet();
            var listed = Regex.Matches(texts[h], "^[0-9a-f]{64}  (.+)$", RegexOptions.Multiline).Select(m => m.Groups[1].Value).ToList();
            wrong.AddRange(Found(runs[h].Text).Where(f => f.Rule == "R5").Select(f => f.Text));
            foreach (var path in listed)
            {
                if (source.Contains(path)) wrong.Add($"{Tool} names {path}");
                if (paths.Contains(path)) agree++;
                else if (runs[h].Text.Contains($": note: {path}: no appendix: checked only with --against")) noted++;
                else wrong.Add($"{h.Path}: {path} has no appendix and no note");
            }
        }
        results.Add(("H2", $"{agree} hashes agree with their appendices, and {noted} are noted as having none", wrong));
    }

    // H3. The hash list against a commit.
    {
        var wrong = new List<string>();
        var against = cases.GetProperty("against").EnumerateArray().ToList();
        foreach (var c in against)
        {
            var (path, commit) = (Text(c, "path"), Text(c, "commit"));
            var output = Lint([path, "--base", Text(c, "base"), "--against", commit]).Text;
            foreach (var verdict in new[] { "same", "different", "absent" })
            {
                var says = Regex.Matches(output, $@"^\S+:\d+: (?:note|R5): {verdict} at \w+: (\S+)", RegexOptions.Multiline)
                    .Select(m => m.Groups[1].Value).Order(StringComparer.Ordinal);
                var expected = c.GetProperty(verdict).EnumerateArray().Select(p => p.GetString()!).Order(StringComparer.Ordinal);
                if (!says.SequenceEqual(expected)) wrong.Add($"{path} at {commit}: {verdict} is {string.Join(", ", says)}");
            }
        }
        results.Add(("H3", $"{against.Count} handoffs against a commit give the files the same, different and absent", wrong));
    }

    // H4. A pass that edits a placed file and its hash too, made in a clone.
    {
        var wrong = new List<string>();
        var c = cases.GetProperty("editedPass");
        var (path, file, clone) = (Text(c, "path"), Text(c, "file"), Path.Combine(temp, "clone"));
        Must(Run("git", ".", "clone", "--quiet", "--no-checkout", ".", clone));
        Must(Run("git", clone, "checkout", "--quiet", Text(c, "from")));
        var (handoff, placed) = (Path.Combine(clone, path), Path.Combine(clone, file));
        var was = Sha(File.ReadAllBytes(placed));
        File.AppendAllText(placed, "// A line the pass added.\n");
        File.WriteAllText(handoff, File.ReadAllText(handoff).Replace(was, Sha(File.ReadAllBytes(placed))));
        Must(Run("git", clone, "-c", "user.name=evals", "-c", "user.email=evals@localhost", "-c", "commit.gpgsign=false",
            "commit", "--quiet", "--all", "--message", "A placed file and its hash, both edited"));
        var run = Run(ToolPath(), clone, path, "--base", Text(c, "base"), "--against", "HEAD");
        outputs.Add(run.Text);
        var found = Found(run.Text);
        var line = c.GetProperty("line").GetInt32();
        if (found.Count != 2 || found.Any(f => f.Rule != "R5" || f.Line != line)
            || !found.Any(f => f.Text.Contains(file)) || !found.Any(f => f.Text.Contains("this handoff")))
            wrong.Add(run.Text);
        results.Add(("H4", "a pass that edits a placed file and its hash is found, in the file and in the handoff", wrong));
    }

    // H5. Each seeded fault, as a draft, against the template its handoff was written to.
    {
        var wrong = new List<string>();
        var faults = cases.GetProperty("seededFaults").EnumerateArray().ToList();
        wrong.AddRange(faults.AsParallel().AsOrdered().SelectMany(f =>
        {
            var (id, rule, line) = (Text(f, "id"), Text(f, "rule"), f.GetProperty("line").GetInt32());
            var h = handoffs.Single(x => x.Path == Text(f, "handoff"));
            var lines = texts[h].Split('\n').ToList();
            foreach (var e in f.GetProperty("edits").EnumerateArray().Reverse())
            {
                var at = e.GetProperty("at").GetInt32() - 1;
                if (lines[at] != Text(e, "was")) return [$"{id}: line {at + 1} of {h.Path} is not what the edit expects"];
                lines.RemoveAt(at);
                lines.InsertRange(at, e.GetProperty("now").EnumerateArray().Select(l => l.GetString()!));
            }
            var copy = Write(Path.Combine(id, Path.GetFileName(h.Path)), string.Join('\n', lines));
            var found = Found(Lint([copy, "--template-at", h.Base]).Text);
            return found.Count == 1 && found[0].Rule == rule && found[0].Line == line ? Array.Empty<string>()
                : [$"{id}: expected {rule} at line {line}, found {(found.Count == 0 ? "nothing" : string.Join("; ", found.Select(x => $"{x.Rule} at {x.Line}")))}"];
        }));
        var after = faults.Count(f => Text(f, "written") == "after");
        if (after * 2 < faults.Count) wrong.Add($"only {after} of {faults.Count} faults were written after the tool");
        results.Add(("H5", $"{faults.Count} seeded faults, {after} of them written after the tool, each give their one finding", wrong));
    }

    // H6. Nothing found on the real handoffs but the known findings, and each of those still found.
    {
        var expected = known.Select(k => $"{Text(k, "handoff")}:{k.GetProperty("line").GetInt32()}: {Text(k, "rule")}").ToList();
        var found = handoffs.SelectMany(h => Found(runs[h].Text)).Select(f => $"{f.Path}:{f.Line}: {f.Rule}").ToList();
        var wrong = found.Except(expected).Select(f => $"not a known finding: {f}")
            .Concat(expected.Except(found).Select(k => $"a known finding, not found: {k}")).ToList();
        results.Add(("H6", $"{handoffs.Count} handoffs give the {known.Count} known findings and no other", wrong));
    }

    // H7. Each known finding cites its ruling, by words that stand in the rulings.
    {
        var rulings = File.ReadAllText(Rulings);
        var wrong = known.Where(k => !rulings.Contains(Text(k, "ruling")))
            .Select(k => $"{Text(k, "handoff")}:{k.GetProperty("line").GetInt32()} cites no entry in {Rulings}").ToList();
        results.Add(("H7", $"{known.Count} known findings each cite an entry in {Rulings}", wrong));
    }

    // H8. The exit codes, the last one a finding and an unreadable commit together.
    {
        var clean = handoffs.First(h => known.All(k => Text(k, "handoff") != h.Path));
        var fault = handoffs.First(h => known.Any(k => Text(k, "handoff") == h.Path) && h.TemplateAt is null);
        var untemplated = handoffs.First(h => h.TemplateAt is not null);
        const string NoCommit = "0000000000000000000000000000000000000000";
        var tie = Lint([fault.Path, "--base", fault.Base, "--against", NoCommit]);
        (string Case, int Expected, int Exit)[] exits =
        [
            ("no findings", 0, runs[clean].Exit),
            ("findings", 1, runs[fault].Exit),
            ("no such handoff", 2, Lint(["docs/handoffs/box-0-pass-0.md"]).Exit),
            ("no template at the base commit", 2, Lint([untemplated.Path, "--base", untemplated.Base]).Exit),
            ("no such commit", 2, Lint([clean.Path, "--base", NoCommit]).Exit),
            ("a finding and no such commit", 2, tie.Exit),
        ];
        var wrong = exits.Where(e => e.Exit != e.Expected).Select(e => $"{e.Case}: exit {e.Exit}, not {e.Expected}").ToList();
        if (Found(tie.Text).Count == 0) wrong.Add("a finding and no such commit: the finding is not printed");
        results.Add(("H8", $"{exits.Length} exit codes are right, 2 winning over 1", wrong));
    }

    // H9. The repo is as it was, and the source has one way to start a program: git, with four commands that read.
    {
        var wrong = new List<string>();
        if (State() != before) wrong.Add("git status, the index or the refs changed during the run");
        var calls = Regex.Matches(source, "\\bRun\\(\"([a-z-]+)\"").Select(m => m.Groups[1].Value).Distinct().ToList();
        wrong.AddRange(calls.Except(["show", "cat-file", "rev-parse", "ls-tree"]).Select(c => $"{Tool} calls git {c}"));
        if (calls.Count == 0) wrong.Add($"no call to git was read from {Tool}");
        if (Regex.Count(source, @"\bRun\((?!"")") != 1) wrong.Add($"{Tool} has a call to git whose command is not written out");
        if (Regex.Count(source, @"\bProcess\.Start\(") != 1 || Regex.Count(source, @"new ProcessStartInfo\(""git""\)") != 1)
            wrong.Add($"{Tool} starts a program other than git, or in more than one place");
        wrong.AddRange(Regex.Matches(source, @"\b(File\.(?!Exists|Read)\w+|Directory\.\w+|FileStream|StreamWriter)").Select(m => $"{Tool} uses {m.Value}"));
        results.Add(("H9", $"nothing in the repo changed, and git is called only through {string.Join(", ", calls.Order(StringComparer.Ordinal))}", wrong));
    }

    // H10. Every line of every run is one the tool may print, and each finding quotes its rule from the EC's table.
    {
        var wrong = new List<string>();
        var rules = Regex.Matches(File.ReadAllText(Criteria), @"^\| (R\d) \| (.+?) \|", RegexOptions.Multiline)
            .ToDictionary(m => m.Groups[1].Value, m => m.Groups[2].Value);
        var total = 0;
        foreach (var output in outputs)
        {
            var findings = 0;
            foreach (var line in Lines(output))
            {
                if (Regex.Match(line, @"^\S.*:\d+: (R\d): .+ \(""([^""]+)""\)$") is { Success: true } m)
                {
                    findings++;
                    if (!rules.TryGetValue(m.Groups[1].Value, out var rule) || !rule.Contains(m.Groups[2].Value))
                        wrong.Add($"does not quote its rule: {line}");
                }
                else if (Regex.IsMatch(line, @"^(No findings\.|1 finding\.|\d+ findings\.)$"))
                {
                    if (line != (findings switch { 0 => "No findings.", 1 => "1 finding.", _ => $"{findings} findings." }))
                        wrong.Add($"{findings} findings, and the count says {line}");
                }
                else if (!Regex.IsMatch(line, @"^\S.*:\d+: note: |^\S.* (on disk|at \w{7}), against \S+ (on disk|at \w{7})$"))
                    wrong.Add($"not a line the tool may print: {line}");
            }
            total += findings;
        }
        results.Add(("H10", $"{total} findings in {outputs.Count} runs are each one line that quotes its rule", wrong));
    }

    results.Add(("H11", "the tool uses no NuGet package",
        Regex.IsMatch(source, @"^\s*#:package", RegexOptions.Multiline) ? [$"{Tool} has a #:package directive"] : []));
    results.Add(("H12", "the skill's front matter turns model invocation off",
        Regex.IsMatch(File.ReadAllText(Skill).Replace("\r\n", "\n"), @"\A---\n(?:(?!---\n).*\n)*disable-model-invocation: true\n")
            ? [] : [$"{Skill} does not have disable-model-invocation: true"]));

    foreach (var (id, says, wrong) in results)
    {
        Console.WriteLine($"{id,-4}{(wrong.Count == 0 ? "pass" : "FAIL")}  {says}");
        foreach (var w in wrong) Console.WriteLine($"          {w.TrimEnd().Replace("\n", "\n          ")}");
    }
    var passed = results.Count(r => r.Wrong.Count == 0);
    Console.WriteLine($"{passed} of {results.Count} hard EC pass.");
    return passed == results.Count ? 0 : 1;

    // Runs the tool on this repo and keeps what it printed for H10.
    Result Lint(string[] arguments)
    {
        var run = Run(ToolPath(), ".", arguments);
        lock (outputs) outputs.Add(run.Text);
        return run;
    }
}
catch (Exception e) when (e is CannotRun or JsonException or KeyNotFoundException or System.ComponentModel.Win32Exception)
{
    Console.Error.WriteLine($"The eval run cannot finish: {e.Message}");
    return 2;
}
finally
{
    // Git marks a clone's objects read-only, and Windows does not delete a read-only file.
    foreach (var file in Directory.EnumerateFiles(temp, "*", SearchOption.AllDirectories)) File.SetAttributes(file, FileAttributes.Normal);
    Directory.Delete(temp, recursive: true);
}

string ToolPath() => Path.Combine(temp, "tool", OperatingSystem.IsWindows() ? "handoff-lint.exe" : "handoff-lint");

string Write(string name, string text)
{
    var path = Path.Combine(temp, name);
    Directory.CreateDirectory(Path.GetDirectoryName(path)!);
    File.WriteAllText(path, text);
    return path.Replace('\\', '/');
}

static byte[] Blob(string commit, string path) => Must(Run("git", ".", "show", $"{commit}:{path}")).Bytes;

static string State() => string.Join('\n', Must(Run("git", ".", "status", "--porcelain")).Text,
    Must(Run("git", ".", "ls-files", "--stage")).Text, Must(Run("git", ".", "show-ref")).Text);

static Result Must(Result result) => result.Exit == 0 ? result : throw new CannotRun(result.Errors.Trim());

static string Text(JsonElement element, string name) => element.GetProperty(name).GetString()!;

static string Sha(byte[] bytes) => Convert.ToHexStringLower(SHA256.HashData(bytes));

static List<string> Lines(string text) => [.. text.Split('\n').Select(l => l.TrimEnd('\r')).Where(l => l.Length > 0)];

static List<(string Letter, string Path)> RowsOf(string text) =>
    [.. Regex.Matches(text, "^\\| ([A-Z]+) \\| `([^`]+)` \\|", RegexOptions.Multiline).Select(m => (m.Groups[1].Value, m.Groups[2].Value))];

static List<Finding> Found(string output) =>
    [.. Lines(output).Select(l => Regex.Match(l, @"^(.+):(\d+): (R\d): ")).Where(m => m.Success)
        .Select(m => new Finding(m.Groups[1].Value, int.Parse(m.Groups[2].Value), m.Groups[3].Value, m.Result("$_")))];

static Result Run(string program, string folder, params string[] arguments)
{
    var start = new ProcessStartInfo(program) { WorkingDirectory = folder, RedirectStandardOutput = true, RedirectStandardError = true };
    foreach (var a in arguments) start.ArgumentList.Add(a);
    using var process = Process.Start(start)!;
    var errors = process.StandardError.ReadToEndAsync();
    using var output = new MemoryStream();
    process.StandardOutput.BaseStream.CopyTo(output);
    process.WaitForExit();
    return new Result(process.ExitCode, output.ToArray(), errors.Result);
}

record Handoff(string Path, string Base, string? TemplateAt)
{
    public string[] Arguments => [Path, "--base", Base, .. TemplateAt is null ? [] : new[] { "--template-at", TemplateAt }];
}
record Finding(string Path, int Line, string Rule, string Text);
record Result(int Exit, byte[] Bytes, string Errors) { public string Text => Encoding.UTF8.GetString(Bytes); }
class CannotRun(string message) : Exception(message);
