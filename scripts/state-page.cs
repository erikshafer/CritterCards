// The state-page rewrite: sets one row of the slice stages table, or adds one session to the ledger,
// in docs/state.md. It touches nothing else on the page; the rest is rewritten by hand.
// Run at the repo root:
//   dotnet run scripts/state-page.cs -- stage "<slice>" "<stage>" [<spec class>]
//   dotnet run scripts/state-page.cs -- ledger <box> <yyyy-MM-dd> "<outcome>"
// Put --file <path> first to rewrite another copy of the page.
// Exit code: 0 when the page was rewritten or already said so, 1 when the request is refused.
// A refused request leaves the page as it was. It does not check the order of stages, so a stage can be set back
// to correct a mistake; nor does it check a box against the cap.

using System.Globalization;

string[] Stages = ["Modelled", "Declared", "Handed off", "Green"];

var path = "docs/state.md";
var rest = args.ToList();
if (rest.Count >= 2 && rest[0] == "--file")
{
    path = rest[1];
    rest = rest[2..];
}

try
{
    if (!File.Exists(path)) throw new Refusal($"There is no page at {path}.");
    var text = File.ReadAllText(path);
    var newline = text.Contains("\r\n") ? "\r\n" : "\n";
    var lines = text.Split(newline).ToList();

    var (heading, table) = rest switch
    {
        ["stage", var slice, var stage] => ("## Slice stages", SetStage(lines, slice, stage, null)),
        ["stage", var slice, var stage, var specClass] => ("## Slice stages", SetStage(lines, slice, stage, specClass)),
        ["ledger", var box, var date, var outcome] => ("## Ledger", AddSession(lines, box, date, outcome)),
        _ => throw new Refusal(
            "Usage: stage \"<slice>\" \"<stage>\" [<spec class>], or ledger <box> <yyyy-MM-dd> \"<outcome>\"."),
    };

    File.WriteAllText(path, string.Join(newline, lines));
    Console.WriteLine(heading);
    foreach (var line in table) Console.WriteLine(line);
    return 0;
}
catch (Refusal refusal)
{
    Console.Error.WriteLine($"Refused: {refusal.Message}");
    return 1;
}
catch (Exception e) when (e is IOException or UnauthorizedAccessException)
{
    Console.Error.WriteLine($"Refused: the page could not be read or written: {e.Message}");
    return 1;
}

List<string> SetStage(List<string> lines, string slice, string stage, string? specClass)
{
    if (!Stages.Contains(stage))
        throw new Refusal($"\"{stage}\" is not a stage. The stages are {string.Join(", ", Stages)}.");
    Cell(slice, "A slice");
    if (specClass is not null) Cell(specClass, "A spec class");

    var (start, end) = Table(lines, "## Slice stages");
    for (var i = start + 2; i < end; i++)
    {
        var cells = Cells(lines[i]);
        if (cells[0] != slice) continue;
        if (specClass is not null && cells[1].Trim('`') != specClass)
            throw new Refusal($"The spec class for {slice} is {cells[1]}, not `{specClass}`.");
        lines[i] = Row(cells[0], cells[1], stage);
        return lines[start..end];
    }

    if (specClass is null)
        throw new Refusal($"There is no row for {slice}. Give its spec class to add one.");
    lines.Insert(end, Row(slice, $"`{specClass}`", stage));
    return lines[start..(end + 1)];
}

List<string> AddSession(List<string> lines, string box, string date, string outcome)
{
    if (!int.TryParse(box, NumberStyles.None, CultureInfo.InvariantCulture, out var boxNumber) || boxNumber < 1)
        throw new Refusal($"\"{box}\" is not a box number.");
    if (!DateOnly.TryParseExact(date, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
        throw new Refusal($"\"{date}\" is not a date in the form yyyy-MM-dd.");
    Cell(outcome, "An outcome");

    var (start, end) = Table(lines, "## Ledger");
    var boxCell = boxNumber.ToString(CultureInfo.InvariantCulture);
    var session = lines[(start + 2)..end].Count(row => Cells(row)[0] == boxCell) + 1;
    lines.Insert(end, Row(boxCell, session.ToString(CultureInfo.InvariantCulture), date, outcome));
    return lines[start..(end + 1)];
}

// The table under a heading: the index of its header row, and the index just past its last row.
(int Start, int End) Table(List<string> lines, string heading)
{
    var at = lines.IndexOf(heading);
    if (at < 0) throw new Refusal($"The page has no \"{heading}\" heading.");
    var start = lines.FindIndex(at + 1, line => line.StartsWith('|') || line.StartsWith("## "));
    if (start < 0 || !lines[start].StartsWith('|') || start + 1 >= lines.Count || !lines[start + 1].StartsWith("|---"))
        throw new Refusal($"There is no table under \"{heading}\".");
    var end = start + 2;
    while (end < lines.Count && lines[end].StartsWith('|')) end++;
    return (start, end);
}

static string[] Cells(string row) => row.Trim().Trim('|').Split('|').Select(c => c.Trim()).ToArray();

static string Row(params string[] cells) => $"| {string.Join(" | ", cells)} |";

static void Cell(string value, string what)
{
    if (string.IsNullOrWhiteSpace(value) || value.Contains('|') || value.Contains('`') || value.Contains('\n')
        || value != value.Trim())
        throw new Refusal($"{what} must be one line of text, with no \"|\" or \"`\" and no space at either end.");
}

sealed class Refusal(string message) : Exception(message);
