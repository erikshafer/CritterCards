# Box 2 · pass 3 — see the shelf, green

*Drafted 2026-12-09 after the Sell a single retrospective's rulings and the See the shelf cards, and frozen when it merges to `main` on Erik's yes. Not edited after that; a revised handoff is a new file. Branch: `box-2/pass-3-see-the-shelf`. Base: `main` at the commit that adds this file. What `AGENTS.md` and `docs/rulings.md` say stands; this handoff names only how its pass differs.*

## Task

Build slice 2, see the shelf, so that its three specs pass on Marten and PostgreSQL, with PostgreSQL started in Docker by Testcontainers, after moving Marten to 10.0.0-rc.6 and WolverineFx and WolverineFx.Bobcat to 7.0.0-rc.9. The nine specs of stock singles and sell a single stay green, and the one spec of see today's sales stays pending. Then take the moved pins off the state page's open items, and move the slice to Green with the state-page rewrite. This pass is mechanical: every file it writes is given below, word for word, and every check below was run on these exact files before the freeze.

**First:** commit `docs/handoffs/box-2-pass-3-report.md` holding only `## Plan` and `## Projected spend` (the seven currencies the glossary's "Spend" names). Box 2, pass 2, which built a slice the same way, took about 5 minutes of machine time; project from that.

**Then start Docker.** The specs need a running Docker engine: Testcontainers starts PostgreSQL in it. In the cloud environment Docker is installed but its engine is not running, and pulls from Docker Hub are rate-limited. Start the engine with Google's mirror of Docker Hub, `mirror.gcr.io`, in front of Docker Hub, and wait for it to answer. Run these at the prompt; they change the environment, not the repo:

```sh
nohup dockerd --registry-mirror=https://mirror.gcr.io > /tmp/dockerd.log 2>&1 &
for i in $(seq 1 30); do docker info > /dev/null 2>&1 && break; sleep 2; done
docker info --format '{{.ServerVersion}} {{.RegistryConfig.Mirrors}}'
```

The last command prints a version number and `[https://mirror.gcr.io/]`. If it prints an error instead, Docker cannot run: that is the stop clause's "no Docker", and the report gives the last lines of `/tmp/dockerd.log`. If Docker was already running with that mirror, that is not a deviation.

**Then place the files.** Each appendix holds one file's full text, between a line of four backticks with a language tag and the next line of four backticks. Place each with the command below, run at the repo root as a shell command at the prompt, with `X` the appendix letter and `FILE` the file's path. This pass writes no script file, adds no project or package reference, and runs no `dotnet new`, `dotnet add` or `dotnet sln` command.

```sh
awk -v h="## Appendix X " 'index($0,h)==1{f=1;next} f&&/^````/{if(o)exit;o=1;next} f&&o{print}' docs/handoffs/box-2-pass-3.md > FILE
```

| Appendix | File | Change |
|---|---|---|
| A | `Directory.Packages.props` | Marten to 10.0.0-rc.6; WolverineFx and WolverineFx.Bobcat to 7.0.0-rc.9 |
| B | `src/CritterCards/EventStore.cs` | Keys `ShelfListing` by its listing id and adds the shelf's projection, inline |
| C | `src/CritterCards/Singles/ShelfListing.cs` | Gains the shelf's projection, `ShelfProjection`, and its query, `Shelf.ByGame` |
| D | `tests/CritterCards.Specs/SpecStore.cs` | Emptying the store also deletes the documents the projections keep |
| E | `tests/CritterCards.Specs/ShelfListingSpecs.cs` | The 3 specs written; now regression specs |

**Then update the state page.** Run these two commands at the repo root. The first deletes the open item for the two pins this pass moves; it is the only line of the page written by hand. The second is the state-page rewrite: it changes one row of the slice stages, See the shelf, from Handed off to Green, and prints the slice stages table. The state page has no appendix: check 2's hash says whether the two commands wrote what the freeze expects.

```sh
sed -i '/^| WolverineFx 7.0.0-rc.1 and Marten 10.0.0-rc.3, behind the newest on NuGet |/d' docs/state.md
DOTNET_NOLOGO=1 DOTNET_CLI_TELEMETRY_OPTOUT=1 dotnet run scripts/state-page.cs -- stage "See the shelf" Green
```

Commit the six files in one or more commits, staging by path.

**Done when.** Checks that are commands go into the report's Verified, each as the command and its full output, as the charter's Oracle requires. The rest are for the look-over to judge. Run every `dotnet` command with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set, so its output holds no first-run banner. Where a check names an exit code, show it as `$ echo $?` and its output, run in the same shell straight after the command. Checks 1 to 7 are commands, run at the repo root after the files are committed; checks 8 to 10 are for the look-over.

1. `git diff --name-only main...HEAD` prints exactly these 7 paths, and nothing else: `Directory.Packages.props`, `docs/handoffs/box-2-pass-3-report.md`, `docs/state.md`, `src/CritterCards/EventStore.cs`, `src/CritterCards/Singles/ShelfListing.cs`, `tests/CritterCards.Specs/ShelfListingSpecs.cs`, `tests/CritterCards.Specs/SpecStore.cs`.
2. `sha256sum Directory.Packages.props src/CritterCards/EventStore.cs src/CritterCards/Singles/ShelfListing.cs tests/CritterCards.Specs/SpecStore.cs tests/CritterCards.Specs/ShelfListingSpecs.cs docs/state.md` prints exactly the hashes below. A mismatch means the file is not its appendix, or the state page is not what the two commands write; it is a stop, not a fix by hand.

```text
1d5bf9752d81f65eb55a828b0ff81aaef89f192e27bdfe8f0b096382781a95cb  Directory.Packages.props
8504a8053d57decc76b13136afc89bb8a6b39669408e7e40fba8e0ddc375a220  src/CritterCards/EventStore.cs
14c1ab3e023ebfebb5d18690f14a684e101c774cc1f9a66bde50a57a8b1790fd  src/CritterCards/Singles/ShelfListing.cs
05aa098df1022929b1dd247d6281422686d8e001d45e104893b402b5280bba04  tests/CritterCards.Specs/SpecStore.cs
f0f7fc55c2c2a178e721469a3cf3ca024e018d0b9e6c15a29e4f52aaa7272252  tests/CritterCards.Specs/ShelfListingSpecs.cs
1c88a7e317e0b460698ea4221c4740b6ce821e0a923d88e29098303ac68ade05  docs/state.md
```

3. `git diff -U0 main...HEAD -- docs/state.md | grep '^[-+]|'` prints exactly these three lines: the state page lost the open item for the moved pins, changed in the See the shelf row, and changed nowhere else.

```text
-| WolverineFx 7.0.0-rc.1 and Marten 10.0.0-rc.3, behind the newest on NuGet | Box 2, pass 3 moves them to 7.0.0-rc.9 and 10.0.0-rc.6 |
-| See the shelf | `ShelfListingSpecs` | Handed off |
+| See the shelf | `ShelfListingSpecs` | Green |
```

4. `dotnet build CritterCards.slnx` exits 0, and its last lines say `0 Warning(s)` and `0 Error(s)`.
5. `dotnet test --solution CritterCards.slnx` exits 0, and its summary says `total: 13`, `failed: 0`, `succeeded: 12` and `skipped: 1`. The one skipped is reported as `acceptance spec, not yet passing`, which is what a pending spec is.
6. `dotnet test --solution CritterCards.slnx --output Detailed | grep -E '^(passed|skipped) ' | sort` prints these 13 lines, the durations in parentheses after each `passed` line aside. The twelve that pass are the stock singles, see the shelf and sell a single specs.

```text
passed Adds_to_a_listing
passed Counts_down_on_a_sale
passed Drops_a_listing_at_zero
passed Lists_each_listing_under_its_game
passed Opens_a_listing
passed Refuses_a_count_under_one
passed Refuses_a_game_the_shop_does_not_sell
passed Refuses_a_listing_never_stocked
passed Refuses_a_price_of_zero_or_less
passed Refuses_a_restock_at_another_price
passed Refuses_when_none_are_left
passed Sells_one_at_the_listings_price
skipped Counts_todays_sales_only
```

7. `dotnet run scripts/nuget-check.cs` exits 0 and prints the lines below. A line that differs only because NuGet has gained a version since the freeze is a finding: name it in a numbered deviation; it is not a stop.

```text
Pins against NuGet (newest of every version NuGet holds, listed or not)
  CritterWatch 2.0.0-alpha.1: newest 2.0.0-alpha.1, newest stable 1.5.2; pin is newest
  Wolverine.CritterWatch 2.0.0-alpha.1: newest 2.0.0-alpha.1, newest stable 1.5.2; pin is newest
  WolverineFx 7.0.0-rc.9: newest 7.0.0-rc.9, newest stable 6.68.0; pin is newest
  WolverineFx.Bobcat 7.0.0-rc.9: newest 7.0.0-rc.9, newest stable 6.68.0; pin is newest
  Marten 10.0.0-rc.6: newest 10.0.0-rc.6, newest stable 9.64.0; pin is newest
  Bobcat 1.3.5: newest 1.3.5, newest stable 1.3.5; pin is newest
  Bobcat.Generators 1.3.5: newest 1.3.5, newest stable 1.3.5; pin is newest
  Bobcat.TUnit 1.3.5: newest 1.3.5, newest stable 1.3.5; pin is newest
  Alba 9.0.0: newest 9.0.0, newest stable 9.0.0; pin is newest
  TUnit 1.90.6: newest 1.90.6, newest stable 1.90.6; pin is newest
  Testcontainers.PostgreSql 4.17.0: newest 4.17.0, newest stable 4.17.0; pin is newest

Floors the pinned packages declare on each other
  CritterWatch 2.0.0-alpha.1 needs Marten >= 10.0.0-rc.3: pinned 10.0.0-rc.6, met
  CritterWatch 2.0.0-alpha.1 needs Wolverine.CritterWatch >= 2.0.0-alpha.1: pinned 2.0.0-alpha.1, met
  CritterWatch 2.0.0-alpha.1 needs WolverineFx >= 7.0.0-rc.1: pinned 7.0.0-rc.9, met
  Wolverine.CritterWatch 2.0.0-alpha.1 needs WolverineFx >= 7.0.0-rc.1: pinned 7.0.0-rc.9, met
  WolverineFx.Bobcat 7.0.0-rc.9 needs Bobcat >= 1.3.5: pinned 1.3.5, met
  WolverineFx.Bobcat 7.0.0-rc.9 needs WolverineFx >= 7.0.0-rc.9: pinned 7.0.0-rc.9, met
  Bobcat.TUnit 1.3.5 needs Bobcat >= 1.3.5: pinned 1.3.5, met

Every floor is met.
```

8. The CI workflow ran on the pull request, and its check passed. The report names the run at the last commit pushed before its Summary was written, since a report cannot name the run that its own commit starts. The look-over names the run at the pull request's head.
9. The report is complete. After `## Projected spend` come this handoff's four headings (Task, Role, Context, Constraints) with what was done under each, then `## Summary` with exactly `### Verified`, `### Deviations` and `### Spent against projected`. Verified holds every check that is a command, each as its command and output. Formatting this handoff does not specify (blank lines, commit messages, the pull request's title) is not a deviation.
10. A pull request is open from the branch to `main`. Its body is the report's Summary.

## Role

You are placing code and records for an owner who ruled every choice in them on cards, and whose yes on this handoff's pull request froze this code. Every word is given. Place it, check it, and report anything that did not go as written. Do not reword, reorder or improve anything in the appendices, and do not write behaviour beyond them: the spec of see today's sales stays pending, and no other record or handler changes. If a line looks wrong, place it as written and say so in a numbered deviation.

## Context

- Why this pass: box 2's third good state on `docs/state.md`, See the shelf built, with its specs green.
- Decided before this pass, all in `docs/rulings.md` at the commit that adds this handoff: the modelling rulings (a single on the shelf is a listing, with a price and a count on hand; selling with none left is refused); the pass 5 rulings (a listing's id is derived from its five fields; the specs run against `postgres:19.0` in a container that Testcontainers starts; Wolverine comes in with the first slice that needs it); the Sell a single rulings (the version check; the pull request that freezes a slice's handoff sets it to Handed off, and its pass sets it to Green); the Sell a single retrospective's rulings, which the pull request that adds this handoff wrote in, among them that WolverineFx and its packages, and Marten, follow the newest version on NuGet, with a mismatch against CritterWatch a finding rather than a stop; and the See the shelf cards: the shelf is kept by an inline projection, every slice's handoff gives its code word for word, and a report names the CI run at its last pushed commit. That pull request also set See the shelf to Handed off, so that row reads Handed off when this pass starts.
- How the slice is built. `ShelfListing` keeps the shape it was declared with. `ShelfProjection` builds one `ShelfListing` document per listing from that listing's stream, using Marten's conventional methods: `Create` opens it from the `SinglesStocked` that opened the listing, one `Apply` adds a restock's count, the other takes one off for a `SingleSold`, and `ShouldDelete` deletes the document when a `SingleSold` takes its last copy, so the shelf shows only listings with any left. A restock after that creates the document afresh, with the restock's count as its count on hand, which is right, because none were left. `Shelf.ByGame` reads every `ShelfListing`, in order of game and then card, and groups them by game. `EventStore.For` keys `ShelfListing` by its `ListingId`, since it has no `Id`, and adds the projection as inline. So every save that appends a `SinglesStocked` or a `SingleSold` (stock singles' handler, sell a single's handler, and `SpecStore.Given`) updates the shelf in the same transaction, and the shelf is never behind the till. `Listing`, which both handlers fetch for writing, does not change: it is still built from its stream when fetched.
- See the shelf runs on Marten alone, as the other two built slices do: an inline projection needs nothing Wolverine brings, and nothing runs in the background.
- How the specs run. They use `SpecStore` as the other built slices' specs do: one PostgreSQL container for the run, specs that touch it one at a time, and each starting from an empty store. Emptying the store now also deletes every document, so each spec starts with an empty shelf; the stock singles and sell a single specs, which run the projection too because it is inline, do not look at it. Each spec keeps its Given and Then comments as they were declared, with the code for each step under its comment. A view's spec has no When: its Given events are appended with `SpecStore.Given`, so they pass through the projection, and its Then reads the shelf with `Shelf.ByGame`. The `SingleSold` in the second and third specs carries a time of 15:30 UTC on 9 December 2026, which the shelf does not show. The class loses `Lifecycle = Lifecycle.Acceptance`, so its specs are regression specs now: a failure fails the build. `TodaysSalesSpecs` is not touched, so its spec stays an acceptance spec, skipped while it throws.
- The pins. Marten moves from 10.0.0-rc.3 to 10.0.0-rc.6, the newest on NuGet. WolverineFx and WolverineFx.Bobcat move from 7.0.0-rc.1 to 7.0.0-rc.9, the newest on NuGet; no project references either yet, so the move changes no build. CritterWatch stays at 2.0.0-alpha.1, still its newest. CritterWatch declares Marten at 10.0.0-rc.3 or later and WolverineFx at 7.0.0-rc.1 or later, so the moved pins meet its floors, but no project references CritterWatch yet, so whether it runs against them is not tested here. That is for the slice that first wires CritterWatch in, and a mismatch then is a finding.
- The CI workflow does not change. GitHub's `ubuntu-latest` runners have Docker running, so Testcontainers starts PostgreSQL there as it does here.
- Why the mirror. Pulls from Docker Hub in the cloud environment were refused with `429 Too Many Requests` while box 1, pass 5 was drafted. With `--registry-mirror`, Docker pulls both images the run needs, `postgres:19.0` and the `testcontainers/ryuk` image Testcontainers starts beside it, through `mirror.gcr.io`, and falls back to Docker Hub if the mirror fails. If a run still fails because an image pull was refused, wait a minute and rerun that check's command, up to three runs in all. That is not a stop. Paste the last run into Verified, and say in a numbered deviation which pull was refused and how many runs it took. A refusal on the third run is a stop.
- Not in this pass: no Wolverine, no host, no HTTP endpoint, no async projection, no new package reference, and no change to `global.json`, `CritterCards.slnx`, either `.csproj` or the CI workflow. `Listing.cs`, `StockSingles.cs`, `SellSingle.cs`, `TodaysSales.cs`, `StockSinglesSpecs.cs`, `SellSingleSpecs.cs` and `TodaysSalesSpecs.cs` are not touched. See today's sales stays Declared. The ledger on the state page is not touched; the coordinator adds box 2's sessions as Erik counts them. No change to `README.md`, `AGENTS.md`, `docs/charter.md`, `docs/constraints.md`, `docs/cut-list.md`, `docs/glossary.md`, `docs/rulings.md`, `docs/tooling-triggers.md` or `docs/handoffs/template.md`: the pull request that adds this handoff wrote this pass's rulings and terms. The other open items on `docs/state.md` stay open.
- Checked before the freeze, on 2026-12-09: in a scratch copy of the branch that adds this handoff, on SDK 11.0.100 with Docker 29.9.3 started as above, these exact files, placed with the command above, and the two state-page commands run as above, gave every output above: the build had no warnings, and `dotnet test` reported 13 specs, the twelve of stock singles, see the shelf and sell a single passing and the one of see today's sales skipped as an acceptance spec not yet passing. Before any shelf code, the pins moved alone gave the same 9 passing and 4 skipped as `main`. With `ShouldDelete` loosened by hand to `listing.OnHand <= 0`, `Drops_a_listing_at_zero` failed and the run exited 2, so the specs can fail. A throwaway spec, not in this handoff, ran the two handlers against the store: stocking one copy put it on the shelf, selling it took the document off, restocking four put it back with 4 on hand, and selling one left 3. `postgres:19.0` is still the newest PostgreSQL tag on Docker Hub.
- From earlier reports, still true: the cloud environment's GitHub tool appends a "Generated by Claude Code" footer to every pull request body it writes, the platform puts a two-line attribution header on top of it, and the environment's git identity is `Claude <noreply@anthropic.com>`. The environment also names its own working branch, `claude/project-thread-…`; the pass uses the branch this handoff names. None of these is a deviation. Do not work around them. The look-over thread keeps the header and footer out of the squash commit, and the squash merge carries Erik's name. A `dotnet` command may also log that it could not reach Microsoft's telemetry hosts; the environment variables above turn that off, and if it shows anyway it is not a deviation. Typing the placement command once inside a shell function, with `X` and `FILE` as its two arguments, and running `sha256sum -c` against the hashes above before check 2, are both fine, and neither is a deviation. To show an exit code, capture it straight after the command, before anything else prints.

## Constraints

- Touch nothing this handoff does not name. No behaviour beyond the appendices, no change to the specs of the other slices, no package reference, no pin beyond Appendix A, no change to the CI workflow, no skill, no `.claude/` folder, and no change to `README.md`, `AGENTS.md`, `docs/charter.md`, `docs/constraints.md`, `docs/cut-list.md`, `docs/glossary.md`, `docs/rulings.md`, `docs/tooling-triggers.md` or `docs/handoffs/template.md`. The two state-page commands are run once each, as above, and the state page is changed in no other way.
- Use no skill.
- Do not edit this file. Do not merge. Commit messages and the pull request body carry no AI attribution.
- Every departure from this handoff, and every choice it left open, is one numbered deviation in the report.
- Stop clause: if a check cannot run at all (no SDK, no Docker), an image pull is still refused on a check's third run, a hash does not match after placing a file with the command above or running the two state-page commands, or the build or the specs do not come out as checks 4 to 6 say, stop. Finish the report's Summary with what you found, push the branch and open the pull request, so the stop arrives as a report. A failing CI check is reported, not fixed. A NuGet check that differs from check 7 is a finding, not a stop.

---

## Appendix A — `Directory.Packages.props`

````xml
<Project>
  <PropertyGroup>
    <ManagePackageVersionsCentrally>true</ManagePackageVersionsCentrally>
  </PropertyGroup>
  <ItemGroup>
    <PackageVersion Include="CritterWatch" Version="2.0.0-alpha.1" />
    <PackageVersion Include="Wolverine.CritterWatch" Version="2.0.0-alpha.1" />
    <PackageVersion Include="WolverineFx" Version="7.0.0-rc.9" />
    <PackageVersion Include="WolverineFx.Bobcat" Version="7.0.0-rc.9" />
    <PackageVersion Include="Marten" Version="10.0.0-rc.6" />
    <PackageVersion Include="Bobcat" Version="1.3.5" />
    <PackageVersion Include="Bobcat.Generators" Version="1.3.5" />
    <PackageVersion Include="Bobcat.TUnit" Version="1.3.5" />
    <PackageVersion Include="Alba" Version="9.0.0" />
    <PackageVersion Include="TUnit" Version="1.90.6" />
    <PackageVersion Include="Testcontainers.PostgreSql" Version="4.17.0" />
  </ItemGroup>
</Project>
````

## Appendix B — `src/CritterCards/EventStore.cs`

````csharp
using CritterCards.Singles;
using JasperFx.Events.Projections;
using Marten;

namespace CritterCards;

/// <summary>
/// How the shop's event store is set up: Marten on PostgreSQL, in its own schema, with the shelf kept
/// by an inline projection, so it is up to date as soon as a save returns.
/// </summary>
public static class EventStore
{
    public const string Schema = "crittercards";

    public static DocumentStore For(string connectionString) =>
        DocumentStore.For(options =>
        {
            options.Connection(connectionString);
            options.DatabaseSchemaName = Schema;

            options.Schema.For<ShelfListing>().Identity(listing => listing.ListingId);
            options.Projections.Add<ShelfProjection>(ProjectionLifecycle.Inline);
        });
}
````

## Appendix C — `src/CritterCards/Singles/ShelfListing.cs`

````csharp
using Marten;
using Marten.Events.Aggregation;

namespace CritterCards.Singles;

/// <summary>Slice 2: one listing on the shelf with any left, built from SinglesStocked and SingleSold.</summary>
public sealed record ShelfListing(
    Guid ListingId,
    string Game,
    string Card,
    string Set,
    Finish Finish,
    Condition Condition,
    decimal Price,
    int OnHand);

/// <summary>
/// Keeps the shelf: one ShelfListing for each listing with any left, updated inline, in the same save
/// as the event that changes it. A restock adds its count, a sale takes one off, and the sale of the
/// last copy takes the listing off the shelf until it is restocked.
/// </summary>
public sealed class ShelfProjection : SingleStreamProjection<ShelfListing, Guid>
{
    public static ShelfListing Create(SinglesStocked stocked) =>
        new(stocked.ListingId, stocked.Game, stocked.Card, stocked.Set, stocked.Finish, stocked.Condition, stocked.Price, stocked.Count);

    public static ShelfListing Apply(SinglesStocked stocked, ShelfListing listing) =>
        listing with { OnHand = listing.OnHand + stocked.Count };

    public static ShelfListing Apply(SingleSold sold, ShelfListing listing) =>
        listing with { OnHand = listing.OnHand - 1 };

    public static bool ShouldDelete(SingleSold sold, ShelfListing listing) => listing.OnHand <= 1;
}

/// <summary>Slice 2's view as a clerk asks for it.</summary>
public static class Shelf
{
    /// <summary>The shelf: each listing with any left, under its game, in order of card.</summary>
    public static async Task<ILookup<string, ShelfListing>> ByGame(
        IQuerySession session, CancellationToken cancellation = default)
    {
        var listings = await session.Query<ShelfListing>()
            .OrderBy(listing => listing.Game)
            .ThenBy(listing => listing.Card)
            .ToListAsync(cancellation);

        return listings.ToLookup(listing => listing.Game);
    }
}
````

## Appendix D — `tests/CritterCards.Specs/SpecStore.cs`

````csharp
using Marten;
using Testcontainers.PostgreSql;

namespace CritterCards.Specs;

/// <summary>
/// The event store the specs run against: a PostgreSQL container that Testcontainers starts in
/// Docker once per spec run and removes at its end. Specs that use it run one at a time, and each
/// starts from an empty store: no events, and no documents the projections keep.
/// </summary>
public static class SpecStore
{
    public const string Image = "postgres:19.0";
    public const string NotInParallelKey = "event store";

    private static PostgreSqlContainer? postgres;
    private static DocumentStore? store;

    public static DocumentStore Store =>
        store ?? throw new InvalidOperationException("The PostgreSQL container has not started.");

    [Before(TestSession)]
    public static async Task StartPostgres()
    {
        postgres = new PostgreSqlBuilder(Image).Build();
        await postgres.StartAsync();
        store = EventStore.For(postgres.GetConnectionString());
    }

    [After(TestSession)]
    public static async Task StopPostgres()
    {
        store?.Dispose();
        if (postgres is not null)
            await postgres.DisposeAsync();
    }

    public static async Task Empty()
    {
        await Store.Advanced.Clean.DeleteAllEventDataAsync();
        await Store.Advanced.Clean.DeleteAllDocumentsAsync();
    }

    public static async Task Given(Guid streamId, params object[] events)
    {
        await using var session = Store.LightweightSession();
        session.Events.Append(streamId, events);
        await session.SaveChangesAsync();
    }

    public static async Task<IReadOnlyList<object>> EventsOf(Guid streamId)
    {
        await using var session = Store.QuerySession();
        var events = await session.Events.FetchStreamAsync(streamId);
        return events.Select(e => e.Data).ToList();
    }

    public static async Task<int> EventCount()
    {
        await using var session = Store.QuerySession();
        return await session.Events.QueryAllRawEvents().CountAsync();
    }
}
````

## Appendix E — `tests/CritterCards.Specs/ShelfListingSpecs.cs`

````csharp
using Bobcat;
using Bobcat.TUnit;
using CritterCards.Singles;

namespace CritterCards.Specs;

[BobcatFeature("See the shelf"), BobcatScenario]
[BobcatSlice(SliceType = typeof(ShelfListing), Chapter = "Shelf to counter sale")]
[NotInParallel(SpecStore.NotInParallelKey)]
public class ShelfListingSpecs
{
    private static readonly Guid MossbackBadger = Listing.IdFor(
        Games.Thicket, "Mossback Badger", "Wildwood", Finish.NonFoil, Condition.NearMint);

    private static readonly Guid CinderWolf = Listing.IdFor(
        Games.Emberhowl, "Cinder Wolf", "Ashfall", Finish.Foil, Condition.LightlyPlayed);

    private static readonly DateTimeOffset Now = new(2026, 12, 9, 15, 30, 0, TimeSpan.Zero);

    private static SinglesStocked MossbackBadgerStocked(int count) =>
        new(MossbackBadger, Games.Thicket, "Mossback Badger", "Wildwood", Finish.NonFoil, Condition.NearMint, 2.50m, count);

    private static ShelfListing MossbackBadgerOnTheShelf(int onHand) =>
        new(MossbackBadger, Games.Thicket, "Mossback Badger", "Wildwood", Finish.NonFoil, Condition.NearMint, 2.50m, onHand);

    private static SingleSold MossbackBadgerSold() => new(MossbackBadger, Games.Thicket, 2.50m, Now);

    private static async Task<ILookup<string, ShelfListing>> TheShelf()
    {
        await using var session = SpecStore.Store.QuerySession();
        return await Shelf.ByGame(session);
    }

    [Before(Test)]
    public Task EmptyTheStore() => SpecStore.Empty();

    [Test]
    public async Task Lists_each_listing_under_its_game()
    {
        // Given SinglesStocked: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 3
        await SpecStore.Given(MossbackBadger, MossbackBadgerStocked(3));

        // And SinglesStocked: Emberhowl, Cinder Wolf, set Ashfall, foil, lightly played, $6.00, count 1
        await SpecStore.Given(CinderWolf, new SinglesStocked(
            CinderWolf, Games.Emberhowl, "Cinder Wolf", "Ashfall", Finish.Foil, Condition.LightlyPlayed, 6.00m, 1));

        // Then the shelf shows Mossback Badger under Thicket with 3 on hand
        var shelf = await TheShelf();
        await Assert.That(shelf[Games.Thicket]).IsEquivalentTo(new[] { MossbackBadgerOnTheShelf(3) });

        // And the shelf shows Cinder Wolf under Emberhowl with 1 on hand
        await Assert.That(shelf[Games.Emberhowl]).IsEquivalentTo(new[]
        {
            new ShelfListing(CinderWolf, Games.Emberhowl, "Cinder Wolf", "Ashfall", Finish.Foil, Condition.LightlyPlayed, 6.00m, 1)
        });
    }

    [Test]
    public async Task Counts_down_on_a_sale()
    {
        // Given SinglesStocked: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 3
        // And SingleSold for that listing
        await SpecStore.Given(MossbackBadger, MossbackBadgerStocked(3), MossbackBadgerSold());

        // Then the shelf shows Mossback Badger with 2 on hand
        var shelf = await TheShelf();
        await Assert.That(shelf[Games.Thicket]).IsEquivalentTo(new[] { MossbackBadgerOnTheShelf(2) });
    }

    [Test]
    public async Task Drops_a_listing_at_zero()
    {
        // Given SinglesStocked: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 1
        // And SingleSold for that listing
        await SpecStore.Given(MossbackBadger, MossbackBadgerStocked(1), MossbackBadgerSold());

        // Then the shelf does not show Mossback Badger
        var shelf = await TheShelf();
        await Assert.That(shelf[Games.Thicket]).IsEmpty();
    }
}
````

---

## Report skeleton

The pass writes `docs/handoffs/box-2-pass-3-report.md` in this form. Plan and Projected spend are committed before the work starts; the rest is written after it.

````markdown
# Box 2 · pass 3 — report

## Plan

1. <Each step, in order.>

## Projected spend

- **Wall-clock:** <estimate>
- **Compute:** <estimate>
- **Erik's attention:** <estimate>
- **Context and tokens:** <estimate>
- **The record:** <files, commits, pull requests>
- **Scope:** <what the pass touches>
- **Account usage:** <estimate>

## Task

<What was done, with commits.>

## Role

<How the role was kept.>

## Context

<What the context held, and anything in it that turned out not to be true.>

## Constraints

<How each constraint was kept.>

## Summary

### Verified

1. **<Check name>.** <One line on the result.>

```text
$ <command>
<full output>
$ echo $?
<its exit code, where the check names one>
```

### Deviations

1. <One departure, or one choice the handoff left open, and why.>

### Spent against projected

- **Wall-clock:** <actual, against projected>
- **Compute:** <actual, against projected>
- **Erik's attention:** <actual, against projected>
- **Context and tokens:** <actual, against projected>
- **The record:** <actual, against projected>
- **Scope:** <actual, against projected>
- **Account usage:** <actual, against projected>
````
