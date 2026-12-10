# Box 2 · pass 5 — sealed product, green

*Drafted 2026-12-10 after sealed product was declared (pull request 18) and the cards on a sealed listing's id and the sealed shelf's specs, and frozen when it merges to `main` on Erik's yes. Not edited after that; a revised handoff is a new file. Branch: `box-2/pass-5-sealed-product`. Base: `main` at the commit that adds this file. What `AGENTS.md` and `docs/rulings.md` say stands; this handoff names only how its pass differs.*

## Task

Build chapter 2: stock sealed product, see sealed on the shelf and sell sealed product, and the change to see today's sales that counts sealed product sold, so that their specs pass on Marten and PostgreSQL, with PostgreSQL started in Docker by Testcontainers. Add the sealed shelf's spec "Keeps a sealed listing with one left". Chapter 1's fifteen specs stay green, so all twenty-nine specs pass and none is pending. Then move the four slices to Green with the state-page rewrite. This pass is mechanical: every file it writes is given below, word for word, and every check below was run on these exact files before the freeze.

**First:** commit `docs/handoffs/box-2-pass-5-report.md` holding only `## Plan` and `## Projected spend` (the seven currencies the glossary's "Spend" names). Box 2's passes 2 to 4 built a slice the same way; project from their reports.

**Then start Docker.** The specs need a running Docker engine: Testcontainers starts PostgreSQL in it. In the cloud environment Docker is installed but its engine is not running, and pulls from Docker Hub are rate-limited. Start the engine with Google's mirror of Docker Hub, `mirror.gcr.io`, in front of Docker Hub, and wait for it to answer. Run these at the prompt; they change the environment, not the repo:

```sh
nohup dockerd --registry-mirror=https://mirror.gcr.io > /tmp/dockerd.log 2>&1 &
for i in $(seq 1 30); do docker info > /dev/null 2>&1 && break; sleep 2; done
docker info --format '{{.ServerVersion}} {{.RegistryConfig.Mirrors}}'
```

The last command prints a version number and `[https://mirror.gcr.io/]`. If it prints an error instead, Docker cannot run: that is the stop clause's "no Docker", and the report gives the last lines of `/tmp/dockerd.log`. If Docker was already running with that mirror, that is not a deviation.

**Then place the files.** Each appendix holds one file's full text, between a line of four backticks with a language tag and the next line of four backticks. Place each with the command below, run at the repo root as a shell command at the prompt, with `X` the appendix letter and `FILE` the file's path. Appendices A and C are new files; the command creates them. The rest replace files already there. This pass writes no script file, adds no project or package reference, and runs no `dotnet new`, `dotnet add` or `dotnet sln` command.

```sh
awk -v h="## Appendix X " 'index($0,h)==1{f=1;next} f&&/^````/{if(o)exit;o=1;next} f&&o{print}' docs/handoffs/box-2-pass-5.md > FILE
```

| Appendix | File | Change |
|---|---|---|
| A | `src/CritterCards/NameBasedId.cs` | New: the code that makes a name-based UUID, moved out of `Listing.cs` unchanged |
| B | `src/CritterCards/Singles/Listing.cs` | `Listing.IdFor` makes its id with `NameBasedId`; every listing's id stays as it was |
| C | `src/CritterCards/Sealed/SealedListing.cs` | New: a sealed listing as stocking and selling decide on it, and its id |
| D | `src/CritterCards/Sealed/StockSealed.cs` | Gains its handler, `StockSealedHandler` |
| E | `src/CritterCards/Sealed/SellSealed.cs` | Gains its handler, `SellSealedHandler` |
| F | `src/CritterCards/Sealed/SealedShelfListing.cs` | Gains its projection, `SealedShelfProjection`, and its query, `SealedShelf.ByGame` |
| G | `src/CritterCards/Singles/TodaysSales.cs` | Gains a count of sealed product sold, and counts each `SealedSold` |
| H | `src/CritterCards/EventStore.cs` | Adds the sealed shelf's projection, as inline |
| I | `tests/CritterCards.Specs/StockSealedSpecs.cs` | The six specs written; now regression specs |
| J | `tests/CritterCards.Specs/SealedShelfSpecs.cs` | The three specs written, and "Keeps a sealed listing with one left" added; now regression specs |
| K | `tests/CritterCards.Specs/SellSealedSpecs.cs` | The three specs written; now regression specs |
| L | `tests/CritterCards.Specs/TodaysSalesSpecs.cs` | "Counts sealed product too" written, and the other two specs given a count of sealed product; all three regression specs |

**Then update the state page.** Run these four commands at the repo root. They are the state-page rewrite: each changes one row of the slice stages from Handed off to Green. The state page has no appendix: check 2's hash says whether the commands wrote what the freeze expects.

```sh
DOTNET_NOLOGO=1 DOTNET_CLI_TELEMETRY_OPTOUT=1 dotnet run scripts/state-page.cs -- stage "See today's sales" Green
DOTNET_NOLOGO=1 DOTNET_CLI_TELEMETRY_OPTOUT=1 dotnet run scripts/state-page.cs -- stage "Stock sealed product" Green
DOTNET_NOLOGO=1 DOTNET_CLI_TELEMETRY_OPTOUT=1 dotnet run scripts/state-page.cs -- stage "See sealed on the shelf" Green
DOTNET_NOLOGO=1 DOTNET_CLI_TELEMETRY_OPTOUT=1 dotnet run scripts/state-page.cs -- stage "Sell sealed product" Green
```

Commit the thirteen files in one or more commits, staging by path.

**Done when.** Checks that are commands go into the report's Verified, each as the command and its full output, as the charter's Oracle requires. The rest are for the look-over to judge. Run every `dotnet` command with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set, so its output holds no first-run banner. Where a check names an exit code, show it as `$ echo $?` and its output, run in the same shell straight after the command. Checks 1 to 7 are commands, run at the repo root after the files are committed; checks 8 to 10 are for the look-over.

1. `git diff --name-only main...HEAD` prints exactly these 14 paths, and nothing else: `docs/handoffs/box-2-pass-5-report.md`, `docs/state.md`, `src/CritterCards/EventStore.cs`, `src/CritterCards/NameBasedId.cs`, `src/CritterCards/Sealed/SealedListing.cs`, `src/CritterCards/Sealed/SealedShelfListing.cs`, `src/CritterCards/Sealed/SellSealed.cs`, `src/CritterCards/Sealed/StockSealed.cs`, `src/CritterCards/Singles/Listing.cs`, `src/CritterCards/Singles/TodaysSales.cs`, `tests/CritterCards.Specs/SealedShelfSpecs.cs`, `tests/CritterCards.Specs/SellSealedSpecs.cs`, `tests/CritterCards.Specs/StockSealedSpecs.cs`, `tests/CritterCards.Specs/TodaysSalesSpecs.cs`.
2. `sha256sum src/CritterCards/NameBasedId.cs src/CritterCards/Singles/Listing.cs src/CritterCards/Sealed/SealedListing.cs src/CritterCards/Sealed/StockSealed.cs src/CritterCards/Sealed/SellSealed.cs src/CritterCards/Sealed/SealedShelfListing.cs src/CritterCards/Singles/TodaysSales.cs src/CritterCards/EventStore.cs tests/CritterCards.Specs/StockSealedSpecs.cs tests/CritterCards.Specs/SealedShelfSpecs.cs tests/CritterCards.Specs/SellSealedSpecs.cs tests/CritterCards.Specs/TodaysSalesSpecs.cs docs/state.md` prints exactly the hashes below. A mismatch means the file is not its appendix, or the state page is not what the commands write; it is a stop, not a fix by hand.

```text
9e3a578a4a5302c39636fad61fb03e06a8947188a98710e45508fba6c6fef38d  src/CritterCards/NameBasedId.cs
977d56b8f37408046389098291335d5060f146a3e7d727144ebd81aacaddb6b5  src/CritterCards/Singles/Listing.cs
d59a8ffd155602af34012a255cf44ddea3d13fd235c7abd6280f98ed492be094  src/CritterCards/Sealed/SealedListing.cs
0fa11b8b2515633697f90968548b217b016affd0c5fd33437cd0da661fbefaa1  src/CritterCards/Sealed/StockSealed.cs
9a76ed291d76ed43491055951abbbc65a8afc3424ce7eeb0793240e3c4c52ff2  src/CritterCards/Sealed/SellSealed.cs
e6bfaef725c36a9f605ae61fc0b55d0b96855171d79d75ab4469ff4aa0af70bf  src/CritterCards/Sealed/SealedShelfListing.cs
0edb31212da3eedb08096327fc7094d6592ee4ea28b2de8846d4051e213b07be  src/CritterCards/Singles/TodaysSales.cs
9057f49f471a5ac034af0d0a9b240167ed2b440faa885ff52962c7031a1ce45a  src/CritterCards/EventStore.cs
b70437307b538007b6b550ec50b691c9294b0242b7dac8d8aa05e114499a48dc  tests/CritterCards.Specs/StockSealedSpecs.cs
82786742f87250dd09b3bf8a9b360092668fd4e8e5856309a9ad21972d7b2aa3  tests/CritterCards.Specs/SealedShelfSpecs.cs
08060271623ab191eff18d1967c03f265fa46a307c64adb04cb01fbe25813d20  tests/CritterCards.Specs/SellSealedSpecs.cs
6245bcb716975d52e0ec8d39400b66c2198cce342261758a5e9759d28b40c299  tests/CritterCards.Specs/TodaysSalesSpecs.cs
a3ccb26a4011ebc38532571b2b1140286be527de1fc4f89621314f175f0d3d27  docs/state.md
```

3. `git diff -U0 main...HEAD -- docs/state.md | grep '^[-+]|'` prints exactly these eight lines: the state page changed in the four rows of chapter 2's slices and See today's sales, and nowhere else.

```text
-| See today's sales | `TodaysSalesSpecs` | Handed off |
-| Stock sealed product | `StockSealedSpecs` | Handed off |
-| See sealed on the shelf | `SealedShelfSpecs` | Handed off |
-| Sell sealed product | `SellSealedSpecs` | Handed off |
+| See today's sales | `TodaysSalesSpecs` | Green |
+| Stock sealed product | `StockSealedSpecs` | Green |
+| See sealed on the shelf | `SealedShelfSpecs` | Green |
+| Sell sealed product | `SellSealedSpecs` | Green |
```

4. `dotnet build CritterCards.slnx` exits 0, and its last lines say `0 Warning(s)` and `0 Error(s)`.
5. `dotnet test --solution CritterCards.slnx` exits 0, and its summary says `total: 29`, `failed: 0`, `succeeded: 29` and `skipped: 0`.
6. `dotnet test --solution CritterCards.slnx --output Detailed | grep -E '^(passed|skipped) ' | sort` prints these 29 lines, the durations in parentheses after each aside. All twenty-nine pass: chapters 1 and 2 are built. A name shows twice where a spec of singles and a spec of sealed product share it.

```text
passed Adds_to_a_listing
passed Adds_to_a_sealed_listing
passed Counts_down_on_a_sale
passed Counts_down_on_a_sale
passed Counts_sealed_product_too
passed Counts_todays_sales_only
passed Drops_a_listing_at_zero
passed Drops_a_sealed_listing_at_zero
passed Keeps_a_listing_with_one_left
passed Keeps_a_sealed_listing_with_one_left
passed Lists_each_listing_under_its_game
passed Lists_each_sealed_listing_under_its_game
passed Opens_a_listing
passed Opens_a_sealed_listing
passed Refuses_a_count_under_one
passed Refuses_a_count_under_one
passed Refuses_a_game_the_shop_does_not_sell
passed Refuses_a_game_the_shop_does_not_sell
passed Refuses_a_listing_never_stocked
passed Refuses_a_price_of_zero_or_less
passed Refuses_a_price_of_zero_or_less
passed Refuses_a_restock_at_another_price
passed Refuses_a_restock_at_another_price
passed Refuses_a_sealed_listing_never_stocked
passed Refuses_when_none_are_left
passed Refuses_when_none_are_left
passed Sells_one_at_the_listings_price
passed Sells_one_at_the_listings_price
passed Shows_none_sold_on_a_quiet_day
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

- Why this pass: box 2's sixth good state on `docs/state.md`, sealed product's slices built, with their specs green. It is box 2's last good state; with it, box 2's deliverable is met.
- Decided before this pass, all in `docs/rulings.md` at the commit that adds this handoff: chapter 1's rulings, which sealed product follows where nothing else is said (a listing's id is a name-based UUID; a sale's time comes from a clock the handler is given; the shelf is kept by an inline projection; today's sales is kept by an async projection, counted by the shop's day in US Central; every slice's handoff gives its code word for word); the sealed product modelling rulings (a sealed listing is one game, set and kind, with a price and a count on hand, and no finish or condition; chapter 2's three slices and the change to today's sales; sealed product works as singles do, the sealed shelf is a view of its own, and no sale checks a release date; sealed product was declared in the modelling thread's pull request, and one handoff builds it); and the rulings that the pull request adding this handoff wrote in: a sealed listing's id, the sealed shelf's added spec, and today's sales' one total beside a count of each. That pull request also set the three sealed slices, and See today's sales for its change, to Handed off, so those four rows read Handed off when this pass starts.
- How the slices are built. `NameBasedId.For` holds the code that makes a name-based UUID, moved out of `Listing.IdFor` unchanged, so every listing's id stays as it was. `SealedListing` is to a sealed listing what `Listing` is to a listing: its game, kind and price, set by the `SealedStocked` that opened it, and how many are on hand. `SealedListing.IdFor` derives a sealed listing's id from its game, set and kind, in a namespace of its own. `StockSealedHandler` and `SellSealedHandler` are written as `StockSinglesHandler` and `SellSingleHandler` are, with the same refusals and the same clock. `SealedShelfProjection` is written as `ShelfProjection` is, kept inline, and `SealedShelf.ByGame` lists the sealed shelf under each game, in order of set, then kind. `TodaysSales` gains `Sealed`, the count of sealed product sold, between `Singles` and `Total`; `Total` is the sum of every sale, singles and sealed product together. `SalesByDayProjection` sends each `SealedSold` to the document of the shop's day it was sold on, as it does each `SingleSold`, and stays async. `TodaysSales.cs` stays where it is, in `Singles`, so that this pass moves no file.
- How the specs run. They use `SpecStore` as the built slices' specs do: one PostgreSQL container for the run, specs that touch it one at a time, and each starting from an empty store. The three sealed spec classes gain `[NotInParallel(SpecStore.NotInParallelKey)]` and empty the store before each spec, and lose `Lifecycle = Lifecycle.Acceptance`, so their specs are regression specs now: a failure fails the build. `Counts_sealed_product_too` loses its own `BobcatScenario(Lifecycle = Lifecycle.Acceptance)` for the same reason. Every spec keeps its Given, When and Then comments as they were declared, with the code for each step under its comment; where a declared step is "Given nothing", its code checks that the store holds no event. "Keeps a sealed listing with one left" sits between "Counts down on a sale" and "Drops a sealed listing at zero" and is written as they are. In "Counts sealed product too", each sealed sale appends a `SealedStocked` of one with its `SealedSold`, each on a sealed listing of its own, and yesterday's sealed sale is at 8:30 PM on 8 December at the shop, which is already 9 December in UTC, so the spec fails if sealed product is counted by the UTC day.
- The CI workflow does not change. GitHub's `ubuntu-latest` runners have Docker running, so Testcontainers starts PostgreSQL there as it does here.
- Why the mirror. Pulls from Docker Hub in the cloud environment were refused with `429 Too Many Requests` while box 1, pass 5 was drafted. With `--registry-mirror`, Docker pulls both images the run needs, `postgres:19.0` and the `testcontainers/ryuk` image Testcontainers starts beside it, through `mirror.gcr.io`, and falls back to Docker Hub if the mirror fails. If a run still fails because an image pull was refused, wait a minute and rerun that check's command, up to three runs in all. That is not a stop. Paste the last run into Verified, and say in a numbered deviation which pull was refused and how many runs it took. A refusal on the third run is a stop.
- Not in this pass: no Wolverine, no host, no HTTP endpoint, no new package reference, no pin moved, and no change to `Directory.Packages.props`, `global.json`, `CritterCards.slnx`, either `.csproj` or the CI workflow. `Games.cs`, `Refused.cs`, `Shop.cs`, `Kind.cs`, `Condition.cs`, `Finish.cs`, `StockSingles.cs`, `SellSingle.cs`, `ShelfListing.cs`, `SpecStore.cs`, `EventModel.cs`, `StockSinglesSpecs.cs`, `ShelfListingSpecs.cs` and `SellSingleSpecs.cs` are not touched. The ledger on the state page is not touched; the coordinator adds box 2's last session as Erik counts it. No change to `README.md`, `AGENTS.md`, `docs/charter.md`, `docs/constraints.md`, `docs/cut-list.md`, `docs/glossary.md`, `docs/rulings.md`, `docs/tooling-triggers.md` or `docs/handoffs/template.md`: the pull request that adds this handoff wrote this pass's rulings and terms. The open items on `docs/state.md` stay open. Opening a booster box, preorders and release dates stay parked on the cut list.
- Checked before the freeze, on 2026-12-10: in a scratch copy of the branch that adds this handoff, on SDK 11.0.100 with Docker 29.9.3 started as above, these exact files, placed with the command above, and the state-page commands run as above, gave every output above: the build had no warnings, and `dotnet test` reported 29 specs, all passing. Each of three changes made by hand, then undone, failed the run with exit 2, each failing one spec, so the specs can fail: `ShouldDelete` in `SealedShelfProjection` widened to `listing.OnHand <= 2` failed "Keeps a sealed listing with one left" and nothing else; `SalesByDayProjection` counting a `SealedSold` by its UTC day failed "Counts sealed product too"; and `StockSealedHandler` without its check on a restock's price failed "Refuses a restock at another price". `Listing.IdFor` gave the same ids before and after its code moved to `NameBasedId`, for the two listings chapter 1's shelf specs use, and the same id as Python's `uuid.uuid5` for one of them. The NuGet check gave the lines in check 7: every pin is the newest on NuGet. `postgres:19.0` is still the newest PostgreSQL tag on Docker Hub.
- From earlier reports, still true: the cloud environment's GitHub tool appends a "Generated by Claude Code" footer to every pull request body it writes, the platform puts a two-line attribution header on top of it, and the environment's git identity is `Claude <noreply@anthropic.com>`. The environment also names its own working branch, `claude/project-thread-…`; the pass uses the branch this handoff names. None of these is a deviation. Do not work around them. The look-over thread keeps the header and footer out of the squash commit, and the squash merge carries Erik's name. Two more are not deviations either. CI runs only on a pull request, so the pass may open its pull request with a placeholder body and then set the body to the report's Summary. A NuGet check line that differs from the handoff's only in a newest stable version that NuGet gained since the freeze is a finding: the report names it under Context, not as a numbered deviation. A `dotnet` command may also log that it could not reach Microsoft's telemetry hosts; the environment variables above turn that off, and if it shows anyway it is not a deviation. Typing the placement command once inside a shell function, with `X` and `FILE` as its two arguments, and running `sha256sum -c` against the hashes above before check 2, are both fine, and neither is a deviation. To show an exit code, capture it straight after the command, before anything else prints.

## Constraints

- Touch nothing this handoff does not name. No behaviour beyond the appendices, no change to chapter 1's specs beyond Appendix L, no package reference, no pin moved, no change to the CI workflow, no skill, no `.claude/` folder, and no change to `README.md`, `AGENTS.md`, `docs/charter.md`, `docs/constraints.md`, `docs/cut-list.md`, `docs/glossary.md`, `docs/rulings.md`, `docs/tooling-triggers.md` or `docs/handoffs/template.md`. The four state-page commands are run once each, as above, and the state page is changed in no other way.
- Use no skill.
- Do not edit this file. Do not merge. Commit messages and the pull request body carry no AI attribution.
- Every departure from this handoff, and every choice it left open, is one numbered deviation in the report.
- Stop clause: if a check cannot run at all (no SDK, no Docker), an image pull is still refused on a check's third run, a hash does not match after placing a file with the command above or running the state-page commands, or the build or the specs do not come out as checks 4 to 6 say, stop. Finish the report's Summary with what you found, push the branch and open the pull request, so the stop arrives as a report. A failing CI check is reported, not fixed. A NuGet check that differs from check 7 is a finding, not a stop.

---

## Appendix A — `src/CritterCards/NameBasedId.cs`

````csharp
using System.Security.Cryptography;
using System.Text;

namespace CritterCards;

/// <summary>
/// A name-based UUID, version 5 of RFC 9562: the same namespace and name always give the same id. Listings and
/// sealed listings are keyed by one, so a restock finds its listing with no lookup.
/// </summary>
public static class NameBasedId
{
    public static Guid For(Guid @namespace, string name)
    {
        var bytes = Encoding.UTF8.GetBytes(name);
        var input = new byte[16 + bytes.Length];
        @namespace.TryWriteBytes(input, bigEndian: true, out _);
        bytes.CopyTo(input, 16);

        var hash = SHA1.HashData(input);
        hash[6] = (byte)((hash[6] & 0x0F) | 0x50);
        hash[8] = (byte)((hash[8] & 0x3F) | 0x80);
        return new Guid(hash.AsSpan(0, 16), bigEndian: true);
    }
}
````

## Appendix B — `src/CritterCards/Singles/Listing.cs`

````csharp
namespace CritterCards.Singles;

/// <summary>
/// A listing as stocking and selling decide on it: its game and price, set by the SinglesStocked
/// that opened it, and how many are on hand. A restock adds its count, and a sale takes one off.
/// </summary>
public sealed record Listing(Guid Id, string Game, decimal Price, int OnHand)
{
    public static Listing Create(SinglesStocked stocked) =>
        new(stocked.ListingId, stocked.Game, stocked.Price, stocked.Count);

    public Listing Apply(SinglesStocked stocked) => this with { OnHand = OnHand + stocked.Count };

    public Listing Apply(SingleSold sold) => this with { OnHand = OnHand - 1 };

    /// <summary>
    /// A listing's id, derived from its game, card, set, finish and condition, so the same five
    /// always give the same id: a name-based UUID, version 5 of RFC 9562.
    /// </summary>
    public static Guid IdFor(string game, string card, string set, Finish finish, Condition condition) =>
        NameBasedId.For(Namespace, $"{game}\n{card}\n{set}\n{finish}\n{condition}");

    /// <summary>The namespace for listing ids. Fixed for good: changing it changes every listing's id.</summary>
    private static readonly Guid Namespace = new("6f1c2d8e-4b7a-4e0b-9c3d-2a5e8f1b7c40");
}
````

## Appendix C — `src/CritterCards/Sealed/SealedListing.cs`

````csharp
namespace CritterCards.Sealed;

/// <summary>
/// A sealed listing as stocking and selling decide on it: its game, kind and price, set by the SealedStocked
/// that opened it, and how many are on hand. A restock adds its count, and a sale takes one off.
/// </summary>
public sealed record SealedListing(Guid Id, string Game, Kind Kind, decimal Price, int OnHand)
{
    public static SealedListing Create(SealedStocked stocked) =>
        new(stocked.SealedListingId, stocked.Game, stocked.Kind, stocked.Price, stocked.Count);

    public SealedListing Apply(SealedStocked stocked) => this with { OnHand = OnHand + stocked.Count };

    public SealedListing Apply(SealedSold sold) => this with { OnHand = OnHand - 1 };

    /// <summary>
    /// A sealed listing's id, derived from its game, set and kind, so the same three always give the
    /// same id: a name-based UUID, version 5 of RFC 9562, in a namespace of its own.
    /// </summary>
    public static Guid IdFor(string game, string set, Kind kind) =>
        NameBasedId.For(Namespace, $"{game}\n{set}\n{kind}");

    /// <summary>The namespace for sealed listing ids. Fixed for good: changing it changes every sealed listing's id.</summary>
    private static readonly Guid Namespace = new("a236ae13-b38f-4ed9-a590-772e52662d6b");
}
````

## Appendix D — `src/CritterCards/Sealed/StockSealed.cs`

````csharp
using Marten;

namespace CritterCards.Sealed;

/// <summary>Slice 5: the clerk stocks sealed product, opening a sealed listing or adding to its count.</summary>
public sealed record StockSealed(
    string Game,
    string Set,
    Kind Kind,
    decimal Price,
    int Count);

public sealed record SealedStocked(
    Guid SealedListingId,
    string Game,
    string Set,
    Kind Kind,
    decimal Price,
    int Count);

public static class StockSealedHandler
{
    public static async Task Handle(
        StockSealed command, IDocumentSession session, CancellationToken cancellation = default)
    {
        if (!Games.All.Contains(command.Game))
            throw new Refused($"The shop does not sell {command.Game}.");
        if (command.Price <= 0m)
            throw new Refused("A price must be more than zero.");
        if (command.Count < 1)
            throw new Refused("A count must be at least one.");

        var sealedListingId = SealedListing.IdFor(command.Game, command.Set, command.Kind);
        var stream = await session.Events.FetchForWriting<SealedListing>(sealedListingId, cancellation);

        if (stream.Aggregate is { } listing && listing.Price != command.Price)
            throw new Refused($"This sealed listing is priced at {listing.Price}; a restock must be too.");

        var stocked = new SealedStocked(
            sealedListingId,
            command.Game,
            command.Set,
            command.Kind,
            command.Price,
            command.Count);

        stream.AppendOne(stocked);
        await session.SaveChangesAsync(cancellation);
    }
}
````

## Appendix E — `src/CritterCards/Sealed/SellSealed.cs`

````csharp
using Marten;

namespace CritterCards.Sealed;

/// <summary>Slice 7: the clerk sells one sealed product from a sealed listing, at the listing's price.</summary>
public sealed record SellSealed(Guid SealedListingId);

public sealed record SealedSold(
    Guid SealedListingId,
    string Game,
    Kind Kind,
    decimal Price,
    DateTimeOffset SoldAt);

public static class SellSealedHandler
{
    public static async Task Handle(
        SellSealed command, IDocumentSession session, TimeProvider clock, CancellationToken cancellation = default)
    {
        var stream = await session.Events.FetchForWriting<SealedListing>(command.SealedListingId, cancellation);

        if (stream.Aggregate is not { } listing)
            throw new Refused("That sealed listing was never stocked.");
        if (listing.OnHand < 1)
            throw new Refused("None are left on that sealed listing.");

        stream.AppendOne(new SealedSold(listing.Id, listing.Game, listing.Kind, listing.Price, clock.GetUtcNow()));
        await session.SaveChangesAsync(cancellation);
    }
}
````

## Appendix F — `src/CritterCards/Sealed/SealedShelfListing.cs`

````csharp
using Marten;
using Marten.Events.Aggregation;

namespace CritterCards.Sealed;

/// <summary>Slice 6: one sealed listing on the shelf with any left, built from SealedStocked and SealedSold.</summary>
public sealed record SealedShelfListing(
    Guid SealedListingId,
    string Game,
    string Set,
    Kind Kind,
    decimal Price,
    int OnHand);

/// <summary>
/// Keeps the sealed shelf: one SealedShelfListing for each sealed listing with any left, updated inline, in the
/// same save as the event that changes it. A restock adds its count, a sale takes one off, and the sale of the
/// last one takes the sealed listing off the shelf until it is restocked.
/// </summary>
public sealed class SealedShelfProjection : SingleStreamProjection<SealedShelfListing, Guid>
{
    public static SealedShelfListing Create(SealedStocked stocked) =>
        new(stocked.SealedListingId, stocked.Game, stocked.Set, stocked.Kind, stocked.Price, stocked.Count);

    public static SealedShelfListing Apply(SealedStocked stocked, SealedShelfListing listing) =>
        listing with { OnHand = listing.OnHand + stocked.Count };

    public static SealedShelfListing Apply(SealedSold sold, SealedShelfListing listing) =>
        listing with { OnHand = listing.OnHand - 1 };

    public static bool ShouldDelete(SealedSold sold, SealedShelfListing listing) => listing.OnHand <= 1;
}

/// <summary>Slice 6's view as a clerk asks for it.</summary>
public static class SealedShelf
{
    /// <summary>The sealed shelf: each sealed listing with any left, under its game, in order of set, then kind.</summary>
    public static async Task<ILookup<string, SealedShelfListing>> ByGame(
        IQuerySession session, CancellationToken cancellation = default)
    {
        var listings = await session.Query<SealedShelfListing>()
            .OrderBy(listing => listing.Game)
            .ThenBy(listing => listing.Set)
            .ThenBy(listing => listing.Kind)
            .ToListAsync(cancellation);

        return listings.ToLookup(listing => listing.Game);
    }
}
````

## Appendix G — `src/CritterCards/Singles/TodaysSales.cs`

````csharp
using System.Globalization;
using CritterCards.Sealed;
using Marten;
using Marten.Events.Projections;

namespace CritterCards.Singles;

/// <summary>
/// Slice 4: the count of singles and the count of sealed product sold on one of the shop's days, and their total,
/// built from SingleSold and SealedSold.
/// </summary>
public sealed record TodaysSales(
    DateOnly Day,
    int Singles,
    int Sealed,
    decimal Total)
{
    /// <summary>The document's id: its day, written as yyyy-MM-dd, since Marten cannot key a document by a DateOnly.</summary>
    public string Id => IdFor(Day);

    public static string IdFor(DateOnly day) => day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
}

/// <summary>
/// Keeps one TodaysSales for each of the shop's days, from the SingleSold of every listing and the SealedSold of
/// every sealed listing: a sale adds one item and its price to the day it was sold on, in the shop's time zone.
/// Marten's async daemon runs it after the save that appends the sale, so it can be a moment behind the till.
/// </summary>
public sealed class SalesByDayProjection : MultiStreamProjection<TodaysSales, string>
{
    public SalesByDayProjection()
    {
        Identity<SingleSold>(sold => TodaysSales.IdFor(Shop.DayOf(sold.SoldAt)));
        Identity<SealedSold>(sold => TodaysSales.IdFor(Shop.DayOf(sold.SoldAt)));
    }

    public static TodaysSales Create(SingleSold sold) => new(Shop.DayOf(sold.SoldAt), 1, 0, sold.Price);

    public static TodaysSales Create(SealedSold sold) => new(Shop.DayOf(sold.SoldAt), 0, 1, sold.Price);

    public static TodaysSales Apply(SingleSold sold, TodaysSales sales) =>
        sales with { Singles = sales.Singles + 1, Total = sales.Total + sold.Price };

    public static TodaysSales Apply(SealedSold sold, TodaysSales sales) =>
        sales with { Sealed = sales.Sealed + 1, Total = sales.Total + sold.Price };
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
            ?? new TodaysSales(today, 0, 0, 0m);
    }
}
````

## Appendix H — `src/CritterCards/EventStore.cs`

````csharp
using CritterCards.Sealed;
using CritterCards.Singles;
using JasperFx.Events.Projections;
using Marten;

namespace CritterCards;

/// <summary>
/// How the shop's event store is set up: Marten on PostgreSQL, in its own schema. The shelf and the sealed shelf
/// are kept by inline projections, so each is up to date as soon as a save returns. The sales of each day are kept
/// by an async projection, which Marten's async daemon runs after the save.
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
            options.Schema.For<SealedShelfListing>().Identity(listing => listing.SealedListingId);
            options.Projections.Add<SealedShelfProjection>(ProjectionLifecycle.Inline);
            options.Projections.Add<SalesByDayProjection>(ProjectionLifecycle.Async);
        });
}
````

## Appendix I — `tests/CritterCards.Specs/StockSealedSpecs.cs`

````csharp
using Bobcat;
using Bobcat.TUnit;
using CritterCards.Sealed;

namespace CritterCards.Specs;

[BobcatFeature("Stock sealed product"), BobcatScenario]
[BobcatSlice(SliceType = typeof(StockSealed), Chapter = "Sealed product")]
[NotInParallel(SpecStore.NotInParallelKey)]
public class StockSealedSpecs
{
    private static readonly Guid WildwoodBox = SealedListing.IdFor(Games.Thicket, "Wildwood", Kind.BoosterBox);

    private static StockSealed Stock(string game, decimal price, int count) =>
        new(game, "Wildwood", Kind.BoosterBox, price, count);

    private static SealedStocked Stocked(decimal price, int count) =>
        new(WildwoodBox, Games.Thicket, "Wildwood", Kind.BoosterBox, price, count);

    private static async Task Handle(StockSealed command)
    {
        await using var session = SpecStore.Store.LightweightSession();
        await StockSealedHandler.Handle(command, session);
    }

    private static async Task<int> OnHand(Guid sealedListingId)
    {
        await using var session = SpecStore.Store.QuerySession();
        var listing = await session.Events.AggregateStreamAsync<SealedListing>(sealedListingId);
        return listing!.OnHand;
    }

    [Before(Test)]
    public Task EmptyTheStore() => SpecStore.Empty();

    [Test]
    public async Task Opens_a_sealed_listing()
    {
        // Given nothing
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(0);

        // When StockSealed: Thicket, set Wildwood, booster box, $110.00, count 2
        await Handle(Stock(Games.Thicket, 110.00m, 2));

        // Then SealedStocked for that sealed listing: Thicket, set Wildwood, booster box, $110.00, count 2
        await Assert.That(await SpecStore.EventsOf(WildwoodBox)).IsEquivalentTo(new object[] { Stocked(110.00m, 2) });

        // And that sealed listing has 2 on hand
        await Assert.That(await OnHand(WildwoodBox)).IsEqualTo(2);
    }

    [Test]
    public async Task Adds_to_a_sealed_listing()
    {
        // Given SealedStocked: Thicket, set Wildwood, booster box, $110.00, count 2
        await SpecStore.Given(WildwoodBox, Stocked(110.00m, 2));

        // When StockSealed: Thicket, set Wildwood, booster box, $110.00, count 1
        await Handle(Stock(Games.Thicket, 110.00m, 1));

        // Then SealedStocked for the same sealed listing, count 1
        await Assert.That(await SpecStore.EventsOf(WildwoodBox)).IsEquivalentTo(new object[] { Stocked(110.00m, 2), Stocked(110.00m, 1) });

        // And that sealed listing has 3 on hand
        await Assert.That(await OnHand(WildwoodBox)).IsEqualTo(3);
    }

    [Test]
    public async Task Refuses_a_price_of_zero_or_less()
    {
        // Given nothing
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(0);

        // When StockSealed: Thicket, set Wildwood, booster box, $0.00, count 2
        var stock = Handle(Stock(Games.Thicket, 0.00m, 2));

        // Then the command is refused and no event is appended
        await Assert.That(async () => await stock).Throws<Refused>();
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(0);
    }

    [Test]
    public async Task Refuses_a_count_under_one()
    {
        // Given nothing
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(0);

        // When StockSealed: Thicket, set Wildwood, booster box, $110.00, count 0
        var stock = Handle(Stock(Games.Thicket, 110.00m, 0));

        // Then the command is refused and no event is appended
        await Assert.That(async () => await stock).Throws<Refused>();
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(0);
    }

    [Test]
    public async Task Refuses_a_game_the_shop_does_not_sell()
    {
        // Given nothing
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(0);
        await Assert.That(Games.All).DoesNotContain("Driftmoor");

        // When StockSealed: a game the shop does not sell, set Wildwood, booster box, $110.00, count 2
        var stock = Handle(Stock("Driftmoor", 110.00m, 2));

        // Then the command is refused and no event is appended
        await Assert.That(async () => await stock).Throws<Refused>();
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(0);
    }

    [Test]
    public async Task Refuses_a_restock_at_another_price()
    {
        // Given SealedStocked: Thicket, set Wildwood, booster box, $110.00, count 2
        await SpecStore.Given(WildwoodBox, Stocked(110.00m, 2));

        // When StockSealed: Thicket, set Wildwood, booster box, $120.00, count 1
        var restock = Handle(Stock(Games.Thicket, 120.00m, 1));

        // Then the command is refused and no event is appended
        await Assert.That(async () => await restock).Throws<Refused>();
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(1);
    }
}
````

## Appendix J — `tests/CritterCards.Specs/SealedShelfSpecs.cs`

````csharp
using Bobcat;
using Bobcat.TUnit;
using CritterCards.Sealed;

namespace CritterCards.Specs;

[BobcatFeature("See sealed on the shelf"), BobcatScenario]
[BobcatSlice(SliceType = typeof(SealedShelfListing), Chapter = "Sealed product")]
[NotInParallel(SpecStore.NotInParallelKey)]
public class SealedShelfSpecs
{
    private static readonly Guid WildwoodBox = SealedListing.IdFor(Games.Thicket, "Wildwood", Kind.BoosterBox);

    private static readonly Guid WildwoodPack = SealedListing.IdFor(Games.Thicket, "Wildwood", Kind.BoosterPack);

    private static readonly Guid AshfallDeck = SealedListing.IdFor(Games.Emberhowl, "Ashfall", Kind.StarterDeck);

    private static readonly DateTimeOffset Now = new(2026, 12, 10, 15, 30, 0, TimeSpan.Zero);

    private static SealedStocked WildwoodPackStocked(int count) =>
        new(WildwoodPack, Games.Thicket, "Wildwood", Kind.BoosterPack, 4.50m, count);

    private static SealedShelfListing WildwoodPackOnTheShelf(int onHand) =>
        new(WildwoodPack, Games.Thicket, "Wildwood", Kind.BoosterPack, 4.50m, onHand);

    private static SealedSold WildwoodPackSold() => new(WildwoodPack, Games.Thicket, Kind.BoosterPack, 4.50m, Now);

    private static async Task<ILookup<string, SealedShelfListing>> TheSealedShelf()
    {
        await using var session = SpecStore.Store.QuerySession();
        return await SealedShelf.ByGame(session);
    }

    [Before(Test)]
    public Task EmptyTheStore() => SpecStore.Empty();

    [Test]
    public async Task Lists_each_sealed_listing_under_its_game()
    {
        // Given SealedStocked: Thicket, set Wildwood, booster box, $110.00, count 2
        await SpecStore.Given(WildwoodBox, new SealedStocked(WildwoodBox, Games.Thicket, "Wildwood", Kind.BoosterBox, 110.00m, 2));

        // And SealedStocked: Emberhowl, set Ashfall, starter deck, $15.00, count 4
        await SpecStore.Given(AshfallDeck, new SealedStocked(AshfallDeck, Games.Emberhowl, "Ashfall", Kind.StarterDeck, 15.00m, 4));

        // Then the sealed shelf shows the Wildwood booster box under Thicket with 2 on hand
        var shelf = await TheSealedShelf();
        await Assert.That(shelf[Games.Thicket]).IsEquivalentTo(new[]
        {
            new SealedShelfListing(WildwoodBox, Games.Thicket, "Wildwood", Kind.BoosterBox, 110.00m, 2)
        });

        // And the sealed shelf shows the Ashfall starter deck under Emberhowl with 4 on hand
        await Assert.That(shelf[Games.Emberhowl]).IsEquivalentTo(new[]
        {
            new SealedShelfListing(AshfallDeck, Games.Emberhowl, "Ashfall", Kind.StarterDeck, 15.00m, 4)
        });
    }

    [Test]
    public async Task Counts_down_on_a_sale()
    {
        // Given SealedStocked: Thicket, set Wildwood, booster pack, $4.50, count 3
        // And SealedSold for that sealed listing
        await SpecStore.Given(WildwoodPack, WildwoodPackStocked(3), WildwoodPackSold());

        // Then the sealed shelf shows the Wildwood booster pack with 2 on hand
        var shelf = await TheSealedShelf();
        await Assert.That(shelf[Games.Thicket]).IsEquivalentTo(new[] { WildwoodPackOnTheShelf(2) });
    }

    [Test]
    public async Task Keeps_a_sealed_listing_with_one_left()
    {
        // Given SealedStocked: Thicket, set Wildwood, booster pack, $4.50, count 2
        // And SealedSold for that sealed listing
        await SpecStore.Given(WildwoodPack, WildwoodPackStocked(2), WildwoodPackSold());

        // Then the sealed shelf shows the Wildwood booster pack with 1 on hand
        var shelf = await TheSealedShelf();
        await Assert.That(shelf[Games.Thicket]).IsEquivalentTo(new[] { WildwoodPackOnTheShelf(1) });
    }

    [Test]
    public async Task Drops_a_sealed_listing_at_zero()
    {
        // Given SealedStocked: Thicket, set Wildwood, booster pack, $4.50, count 1
        // And SealedSold for that sealed listing
        await SpecStore.Given(WildwoodPack, WildwoodPackStocked(1), WildwoodPackSold());

        // Then the sealed shelf does not show the Wildwood booster pack
        var shelf = await TheSealedShelf();
        await Assert.That(shelf[Games.Thicket]).IsEmpty();
    }
}
````

## Appendix K — `tests/CritterCards.Specs/SellSealedSpecs.cs`

````csharp
using Bobcat;
using Bobcat.TUnit;
using CritterCards.Sealed;

namespace CritterCards.Specs;

[BobcatFeature("Sell sealed product"), BobcatScenario]
[BobcatSlice(SliceType = typeof(SellSealed), Chapter = "Sealed product")]
[NotInParallel(SpecStore.NotInParallelKey)]
public class SellSealedSpecs
{
    private static readonly Guid WildwoodPack = SealedListing.IdFor(Games.Thicket, "Wildwood", Kind.BoosterPack);

    private static readonly DateTimeOffset Now = new(2026, 12, 10, 15, 30, 0, TimeSpan.Zero);

    private static SealedStocked Stocked(int count) =>
        new(WildwoodPack, Games.Thicket, "Wildwood", Kind.BoosterPack, 4.50m, count);

    private static async Task Handle(SellSealed command)
    {
        await using var session = SpecStore.Store.LightweightSession();
        await SellSealedHandler.Handle(command, session, new FixedClock(Now));
    }

    /// <summary>A clock stopped at one time, so a spec can say when a sale happened.</summary>
    private sealed class FixedClock(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }

    [Before(Test)]
    public Task EmptyTheStore() => SpecStore.Empty();

    [Test]
    public async Task Sells_one_at_the_listings_price()
    {
        // Given SealedStocked: Thicket, set Wildwood, booster pack, $4.50, count 3
        await SpecStore.Given(WildwoodPack, Stocked(3));

        // When SellSealed for that sealed listing
        await Handle(new SellSealed(WildwoodPack));

        // Then SealedSold for that sealed listing, game Thicket, booster pack, at $4.50
        await Assert.That(await SpecStore.EventsOf(WildwoodPack)).IsEquivalentTo(
            new object[] { Stocked(3), new SealedSold(WildwoodPack, Games.Thicket, Kind.BoosterPack, 4.50m, Now) });
    }

    [Test]
    public async Task Refuses_when_none_are_left()
    {
        // Given SealedStocked: Thicket, set Wildwood, booster pack, $4.50, count 1
        // And SealedSold for that sealed listing
        await SpecStore.Given(WildwoodPack, Stocked(1), new SealedSold(WildwoodPack, Games.Thicket, Kind.BoosterPack, 4.50m, Now));

        // When SellSealed for that sealed listing
        var sale = Handle(new SellSealed(WildwoodPack));

        // Then the command is refused and no event is appended
        await Assert.That(async () => await sale).Throws<Refused>();
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(2);
    }

    [Test]
    public async Task Refuses_a_sealed_listing_never_stocked()
    {
        // Given no sealed listing was ever stocked
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(0);

        // When SellSealed for a sealed listing id nothing has used
        var sale = Handle(new SellSealed(Guid.NewGuid()));

        // Then the command is refused and no event is appended
        await Assert.That(async () => await sale).Throws<Refused>();
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(0);
    }
}
````

## Appendix L — `tests/CritterCards.Specs/TodaysSalesSpecs.cs`

````csharp
using Bobcat;
using Bobcat.TUnit;
using CritterCards.Sealed;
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

    /// <summary>One sealed product stocked and sold. A sale needs a sealed listing stocked first, so both are appended.</summary>
    private static async Task SoldSealed(string game, string set, Kind kind, decimal price, DateTimeOffset soldAt)
    {
        var sealedListing = SealedListing.IdFor(game, set, kind);
        await SpecStore.Given(sealedListing,
            new SealedStocked(sealedListing, game, set, kind, price, 1),
            new SealedSold(sealedListing, game, kind, price, soldAt));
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
        await Assert.That(await TheSales()).IsEqualTo(new TodaysSales(new DateOnly(2026, 12, 9), 2, 0, 6.50m));
    }

    [Test]
    public async Task Shows_none_sold_on_a_quiet_day()
    {
        // Given SingleSold at $3.00 yesterday only
        await Sold(Games.Thicket, "Fernback Toad", "Wildwood", 3.00m, YesterdayEvening);

        // Then today's sales show 0 singles and a total of $0.00
        await Assert.That(await TheSales()).IsEqualTo(new TodaysSales(new DateOnly(2026, 12, 9), 0, 0, 0m));
    }

    [Test]
    public async Task Counts_sealed_product_too()
    {
        // Given SingleSold at $2.50 today
        await Sold(Games.Thicket, "Mossback Badger", "Wildwood", 2.50m, ThisMorning);

        // And SealedSold at $110.00 today
        await SoldSealed(Games.Thicket, "Wildwood", Kind.BoosterBox, 110.00m, ThisAfternoon);

        // And SealedSold at $4.50 yesterday
        await SoldSealed(Games.Emberhowl, "Ashfall", Kind.BoosterPack, 4.50m, YesterdayEvening);

        // Then today's sales show 1 single, 1 sealed product and a total of $112.50
        await Assert.That(await TheSales()).IsEqualTo(new TodaysSales(new DateOnly(2026, 12, 9), 1, 1, 112.50m));
    }
}
````

---

## Report skeleton

The pass writes `docs/handoffs/box-2-pass-5-report.md` in this form. Plan and Projected spend are committed before the work starts; the rest is written after it.

````markdown
# Box 2 · pass 5 — report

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
