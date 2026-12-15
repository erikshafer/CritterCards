// The Event Model render: draws each chapter of the canvas as an SVG, writes its slices, specs and open questions
// as Markdown, and draws the whole model as one SVG for the README, all into docs/event-model/.
// The canvas stays the source. Its elements are kept in docs/event-model/board.json, a snapshot taken from an
// export of the canvas's "elements" collection, one JSON document a line, each with its id and data.
// Run at the repo root:
//   dotnet run scripts/event-model.cs -- snapshot <export file>   takes a new snapshot, then renders
//   dotnet run scripts/event-model.cs -- render                   renders from the snapshot as it is
// Exit code: 0 when the files were written, 1 when the request is refused. A refused request writes nothing.

using System.Globalization;
using System.Net;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

const string Folder = "docs/event-model";
var boardPath = Path.Combine(Folder, "board.json");

try
{
    switch (args)
    {
        case ["snapshot", var export]:
            WriteSnapshot(export, boardPath);
            Render(boardPath);
            return 0;
        case ["render"]:
            Render(boardPath);
            return 0;
        default:
            throw new Refusal("Usage: snapshot <export file>, or render.");
    }
}
catch (Refusal refusal)
{
    Console.Error.WriteLine($"Refused: {refusal.Message}");
    return 1;
}
catch (Exception e) when (e is IOException or UnauthorizedAccessException or JsonException)
{
    Console.Error.WriteLine($"Refused: a file could not be read or written: {e.Message}");
    return 1;
}

// The snapshot keeps each element's id and data, in order of id, one element a line, so that a diff shows
// which elements the canvas changed.
void WriteSnapshot(string export, string path)
{
    if (!File.Exists(export)) throw new Refusal($"There is no export at {export}.");
    var elements = new List<JsonObject>();
    foreach (var line in File.ReadLines(export))
    {
        var at = line.IndexOf('{');
        if (at < 0) continue;
        if (JsonNode.Parse(line[at..]) is not JsonObject row || row["id"] is null || row["data"] is not JsonObject data)
            throw new Refusal("A line of the export is not a document with an id and data.");
        var element = new JsonObject { ["id"] = row["id"]!.GetValue<string>() };
        foreach (var (key, value) in data) element[key] = value?.DeepClone();
        elements.Add(element);
    }
    if (elements.Count == 0) throw new Refusal("The export holds no elements.");
    var lines = elements.OrderBy(e => IdNumber(e["id"]!.GetValue<string>())).Select(e => "  " + e.ToJsonString(new JsonSerializerOptions { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping }));
    Directory.CreateDirectory(Folder);
    File.WriteAllText(path, "[\n" + string.Join(",\n", lines) + "\n]\n");
    Console.WriteLine($"{path}: {elements.Count} elements");
}

int IdNumber(string id) => int.TryParse(id.TrimStart('e'), out var n) ? n : int.MaxValue;

void Render(string path)
{
    if (!File.Exists(path)) throw new Refusal($"There is no snapshot at {path}. Take one with snapshot first.");
    var board = JsonNode.Parse(File.ReadAllText(path))!.AsArray().Select(n => new Element(n!.AsObject())).ToList();
    var chapters = Chapters(board);
    if (chapters.Count == 0) throw new Refusal("The snapshot has no chapter title.");

    var files = new List<(string Name, string Text)>();
    foreach (var chapter in chapters)
    {
        files.Add(($"chapter-{chapter.Number}.svg", ChapterSvg(chapter)));
        files.Add(($"chapter-{chapter.Number}.md", ChapterMarkdown(chapter)));
    }
    files.Add(("event-model.svg", OverviewSvg(chapters)));

    foreach (var (name, text) in files)
    {
        File.WriteAllText(Path.Combine(Folder, name), text);
        Console.WriteLine(Path.Combine(Folder, name));
    }
}

// A chapter runs from its title down to the next chapter's title.
List<Chapter> Chapters(List<Element> board)
{
    var titles = board.Where(e => e.Type == "text" && e.Size == "title").OrderBy(e => e.Y).ToList();
    var chapters = new List<Chapter>();
    for (var i = 0; i < titles.Count; i++)
    {
        var top = titles[i].Y;
        var bottom = i + 1 < titles.Count ? titles[i + 1].Y : double.MaxValue;
        var inside = board.Where(e => e.Type != "arrow" && e.Y >= top && e.Y < bottom).ToList();
        var match = Regex.Match(titles[i].Text, @"chapter (\d+):?\s*(.*)$");
        if (!match.Success) throw new Refusal($"The title \"{titles[i].Text}\" names no chapter.");
        var ids = inside.Select(e => e.Id).ToHashSet();
        chapters.Add(new Chapter(
            int.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture),
            match.Groups[2].Value,
            titles[i].Text,
            inside.FirstOrDefault(e => e.Type == "text" && e.Wrap >= 1000)?.Text ?? "",
            inside.Where(e => e.Type == "container").OrderBy(e => e.X).ToList(),
            inside.Where(e => e.Type == "shape").ToList(),
            inside.Where(e => e.Type == "text" && e.Wrap == 150).OrderBy(e => e.Y).ToList(),
            inside.Where(e => e.Type == "text" && e.Size == "small").ToList(),
            inside.Where(e => e.Groups.Count > 0).ToList(),
            board.Where(e => e.Type == "arrow" && ids.Contains(e.From) && ids.Contains(e.To)).ToList()));
    }
    return chapters;
}

// ---------- One chapter, as on the canvas: slices left to right, in three lanes ----------

string ChapterSvg(Chapter c)
{
    var lanes = Lanes(c);
    var shapes = c.Shapes.ToDictionary(s => s.Id, s => Fit(s));
    var slicesTop = c.Slices.Min(s => s.Y);
    var shapesBottom = shapes.Values.Max(s => s.Y + s.H);
    var left = -20.0;
    var top = slicesTop - 110;
    var right = c.Slices.Max(s => s.X + s.W) + 30;
    var bottom = shapesBottom + 40;
    var svg = new Svg(right - left, bottom - top, left, top);

    svg.Text(0, slicesTop - 72, $"CritterCards · chapter {c.Number}: {c.Name}", 26, bold: true);
    foreach (var lane in lanes)
    {
        svg.Rect(left + 10, lane.Top, right - left - 20, lane.Bottom - lane.Top, "#f6f8fa", "none", 8);
        svg.WrappedText(0, (lane.Top + lane.Bottom) / 2, 140, Plain(lane.Label.Text), 15, bold: true, anchor: "start");
    }
    foreach (var slice in c.Slices)
    {
        var height = shapesBottom + 20 - (slice.Y - 40);
        svg.Rect(slice.X, slice.Y - 40, slice.W, height, "none", "#afb8c1", 10, dash: true);
        SliceLabel(svg, slice, slice.X + 12, slice.Y - 15, slice.W - 24);
    }
    foreach (var arrow in c.Arrows) DrawArrow(svg, arrow, shapes);
    foreach (var shape in shapes.Values) DrawShape(svg, shape, 15, 13);
    return svg.ToString();
}

List<Lane> Lanes(Chapter c)
{
    var lanes = new List<Lane>();
    foreach (var label in c.LaneLabels)
    {
        var mine = c.Shapes.Where(s => NearestLabel(c, s) == label).ToList();
        if (mine.Count == 0) continue;
        lanes.Add(new Lane(label, mine.Min(s => s.Y) - 16, mine.Max(s => Fit(s).Y + Fit(s).H) + 16, mine));
    }
    return lanes;
}

Element NearestLabel(Chapter c, Element shape) =>
    c.LaneLabels.Where(l => l.Y <= shape.Y + shape.H).OrderBy(l => Math.Abs(l.Y - (shape.Y + 35))).First();

// A block keeps its place and width; it grows down only when its words need more room than the canvas gave it.
Element Fit(Element shape)
{
    var (title, body) = TitleAndBody(shape.Text);
    var needed = BlockHeight(title, body, shape.W - 24, 15, 13) + 22;
    return needed > shape.H ? shape with { H = needed } : shape;
}

void SliceLabel(Svg svg, Element slice, double x, double y, double width, bool twoLines = false)
{
    var parts = slice.Text.Split(" · ");
    var stage = parts.Length > 2 ? parts[^1] : "";
    var name = string.Join(" · ", stage == "" ? parts : parts[..^1]);
    var room = width - (stage == "" ? 0 : TextWidth(stage, 12, true) + 22);
    var size = 14.0;
    var lines = new List<string> { name };
    if (twoLines && TextWidth(name, size, true) > room) lines = Wrap(name, room, size, true);
    while (size > 11 && lines.Max(l => TextWidth(l, size, true)) > room) size -= 0.5;
    var lineY = y - (lines.Count - 1) * size * 0.65;
    foreach (var line in lines) { svg.Text(x, lineY, line, size, bold: true); lineY += size * 1.3; }
    if (stage == "") return;
    var badgeWidth = TextWidth(stage, 12, true) + 14;
    var badgeX = x + width - badgeWidth;
    var (fill, ink) = stage == "Green" ? ("#dafbe1", "#1a7f37") : ("#eaeef2", "#57606a");
    svg.Rect(badgeX, y - 14, badgeWidth, 20, fill, "none", 10);
    svg.Text(badgeX + badgeWidth / 2, y + 0.5, stage, 12, bold: true, anchor: "middle", color: ink);
}

void DrawShape(Svg svg, Element s, double titleSize, double bodySize)
{
    var (fill, stroke) = Palette(s.Color);
    if (s.Kind == "hexagon")
    {
        var inset = Math.Min(24, s.W / 6);
        var mid = s.Y + s.H / 2;
        svg.Polygon([(s.X + inset, s.Y), (s.X + s.W - inset, s.Y), (s.X + s.W, mid), (s.X + s.W - inset, s.Y + s.H), (s.X + inset, s.Y + s.H), (s.X, mid)], fill, stroke);
    }
    else svg.Rect(s.X, s.Y, s.W, s.H, fill, stroke, 6);

    var (title, body) = TitleAndBody(s.Text);
    var inner = s.W - (s.Kind == "hexagon" ? 52 : 24);
    var titleLines = Wrap(title, inner, titleSize, true);
    var bodyLines = Wrap(body, inner, bodySize, false);
    var height = BlockHeight(title, body, inner, titleSize, bodySize);
    var y = s.Y + (s.H - height) / 2;
    foreach (var line in titleLines) { y += titleSize * 1.3; svg.Text(s.X + s.W / 2, y - titleSize * 0.3, line, titleSize, bold: true, anchor: "middle"); }
    if (bodyLines.Count > 0) y += 4;
    foreach (var line in bodyLines) { y += bodySize * 1.35; svg.Text(s.X + s.W / 2, y - bodySize * 0.35, line, bodySize, anchor: "middle", color: "#424a53"); }
}

double BlockHeight(string title, string body, double width, double titleSize, double bodySize)
{
    var bodyLines = Wrap(body, width, bodySize, false).Count;
    return Wrap(title, width, titleSize, true).Count * titleSize * 1.3 + (bodyLines > 0 ? 4 + bodyLines * bodySize * 1.35 : 0);
}

(string Fill, string Stroke) Palette(string color) => color switch
{
    "blue" => ("#dbeafe", "#3b82f6"),
    "green" => ("#dcfce7", "#22a050"),
    "peach" => ("#ffe4cc", "#f08c38"),
    "gray" => ("#e5e7eb", "#6b7280"),
    _ => ("#ffffff", "#8c959f"),
};

// An arrow runs in right-angle legs between the middles of the sides it names. With bends ["v", d] it leaves its
// start upright, runs level d below the start's centre, and drops into its end; the level leg moves down past any
// block it would cross.
void DrawArrow(Svg svg, Element arrow, Dictionary<string, Element> shapes)
{
    if (!shapes.TryGetValue(arrow.From, out var from) || !shapes.TryGetValue(arrow.To, out var to)) return;
    List<(double X, double Y)> points;
    if (arrow.Bends is ["v", double offset])
    {
        var level = from.Y + from.H / 2 + offset;
        var startX = from.X + from.W / 2;
        var endX = to.X + to.W / 2;
        var others = shapes.Values.Where(s => s != from && s != to).ToList();
        // A block under the start would hide the leg that drops from it, so the arrow leaves by the side that
        // faces its end, and drops in the gutter between slices.
        var blocked = others.Any(s => s.X < startX && startX < s.X + s.W && s.Y >= from.Y + from.H && s.Y < level);
        var gutterX = endX < startX ? from.X - 32 : from.X + from.W + 32;
        var legX = blocked ? gutterX : startX;
        foreach (var shape in others.OrderBy(s => s.Y))
        {
            var crossesLevel = shape.Y - 6 < level && level < shape.Y + shape.H + 6
                && shape.X < Math.Max(legX, endX) && shape.X + shape.W > Math.Min(legX, endX);
            if (crossesLevel) level = shape.Y + shape.H + 14;
        }
        var end = (endX, level > to.Y ? to.Y + to.H : to.Y);
        points = blocked
            ? [(endX < startX ? from.X : from.X + from.W, from.Y + from.H / 2), (gutterX, from.Y + from.H / 2), (gutterX, level), (endX, level), end]
            : [(startX, level > from.Y ? from.Y + from.H : from.Y), (startX, level), (endX, level), end];
    }
    else
    {
        var start = Side(from, arrow.FromSide);
        var end = Side(to, arrow.ToSide);
        var fromUpright = arrow.FromSide is "top" or "bottom";
        var toUpright = arrow.ToSide is "top" or "bottom";
        if (Math.Abs(start.X - end.X) < 1 || Math.Abs(start.Y - end.Y) < 1) points = [start, end];
        else if (fromUpright && toUpright) points = [start, (start.X, (start.Y + end.Y) / 2), (end.X, (start.Y + end.Y) / 2), end];
        else if (!fromUpright && !toUpright) points = [start, ((start.X + end.X) / 2, start.Y), ((start.X + end.X) / 2, end.Y), end];
        else if (fromUpright) points = [start, (start.X, end.Y), end];
        else points = [start, (end.X, start.Y), end];
    }
    svg.Arrow(points, arrow.Dash);
}

(double X, double Y) Side(Element s, string side) => side switch
{
    "top" => (s.X + s.W / 2, s.Y),
    "bottom" => (s.X + s.W / 2, s.Y + s.H),
    "left" => (s.X, s.Y + s.H / 2),
    _ => (s.X + s.W, s.Y + s.H / 2),
};

// ---------- The whole model, for the README: time runs down the page, one row a slice ----------

string OverviewSvg(List<Chapter> chapters)
{
    const double margin = 24, sliceWidth = 250, laneWidth = 210, gap = 14, boxHeight = 46;
    string[] laneNames = ["Clerk's screen", "Command or view", "Events"];
    var laneX = Enumerable.Range(0, 3).Select(i => margin + sliceWidth + gap + i * (laneWidth + gap)).ToArray();
    var width = laneX[2] + laneWidth + margin;

    var y = margin;
    var drawn = new List<Action<Svg>>();

    drawn.Add(s => s.Text(margin, margin + 26, "CritterCards · the Event Model", 26, bold: true));
    drawn.Add(s => s.Text(margin, margin + 50, "Time runs down the page. Each chapter's own drawing runs left to right, as on the canvas.", 13, color: "#57606a"));
    y += 76;
    var headerY = y;
    drawn.Add(s =>
    {
        for (var i = 0; i < 3; i++) s.Text(laneX[i] + laneWidth / 2, headerY + 14, laneNames[i], 14, bold: true, anchor: "middle", color: "#57606a");
    });
    y += 26;

    foreach (var chapter in chapters)
    {
        var chapterY = y + 10;
        drawn.Add(s => s.Text(margin, chapterY + 22, $"Chapter {chapter.Number}: {chapter.Name}", 18, bold: true));
        y += 42;
        var lanes = Lanes(chapter);
        foreach (var slice in chapter.Slices)
        {
            var cells = new List<Element>[3];
            for (var i = 0; i < 3; i++)
                cells[i] = i < lanes.Count
                    ? lanes[i].Shapes.Where(s => s.X >= slice.X && s.X < slice.X + slice.W).OrderBy(s => s.Y).ToList()
                    : [];
            var count = Math.Max(1, cells.Max(c => c.Count));
            var rowHeight = count * boxHeight + (count - 1) * 8 + 16;
            var rowY = y;
            drawn.Add(s =>
            {
                s.Rect(margin, rowY, width - 2 * margin, rowHeight, "#f6f8fa", "none", 8);
                SliceLabel(s, slice, margin + 12, rowY + rowHeight / 2 + 5, sliceWidth - 16, twoLines: true);
                for (var i = 0; i < 3; i++)
                    for (var k = 0; k < cells[i].Count; k++)
                    {
                        var shape = cells[i][k];
                        var box = shape with { X = laneX[i], Y = rowY + 8 + k * (boxHeight + 8), W = laneWidth, H = boxHeight };
                        var (title, _) = TitleAndBody(shape.Text);
                        DrawShape(s, box with { Text = $"**{title}**" }, Wrap(title, laneWidth - 24, 13.5, true).Count > 1 ? 12 : 13.5, 12);
                    }
            });
            y += rowHeight + 8;
        }
        y += 6;
    }

    var svg = new Svg(width, y + margin, 0, 0);
    foreach (var draw in drawn) draw(svg);
    return svg.ToString();
}

// ---------- One chapter, in words ----------

string ChapterMarkdown(Chapter c)
{
    var md = new StringBuilder();
    md.Append($"# Chapter {c.Number}: {c.Name}\n\n");
    md.Append("*Written by `scripts/event-model.cs` from `board.json`, the canvas's snapshot. Do not edit it by hand.*\n\n");
    md.Append(c.Description.Trim()).Append("\n\n");
    md.Append($"![Chapter {c.Number}'s Event Model](chapter-{c.Number}.svg)\n\n");

    var lanes = Lanes(c);
    foreach (var slice in c.Slices)
    {
        md.Append($"## {slice.Text}\n\n");
        foreach (var lane in lanes)
        {
            var inSlice = lane.Shapes.Where(s => s.X >= slice.X && s.X < slice.X + slice.W).OrderBy(s => s.Y).ToList();
            if (inSlice.Count == 0) continue;
            var items = inSlice.Select(s =>
            {
                var (title, body) = TitleAndBody(s.Text);
                var kind = s.Color switch { "blue" => "command", "green" => "view", "peach" => "event", "gray" => "automation", _ => "screen" };
                return $"**{title}** ({kind})" + (body == "" ? "" : $": {body}");
            });
            md.Append($"- {Plain(lane.Label.Text)}: {string.Join("; ", items)}\n");
        }
        md.Append('\n');
        foreach (var spec in c.Specs.Where(s => s.X >= slice.X && s.X < slice.X + slice.W).OrderBy(s => s.Y))
            md.Append(Regex.Replace(spec.Text.Trim(), @"^\*\*Specs\*\*", "### Specs")).Append("\n\n");
    }

    var header = c.Questions.FirstOrDefault(q => q.Size == "large");
    var cells = c.Questions.Where(q => q != header).GroupBy(q => q.X).OrderBy(g => g.Key);
    var pairs = new List<(double Y, double X, string Question, string Answer)>();
    foreach (var column in cells)
    {
        var inOrder = column.OrderBy(q => q.Y).ToList();
        for (var i = 0; i < inOrder.Count; i += 2)
            pairs.Add((inOrder[i].Y, inOrder[i].X, inOrder[i].Text.Trim(), i + 1 < inOrder.Count ? inOrder[i + 1].Text.Trim() : ""));
    }
    if (pairs.Count > 0)
    {
        md.Append($"## {header?.Text ?? "Open questions"}\n\n| Question | Answer |\n|---|---|\n");
        foreach (var (_, _, question, answer) in pairs.OrderBy(p => p.Y).ThenBy(p => p.X))
            md.Append($"| {Cell(question)} | {Cell(answer)} |\n");
    }
    return md.ToString().TrimEnd() + "\n";
}

string Cell(string text) => text.Replace("|", "\\|").Replace("\r", "").Replace("\n", " ");

// ---------- Words ----------

(string Title, string Body) TitleAndBody(string text)
{
    var lines = text.Replace("\r", "").Split('\n');
    var first = lines[0].Trim();
    var title = first.StartsWith("**") && first.EndsWith("**") ? first.Trim('*') : "";
    var body = string.Join(" ", title == "" ? lines : lines[1..]).Trim();
    return (title, Plain(body));
}

string Plain(string text) => text.Replace("**", "").Replace("`", "").Trim();

List<string> Wrap(string text, double width, double size, bool bold)
{
    var lines = new List<string>();
    if (text.Trim() == "") return lines;
    var line = "";
    foreach (var word in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
    {
        var next = line == "" ? word : line + " " + word;
        if (line != "" && TextWidth(next, size, bold) > width) { lines.Add(line); line = word; }
        else line = next;
    }
    lines.Add(line);
    return lines;
}

// A rough width for a sans-serif face, so that lines wrap a little early rather than spill.
double TextWidth(string text, double size, bool bold)
{
    var em = 0.0;
    foreach (var ch in text)
        em += ch switch
        {
            'i' or 'l' or 'j' or '.' or ',' or '\'' or '|' or ':' or ';' or '!' or '·' => 0.3,
            ' ' or 'f' or 't' or 'r' or '(' or ')' => 0.36,
            'm' or 'w' or 'M' or 'W' or '%' => 0.88,
            _ when char.IsUpper(ch) => 0.68,
            _ when char.IsDigit(ch) => 0.58,
            _ => 0.56,
        };
    return em * size * (bold ? 1.06 : 1.0);
}

sealed class Refusal(string message) : Exception(message);

sealed record Element(string Id, string Type, double X, double Y, double W, double H, string Text, string Color,
    string Kind, string Size, double Wrap, string From, string To, string FromSide, string ToSide, bool Dash,
    List<string> Groups, object[]? Bends)
{
    public Element(JsonObject o) : this(
        o["id"]!.GetValue<string>(),
        Str(o, "type"), Num(o, "x"), Num(o, "y"), Num(o, "w"), Num(o, "h"), Str(o, "text"), Str(o, "color"),
        Str(o, "kind"), Str(o, "size"), Num(o, "wrap"), Str(o, "from"), Str(o, "to"), Str(o, "fromSide"), Str(o, "toSide"),
        o["dash"]?.GetValue<bool>() ?? false,
        o["groups"]?.AsArray().Select(g => g!.GetValue<string>()).ToList() ?? [],
        o["bends"]?.AsArray().Select(b => b!.GetValueKind() == JsonValueKind.Number ? (object)b.GetValue<double>() : b.GetValue<string>()).ToArray())
    { }

    static string Str(JsonObject o, string key) => o[key]?.GetValueKind() == JsonValueKind.String ? o[key]!.GetValue<string>() : "";
    static double Num(JsonObject o, string key) => o[key]?.GetValueKind() == JsonValueKind.Number ? o[key]!.GetValue<double>() : 0;
}

sealed record Chapter(int Number, string Name, string Title, string Description, List<Element> Slices,
    List<Element> Shapes, List<Element> LaneLabels, List<Element> Specs, List<Element> Questions, List<Element> Arrows);

sealed record Lane(Element Label, double Top, double Bottom, List<Element> Shapes);

sealed class Svg(double width, double height, double left, double top)
{
    const string Font = "-apple-system, BlinkMacSystemFont, 'Segoe UI', Helvetica, Arial, sans-serif";
    readonly StringBuilder body = new();

    static string N(double v) => Math.Round(v, 1).ToString(CultureInfo.InvariantCulture);

    public void Rect(double x, double y, double w, double h, string fill, string stroke, double radius, bool dash = false) =>
        body.Append($"  <rect x=\"{N(x)}\" y=\"{N(y)}\" width=\"{N(w)}\" height=\"{N(h)}\" rx=\"{N(radius)}\" fill=\"{fill}\" stroke=\"{stroke}\"{(stroke == "none" ? "" : " stroke-width=\"1.5\"")}{(dash ? " stroke-dasharray=\"6 5\"" : "")}/>\n");

    public void Polygon(IEnumerable<(double X, double Y)> points, string fill, string stroke) =>
        body.Append($"  <polygon points=\"{string.Join(" ", points.Select(p => $"{N(p.X)},{N(p.Y)}"))}\" fill=\"{fill}\" stroke=\"{stroke}\" stroke-width=\"1.5\"/>\n");

    public void Text(double x, double y, string text, double size, bool bold = false, string anchor = "start", string color = "#1f2328") =>
        body.Append($"  <text x=\"{N(x)}\" y=\"{N(y)}\" font-size=\"{N(size)}\"{(bold ? " font-weight=\"600\"" : "")}{(anchor == "start" ? "" : $" text-anchor=\"{anchor}\"")} fill=\"{color}\">{WebUtility.HtmlEncode(text)}</text>\n");

    public void WrappedText(double x, double middle, double width, string text, double size, bool bold, string anchor)
    {
        var words = text.Split(' ');
        var lines = new List<string>();
        var line = "";
        foreach (var word in words)
        {
            var next = line == "" ? word : line + " " + word;
            if (line != "" && next.Length * size * 0.6 > width) { lines.Add(line); line = word; } else line = next;
        }
        lines.Add(line);
        var y = middle - (lines.Count - 1) * size * 0.65 + size * 0.35;
        foreach (var l in lines) { Text(x, y, l, size, bold, anchor, "#57606a"); y += size * 1.3; }
    }

    public void Arrow(List<(double X, double Y)> points, bool dash) =>
        body.Append($"  <polyline points=\"{string.Join(" ", points.Select(p => $"{N(p.X)},{N(p.Y)}"))}\" fill=\"none\" stroke=\"#57606a\" stroke-width=\"1.6\" stroke-linejoin=\"round\"{(dash ? " stroke-dasharray=\"6 4\"" : "")} marker-end=\"url(#head)\"/>\n");

    public override string ToString() =>
        $"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{N(width)}\" height=\"{N(height)}\" viewBox=\"{N(left)} {N(top)} {N(width)} {N(height)}\" font-family=\"{Font}\">\n" +
        "  <defs><marker id=\"head\" viewBox=\"0 0 10 10\" refX=\"9\" refY=\"5\" markerWidth=\"8\" markerHeight=\"8\" orient=\"auto-start-reverse\"><path d=\"M0,0 L10,5 L0,10 z\" fill=\"#57606a\"/></marker></defs>\n" +
        $"  <rect x=\"{N(left)}\" y=\"{N(top)}\" width=\"{N(width)}\" height=\"{N(height)}\" fill=\"#ffffff\"/>\n" +
        body + "</svg>\n";
}
