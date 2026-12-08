# Box 1 · pass 4 — chapter 1, declared

*Drafted 2026-12-08 after the modelling session's cards, and frozen when it merges to `main` on Erik's yes. Not edited after that; a revised handoff is a new file. Branch: `box-1/pass-4-chapter-1-declared`. Base: `main` at the commit that adds this file. What `AGENTS.md` and `docs/rulings.md` say stands; this handoff names only how its pass differs.*

## Task

Declare chapter 1 in code, with its specs pending: one app project holding each slice's commands, events and views as records, one spec project holding each slice's specs as pending specs, the pins they need, and the CI workflow the charter calls for. Then write the modelling session's rulings into the repo. This pass is mechanical: every file it writes is given below, word for word.

**First:** commit `docs/handoffs/box-1-pass-4-report.md` holding only `## Plan` and `## Projected spend` (the seven currencies the glossary's "Spend" names).

**Then place the files.** First make their folders, with `mkdir -p src/CritterCards/Singles tests/CritterCards.Specs .github/workflows`. Each appendix holds one file's full text, between a line of four backticks with a language tag and the next line of four backticks. Place each with the command below, run at the repo root as a shell command at the prompt, with `X` the appendix letter and `FILE` the file's path. This pass writes no script file, and runs no `dotnet new` or `dotnet sln` command: the appendices give those files too.

```sh
awk -v h="## Appendix X " 'index($0,h)==1{f=1;next} f&&/^````/{if(o)exit;o=1;next} f&&o{print}' docs/handoffs/box-1-pass-4.md > FILE
```

| Appendix | File | Change |
|---|---|---|
| A | `global.json` | Gains a `test` section |
| B | `Directory.Packages.props` | Three pins added |
| C | `CritterCards.slnx` | Both projects added |
| D | `src/CritterCards/CritterCards.csproj` | New: the app project |
| E | `src/CritterCards/Games.cs` | New: the games |
| F | `src/CritterCards/Singles/Finish.cs` | New |
| G | `src/CritterCards/Singles/Condition.cs` | New |
| H | `src/CritterCards/Singles/StockSingles.cs` | New: slice 1 |
| I | `src/CritterCards/Singles/ShelfListing.cs` | New: slice 2 |
| J | `src/CritterCards/Singles/SellSingle.cs` | New: slice 3 |
| K | `src/CritterCards/Singles/TodaysSales.cs` | New: slice 4 |
| L | `tests/CritterCards.Specs/CritterCards.Specs.csproj` | New: the spec project |
| M | `tests/CritterCards.Specs/EventModel.cs` | New: names the Event Model |
| N | `tests/CritterCards.Specs/StockSinglesSpecs.cs` | New: 6 pending specs |
| O | `tests/CritterCards.Specs/ShelfListingSpecs.cs` | New: 3 pending specs |
| P | `tests/CritterCards.Specs/SellSingleSpecs.cs` | New: 3 pending specs |
| Q | `tests/CritterCards.Specs/TodaysSalesSpecs.cs` | New: 1 pending spec |
| R | `.github/workflows/ci.yml` | New: the CI workflow |
| S | `docs/rulings.md` | Ten entries appended |
| T | `docs/glossary.md` | Twelve terms added |
| U | `docs/state.md` | Rewritten |
| V | `docs/cut-list.md` | Three rows added |

Commit them in one or more commits, staging by path.

**Done when.** Checks 1 to 5 are commands. Paste each command and its full output into the report's Verified, as the charter's Oracle requires. Run every `dotnet` command with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set, so the output holds no first-run banner. Checks 6 to 8 are for the look-over to judge.

1. `git diff --name-only main...HEAD` prints exactly these 23 paths, and nothing else: `.github/workflows/ci.yml`, `CritterCards.slnx`, `Directory.Packages.props`, `docs/cut-list.md`, `docs/glossary.md`, `docs/handoffs/box-1-pass-4-report.md`, `docs/rulings.md`, `docs/state.md`, `global.json`, `src/CritterCards/CritterCards.csproj`, `src/CritterCards/Games.cs`, `src/CritterCards/Singles/Condition.cs`, `src/CritterCards/Singles/Finish.cs`, `src/CritterCards/Singles/SellSingle.cs`, `src/CritterCards/Singles/ShelfListing.cs`, `src/CritterCards/Singles/StockSingles.cs`, `src/CritterCards/Singles/TodaysSales.cs`, `tests/CritterCards.Specs/CritterCards.Specs.csproj`, `tests/CritterCards.Specs/EventModel.cs`, `tests/CritterCards.Specs/SellSingleSpecs.cs`, `tests/CritterCards.Specs/ShelfListingSpecs.cs`, `tests/CritterCards.Specs/StockSinglesSpecs.cs`, `tests/CritterCards.Specs/TodaysSalesSpecs.cs`.
2. `sha256sum global.json Directory.Packages.props CritterCards.slnx src/CritterCards/CritterCards.csproj src/CritterCards/Games.cs src/CritterCards/Singles/Finish.cs src/CritterCards/Singles/Condition.cs src/CritterCards/Singles/StockSingles.cs src/CritterCards/Singles/ShelfListing.cs src/CritterCards/Singles/SellSingle.cs src/CritterCards/Singles/TodaysSales.cs tests/CritterCards.Specs/CritterCards.Specs.csproj tests/CritterCards.Specs/EventModel.cs tests/CritterCards.Specs/StockSinglesSpecs.cs tests/CritterCards.Specs/ShelfListingSpecs.cs tests/CritterCards.Specs/SellSingleSpecs.cs tests/CritterCards.Specs/TodaysSalesSpecs.cs .github/workflows/ci.yml docs/rulings.md docs/glossary.md docs/state.md docs/cut-list.md` prints exactly the hashes below. A mismatch means the file is not its appendix; it is a stop, not a fix by hand.

```text
3ac750e83fc5d4d1b89300f11f0d424f58731aad55f353aeddd3ca8b40d6c979  global.json
24c93b8371da1b2630ac65b1cf5bf1693e02f5a0594a43585d514ca13fad125a  Directory.Packages.props
5b96a23d859247338fefc36b7149241a856d45b08f17b1d9bbf0df4678479d03  CritterCards.slnx
e18704e59bccae9acd3260801af5b3fa260df2db16230b857ad65cba5cb12bf2  src/CritterCards/CritterCards.csproj
9f4b2adb2832ce6835b926f801f63be1fdf5f7106342f5fbda79ac910ef372bd  src/CritterCards/Games.cs
f0248c9244744256054a559ee4975628fcd5032ef755608e53ccebb42364734c  src/CritterCards/Singles/Finish.cs
06f016c89ede2a06d22063796581a9d045b209d00ba7d2d8b885835f03943af6  src/CritterCards/Singles/Condition.cs
8837dda0e03fc1778dcd0d06d3428ec80a1819895ff1d4fe6ce6ca628749bbac  src/CritterCards/Singles/StockSingles.cs
e1c0b5e4b6852ebda18608686b0c8ac367ee690df23ed37dbf43834268fc03cb  src/CritterCards/Singles/ShelfListing.cs
c72f480ff672b51204627afe51b517f80f1915e5d61c1151ff2377f7ad23c21c  src/CritterCards/Singles/SellSingle.cs
69dbd13a585370d759c2e46b2d8d1e37c2b40a626e65cffa22ae3ea4c8082097  src/CritterCards/Singles/TodaysSales.cs
c42a952cb69cfdfabad8a5740c8c471a7876d4c763fb6e52e4d24c888237368d  tests/CritterCards.Specs/CritterCards.Specs.csproj
ec70f0c75fa357235e7ec1566b327a64472851db3c67c870402958a5dc1b7bbc  tests/CritterCards.Specs/EventModel.cs
7e0092bcd048f03e08b9cedd4d8ff5b9920f40912930b9f713cd2ca4a7097a18  tests/CritterCards.Specs/StockSinglesSpecs.cs
f86c9f69f531d245549ed7174992e14295ae7c5fae444be82977dc4daab8018b  tests/CritterCards.Specs/ShelfListingSpecs.cs
936045c3edc75431f87d1ac27d968315f7753e0592ab2fd11cdd57f30192f665  tests/CritterCards.Specs/SellSingleSpecs.cs
3758b345857f7a6c43735b31cf09c45da51800a2d47933c7685d137cc5216c3d  tests/CritterCards.Specs/TodaysSalesSpecs.cs
a442763108431ad51aade07ad5743b76a64274f41e540062d81770bef7b8de8f  .github/workflows/ci.yml
d162b75ec7228537847e152ed9c20f222f9e4cb3d725dde6e87978752f841bec  docs/rulings.md
ede1ccdfb38a9c167de3a1d8b1bda143088b2c27867339d4ef3b5afa12d92c98  docs/glossary.md
edd26fb8914f940e61e22992fd7aeccddeeb4a1400e3626a2896fb2a7e94a329  docs/state.md
f48baf3cdbba2b40bb9f31a1e641b57ad5e53423058f19574e963ff35db010a7  docs/cut-list.md
```

3. `dotnet build CritterCards.slnx` exits 0, and its last lines say `0 Warning(s)` and `0 Error(s)`.
4. `dotnet test --solution CritterCards.slnx` exits 0, and its summary says `total: 13`, `failed: 0`, `succeeded: 0` and `skipped: 13`. Every one of the 13 is skipped as `acceptance spec, not yet passing`, which is what a pending spec is.
5. On NuGet, each new pin is listed and the adapter's floors are met:
   - `curl -s https://api.nuget.org/v3-flatcontainer/tunit/index.json | grep -o '"1.90.6"'` prints `"1.90.6"`.
   - `curl -s https://api.nuget.org/v3-flatcontainer/bobcat.generators/index.json | grep -o '"1.3.5"'` prints `"1.3.5"`.
   - `curl -s https://api.nuget.org/v3-flatcontainer/bobcat.tunit/1.3.5/bobcat.tunit.nuspec | grep -E 'id="(Bobcat|TUnit.Core)"'` prints dependency lines on `Bobcat` at `1.3.5` and on `TUnit.Core` at `1.74.0`, a floor TUnit 1.90.6 is above.
6. The CI workflow ran on the pull request, and its check passed. The report names the run.
7. The report is complete. After `## Projected spend` come this handoff's four headings (Task, Role, Context, Constraints) with what was done under each, then `## Summary` with exactly `### Verified`, `### Deviations` and `### Spent against projected`. Verified holds checks 1 to 5, each as its command and output. Formatting this handoff does not specify (blank lines, commit messages, the pull request's title) is not a deviation.
8. A pull request is open from the branch to `main`. Its body is the report's Summary.

## Role

You are placing code and records for an owner who ruled every choice in them during the modelling session. Every word is given. Place it, check it, and report anything that did not go as written. Do not reword, reorder or improve anything in the appendices, and do not write any behaviour: a pending spec stays pending, and no record gains a method. If a line looks wrong, place it as written and say so in a numbered deviation.

## Context

- Why this pass: box 1's fourth good state on `docs/state.md` is the first chapter modelled on a canvas and declared in code, with its specs pending. The chapter was modelled with Erik on 2026-12-08, on the [chapter 1 canvas](https://claude.ai/artifact/Uh2jdKo7fofmxoxhH4Wqn9). It has four slices: stock singles, see the shelf, sell a single, and see today's sales. Appendix S lists the rulings, and the code follows them.
- What "declared" means here. Each slice's command, events and view are records in `src/CritterCards/Singles`, one file per slice. Each slice has one spec class in `tests/CritterCards.Specs`. Each spec is a Bobcat acceptance spec: its Given, When and Then are comments, which Bobcat.Generators reads as the spec's steps, and its body throws until the slice is built. Bobcat.TUnit has no "pending" flag, so this is how a spec stays pending while the build stays green. Building a slice later means writing each body and taking `Lifecycle = Lifecycle.Acceptance` off its class.
- CI comes in with this pass, under the ruling that the pass adding the first specs adds it. The workflow runs on each pull request, including this pass's own, and runs checks 3 and 4.
- `global.json` gains a `test` section. On SDK 11, `dotnet test` refuses to run a Microsoft Testing Platform project, which TUnit is, unless `global.json` names that platform as its runner. The SDK pin does not move.
- Not in this pass: no behaviour, no host, no Wolverine or Marten reference, and no change to `README.md`, `AGENTS.md`, `docs/charter.md` or `docs/constraints.md`. The open items on `docs/state.md` stay open, except that the games are now named.
- Checked before the freeze, on 2026-12-08: TUnit 1.90.6 was the latest TUnit on NuGet; Bobcat.TUnit 1.3.5 declared Bobcat 1.3.5 and TUnit.Core 1.74.0 as its floors; Bobcat.Generators 1.3.5 was listed. In a scratch copy of the repo, on SDK 11.0.100, these exact files built with no warnings, and `dotnet test` reported 13 specs, all skipped as acceptance specs not yet passing. `actions/checkout@v6` and `actions/setup-dotnet@v5` were the current major versions, read from their release notes; this session had no GitHub API access to confirm them, which check 6 does.
- From earlier reports, still true: the cloud environment's GitHub tool appends a "Generated by Claude Code" footer to every pull request body it writes, and its git identity is `Claude <noreply@anthropic.com>`. Neither is a deviation. Do not work around them. The coordinator keeps the footer out of the squash commit, and the squash merge carries Erik's name. A `dotnet` command may also log that it could not reach Microsoft's telemetry hosts; the environment variables above turn that off, and if it shows anyway it is not a deviation.

## Constraints

- Touch nothing this handoff does not name. No behaviour in any record, no spec body beyond its appendix, no package reference or pin beyond the appendices, no skill, no `.claude/` folder, and no change to `README.md`, `AGENTS.md`, `docs/charter.md`, `docs/constraints.md` or `docs/tooling-triggers.md`.
- Use no skill.
- Do not edit this file. Do not merge. Commit messages and the pull request body carry no AI attribution.
- Every departure from this handoff, and every choice it left open, is one numbered deviation in the report.
- Stop clause: if a check cannot run at all (no SDK, no route to NuGet), a hash does not match after placing a file with the command above, or the build or the specs do not come out as checks 3 and 4 say, stop. Finish the report's Summary with what you found, push the branch and open the pull request, so the stop arrives as a report. A failing CI check is reported, not fixed.

---

## Appendix A — `global.json`

````json
{
  "sdk": {
    "version": "11.0.100",
    "rollForward": "disable"
  },
  "test": {
    "runner": "Microsoft.Testing.Platform"
  }
}
````

## Appendix B — `Directory.Packages.props`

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
  </ItemGroup>
</Project>
````

## Appendix C — `CritterCards.slnx`

````xml
<Solution>
  <Folder Name="/src/">
    <Project Path="src/CritterCards/CritterCards.csproj" />
  </Folder>
  <Folder Name="/tests/">
    <Project Path="tests/CritterCards.Specs/CritterCards.Specs.csproj" />
  </Folder>
</Solution>
````

## Appendix D — `src/CritterCards/CritterCards.csproj`

````xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net11.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>

</Project>
````

## Appendix E — `src/CritterCards/Games.cs`

````csharp
namespace CritterCards;

/// <summary>The fictional games the shop sells. A game is named when a scenario first needs it.</summary>
public static class Games
{
    public const string Thicket = "Thicket";
    public const string Emberhowl = "Emberhowl";
}
````

## Appendix F — `src/CritterCards/Singles/Finish.cs`

````csharp
namespace CritterCards.Singles;

public enum Finish
{
    NonFoil,
    Foil
}
````

## Appendix G — `src/CritterCards/Singles/Condition.cs`

````csharp
namespace CritterCards.Singles;

public enum Condition
{
    NearMint,
    LightlyPlayed,
    ModeratelyPlayed,
    HeavilyPlayed,
    Damaged
}
````

## Appendix H — `src/CritterCards/Singles/StockSingles.cs`

````csharp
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
````

## Appendix I — `src/CritterCards/Singles/ShelfListing.cs`

````csharp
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
````

## Appendix J — `src/CritterCards/Singles/SellSingle.cs`

````csharp
namespace CritterCards.Singles;

/// <summary>Slice 3: the clerk sells one copy from a listing, at the listing's price.</summary>
public sealed record SellSingle(Guid ListingId);

public sealed record SingleSold(
    Guid ListingId,
    string Game,
    decimal Price,
    DateTimeOffset SoldAt);
````

## Appendix K — `src/CritterCards/Singles/TodaysSales.cs`

````csharp
namespace CritterCards.Singles;

/// <summary>Slice 4: the count and total of singles sold today, built from SingleSold.</summary>
public sealed record TodaysSales(
    DateOnly Day,
    int Singles,
    decimal Total);
````

## Appendix L — `tests/CritterCards.Specs/CritterCards.Specs.csproj`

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
  </ItemGroup>

  <ItemGroup>
    <ProjectReference Include="../../src/CritterCards/CritterCards.csproj" />
  </ItemGroup>

</Project>
````

## Appendix M — `tests/CritterCards.Specs/EventModel.cs`

````csharp
[assembly: Bobcat.EventModelName("CritterCards")]
````

## Appendix N — `tests/CritterCards.Specs/StockSinglesSpecs.cs`

````csharp
using Bobcat;
using Bobcat.TUnit;
using CritterCards.Singles;

namespace CritterCards.Specs;

[BobcatFeature("Stock singles"), BobcatScenario(Lifecycle = Lifecycle.Acceptance)]
[BobcatSlice(SliceType = typeof(StockSingles), Chapter = "Shelf to counter sale")]
public class StockSinglesSpecs
{
    [Test]
    public void Opens_a_listing()
    {
        // Given no listing for Thicket, Mossback Badger, set Wildwood, non-foil, near mint
        // When StockSingles: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 3
        // Then SinglesStocked for a new listing with those fields and count 3
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Adds_to_a_listing()
    {
        // Given SinglesStocked: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 3
        // When StockSingles: the same game, card, set, finish and condition, $2.50, count 2
        // Then SinglesStocked for the same listing with count 2
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Refuses_a_restock_at_another_price()
    {
        // Given SinglesStocked: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 3
        // When StockSingles: the same game, card, set, finish and condition, $3.00, count 2
        // Then the command is refused and no event is appended
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Refuses_a_price_of_zero_or_less()
    {
        // Given no listing for Thicket, Mossback Badger, set Wildwood, non-foil, near mint
        // When StockSingles: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $0.00, count 3
        // Then the command is refused and no event is appended
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Refuses_a_count_under_one()
    {
        // Given no listing for Thicket, Mossback Badger, set Wildwood, non-foil, near mint
        // When StockSingles: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 0
        // Then the command is refused and no event is appended
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Refuses_a_game_the_shop_does_not_sell()
    {
        // Given the shop sells Thicket and Emberhowl
        // When StockSingles: Driftmoor, Salt Heron, set Shoals, non-foil, near mint, $2.50, count 1
        // Then the command is refused and no event is appended
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }
}
````

## Appendix O — `tests/CritterCards.Specs/ShelfListingSpecs.cs`

````csharp
using Bobcat;
using Bobcat.TUnit;
using CritterCards.Singles;

namespace CritterCards.Specs;

[BobcatFeature("See the shelf"), BobcatScenario(Lifecycle = Lifecycle.Acceptance)]
[BobcatSlice(SliceType = typeof(ShelfListing), Chapter = "Shelf to counter sale")]
public class ShelfListingSpecs
{
    [Test]
    public void Lists_each_listing_under_its_game()
    {
        // Given SinglesStocked: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 3
        // And SinglesStocked: Emberhowl, Cinder Wolf, set Ashfall, foil, lightly played, $6.00, count 1
        // Then the shelf shows Mossback Badger under Thicket with 3 on hand
        // And the shelf shows Cinder Wolf under Emberhowl with 1 on hand
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Counts_down_on_a_sale()
    {
        // Given SinglesStocked: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 3
        // And SingleSold for that listing
        // Then the shelf shows Mossback Badger with 2 on hand
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Drops_a_listing_at_zero()
    {
        // Given SinglesStocked: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 1
        // And SingleSold for that listing
        // Then the shelf does not show Mossback Badger
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }
}
````

## Appendix P — `tests/CritterCards.Specs/SellSingleSpecs.cs`

````csharp
using Bobcat;
using Bobcat.TUnit;
using CritterCards.Singles;

namespace CritterCards.Specs;

[BobcatFeature("Sell a single"), BobcatScenario(Lifecycle = Lifecycle.Acceptance)]
[BobcatSlice(SliceType = typeof(SellSingle), Chapter = "Shelf to counter sale")]
public class SellSingleSpecs
{
    [Test]
    public void Sells_one_at_the_listings_price()
    {
        // Given SinglesStocked: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 3
        // When SellSingle for that listing
        // Then SingleSold for that listing, game Thicket, at $2.50
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Refuses_when_none_are_left()
    {
        // Given SinglesStocked: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 1
        // And SingleSold for that listing
        // When SellSingle for that listing
        // Then the command is refused and no event is appended
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Refuses_a_listing_never_stocked()
    {
        // Given no listing was ever stocked
        // When SellSingle for a listing id nothing has used
        // Then the command is refused and no event is appended
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }
}
````

## Appendix Q — `tests/CritterCards.Specs/TodaysSalesSpecs.cs`

````csharp
using Bobcat;
using Bobcat.TUnit;
using CritterCards.Singles;

namespace CritterCards.Specs;

[BobcatFeature("See today's sales"), BobcatScenario(Lifecycle = Lifecycle.Acceptance)]
[BobcatSlice(SliceType = typeof(TodaysSales), Chapter = "Shelf to counter sale")]
public class TodaysSalesSpecs
{
    [Test]
    public void Counts_todays_sales_only()
    {
        // Given SingleSold at $3.00 yesterday
        // And SingleSold at $2.50 today
        // And SingleSold at $4.00 today
        // Then today's sales show 2 singles and a total of $6.50
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }
}
````

## Appendix R — `.github/workflows/ci.yml`

````yaml
name: CI

on:
  pull_request:

jobs:
  build-and-specs:
    runs-on: ubuntu-latest
    env:
      DOTNET_NOLOGO: "1"
      DOTNET_CLI_TELEMETRY_OPTOUT: "1"
    steps:
      - uses: actions/checkout@v6
      - uses: actions/setup-dotnet@v5
        with:
          global-json-file: global.json
      - name: Build
        run: dotnet build CritterCards.slnx
      - name: Specs
        run: dotnet test --solution CritterCards.slnx
````

## Appendix S — `docs/rulings.md`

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
````

## Appendix T — `docs/glossary.md`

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
- **Coordinator.** The Claude project conversation that plans the work, starts each pass and looks it over.
- **Counter sale.** A sale to a customer in the shop.
- **Cut list.** The parked items, each with its trigger, kept in `docs/cut-list.md`.
- **Declared.** The second stage of a slice: it is in code, with its specs pending.
- **Deviation.** One departure from a handoff, or one choice the handoff left open, numbered in the report.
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
- **Handoff.** The frozen instructions one pass works from, kept in `docs/handoffs/`.
- **Implementing thread.** A separate session that works one handoff on its own branch.
- **Listing.** One game, card, set, finish and condition on the shelf, with a price and a count on hand. A single on the shelf is a listing.
- **Look-over.** The coordinator's check of a finished pass against its handoff's "Done when". It reruns the commands the handoff names, and ends in merge or hold.
- **Model invocation.** Claude loading a skill by its own choice, because a request seems to match it. `disable-model-invocation: true` turns it off.
- **Modelled.** The first stage of a slice: it is on the canvas.
- **Modelling session.** The session that models the first chapter on the canvas: box 1's fourth good state.
- **Oracle.** What says whether work is right. The charter names it.
- **Pass.** One implementing thread's work on one handoff.
- **Pending spec.** A spec in the Declared stage: an acceptance spec whose body holds its Given, When and Then as comments, and throws until its slice is built.
- **Pin.** An exact version, written in one place.
- **Pinned list.** Things that came up mid-box, one line each on the state page. It has nothing to do with version pins.
- **Report.** What a pass writes back: its plan and projected spend, written before the work; then what was done under each of the handoff's headings; then a summary of what was verified, what deviated and what was spent.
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
- **Trade-in.** The shop buying cards from a customer, for cash or store credit.
- **Triage.** One row per skill, saying what it is for and Erik's verdict on it, written before any EC. Where the triage file lives is set when the first skill comes in.
- **Trigger.** The named event that reopens a parked item or moves a pin.
- **TUnit.** The test runner the specs run on.
- **Verified.** The part of a report's summary that gives each check its handoff names, as the command and its output.
- **View.** What a screen reads, built from events, such as the shelf.
````

## Appendix U — `docs/state.md`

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
5. First slice built from a frozen handoff, with its specs green.

## Ledger

| Session | Date | Outcome |
|---|---|---|

## Open items

| Item | Trigger |
|---|---|
| CritterWatch 2.0.0-alpha.1 | Its next release; the Critter Stack pins move with it |
| WolverineFx 7.0.0-rc.1 and Marten 10.0.0-rc.3 | Move with CritterWatch |
| WolverineFx.Marten and WolverineFx.Postgresql, not yet pinned | A project first needs them; they ride the CritterWatch train |
| `docs/constraints.md`, carried from Erik's guide | Erik shares the guide |
| How trade-ins fit the ruling "in-store selling only" | Erik's word |
| Whether preorders and events are parked | Erik's word |
| The cap | Box 1 closes |
| The sessions box 1 has spent, for the ledger | Erik's count |

## Slice stages

Chapter 1, a single from shelf to counter sale. Stock singles is built first.

| Slice | Spec class | Stage |
|---|---|---|
| Stock singles | `StockSinglesSpecs` | Declared |
| See the shelf | `ShelfListingSpecs` | Declared |
| Sell a single | `SellSingleSpecs` | Declared |
| See today's sales | `TodaysSalesSpecs` | Declared |

## Pinned list

Empty.
````

## Appendix V — `docs/cut-list.md`

````markdown
# Cut list

| Item | Parked on | Trigger |
|---|---|---|
| The Burrow, as the shop's name | 2026-12-08 | A v2 of CritterCards, or a version lifted for a particular audience, such as a conference or a user group |
| Graded and numbered singles, each one of a kind and kept as a record of its own rather than in a listing's count | 2026-12-08 | A scenario first needs a graded or numbered card |
| A counter sale of several items paid together | 2026-12-08 | The chapter after chapter 1 is chosen, or a scenario first needs two items in one sale |
| Changing a listing's price | 2026-12-08 | A scenario first needs a listing repriced |
````
