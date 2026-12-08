# Box 1 · pass 5 — stock singles, green

*Drafted 2026-12-08 after the pass 5 cards, and frozen when it merges to `main` on Erik's yes. Not edited after that; a revised handoff is a new file. Branch: `box-1/pass-5-stock-singles-green`. Base: `main` at the commit that adds this file. What `AGENTS.md` and `docs/rulings.md` say stands; this handoff names only how its pass differs.*

## Task

Build slice 1, stock singles, so that its six specs pass on Marten and PostgreSQL, with PostgreSQL started in Docker by Testcontainers, while the seven specs of the other three slices stay pending. Then write the pass 5 rulings into the repo and move the slice to Green on the state page. This pass is mechanical: every file it writes is given below, word for word, and was built and run green on these exact files before the freeze.

**First:** commit `docs/handoffs/box-1-pass-5-report.md` holding only `## Plan` and `## Projected spend` (the seven currencies the glossary's "Spend" names).

**Then start Docker.** The specs need a running Docker engine: Testcontainers starts PostgreSQL in it. In the cloud environment Docker is installed but its engine is not running, and pulls from Docker Hub are rate-limited. Start the engine with Google's mirror of Docker Hub, `mirror.gcr.io`, in front of Docker Hub, and wait for it to answer. Run these at the prompt; they change the environment, not the repo:

```sh
nohup dockerd --registry-mirror=https://mirror.gcr.io > /tmp/dockerd.log 2>&1 &
for i in $(seq 1 30); do docker info > /dev/null 2>&1 && break; sleep 2; done
docker info --format '{{.ServerVersion}} {{.RegistryConfig.Mirrors}}'
```

The last command prints a version number and `[https://mirror.gcr.io/]`. If it prints an error instead, Docker cannot run: that is the stop clause's "no Docker", and the report gives the last lines of `/tmp/dockerd.log`. If Docker was already running with that mirror, that is not a deviation.

**Then place the files.** Each appendix holds one file's full text, between a line of four backticks with a language tag and the next line of four backticks. Place each with the command below, run at the repo root as a shell command at the prompt, with `X` the appendix letter and `FILE` the file's path. This pass writes no script file, and runs no `dotnet new`, `dotnet add` or `dotnet sln` command: the appendices give those files too.

```sh
awk -v h="## Appendix X " 'index($0,h)==1{f=1;next} f&&/^````/{if(o)exit;o=1;next} f&&o{print}' docs/handoffs/box-1-pass-5.md > FILE
```

| Appendix | File | Change |
|---|---|---|
| A | `Directory.Packages.props` | One pin added: Testcontainers.PostgreSql |
| B | `src/CritterCards/CritterCards.csproj` | References Marten |
| C | `src/CritterCards/Games.cs` | Gains the list of games the shop sells |
| D | `src/CritterCards/Refused.cs` | New: how a command is refused |
| E | `src/CritterCards/EventStore.cs` | New: the Marten store |
| F | `src/CritterCards/Singles/Listing.cs` | New: the listing state and its id |
| G | `src/CritterCards/Singles/StockSingles.cs` | Gains its handler |
| H | `tests/CritterCards.Specs/CritterCards.Specs.csproj` | References Testcontainers.PostgreSql |
| I | `tests/CritterCards.Specs/SpecStore.cs` | New: PostgreSQL in Docker for the spec run |
| J | `tests/CritterCards.Specs/StockSinglesSpecs.cs` | The 6 specs written; now regression specs |
| K | `docs/rulings.md` | Five entries appended |
| L | `docs/glossary.md` | Eleven terms added |
| M | `docs/state.md` | Stock singles is Green; the image is an open item |

Commit them in one or more commits, staging by path.

**Done when.** Checks that are commands go into the report's Verified, each as the command and its full output, as the charter's Oracle requires. The rest are for the look-over to judge. Checks 1 to 6 are commands, and checks 7 to 9 are for the look-over. Run every `dotnet` command with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set, so the output holds no first-run banner.

1. `git diff --name-only main...HEAD` prints exactly these 14 paths, and nothing else: `Directory.Packages.props`, `docs/glossary.md`, `docs/handoffs/box-1-pass-5-report.md`, `docs/rulings.md`, `docs/state.md`, `src/CritterCards/CritterCards.csproj`, `src/CritterCards/EventStore.cs`, `src/CritterCards/Games.cs`, `src/CritterCards/Refused.cs`, `src/CritterCards/Singles/Listing.cs`, `src/CritterCards/Singles/StockSingles.cs`, `tests/CritterCards.Specs/CritterCards.Specs.csproj`, `tests/CritterCards.Specs/SpecStore.cs`, `tests/CritterCards.Specs/StockSinglesSpecs.cs`.
2. `sha256sum Directory.Packages.props src/CritterCards/CritterCards.csproj src/CritterCards/Games.cs src/CritterCards/Refused.cs src/CritterCards/EventStore.cs src/CritterCards/Singles/Listing.cs src/CritterCards/Singles/StockSingles.cs tests/CritterCards.Specs/CritterCards.Specs.csproj tests/CritterCards.Specs/SpecStore.cs tests/CritterCards.Specs/StockSinglesSpecs.cs docs/rulings.md docs/glossary.md docs/state.md` prints exactly the hashes below. A mismatch means the file is not its appendix; it is a stop, not a fix by hand.

```text
7fce6ae024062f005224be65199ae40c31b71e5ad9064707385614b97fd6f2b7  Directory.Packages.props
03922f85f6a3733a7676d57ca49c9351831c7c10f52d01578a3f97a2ce918ae5  src/CritterCards/CritterCards.csproj
e858b7e2eceaa68784397f7d0935509937c33be78cdc2b9dbcc8e929dddc77e0  src/CritterCards/Games.cs
e3b6c8c011a936499f0e58d468858970b6c602cd6ea53756e5fe83d2b03cdd09  src/CritterCards/Refused.cs
694095376dc11c71ed0228c1e139b7495c7774a544e47c66440b63f9fbd64637  src/CritterCards/EventStore.cs
8a2473b33a75052106d381f4681df05e0d986478ecbee98226d867c183f401f0  src/CritterCards/Singles/Listing.cs
6deaaa22361a71e91a6c8ec7666a1f17e030d7a8c8713ad9f11f01b59ed51d53  src/CritterCards/Singles/StockSingles.cs
427204003edb0fa81c7d7d384acd1cfba520b0a09bbd54e6c71c4ab4a9766f04  tests/CritterCards.Specs/CritterCards.Specs.csproj
353005e5b489e3c992b241c353c395e7ecbf2210a21eb3ba842681c8b08c6722  tests/CritterCards.Specs/SpecStore.cs
de9f43597a1b470e356b0fce33fd07d012fd6e605c1263c0749e1e0279d7f5aa  tests/CritterCards.Specs/StockSinglesSpecs.cs
57bc54399517817fe1b19216c5e1d5bd696e7b9c61f3119c2ba65c285e37f39e  docs/rulings.md
2f32d1d2db119480dbe1363faa174f5783c37188daf5201959b31a8a516c9da0  docs/glossary.md
c946b3bbff329103df1bc34305e1a43e26cfa5a1ae7bb46c1a479ba0c6fc0b2a  docs/state.md
```

3. `dotnet build CritterCards.slnx` exits 0, and its last lines say `0 Warning(s)` and `0 Error(s)`.
4. `dotnet test --solution CritterCards.slnx` exits 0, and its summary says `total: 13`, `failed: 0`, `succeeded: 6` and `skipped: 7`. Each of the seven skipped is reported as `acceptance spec, not yet passing`, which is what a pending spec is.
5. `dotnet test --solution CritterCards.slnx --output Detailed | grep -E '^(passed|skipped) ' | sort` prints these 13 lines, the durations in parentheses after each `passed` line aside. The six that pass are the stock singles specs.

```text
passed Adds_to_a_listing
passed Opens_a_listing
passed Refuses_a_count_under_one
passed Refuses_a_game_the_shop_does_not_sell
passed Refuses_a_price_of_zero_or_less
passed Refuses_a_restock_at_another_price
skipped Counts_down_on_a_sale
skipped Counts_todays_sales_only
skipped Drops_a_listing_at_zero
skipped Lists_each_listing_under_its_game
skipped Refuses_a_listing_never_stocked
skipped Refuses_when_none_are_left
skipped Sells_one_at_the_listings_price
```

6. On NuGet, the new pin is listed: `curl -s https://api.nuget.org/v3-flatcontainer/testcontainers.postgresql/index.json | grep -o '"4.17.0"'` prints `"4.17.0"`.
7. The CI workflow ran on the pull request, and its check passed. The report names the run.
8. The report is complete. After `## Projected spend` come this handoff's four headings (Task, Role, Context, Constraints) with what was done under each, then `## Summary` with exactly `### Verified`, `### Deviations` and `### Spent against projected`. Verified holds every check that is a command, each as its command and output. Formatting this handoff does not specify (blank lines, commit messages, the pull request's title) is not a deviation.
9. A pull request is open from the branch to `main`. Its body is the report's Summary.

## Role

You are placing code and records for an owner who ruled every choice in them on cards, and whose yes on this handoff's pull request froze this code. Every word is given. Place it, check it, and report anything that did not go as written. Do not reword, reorder or improve anything in the appendices, and do not write behaviour beyond them: the specs of the other three slices stay pending, and no other record gains a method. If a line looks wrong, place it as written and say so in a numbered deviation.

## Context

- Why this pass: box 1's fifth good state on `docs/state.md` is the first slice built from a frozen handoff, with its specs green. Stock singles is that slice, by the modelling ruling that it is built first.
- Decided before this pass: the modelling rulings in `docs/rulings.md` (a listing, a restock at another price refused, specs on TUnit through Bobcat.TUnit, a pending spec as a Bobcat acceptance spec, one app project and one spec project); the event store ruling (Marten on PostgreSQL, pinned at 10.0.0-rc.3); and the pass 5 cards, which Appendix K writes into `docs/rulings.md`: the listing id is derived from the listing's five fields, stock singles runs on Marten alone, the specs run against PostgreSQL 19.0 in a container that Testcontainers starts, and this handoff gives its code word for word. Appendix K also proposes the Testcontainers.PostgreSql pin, ruled by this handoff's freeze.
- How the slice is built. `StockSinglesHandler.Handle` takes a `StockSingles` command and a Marten session. It refuses a game the shop does not sell, a price of zero or less, and a count under one, by throwing `Refused`. It derives the listing id from the five fields with `Listing.IdFor`, a name-based UUID (version 5 of RFC 9562, under a namespace fixed in `Listing.cs`), and fetches that listing's stream for writing. It refuses a restock at a price other than the listing's, and otherwise appends one `SinglesStocked` and saves. `Listing` is the state the decision needs: the listing's price, from the `SinglesStocked` that opened it. It holds no count yet; the slices that need one add it. Nothing is recorded when a command is refused.
- How the specs run. `SpecStore` starts one PostgreSQL container for the spec run, from the image `postgres:19.0`, and holds one Marten store pointed at it. Marten creates its tables in the container's `crittercards` schema on first use. Testcontainers removes the container when the run ends. It starts before any spec, so every spec run now needs Docker, the pending specs' runs included. The stock singles specs run one at a time, and each starts from an empty store. Each spec keeps its Given, When and Then comments as they were declared, with the code for each step under its comment. The class loses `Lifecycle = Lifecycle.Acceptance`, so its specs are regression specs now: a failure fails the build. The other three spec classes are not touched, so their specs stay acceptance specs, skipped while they throw.
- The CI workflow does not change. GitHub's `ubuntu-latest` runners have Docker running, so Testcontainers starts PostgreSQL there as it does here.
- Why the mirror. Pulls from Docker Hub in the cloud environment were refused with `429 Too Many Requests` while this handoff was drafted. With `--registry-mirror`, Docker pulls both images the run needs, `postgres:19.0` and the `testcontainers/ryuk` image Testcontainers starts beside it, through `mirror.gcr.io`, and falls back to Docker Hub if the mirror fails. The code names only `postgres:19.0`, so on GitHub's runners and on Erik's machine the images come from Docker Hub as usual. If a run still fails because an image pull was refused, wait a minute and rerun that check's command, up to three runs in all. That is not a stop. Paste the last run into Verified, and say in a numbered deviation which pull was refused and how many runs it took. A refusal on the third run is a stop.
- Not in this pass: no Wolverine, no host, no HTTP endpoint, no projection, no pin but Testcontainers.PostgreSql, and no change to `global.json`, `CritterCards.slnx` or the CI workflow. Marten is already pinned; `src/CritterCards` gains a reference to it. The other three slices stay Declared. No change to `README.md`, `AGENTS.md`, `docs/charter.md`, `docs/constraints.md`, `docs/cut-list.md` or `docs/tooling-triggers.md`. The open items on `docs/state.md` stay open.
- Checked before the freeze, on 2026-12-08: in a scratch copy of `main` at `be2866b`, on SDK 11.0.100 with Docker 29.9.3 started as above, these exact files, placed with the command above, built with no warnings, and `dotnet test` reported 13 specs, with both images pulled fresh through the mirror: the six stock singles specs passed and the other seven were skipped as acceptance specs not yet passing. With the price check loosened by hand, one stock singles spec failed and the run exited non-zero, so the specs can fail. `Listing.IdFor` gave the same id for the specs' listing as Python's `uuid.uuid5` with the same namespace and name. Testcontainers.PostgreSql 4.17.0, published 2026-11-16, was the latest on NuGet; it ships for .NET 10 and earlier and .NET Standard, which a .NET 11 project uses. PostgreSQL 19 was released on 19 November 2026, per the release announcement and its coverage, and `postgres:19.0` was the newest PostgreSQL tag on Docker Hub. WolverineFx.Marten 7.0.0-rc.1 is on NuGet with Marten 10.0.0-rc.3 as its floor, for when Wolverine comes in.
- From earlier reports, still true: the cloud environment's GitHub tool appends a "Generated by Claude Code" footer to every pull request body it writes, and its git identity is `Claude <noreply@anthropic.com>`. Neither is a deviation. Do not work around them. The coordinator keeps the footer out of the squash commit, and the squash merge carries Erik's name. A `dotnet` command may also log that it could not reach Microsoft's telemetry hosts; the environment variables above turn that off, and if it shows anyway it is not a deviation.
- From the pass 4 report: the cloud environment names its own working branch, `claude/project-thread-…`; this pass uses the branch this handoff names, as passes 1 to 4 did. Typing the placement command once inside a shell function, with `X` and `FILE` as its two arguments, and running `sha256sum -c` against the hashes below before check 2, are both fine. None of the three is a deviation.

## Constraints

- Touch nothing this handoff does not name. No behaviour beyond the appendices, no change to the specs of the other three slices, no package reference or pin beyond the appendices, no change to the CI workflow, no skill, no `.claude/` folder, and no change to `README.md`, `AGENTS.md`, `docs/charter.md`, `docs/constraints.md`, `docs/cut-list.md` or `docs/tooling-triggers.md`.
- Use no skill.
- Do not edit this file. Do not merge. Commit messages and the pull request body carry no AI attribution.
- Every departure from this handoff, and every choice it left open, is one numbered deviation in the report.
- Stop clause: if a check cannot run at all (no SDK, no Docker, no route to NuGet), an image pull is still refused on a check's third run, a hash does not match after placing a file with the command above, or the build or the specs do not come out as checks 3 to 5 say, stop. Finish the report's Summary with what you found, push the branch and open the pull request, so the stop arrives as a report. A failing CI check is reported, not fixed.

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
    <PackageVersion Include="WolverineFx" Version="7.0.0-rc.1" />
    <PackageVersion Include="WolverineFx.Bobcat" Version="7.0.0-rc.1" />
    <PackageVersion Include="Marten" Version="10.0.0-rc.3" />
    <PackageVersion Include="Bobcat" Version="1.3.5" />
    <PackageVersion Include="Bobcat.Generators" Version="1.3.5" />
    <PackageVersion Include="Bobcat.TUnit" Version="1.3.5" />
    <PackageVersion Include="Alba" Version="9.0.0" />
    <PackageVersion Include="TUnit" Version="1.90.6" />
    <PackageVersion Include="Testcontainers.PostgreSql" Version="4.17.0" />
  </ItemGroup>
</Project>
````

## Appendix B — `src/CritterCards/CritterCards.csproj`

````xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net11.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="Marten" />
  </ItemGroup>

</Project>
````

## Appendix C — `src/CritterCards/Games.cs`

````csharp
namespace CritterCards;

/// <summary>The fictional games the shop sells. A game is named when a scenario first needs it.</summary>
public static class Games
{
    public const string Thicket = "Thicket";
    public const string Emberhowl = "Emberhowl";

    /// <summary>Every game the shop sells. A command naming any other game is refused.</summary>
    public static readonly IReadOnlySet<string> All = new HashSet<string> { Thicket, Emberhowl };
}
````

## Appendix D — `src/CritterCards/Refused.cs`

````csharp
namespace CritterCards;

/// <summary>Thrown when the shop refuses a command. Nothing is recorded when a command is refused.</summary>
public sealed class Refused(string reason) : Exception(reason);
````

## Appendix E — `src/CritterCards/EventStore.cs`

````csharp
using Marten;

namespace CritterCards;

/// <summary>How the shop's event store is set up: Marten on PostgreSQL, in its own schema.</summary>
public static class EventStore
{
    public const string Schema = "crittercards";

    public static DocumentStore For(string connectionString) =>
        DocumentStore.For(options =>
        {
            options.Connection(connectionString);
            options.DatabaseSchemaName = Schema;
        });
}
````

## Appendix F — `src/CritterCards/Singles/Listing.cs`

````csharp
using System.Security.Cryptography;
using System.Text;

namespace CritterCards.Singles;

/// <summary>
/// A listing as stocking decides on it: its price, set by the SinglesStocked that opened it.
/// A restock never changes the price, so nothing else needs to be applied yet.
/// </summary>
public sealed record Listing(Guid Id, decimal Price)
{
    public static Listing Create(SinglesStocked stocked) =>
        new(stocked.ListingId, stocked.Price);

    /// <summary>
    /// A listing's id, derived from its game, card, set, finish and condition, so the same five
    /// always give the same id: a name-based UUID, version 5 of RFC 9562.
    /// </summary>
    public static Guid IdFor(string game, string card, string set, Finish finish, Condition condition)
    {
        var name = Encoding.UTF8.GetBytes($"{game}\n{card}\n{set}\n{finish}\n{condition}");
        var input = new byte[16 + name.Length];
        Namespace.TryWriteBytes(input, bigEndian: true, out _);
        name.CopyTo(input, 16);

        var hash = SHA1.HashData(input);
        hash[6] = (byte)((hash[6] & 0x0F) | 0x50);
        hash[8] = (byte)((hash[8] & 0x3F) | 0x80);
        return new Guid(hash.AsSpan(0, 16), bigEndian: true);
    }

    /// <summary>The namespace for listing ids. Fixed for good: changing it changes every listing's id.</summary>
    private static readonly Guid Namespace = new("6f1c2d8e-4b7a-4e0b-9c3d-2a5e8f1b7c40");
}
````

## Appendix G — `src/CritterCards/Singles/StockSingles.cs`

````csharp
using Marten;

namespace CritterCards.Singles;

/// <summary>Slice 1: the clerk stocks singles, opening a listing or adding to its count.</summary>
public sealed record StockSingles(
    string Game,
    string Card,
    string Set,
    Finish Finish,
    Condition Condition,
    decimal Price,
    int Count);

public sealed record SinglesStocked(
    Guid ListingId,
    string Game,
    string Card,
    string Set,
    Finish Finish,
    Condition Condition,
    decimal Price,
    int Count);

public static class StockSinglesHandler
{
    public static async Task Handle(
        StockSingles command, IDocumentSession session, CancellationToken cancellation = default)
    {
        if (!Games.All.Contains(command.Game))
            throw new Refused($"The shop does not sell {command.Game}.");
        if (command.Price <= 0m)
            throw new Refused("A price must be more than zero.");
        if (command.Count < 1)
            throw new Refused("A count must be at least one.");

        var listingId = Listing.IdFor(
            command.Game, command.Card, command.Set, command.Finish, command.Condition);
        var stream = await session.Events.FetchForWriting<Listing>(listingId, cancellation);

        if (stream.Aggregate is { } listing && listing.Price != command.Price)
            throw new Refused($"This listing is priced at {listing.Price}; a restock must be too.");

        var stocked = new SinglesStocked(
            listingId,
            command.Game,
            command.Card,
            command.Set,
            command.Finish,
            command.Condition,
            command.Price,
            command.Count);

        stream.AppendOne(stocked);
        await session.SaveChangesAsync(cancellation);
    }
}
````

## Appendix H — `tests/CritterCards.Specs/CritterCards.Specs.csproj`

````xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net11.0</TargetFramework>
    <OutputType>Exe</OutputType>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="TUnit" />
    <PackageReference Include="Bobcat.TUnit" />
    <PackageReference Include="Bobcat.Generators" PrivateAssets="all" />
    <PackageReference Include="Testcontainers.PostgreSql" />
  </ItemGroup>

  <ItemGroup>
    <ProjectReference Include="../../src/CritterCards/CritterCards.csproj" />
  </ItemGroup>

</Project>
````

## Appendix I — `tests/CritterCards.Specs/SpecStore.cs`

````csharp
using Marten;
using Testcontainers.PostgreSql;

namespace CritterCards.Specs;

/// <summary>
/// The event store the specs run against: a PostgreSQL container that Testcontainers starts in
/// Docker once per spec run and removes at its end. Specs that use it run one at a time, and each
/// starts from an empty store.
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

    public static Task Empty() => Store.Advanced.Clean.DeleteAllEventDataAsync();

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

## Appendix J — `tests/CritterCards.Specs/StockSinglesSpecs.cs`

````csharp
using Bobcat;
using Bobcat.TUnit;
using CritterCards.Singles;

namespace CritterCards.Specs;

[BobcatFeature("Stock singles"), BobcatScenario]
[BobcatSlice(SliceType = typeof(StockSingles), Chapter = "Shelf to counter sale")]
[NotInParallel(SpecStore.NotInParallelKey)]
public class StockSinglesSpecs
{
    private static readonly Guid MossbackBadger = Listing.IdFor(
        Games.Thicket, "Mossback Badger", "Wildwood", Finish.NonFoil, Condition.NearMint);

    private static StockSingles Stock(string game, string card, string set, decimal price, int count) =>
        new(game, card, set, Finish.NonFoil, Condition.NearMint, price, count);

    private static SinglesStocked Stocked(decimal price, int count) =>
        new(MossbackBadger, Games.Thicket, "Mossback Badger", "Wildwood", Finish.NonFoil, Condition.NearMint, price, count);

    private static async Task Handle(StockSingles command)
    {
        await using var session = SpecStore.Store.LightweightSession();
        await StockSinglesHandler.Handle(command, session);
    }

    [Before(Test)]
    public Task EmptyTheStore() => SpecStore.Empty();

    [Test]
    public async Task Opens_a_listing()
    {
        // Given no listing for Thicket, Mossback Badger, set Wildwood, non-foil, near mint
        await Assert.That(await SpecStore.EventsOf(MossbackBadger)).IsEmpty();

        // When StockSingles: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 3
        await Handle(Stock(Games.Thicket, "Mossback Badger", "Wildwood", 2.50m, 3));

        // Then SinglesStocked for a new listing with those fields and count 3
        await Assert.That(await SpecStore.EventsOf(MossbackBadger)).IsEquivalentTo(new object[] { Stocked(2.50m, 3) });
    }

    [Test]
    public async Task Adds_to_a_listing()
    {
        // Given SinglesStocked: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 3
        await SpecStore.Given(MossbackBadger, Stocked(2.50m, 3));

        // When StockSingles: the same game, card, set, finish and condition, $2.50, count 2
        await Handle(Stock(Games.Thicket, "Mossback Badger", "Wildwood", 2.50m, 2));

        // Then SinglesStocked for the same listing with count 2
        await Assert.That(await SpecStore.EventsOf(MossbackBadger)).IsEquivalentTo(new object[] { Stocked(2.50m, 3), Stocked(2.50m, 2) });
    }

    [Test]
    public async Task Refuses_a_restock_at_another_price()
    {
        // Given SinglesStocked: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 3
        await SpecStore.Given(MossbackBadger, Stocked(2.50m, 3));

        // When StockSingles: the same game, card, set, finish and condition, $3.00, count 2
        var restock = Handle(Stock(Games.Thicket, "Mossback Badger", "Wildwood", 3.00m, 2));

        // Then the command is refused and no event is appended
        await Assert.That(async () => await restock).Throws<Refused>();
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(1);
    }

    [Test]
    public async Task Refuses_a_price_of_zero_or_less()
    {
        // Given no listing for Thicket, Mossback Badger, set Wildwood, non-foil, near mint
        await Assert.That(await SpecStore.EventsOf(MossbackBadger)).IsEmpty();

        // When StockSingles: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $0.00, count 3
        var stock = Handle(Stock(Games.Thicket, "Mossback Badger", "Wildwood", 0.00m, 3));

        // Then the command is refused and no event is appended
        await Assert.That(async () => await stock).Throws<Refused>();
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(0);
    }

    [Test]
    public async Task Refuses_a_count_under_one()
    {
        // Given no listing for Thicket, Mossback Badger, set Wildwood, non-foil, near mint
        await Assert.That(await SpecStore.EventsOf(MossbackBadger)).IsEmpty();

        // When StockSingles: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 0
        var stock = Handle(Stock(Games.Thicket, "Mossback Badger", "Wildwood", 2.50m, 0));

        // Then the command is refused and no event is appended
        await Assert.That(async () => await stock).Throws<Refused>();
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(0);
    }

    [Test]
    public async Task Refuses_a_game_the_shop_does_not_sell()
    {
        // Given the shop sells Thicket and Emberhowl
        await Assert.That(Games.All).Contains(Games.Thicket);
        await Assert.That(Games.All).Contains(Games.Emberhowl);
        await Assert.That(Games.All).DoesNotContain("Driftmoor");

        // When StockSingles: Driftmoor, Salt Heron, set Shoals, non-foil, near mint, $2.50, count 1
        var stock = Handle(Stock("Driftmoor", "Salt Heron", "Shoals", 2.50m, 1));

        // Then the command is refused and no event is appended
        await Assert.That(async () => await stock).Throws<Refused>();
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(0);
    }
}
````

## Appendix K — `docs/rulings.md`

````markdown
# Rulings

One entry per ruling: what was ruled, when, and whether it was the option Claude recommended.

- CritterCards is a single-seller trading-card shop, informed by CritterMart and CritterBids. (Pre-footing, 2026-12-06; the option Claude recommended.)
- It covers in-store selling only. (Pre-footing, 2026-12-06; Erik's own.)
- It is modelled with Event Modeling as if new. The archives are reference: they answer questions that come up while modelling, and nothing is copied from them or rebuilt to match them. (Pre-footing, 2026-12-06; Erik's own.)
- Specs written before the code are the measure of a slice. (Pre-footing, 2026-12-06; Erik's own.)
- CritterWatch leads the pins that ship on its release train: WolverineFx and its packages, and the store. Each is the version the pinned CritterWatch release was cut from, and they move together as one ruled step. Bobcat and Alba are pinned separately. (Pre-footing, 2026-12-06; the option Claude recommended.)
- CritterWatch is on the 2.0 line from the first slice. (Pre-footing, 2026-12-06; Erik's own.)
- Alba is pinned at the latest stable 9.x. (Pre-footing, 2026-12-06; Erik's own.)
- Bobcat is pinned at the latest stable 1.x. (Pre-footing, 2026-12-07; the option Claude recommended.)
- The coordinator runs the whole loop: it runs `git` and `gh`, and writes code or starts the implementing thread itself. Erik pastes nothing into a terminal. (Pre-footing, 2026-12-06; Erik's own.)
- Erik's EDD reference, version 0.4, governs skills. Every skill brought into the repo is triaged and has model invocation disabled before any EC is written for it. (Pre-footing, 2026-12-07; Claude's proposed amendment, Erik's yes.)
- The repo, the solution and the Project are named CritterCards. (Pre-footing, 2026-12-07; not the option Claude recommended.)
- Box 1 is seven sessions, with the five good states on the state page. (Pre-footing, 2026-12-07; the option Claude recommended.)
- CritterMart, CritterBids and CritterCab are closed. Each is tagged `<name>-closed` and archived on GitHub, read by that tag and never written to. (Pre-footing, 2026-12-07; the option Claude recommended.)
- Scripts are single-file C# by default, with Python on a named reason, and no packages unless needed and asked for first. (Pre-footing, 2026-12-07; Erik's own.)
- A frozen handoff is Erik's yes for commits and pushes on its own pass's branch. Merging still needs a yes that names the pull request. (Pre-footing, 2026-12-07; the option Claude recommended.)
- The footing pass runs in the cloud, in an environment whose setup script installs the pinned SDK. (Pre-footing, 2026-12-07; the option Claude recommended.)
- No session of box 1 is spent before the footing pass is looked over. (Pre-footing, 2026-12-07; the option Claude recommended.)
- The charter is ruled on cards first, and a pass then writes the rulings into the repo. (Charter, 2026-12-08; the option Claude recommended.)
- The event store is Marten on PostgreSQL. Marten is pinned at 10.0.0-rc.3, the floor that CritterWatch 2.0.0-alpha.1 declares, read the way WolverineFx was pinned. (Charter, 2026-12-08; the option Claude recommended.)
- The scope is counter sales of singles and sealed product, plus trade-ins: the shop buying cards from customers for cash or store credit. The card for this ruling noted that a trade-in is a purchase, which stretches the earlier ruling that CritterCards covers in-store selling only. How the two fit is not yet ruled. (Charter, 2026-12-08; not the option Claude recommended.)
- CritterCards exits when counter sales and trade-ins run end to end, with every slice's specs green. A cap is ruled when box 1 closes, once one slice's real cost is known. (Charter, 2026-12-08; the option Claude recommended.)
- A slice moves through four stages: Modelled, Declared, Handed off and Green. (Charter, 2026-12-08; the option Claude recommended.)
- A pass's "Verified" comes from commands its handoff names. The report pastes each command's output, and the coordinator reruns the commands at look-over, before saying merge. (Charter, 2026-12-08; the option Claude recommended.)
- The coordinator runs a skill only when Erik's message names it. (Charter, 2026-12-08; the option Claude recommended, given in Erik's words.)
- Candidate skills, and scripts for operations the coordinator repeats, are rows in `docs/tooling-triggers.md`. Each comes to Erik as a card once it has been done by hand a third time. (Charter, 2026-12-08; Erik's ask, put to him as a card; the option Claude recommended.)
- No skill comes into the repo during box 1. Erik can still name one of his own skills, under the ruling that the coordinator runs a skill only when Erik's message names it. (Charter, 2026-12-08; the option Claude recommended.)
- CI is one GitHub Actions workflow that builds and runs the specs on each pull request. The pass that adds the first specs adds it, and it runs the commands that "Verified" names. (Charter, 2026-12-08; the option Claude recommended.)
- CritterCards is licensed under MIT. (Charter, 2026-12-08; the option Claude recommended.)
- The shop is called CritterCards, the same as the repo. The Burrow is parked on the cut list. (Charter, 2026-12-08; the option Claude recommended, given in Erik's words, with the parked name his own.)
- The shop sells several fictional games. Every slice that touches a card says which game. (Charter, 2026-12-08; not the option Claude recommended.)
- The games are named in the modelling session, as the first scenarios need them. (Charter, 2026-12-08; the option Claude recommended.)
- The script that rewrites `docs/state.md` is a row in `docs/tooling-triggers.md`. The page is rewritten by hand until then, starting with pass 3. (Charter, 2026-12-08; the option Claude recommended.)
- Every handoff follows `docs/handoffs/template.md`: its fixed headings, its header line, "Done when" as commands, and the report's skeleton. The template lands with the next handoff's pull request, which also records this ruling. (Charter, 2026-12-08; the option Claude recommended.)
- The first chapter tells a single's story, from shelf to counter sale, in four slices: stock singles, see the shelf, sell a single, and see today's sales. Stock singles, the smallest, is built first. (Modelling, 2026-12-08; the option Claude recommended.)
- The shop's first two games are Thicket and Emberhowl. More games are named when a scenario needs one. (Modelling, 2026-12-08; the option Claude recommended. Erik asked that the two names not start with the same letter, so the second, first ruled as Tidewild, was renamed on a second card.)
- Questions that a shop's owner would answer, such as how singles are counted, are researched online before they come to Erik as a card. (Modelling, 2026-12-08; Erik's own.)
- A single on the shelf is a listing: one game, card, set, finish and condition, with a price and a count on hand. Selling takes one off the count, and selling with none left is refused. (Modelling, 2026-12-08; the option Claude recommended, after the research Erik asked for.)
- A counter sale in chapter 1 holds one single, sold at its listing's price. A sale of several items paid together is parked on the cut list. (Modelling, 2026-12-08; the option Claude recommended.)
- A restock at a price other than its listing's is refused. Changing a listing's price is parked on the cut list. (Modelling, 2026-12-08; the option Claude recommended, after the research Erik asked for.)
- Specs run on TUnit, through Bobcat.TUnit. (Modelling, 2026-12-08; not the option Claude recommended, given in Erik's words.)
- A pending spec is a Bobcat acceptance spec: its body holds its Given, When and Then as comments, and throws until its slice is built. (Modelling, 2026-12-08; the option Claude recommended.)
- The code is one app project, `src/CritterCards`, and one spec project, `tests/CritterCards.Specs`, with one file for each slice in each. (Modelling, 2026-12-08; the option Claude recommended.)
- TUnit is pinned at 1.90.6, the latest on NuGet on 2026-12-08, and Bobcat.TUnit and Bobcat.Generators at 1.3.5, the version of the pinned Bobcat. (Modelling, 2026-12-08; proposed in the pass 4 handoff, and ruled by its freeze.)
- A listing's id is derived from its game, card, set, finish and condition, as a name-based UUID, so the same five always give the same id and a restock finds its listing with no lookup. (Pass 5, 2026-12-08; the option Claude recommended, with research on how card sellers key their stock.)
- Stock singles runs on Marten alone. Wolverine comes in with the first slice that needs it. (Pass 5, 2026-12-08; the option Claude recommended.)
- The specs run against PostgreSQL 19, in a container that Testcontainers starts in Docker for each spec run. (Pass 5, 2026-12-08; Erik's own, given in his words, over Claude's recommendation of a PostgreSQL server that the run provides. Erik first confirmed 18, at its patch 18.7, on a second card, where it was the option Claude recommended, then chose 19 because, as a JasperFx core team member, he is to find bugs and provide patches and feedback.)
- The pass 5 handoff gives its code word for word, built and run green before the freeze, and Erik reviews that code in the handoff's pull request. (Pass 5, 2026-12-08; the option Claude recommended.)
- Testcontainers.PostgreSql is pinned at 4.17.0, the latest on NuGet on 2026-12-08. The PostgreSQL image is pinned at the tag `postgres:19.0`, written once in `tests/CritterCards.Specs/SpecStore.cs`, and moving it is a ruled step, as moving any pin is. (Pass 5, 2026-12-08; proposed in the pass 5 handoff, and ruled by its freeze.)
````

## Appendix L — `docs/glossary.md`

````markdown
# Glossary

- **Acceptance spec.** A Bobcat spec written before the behaviour it describes. It runs every time; when it fails, Bobcat records the failure and the runner reports the spec skipped, so the build stays green.
- **Archive.** One of the closed projects: CritterMart, CritterBids or CritterCab.
- **Bobcat.** The JasperFx tool that renders tests as specifications and binds each to a slice of the Event Model. The specs reach it through its TUnit adapter, Bobcat.TUnit, and its source generator, Bobcat.Generators.
- **Bounded context.** A part of a domain with its own model and its own language, kept apart from the other parts. The term comes from domain-driven design; the archives use it.
- **Box.** A timebox counted in sessions. It has a session count, a good state named for each item, and one deliverable. It is cut, never extended.
- **Canvas.** The board the Event Model is drawn on.
- **Cap.** The most boxes CritterCards may spend. Ruled when box 1 closes.
- **Card.** One decision put to Erik: one question, two to four options, the recommended one first.
- **Chapter.** A run of slices that tells one part of the shop's story in the Event Model.
- **CI.** Checks that GitHub runs on each pull request, from a workflow in the repo.
- **Command.** A request to change what the shop records, such as StockSingles. A slice that takes a command ends in events.
- **Condition.** How worn a single is: near mint, lightly played, moderately played, heavily played or damaged.
- **Container.** A program that Docker runs apart from the rest of the machine, started from an image.
- **Coordinator.** The Claude project conversation that plans the work, starts each pass and looks it over.
- **Counter sale.** A sale to a customer in the shop.
- **Cut list.** The parked items, each with its trigger, kept in `docs/cut-list.md`.
- **Declared.** The second stage of a slice: it is in code, with its specs pending.
- **Deviation.** One departure from a handoff, or one choice the handoff left open, numbered in the report.
- **Docker.** The container engine that Testcontainers starts PostgreSQL in for the specs.
- **EC.** Evaluation Criteria: the quality bar for a skill's output, owned by Erik.
- **Event.** A fact the shop records, such as SinglesStocked, kept in the event store.
- **Event Model.** The shop's screens, commands, events and views, laid out in slices along a timeline and drawn on the canvas.
- **Event store.** Where events are kept: Marten on PostgreSQL. Earlier rulings call it the store. "In-store" and "store credit" mean the shop, not the event store.
- **Exit.** The point at which CritterCards is done. The charter names it.
- **Experience brief.** One page per archive, kept in `docs/brief/`, in two parts: domain facts, then past design choices. Box 1's second good state.
- **Finish.** Whether a single is foil or non-foil.
- **Floor.** The lowest version of another package that a package declares it needs.
- **Footing.** The first pass: the rules file, the governing docs, the state page, the pins and an empty solution.
- **Game.** One of the fictional card games the shop sells. The games are named in the modelling session.
- **Good state.** A point where the work can stop and still be worth having. A box names its good states before the work starts.
- **Green.** The fourth stage of a slice: its specs pass.
- **Handed off.** The third stage of a slice: it is in a frozen handoff.
- **Handler.** The code that takes one command and either refuses it or appends its events.
- **Handoff.** The frozen instructions one pass works from, kept in `docs/handoffs/`.
- **Image.** What Docker starts a container from, named by a tag such as `postgres:19.0`. A tag written in the repo is a pin.
- **Implementing thread.** A separate session that works one handoff on its own branch.
- **Listing.** One game, card, set, finish and condition on the shelf, with a price and a count on hand. A single on the shelf is a listing.
- **Listing id.** The id a listing's events are kept under. It is a name-based UUID derived from the listing's game, card, set, finish and condition, so the same five always give the same id.
- **Look-over.** The coordinator's check of a finished pass against its handoff's "Done when". It reruns the commands the handoff names, and ends in merge or hold.
- **Model invocation.** Claude loading a skill by its own choice, because a request seems to match it. `disable-model-invocation: true` turns it off.
- **Modelled.** The first stage of a slice: it is on the canvas.
- **Modelling session.** The session that models the first chapter on the canvas: box 1's fourth good state.
- **Oracle.** What says whether work is right. The charter names it.
- **Pass.** One implementing thread's work on one handoff.
- **Pending spec.** A spec in the Declared stage: an acceptance spec whose body holds its Given, When and Then as comments, and throws until its slice is built.
- **Pin.** An exact version, written in one place.
- **Pinned list.** Things that came up mid-box, one line each on the state page. It has nothing to do with version pins.
- **Refused.** What happens to a command the shop will not take: nothing is recorded, and the reason is given.
- **Regression spec.** A spec whose slice is built. When it fails, the build fails. An acceptance spec becomes one when its slice is green.
- **Report.** What a pass writes back: its plan and projected spend, written before the work; then what was done under each of the handoff's headings; then a summary of what was verified, what deviated and what was spent.
- **Ruled step.** A step taken only on a ruling, such as moving a pin.
- **Ruling.** Erik's decision, recorded as one entry in `docs/rulings.md`.
- **Sealed product.** Unopened packs, boxes and decks, sold as they came from the maker.
- **Session.** One sitting of Erik's attention with a stated outcome. An unattended run does not count; reviewing it does.
- **Set.** The release a card was printed in.
- **Single.** One card sold by itself.
- **Skill.** A folder of instructions, with a `SKILL.md`, that Claude can load to do one kind of task.
- **Slice.** One unit of the Event Model that is specified, built and checked by itself. Its exact shape is set in the modelling session.
- **Spec.** A test, written before the code, that states what a slice must do.
- **Spend.** What a step costs, in seven currencies: wall-clock time, compute, Erik's attention, context and tokens, the record (what gets written to the repo), scope, and account usage (what it draws from the Claude plan).
- **Stage.** How far one slice has got: Modelled, Declared, Handed off or Green, in that order.
- **Store credit.** Value the shop owes a customer, to be spent in the shop.
- **Stream.** The events of one listing, in the order they were recorded, kept in the event store under its listing id.
- **Testcontainers.** The library the specs use to start PostgreSQL in Docker for a spec run, and to remove it when the run ends.
- **Trade-in.** The shop buying cards from a customer, for cash or store credit.
- **Triage.** One row per skill, saying what it is for and Erik's verdict on it, written before any EC. Where the triage file lives is set when the first skill comes in.
- **Trigger.** The named event that reopens a parked item or moves a pin.
- **TUnit.** The test runner the specs run on.
- **Verified.** The part of a report's summary that gives each check its handoff names, as the command and its output.
- **View.** What a screen reads, built from events, such as the shelf.
- **Wolverine.** The Critter Stack's framework for handling commands and messages, WolverineFx on NuGet. Not used until a slice needs it.
````

## Appendix M — `docs/state.md`

````markdown
# State

*Rewritten in place. Kept to one page.*

## Box

Box 1: seven sessions. Deliverable: the first slice built, with its specs green.

## Plan: box 1's good states, cut from the bottom

1. Footing: rules file, governing docs, state page, pins, and an empty solution that builds. Done 2026-12-08.
2. Experience brief: one page per archive, in two parts (domain facts, then past design choices). Done 2026-12-08.
3. Charter ruled on cards. Ruled 2026-12-08, and written into the repo by pass 3.
4. First chapter modelled on a canvas and declared in code, with its specs pending. Modelled 2026-12-08 on the [chapter 1 canvas](https://claude.ai/artifact/Uh2jdKo7fofmxoxhH4Wqn9), and declared by pass 4.
5. First slice built from a frozen handoff, with its specs green. Stock singles, built by pass 5.

## Ledger

| Session | Date | Outcome |
|---|---|---|

## Open items

| Item | Trigger |
|---|---|
| CritterWatch 2.0.0-alpha.1 | Its next release; the Critter Stack pins move with it |
| WolverineFx 7.0.0-rc.1 and Marten 10.0.0-rc.3 | Move with CritterWatch |
| WolverineFx.Marten and WolverineFx.Postgresql, not yet pinned | A project first needs them; they ride the CritterWatch train |
| The PostgreSQL image, `postgres:19.0` | Its next patch release; moving it is a ruled step |
| `docs/constraints.md`, carried from Erik's guide | Erik shares the guide |
| How trade-ins fit the ruling "in-store selling only" | Erik's word |
| Whether preorders and events are parked | Erik's word |
| The cap | Box 1 closes |
| The sessions box 1 has spent, for the ledger | Erik's count |

## Slice stages

Chapter 1, a single from shelf to counter sale. Stock singles is built first, on Marten alone.

| Slice | Spec class | Stage |
|---|---|---|
| Stock singles | `StockSinglesSpecs` | Green |
| See the shelf | `ShelfListingSpecs` | Declared |
| Sell a single | `SellSingleSpecs` | Declared |
| See today's sales | `TodaysSalesSpecs` | Declared |

## Pinned list

Empty.
````

---

## Report skeleton

The pass writes `docs/handoffs/box-1-pass-5-report.md` in this form. Plan and Projected spend are committed before the work starts; the rest is written after it.

````markdown
# Box 1 · pass 5 — report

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
