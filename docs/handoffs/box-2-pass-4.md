# Box 2 · pass 4 — see today's sales, green

*Drafted 2026-12-09 after the See the shelf retrospective's rulings and the See today's sales cards, and frozen when it merges to `main` on Erik's yes. Not edited after that; a revised handoff is a new file. Branch: `box-2/pass-4-see-todays-sales`. Base: `main` at the commit that adds this file. What `AGENTS.md` and `docs/rulings.md` say stands; this handoff names only how its pass differs.*

## Task

Build slice 4, see today's sales, so that its spec passes on Marten and PostgreSQL, with PostgreSQL started in Docker by Testcontainers, and add the shelf's spec "Keeps a listing with one left". The twelve specs of stock singles, see the shelf and sell a single stay green, so all fourteen of chapter 1's specs pass and none is pending. Then move the slice to Green with the state-page rewrite. This pass is mechanical: every file it writes is given below, word for word, and every check below was run on these exact files before the freeze.

**First:** commit `docs/handoffs/box-2-pass-4-report.md` holding only `## Plan` and `## Projected spend` (the seven currencies the glossary's "Spend" names). Box 2's passes 2 and 3 built a slice the same way; project from their reports.

**Then start Docker.** The specs need a running Docker engine: Testcontainers starts PostgreSQL in it. In the cloud environment Docker is installed but its engine is not running, and pulls from Docker Hub are rate-limited. Start the engine with Google's mirror of Docker Hub, `mirror.gcr.io`, in front of Docker Hub, and wait for it to answer. Run these at the prompt; they change the environment, not the repo:

```sh
nohup dockerd --registry-mirror=https://mirror.gcr.io > /tmp/dockerd.log 2>&1 &
for i in $(seq 1 30); do docker info > /dev/null 2>&1 && break; sleep 2; done
docker info --format '{{.ServerVersion}} {{.RegistryConfig.Mirrors}}'
```

The last command prints a version number and `[https://mirror.gcr.io/]`. If it prints an error instead, Docker cannot run: that is the stop clause's "no Docker", and the report gives the last lines of `/tmp/dockerd.log`. If Docker was already running with that mirror, that is not a deviation.

**Then place the files.** Each appendix holds one file's full text, between a line of four backticks with a language tag and the next line of four backticks. Place each with the command below, run at the repo root as a shell command at the prompt, with `X` the appendix letter and `FILE` the file's path. Appendix A is a new file; the command creates it. This pass writes no script file, adds no project or package reference, and runs no `dotnet new`, `dotnet add` or `dotnet sln` command.

```sh
awk -v h="## Appendix X " 'index($0,h)==1{f=1;next} f&&/^````/{if(o)exit;o=1;next} f&&o{print}' docs/handoffs/box-2-pass-4.md > FILE
```

| Appendix | File | Change |
|---|---|---|
| A | `src/CritterCards/Shop.cs` | New: the shop's time zone, US Central, and the shop's day a moment falls on |
| B | `src/CritterCards/EventStore.cs` | Adds the sales of each day's projection, as async |
| C | `src/CritterCards/Singles/TodaysSales.cs` | Gains a document id, the projection, `SalesByDayProjection`, and its query, `Sales.Today` |
| D | `tests/CritterCards.Specs/TodaysSalesSpecs.cs` | The spec written; now a regression spec |
| E | `tests/CritterCards.Specs/ShelfListingSpecs.cs` | Adds the spec "Keeps a listing with one left" |

**Then update the state page.** Run this command at the repo root. It is the state-page rewrite: it changes one row of the slice stages, See today's sales, from Handed off to Green, and prints the slice stages table. The state page has no appendix: check 2's hash says whether the command wrote what the freeze expects.

```sh
DOTNET_NOLOGO=1 DOTNET_CLI_TELEMETRY_OPTOUT=1 dotnet run scripts/state-page.cs -- stage "See today's sales" Green
```

Commit the six files in one or more commits, staging by path.

**Done when.** Checks that are commands go into the report's Verified, each as the command and its full output, as the charter's Oracle requires. The rest are for the look-over to judge. Run every `dotnet` command with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set, so its output holds no first-run banner. Where a check names an exit code, show it as `$ echo $?` and its output, run in the same shell straight after the command. Checks 1 to 7 are commands, run at the repo root after the files are committed; checks 8 to 10 are for the look-over.

1. `git diff --name-only main...HEAD` prints exactly these 7 paths, and nothing else: `docs/handoffs/box-2-pass-4-report.md`, `docs/state.md`, `src/CritterCards/EventStore.cs`, `src/CritterCards/Shop.cs`, `src/CritterCards/Singles/TodaysSales.cs`, `tests/CritterCards.Specs/ShelfListingSpecs.cs`, `tests/CritterCards.Specs/TodaysSalesSpecs.cs`.
2. `sha256sum src/CritterCards/Shop.cs src/CritterCards/EventStore.cs src/CritterCards/Singles/TodaysSales.cs tests/CritterCards.Specs/TodaysSalesSpecs.cs tests/CritterCards.Specs/ShelfListingSpecs.cs docs/state.md` prints exactly the hashes below. A mismatch means the file is not its appendix, or the state page is not what the command writes; it is a stop, not a fix by hand.

```text
290ee4d91338eed73d5d5d58e9a5b14bd8ac463fb2ac56ade0e9ed7454319ef8  src/CritterCards/Shop.cs
9f0f0acc7a38834ab5df6c8fbcaec06dde1e25bb970b44c9b8d7201537592d92  src/CritterCards/EventStore.cs
048c32c16db85846d51f56e81fb6a410c4c770da6fd1841184d7ba3530a6f962  src/CritterCards/Singles/TodaysSales.cs
b60e77b62baf58d5748e29cdf9828df445d2380d27886c57ece24ae939692af8  tests/CritterCards.Specs/TodaysSalesSpecs.cs
bb4eaea5371d6cb16344ae65a54a34372b774a410e9518b224b50b55867f08c3  tests/CritterCards.Specs/ShelfListingSpecs.cs
3e9184a7a856c57f965eb29c5fa341bab6ae8b11f5f44ca186458a213e8b5764  docs/state.md
```

3. `git diff -U0 main...HEAD -- docs/state.md | grep '^[-+]|'` prints exactly these two lines: the state page changed in the See today's sales row, and nowhere else.

```text
-| See today's sales | `TodaysSalesSpecs` | Handed off |
+| See today's sales | `TodaysSalesSpecs` | Green |
```

4. `dotnet build CritterCards.slnx` exits 0, and its last lines say `0 Warning(s)` and `0 Error(s)`.
5. `dotnet test --solution CritterCards.slnx` exits 0, and its summary says `total: 14`, `failed: 0`, `succeeded: 14` and `skipped: 0`.
6. `dotnet test --solution CritterCards.slnx --output Detailed | grep -E '^(passed|skipped) ' | sort` prints these 14 lines, the durations in parentheses after each aside. All fourteen pass: chapter 1's four slices are built.

```text
passed Adds_to_a_listing
passed Counts_down_on_a_sale
passed Counts_todays_sales_only
passed Drops_a_listing_at_zero
passed Keeps_a_listing_with_one_left
passed Lists_each_listing_under_its_game
passed Opens_a_listing
passed Refuses_a_count_under_one
passed Refuses_a_game_the_shop_does_not_sell
passed Refuses_a_listing_never_stocked
passed Refuses_a_price_of_zero_or_less
passed Refuses_a_restock_at_another_price
passed Refuses_when_none_are_left
passed Sells_one_at_the_listings_price
```

7. `dotnet run scripts/nuget-check.cs` exits 0 and prints the lines below. A line that differs only in a newest stable version that NuGet gained since the freeze is a finding, not a deviation: name it under Context in the report. Any other difference that comes only from NuGet gaining a version since the freeze is a finding too: name it in a numbered deviation. Neither is a stop.

```text
Pins against NuGet (newest of every version NuGet holds, listed or not)
  CritterWatch 2.0.0-alpha.1: newest 2.0.0-alpha.1, newest stable 1.5.2; pin is newest
  Wolverine.CritterWatch 2.0.0-alpha.1: newest 2.0.0-alpha.1, newest stable 1.5.2; pin is newest
  WolverineFx 7.0.0-rc.9: newest 7.0.0-rc.9, newest stable 6.68.1; pin is newest
  WolverineFx.Bobcat 7.0.0-rc.9: newest 7.0.0-rc.9, newest stable 6.68.1; pin is newest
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

You are placing code and records for an owner who ruled every choice in them on cards, and whose yes on this handoff's pull request froze this code. Every word is given. Place it, check it, and report anything that did not go as written. Do not reword, reorder or improve anything in the appendices, and do not write behaviour beyond them: no other record, handler, projection or spec changes. If a line looks wrong, place it as written and say so in a numbered deviation.

## Context

- Why this pass: box 2's fourth good state on `docs/state.md`, See today's sales built, with its specs green. Chapter 1 then runs from shelf to counter sale.
- Decided before this pass, all in `docs/rulings.md` at the commit that adds this handoff: the modelling rulings (a single on the shelf is a listing; a counter sale holds one single, sold at its listing's price); the pass 5 rulings (the specs run against `postgres:19.0` in a container that Testcontainers starts; Wolverine comes in with the first slice that needs it); the Sell a single rulings (a sale's time comes from a clock the handler is given; the pull request that freezes a slice's handoff sets it to Handed off, and its pass sets it to Green); the See the shelf rulings (the shelf is kept by an inline projection; every slice's handoff gives its code word for word); the See the shelf retrospective's rulings, which the pull request that adds this handoff wrote in: the spec "Keeps a listing with one left", a price in US dollars to the cent and the five conditions as built, the two things the template now says are not deviations, and Marten questions answered from public docs; and the See today's sales cards: today's sales is kept by an async projection, a sale counts toward the shop's day in US Central, and a day's document is keyed by its day as `yyyy-MM-dd`. That pull request also set See today's sales to Handed off, so that row reads Handed off when this pass starts.
- How the slice is built. `Shop` holds the shop's time zone, `America/Chicago`, and `Shop.DayOf`, the shop's day a moment falls on. `TodaysSales` keeps the three fields it was declared with, and gains `Id`, worked out from `Day` and never stored apart from it, since Marten keys a document by an int, a long, a Guid or a string, not a `DateOnly`. `SalesByDayProjection` is a multi-stream projection: it sends each `SingleSold`, from any listing's stream, to the document of the shop's day it was sold on, by `Identity`; `Create` opens a day's document from its first sale, and `Apply` adds one single and its price for each later one. `EventStore.For` adds it as async, so Marten's async daemon runs it after the save that appends the sale; Marten's docs advise that for a multi-stream projection, because two saves running the projection inline at once can each overwrite the other's update. `Sales.Today` reads the document of the shop's day the clock is on, or gives that day with no sales if there is none. No handler changes: `SellSingleHandler` still appends `SingleSold` as it did, and the shelf is still kept inline.
- Today's sales runs on Marten alone. Nothing runs the async daemon in the shop yet, since the shop has no host; that is parked on the cut list. In the spec, the daemon is built from the store and run until it has caught up, with `CatchUpAsync`, which Marten provides for tests, and only then is the view read.
- How the specs run. They use `SpecStore` as the other built slices' specs do: one PostgreSQL container for the run, specs that touch it one at a time, and each starting from an empty store. `TodaysSalesSpecs` gains `[NotInParallel(SpecStore.NotInParallelKey)]` and empties the store before its spec, as the other spec classes do, and loses `Lifecycle = Lifecycle.Acceptance`, so its spec is a regression spec now: a failure fails the build. Its spec keeps its Given and Then comments as they were declared, with the code for each step under its comment. A sale needs a listing stocked first, so each Given appends a `SinglesStocked` of one copy with its `SingleSold`, each on a listing of its own. Today is 9 December 2026 at the shop, the clock fixed at 4 PM there. Yesterday's sale is at 8:30 PM on 8 December at the shop, which is already 9 December in UTC, so the spec fails if the day is counted in UTC. The new shelf spec sits between "Counts down on a sale" and "Drops a listing at zero" and is written as they are.
- The CI workflow does not change. GitHub's `ubuntu-latest` runners have Docker running, so Testcontainers starts PostgreSQL there as it does here. `America/Chicago` is found from the time zone data on Linux, and on Windows through ICU, which .NET uses by default.
- Why the mirror. Pulls from Docker Hub in the cloud environment were refused with `429 Too Many Requests` while box 1, pass 5 was drafted. With `--registry-mirror`, Docker pulls both images the run needs, `postgres:19.0` and the `testcontainers/ryuk` image Testcontainers starts beside it, through `mirror.gcr.io`, and falls back to Docker Hub if the mirror fails. If a run still fails because an image pull was refused, wait a minute and rerun that check's command, up to three runs in all. That is not a stop. Paste the last run into Verified, and say in a numbered deviation which pull was refused and how many runs it took. A refusal on the third run is a stop.
- Not in this pass: no Wolverine, no host, no HTTP endpoint, no new package reference, no pin moved, and no change to `Directory.Packages.props`, `global.json`, `CritterCards.slnx`, either `.csproj` or the CI workflow. `Games.cs`, `Refused.cs`, `Listing.cs`, `StockSingles.cs`, `SellSingle.cs`, `ShelfListing.cs`, `SpecStore.cs`, `StockSinglesSpecs.cs` and `SellSingleSpecs.cs` are not touched. The ledger on the state page is not touched; the coordinator adds box 2's sessions as Erik counts them. No change to `README.md`, `AGENTS.md`, `docs/charter.md`, `docs/constraints.md`, `docs/cut-list.md`, `docs/glossary.md`, `docs/rulings.md`, `docs/tooling-triggers.md` or `docs/handoffs/template.md`: the pull request that adds this handoff wrote this pass's rulings and terms. The open items on `docs/state.md` stay open.
- Checked before the freeze, on 2026-12-09: in a scratch copy of the branch that adds this handoff, on SDK 11.0.100 with Docker 29.9.3 started as above, these exact files, placed with the command above, and the state-page command run as above, gave every output above: the build had no warnings, and `dotnet test` reported 14 specs, all passing. Each of three changes made by hand, then undone, failed the run with exit 2, so the specs can fail: `ShouldDelete` widened to `listing.OnHand <= 2`, as if Marten applied a sale before asking whether to delete, failed "Keeps a listing with one left"; `Shop.TimeZone` set to UTC failed "Counts today's sales only" with 3 singles and $9.50; and the spec without `CatchUpAsync` failed it too, since nothing had run the projection. The NuGet check gave the lines in check 7, and `postgres:19.0` is still the newest PostgreSQL tag on Docker Hub. Marten's behaviour was read from martendb.io: the multi-stream projections page, on async as the safe lifecycle, and the async daemon page, on `CatchUpAsync`.
- From earlier reports, still true: the cloud environment's GitHub tool appends a "Generated by Claude Code" footer to every pull request body it writes, the platform puts a two-line attribution header on top of it, and the environment's git identity is `Claude <noreply@anthropic.com>`. The environment also names its own working branch, `claude/project-thread-…`; the pass uses the branch this handoff names. None of these is a deviation. Do not work around them. The look-over thread keeps the header and footer out of the squash commit, and the squash merge carries Erik's name. Two more are not deviations either. CI runs only on a pull request, so the pass may open its pull request with a placeholder body and then set the body to the report's Summary. A NuGet check line that differs from the handoff's only in a newest stable version that NuGet gained since the freeze is a finding: the report names it under Context, not as a numbered deviation. A `dotnet` command may also log that it could not reach Microsoft's telemetry hosts; the environment variables above turn that off, and if it shows anyway it is not a deviation. Typing the placement command once inside a shell function, with `X` and `FILE` as its two arguments, and running `sha256sum -c` against the hashes above before check 2, are both fine, and neither is a deviation. To show an exit code, capture it straight after the command, before anything else prints.

## Constraints

- Touch nothing this handoff does not name. No behaviour beyond the appendices, no change to the specs of the other slices beyond Appendix E, no package reference, no pin moved, no change to the CI workflow, no skill, no `.claude/` folder, and no change to `README.md`, `AGENTS.md`, `docs/charter.md`, `docs/constraints.md`, `docs/cut-list.md`, `docs/glossary.md`, `docs/rulings.md`, `docs/tooling-triggers.md` or `docs/handoffs/template.md`. The state-page command is run once, as above, and the state page is changed in no other way.
- Use no skill.
- Do not edit this file. Do not merge. Commit messages and the pull request body carry no AI attribution.
- Every departure from this handoff, and every choice it left open, is one numbered deviation in the report.
- Stop clause: if a check cannot run at all (no SDK, no Docker), an image pull is still refused on a check's third run, a hash does not match after placing a file with the command above or running the state-page command, or the build or the specs do not come out as checks 4 to 6 say, stop. Finish the report's Summary with what you found, push the branch and open the pull request, so the stop arrives as a report. A failing CI check is reported, not fixed. A NuGet check that differs from check 7 is a finding, not a stop.

---

## Appendix A — `src/CritterCards/Shop.cs`

````csharp
namespace CritterCards;

/// <summary>The shop itself: the time zone its days are kept in.</summary>
public static class Shop
{
    /// <summary>The shop's time zone, US Central. Each of the shop's days runs from midnight to midnight in it.</summary>
    public static readonly TimeZoneInfo TimeZone = TimeZoneInfo.FindSystemTimeZoneById("America/Chicago");

    /// <summary>The shop's day that a moment falls on.</summary>
    public static DateOnly DayOf(DateTimeOffset moment) =>
        DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(moment, TimeZone).DateTime);
}
````

## Appendix B — `src/CritterCards/EventStore.cs`

````csharp
using CritterCards.Singles;
using JasperFx.Events.Projections;
using Marten;

namespace CritterCards;

/// <summary>
/// How the shop's event store is set up: Marten on PostgreSQL, in its own schema. The shelf is kept by an inline
/// projection, so it is up to date as soon as a save returns. The sales of each day are kept by an async projection,
/// which Marten's async daemon runs after the save.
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
            options.Projections.Add<SalesByDayProjection>(ProjectionLifecycle.Async);
        });
}
````

## Appendix C — `src/CritterCards/Singles/TodaysSales.cs`

````csharp
using System.Globalization;
using Marten;
using Marten.Events.Projections;

namespace CritterCards.Singles;

/// <summary>Slice 4: the count and total of singles sold on one of the shop's days, built from SingleSold.</summary>
public sealed record TodaysSales(
    DateOnly Day,
    int Singles,
    decimal Total)
{
    /// <summary>The document's id: its day, written as yyyy-MM-dd, since Marten cannot key a document by a DateOnly.</summary>
    public string Id => IdFor(Day);

    public static string IdFor(DateOnly day) => day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
}

/// <summary>
/// Keeps one TodaysSales for each of the shop's days, from the SingleSold of every listing: a sale adds one single
/// and its price to the day it was sold on, in the shop's time zone. Marten's async daemon runs it after the save
/// that appends the sale, so it can be a moment behind the till.
/// </summary>
public sealed class SalesByDayProjection : MultiStreamProjection<TodaysSales, string>
{
    public SalesByDayProjection() =>
        Identity<SingleSold>(sold => TodaysSales.IdFor(Shop.DayOf(sold.SoldAt)));

    public static TodaysSales Create(SingleSold sold) => new(Shop.DayOf(sold.SoldAt), 1, sold.Price);

    public static TodaysSales Apply(SingleSold sold, TodaysSales sales) =>
        sales with { Singles = sales.Singles + 1, Total = sales.Total + sold.Price };
}

/// <summary>Slice 4's view as a clerk asks for it.</summary>
public static class Sales
{
    /// <summary>Today's sales: the shop's day the clock is on, with none sold if no sale has been counted on it.</summary>
    public static async Task<TodaysSales> Today(
        IQuerySession session, TimeProvider clock, CancellationToken cancellation = default)
    {
        var today = Shop.DayOf(clock.GetUtcNow());
        return await session.LoadAsync<TodaysSales>(TodaysSales.IdFor(today), cancellation)
            ?? new TodaysSales(today, 0, 0m);
    }
}
````

## Appendix D — `tests/CritterCards.Specs/TodaysSalesSpecs.cs`

````csharp
using Bobcat;
using Bobcat.TUnit;
using CritterCards.Singles;
using Marten;

namespace CritterCards.Specs;

[BobcatFeature("See today's sales"), BobcatScenario]
[BobcatSlice(SliceType = typeof(TodaysSales), Chapter = "Shelf to counter sale")]
[NotInParallel(SpecStore.NotInParallelKey)]
public class TodaysSalesSpecs
{
    /// <summary>4 PM on 9 December 2026 at the shop, in US Central time.</summary>
    private static readonly DateTimeOffset Now = new(2026, 12, 9, 22, 0, 0, TimeSpan.Zero);

    /// <summary>8:30 PM on 8 December at the shop: yesterday there, though already 9 December in UTC.</summary>
    private static readonly DateTimeOffset YesterdayEvening = new(2026, 12, 9, 2, 30, 0, TimeSpan.Zero);

    /// <summary>9:30 AM on 9 December at the shop.</summary>
    private static readonly DateTimeOffset ThisMorning = new(2026, 12, 9, 15, 30, 0, TimeSpan.Zero);

    /// <summary>3 PM on 9 December at the shop.</summary>
    private static readonly DateTimeOffset ThisAfternoon = new(2026, 12, 9, 21, 0, 0, TimeSpan.Zero);

    /// <summary>One copy of a card stocked and sold. A sale needs a listing stocked first, so both are appended.</summary>
    private static async Task Sold(string game, string card, string set, decimal price, DateTimeOffset soldAt)
    {
        var listing = Listing.IdFor(game, card, set, Finish.NonFoil, Condition.NearMint);
        await SpecStore.Given(listing,
            new SinglesStocked(listing, game, card, set, Finish.NonFoil, Condition.NearMint, price, 1),
            new SingleSold(listing, game, price, soldAt));
    }

    /// <summary>Runs the async projections up to the last event, then reads today's sales as a clerk would.</summary>
    private static async Task<TodaysSales> TheSales()
    {
        using var daemon = await SpecStore.Store.BuildProjectionDaemonAsync();
        await daemon.CatchUpAsync(CancellationToken.None);

        await using var session = SpecStore.Store.QuerySession();
        return await Sales.Today(session, new FixedClock(Now));
    }

    /// <summary>A clock stopped at one time, so a spec can say what today is.</summary>
    private sealed class FixedClock(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }

    [Before(Test)]
    public Task EmptyTheStore() => SpecStore.Empty();

    [Test]
    public async Task Counts_todays_sales_only()
    {
        // Given SingleSold at $3.00 yesterday
        await Sold(Games.Thicket, "Fernback Toad", "Wildwood", 3.00m, YesterdayEvening);

        // And SingleSold at $2.50 today
        await Sold(Games.Thicket, "Mossback Badger", "Wildwood", 2.50m, ThisMorning);

        // And SingleSold at $4.00 today
        await Sold(Games.Emberhowl, "Cinder Wolf", "Ashfall", 4.00m, ThisAfternoon);

        // Then today's sales show 2 singles and a total of $6.50
        await Assert.That(await TheSales()).IsEqualTo(new TodaysSales(new DateOnly(2026, 12, 9), 2, 6.50m));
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
    public async Task Keeps_a_listing_with_one_left()
    {
        // Given SinglesStocked: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 2
        // And SingleSold for that listing
        await SpecStore.Given(MossbackBadger, MossbackBadgerStocked(2), MossbackBadgerSold());

        // Then the shelf shows Mossback Badger with 1 on hand
        var shelf = await TheShelf();
        await Assert.That(shelf[Games.Thicket]).IsEquivalentTo(new[] { MossbackBadgerOnTheShelf(1) });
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

The pass writes `docs/handoffs/box-2-pass-4-report.md` in this form. Plan and Projected spend are committed before the work starts; the rest is written after it.

````markdown
# Box 2 · pass 4 — report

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
