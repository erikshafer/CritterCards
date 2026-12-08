// The NuGet check: each pin in Directory.Packages.props against the newest versions on NuGet,
// and each floor a pinned package declares on another pinned package against that package's pin.
// Run at the repo root: dotnet run scripts/nuget-check.cs
// Exit code: 0 when every floor is met, 1 when a pin is under a floor, 2 when NuGet or the file cannot be read.
// It changes nothing: moving a pin is a ruled step.
// A floor is the lower bound of the range a package declares, read as inclusive; an upper bound is not checked.
// Pins are looked up as written, so they are written in NuGet's normal form, such as 1.0.0 rather than 1.0.

using System.Text.Json;
using System.Xml.Linq;

const string Feed = "https://api.nuget.org/v3-flatcontainer";
const string PinsFile = "Directory.Packages.props";

try
{
    var pins = XDocument.Load(PinsFile)
        .Descendants("PackageVersion")
        .Select(e => (Id: (string)e.Attribute("Include")!, Version: (string)e.Attribute("Version")!))
        .ToList();

    using var http = new HttpClient();
    http.DefaultRequestHeaders.UserAgent.ParseAdd("CritterCards-nuget-check");

    Console.WriteLine("Pins against NuGet (newest of every version NuGet holds, listed or not)");
    foreach (var (id, pin) in pins)
    {
        var versions = await Versions(http, id);
        var newest = versions.Max(SemVer.Comparer)!;
        var stable = versions.Where(v => !v.Contains('-')).Max(SemVer.Comparer) ?? "none";
        var verdict = SemVer.Compare(pin, newest) >= 0 ? "pin is newest" : "pin is behind";
        Console.WriteLine($"  {id} {pin}: newest {newest}, newest stable {stable}; {verdict}");
    }

    Console.WriteLine();
    Console.WriteLine("Floors the pinned packages declare on each other");
    var pinned = pins.ToDictionary(p => p.Id, p => p.Version, StringComparer.OrdinalIgnoreCase);
    var unmet = 0;
    foreach (var (id, pin) in pins)
    {
        var floors = (await Floors(http, id, pin))
            .Where(f => pinned.ContainsKey(f.Id))
            .Distinct()
            .OrderBy(f => f.Id, StringComparer.OrdinalIgnoreCase)
            .ThenBy(f => f.Floor, SemVer.Comparer);
        foreach (var (depId, floor) in floors)
        {
            var depPin = pinned[depId];
            var met = SemVer.Compare(depPin, floor) >= 0;
            if (!met) unmet++;
            Console.WriteLine($"  {id} {pin} needs {depId} >= {floor}: pinned {depPin}, {(met ? "met" : "NOT MET")}");
        }
    }

    Console.WriteLine();
    Console.WriteLine(unmet == 0 ? "Every floor is met." : $"{unmet} floor(s) not met.");
    return unmet == 0 ? 0 : 1;
}
catch (Exception e) when (e is HttpRequestException or TaskCanceledException or IOException
    or JsonException or KeyNotFoundException or System.Xml.XmlException)
{
    Console.Error.WriteLine($"Could not finish the check: {e.Message}");
    return 2;
}

static async Task<List<string>> Versions(HttpClient http, string id)
{
    var json = await http.GetStringAsync($"{Feed}/{id.ToLowerInvariant()}/index.json");
    using var doc = JsonDocument.Parse(json);
    return doc.RootElement.GetProperty("versions").EnumerateArray().Select(v => v.GetString()!).ToList();
}

static async Task<List<(string Id, string Floor)>> Floors(HttpClient http, string id, string version)
{
    var lower = id.ToLowerInvariant();
    var nuspec = XDocument.Parse(
        await http.GetStringAsync($"{Feed}/{lower}/{version.ToLowerInvariant()}/{lower}.nuspec"));
    return nuspec.Descendants()
        .Where(e => e.Name.LocalName == "dependency")
        .Select(e => ((string)e.Attribute("id")!, LowerBound((string?)e.Attribute("version") ?? "")))
        .Where(f => f.Item2.Length > 0)
        .ToList();
}

// A NuGet range such as "1.2.0", "[1.2.0, )" or "[1.2.0]" has its floor before the comma.
static string LowerBound(string range) =>
    range.Trim().TrimStart('[', '(').Split(',')[0].TrimEnd(']', ')').Trim();

// NuGet's version order, which is semantic versioning 2.0 with labels compared ignoring case: build metadata
// is ignored, numbers compare as numbers, and a prerelease comes before its release.
static class SemVer
{
    public static readonly IComparer<string> Comparer = Comparer<string>.Create(Compare);

    public static int Compare(string? a, string? b)
    {
        if (a is null || b is null) return a is null ? (b is null ? 0 : -1) : 1;
        var (coreA, preA) = Split(a);
        var (coreB, preB) = Split(b);

        var numsA = coreA.Split('.');
        var numsB = coreB.Split('.');
        for (var i = 0; i < Math.Max(numsA.Length, numsB.Length); i++)
        {
            var c = Number(numsA, i).CompareTo(Number(numsB, i));
            if (c != 0) return c;
        }

        if (preA.Length == 0 && preB.Length == 0) return 0;
        if (preA.Length == 0) return 1;
        if (preB.Length == 0) return -1;

        var idsA = preA.Split('.');
        var idsB = preB.Split('.');
        for (var i = 0; i < Math.Min(idsA.Length, idsB.Length); i++)
        {
            var isNumA = long.TryParse(idsA[i], out var nA);
            var isNumB = long.TryParse(idsB[i], out var nB);
            var c = (isNumA, isNumB) switch
            {
                (true, true) => nA.CompareTo(nB),
                (true, false) => -1,
                (false, true) => 1,
                _ => string.CompareOrdinal(idsA[i].ToLowerInvariant(), idsB[i].ToLowerInvariant()),
            };
            if (c != 0) return c;
        }
        return idsA.Length.CompareTo(idsB.Length);
    }

    private static (string Core, string Pre) Split(string version)
    {
        var plain = version.Split('+')[0];
        var dash = plain.IndexOf('-');
        return dash < 0 ? (plain, "") : (plain[..dash], plain[(dash + 1)..]);
    }

    private static long Number(string[] parts, int i) =>
        i < parts.Length && long.TryParse(parts[i], out var n) ? n : 0;
}
