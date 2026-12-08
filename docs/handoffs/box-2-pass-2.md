# Box 2 · pass 2 — sell a single, green

*Drafted 2026-12-08 after the Sell a single cards, and frozen when it merges to `main` on Erik's yes. Not edited after that; a revised handoff is a new file. Branch: `box-2/pass-2-sell-a-single`. Base: `main` at the commit that adds this file. What `AGENTS.md` and `docs/rulings.md` say stands; this handoff names only how its pass differs.*

## Task

Build slice 3, sell a single, so that its three specs pass on Marten and PostgreSQL, with PostgreSQL started in Docker by Testcontainers, while stock singles' six specs stay green and the four specs of the other two slices stay pending. Then write the pass's rulings and terms into the repo and move the slice to Green on the state page with the state-page rewrite. This pass is mechanical: every file it writes is given below, word for word, and every check below was run on these exact files before the freeze.

**First:** commit `docs/handoffs/box-2-pass-2-report.md` holding only `## Plan` and `## Projected spend` (the seven currencies the glossary's "Spend" names). Box 1, pass 5, which built a slice the same way, took about 15 minutes against 30 to 45 projected; project from that.

**Then start Docker.** The specs need a running Docker engine: Testcontainers starts PostgreSQL in it. In the cloud environment Docker is installed but its engine is not running, and pulls from Docker Hub are rate-limited. Start the engine with Google's mirror of Docker Hub, `mirror.gcr.io`, in front of Docker Hub, and wait for it to answer. Run these at the prompt; they change the environment, not the repo:

```sh
nohup dockerd --registry-mirror=https://mirror.gcr.io > /tmp/dockerd.log 2>&1 &
for i in $(seq 1 30); do docker info > /dev/null 2>&1 && break; sleep 2; done
docker info --format '{{.ServerVersion}} {{.RegistryConfig.Mirrors}}'
```

The last command prints a version number and `[https://mirror.gcr.io/]`. If it prints an error instead, Docker cannot run: that is the stop clause's "no Docker", and the report gives the last lines of `/tmp/dockerd.log`. If Docker was already running with that mirror, that is not a deviation.

**Then place the files.** Each appendix holds one file's full text, between a line of four backticks with a language tag and the next line of four backticks. Place each with the command below, run at the repo root as a shell command at the prompt, with `X` the appendix letter and `FILE` the file's path. This pass writes no script file, adds no project or package, and runs no `dotnet new`, `dotnet add` or `dotnet sln` command.

```sh
awk -v h="## Appendix X " 'index($0,h)==1{f=1;next} f&&/^````/{if(o)exit;o=1;next} f&&o{print}' docs/handoffs/box-2-pass-2.md > FILE
```

| Appendix | File | Change |
|---|---|---|
| A | `src/CritterCards/Singles/Listing.cs` | The listing gains its game and its count on hand |
| B | `src/CritterCards/Singles/SellSingle.cs` | Gains its handler |
| C | `tests/CritterCards.Specs/SellSingleSpecs.cs` | The 3 specs written; now regression specs |
| D | `docs/rulings.md` | Four entries appended |
| E | `docs/glossary.md` | Three terms added: Clock, On hand, Version check |

**Then move the slice to Green.** Run the state-page rewrite at the repo root. It changes one row of `docs/state.md`, the Sell a single row, from Handed off to Green, and prints the slice stages table. The state page has no appendix: the script writes it, and check 2's hash says whether it wrote what the freeze expects.

```sh
DOTNET_NOLOGO=1 DOTNET_CLI_TELEMETRY_OPTOUT=1 dotnet run scripts/state-page.cs -- stage "Sell a single" Green
```

Commit the six files in one or more commits, staging by path.

**Done when.** Checks that are commands go into the report's Verified, each as the command and its full output, as the charter's Oracle requires. The rest are for the look-over to judge. Run every `dotnet` command with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set, so its output holds no first-run banner. Where a check names an exit code, show it as `$ echo $?` and its output, run in the same shell straight after the command. Checks 1 to 6 are commands, run at the repo root after the files are committed; checks 7 to 9 are for the look-over.

1. `git diff --name-only main...HEAD` prints exactly these 7 paths, and nothing else: `docs/glossary.md`, `docs/handoffs/box-2-pass-2-report.md`, `docs/rulings.md`, `docs/state.md`, `src/CritterCards/Singles/Listing.cs`, `src/CritterCards/Singles/SellSingle.cs`, `tests/CritterCards.Specs/SellSingleSpecs.cs`.
2. `sha256sum src/CritterCards/Singles/Listing.cs src/CritterCards/Singles/SellSingle.cs tests/CritterCards.Specs/SellSingleSpecs.cs docs/rulings.md docs/glossary.md docs/state.md` prints exactly the hashes below. A mismatch means the file is not its appendix, or the state page is not what the script writes; it is a stop, not a fix by hand.

```text
871bc3504641c29730b52d6eeff41e756c5d5a5d160529f14b03bb2cf2a01e45  src/CritterCards/Singles/Listing.cs
7188c5299c7d782948f9ee94ac16f8e2b152e41895d1611b4e6e3905d209b219  src/CritterCards/Singles/SellSingle.cs
5a4f8e1536257399ff0cce13803ed6861bd2e7379d9303ecc10341c6562ede16  tests/CritterCards.Specs/SellSingleSpecs.cs
dc0a22f9c45257da153a1894b9b6a351857760fa28b7e7d7624cc7ff40b7093c  docs/rulings.md
286e31978812042673108340a9464fac7ed6ae04f1b0a7c0542cb605c84f18e5  docs/glossary.md
fb197e4900134725ddcf0efeac79b58254867749c3d2aa877d752f4ecc40cca5  docs/state.md
```

3. `git diff -U0 main...HEAD -- docs/state.md | grep '^[-+]|'` prints exactly these two lines: the state page changed in the Sell a single row and nowhere else.

```text
-| Sell a single | `SellSingleSpecs` | Handed off |
+| Sell a single | `SellSingleSpecs` | Green |
```

4. `dotnet build CritterCards.slnx` exits 0, and its last lines say `0 Warning(s)` and `0 Error(s)`.
5. `dotnet test --solution CritterCards.slnx` exits 0, and its summary says `total: 13`, `failed: 0`, `succeeded: 9` and `skipped: 4`. Each of the four skipped is reported as `acceptance spec, not yet passing`, which is what a pending spec is.
6. `dotnet test --solution CritterCards.slnx --output Detailed | grep -E '^(passed|skipped) ' | sort` prints these 13 lines, the durations in parentheses after each `passed` line aside. The nine that pass are the stock singles and sell a single specs.

```text
passed Adds_to_a_listing
passed Opens_a_listing
passed Refuses_a_count_under_one
passed Refuses_a_game_the_shop_does_not_sell
passed Refuses_a_listing_never_stocked
passed Refuses_a_price_of_zero_or_less
passed Refuses_a_restock_at_another_price
passed Refuses_when_none_are_left
passed Sells_one_at_the_listings_price
skipped Counts_down_on_a_sale
skipped Counts_todays_sales_only
skipped Drops_a_listing_at_zero
skipped Lists_each_listing_under_its_game
```

7. The CI workflow ran on the pull request, and its check passed. The report names the run.
8. The report is complete. After `## Projected spend` come this handoff's four headings (Task, Role, Context, Constraints) with what was done under each, then `## Summary` with exactly `### Verified`, `### Deviations` and `### Spent against projected`. Verified holds every check that is a command, each as its command and output. Formatting this handoff does not specify (blank lines, commit messages, the pull request's title) is not a deviation.
9. A pull request is open from the branch to `main`. Its body is the report's Summary.

## Role

You are placing code and records for an owner who ruled every choice in them on cards, and whose yes on this handoff's pull request froze this code. Every word is given. Place it, check it, and report anything that did not go as written. Do not reword, reorder or improve anything in the appendices, and do not write behaviour beyond them: the specs of the other two slices stay pending, and no other record gains a method. If a line looks wrong, place it as written and say so in a numbered deviation.

## Context

- Why this pass: box 2's second good state on `docs/state.md`, Sell a single built, with its specs green.
- Decided before this pass: the modelling rulings in `docs/rulings.md` (a counter sale holds one single, sold at its listing's price; selling takes one off the count, and selling with none left is refused); the pass 5 rulings (a listing's id is derived from its five fields; stock singles runs on Marten alone, and Wolverine comes in with the first slice that needs it; the specs run against `postgres:19.0` in a container that Testcontainers starts); and the Sell a single cards, which Appendix D writes into `docs/rulings.md`: a sale's time comes from a clock the handler is given, and this handoff gives its code word for word. Appendix D also proposes two entries, ruled by this handoff's freeze: two sales of a listing's last copy at the same moment are settled by the event store's version check, with no spec in chapter 1; and the pull request that freezes a slice's handoff sets the slice to Handed off, and its pass sets it to Green, each with `scripts/state-page.cs`. The pull request that adds this handoff set Sell a single to Handed off, so that row reads Handed off when this pass starts.
- How the slice is built. `SellSingleHandler.Handle` takes a `SellSingle` command, a Marten session and a clock, a `TimeProvider`. It fetches the listing's stream for writing. It refuses a listing that was never stocked, and a listing with none on hand, by throwing `Refused`. Otherwise it appends one `SingleSold`, with the listing's id, game and price and the clock's time, and saves. `Listing` gains the listing's game, which `SingleSold` carries, and its count on hand: a `SinglesStocked` adds its count, and a `SingleSold` takes one off. Stock singles' handler fetches the same `Listing`, so its six specs, now regression specs, check that the change keeps stocking as it was. Nothing is recorded when a command is refused. The records `SellSingle` and `SingleSold` keep the shapes they were declared with.
- Sell a single runs on Marten alone, as stock singles does: it needs nothing Wolverine brings, so Wolverine still waits for the first slice that needs it.
- How the specs run. They use `SpecStore` as the stock singles specs do: one PostgreSQL container for the run, specs that touch it one at a time, and each starting from an empty store. Each spec keeps its Given, When and Then comments as they were declared, with the code for each step under its comment. A spec hands the handler a clock stopped at 15:30 UTC on 8 December 2026, written inside the spec class, so `SingleSold`'s time is checked exactly; it needs no package. The never-stocked spec sells from a fresh `Guid.NewGuid()`, an id nothing has used. The class loses `Lifecycle = Lifecycle.Acceptance`, so its specs are regression specs now: a failure fails the build. The other two spec classes are not touched, so their specs stay acceptance specs, skipped while they throw.
- The version check. `FetchForWriting` remembers the stream's version when it reads it, and the save fails if another save reached the stream in between, so two clerks selling the last copy at once cannot both record a sale. The second save throws Marten's own exception, not `Refused`. No spec covers this; the ruling in Appendix D says so.
- The CI workflow does not change. GitHub's `ubuntu-latest` runners have Docker running, so Testcontainers starts PostgreSQL there as it does here.
- Why the mirror. Pulls from Docker Hub in the cloud environment were refused with `429 Too Many Requests` while box 1, pass 5 was drafted. With `--registry-mirror`, Docker pulls both images the run needs, `postgres:19.0` and the `testcontainers/ryuk` image Testcontainers starts beside it, through `mirror.gcr.io`, and falls back to Docker Hub if the mirror fails. If a run still fails because an image pull was refused, wait a minute and rerun that check's command, up to three runs in all. That is not a stop. Paste the last run into Verified, and say in a numbered deviation which pull was refused and how many runs it took. A refusal on the third run is a stop.
- Not in this pass: no Wolverine, no host, no HTTP endpoint, no projection, no pin or package reference, and no change to `global.json`, `CritterCards.slnx`, `Directory.Packages.props`, either `.csproj` or the CI workflow. `SpecStore.cs` and `StockSinglesSpecs.cs` are not touched. See the shelf and See today's sales stay Declared; `ShelfListing` and `TodaysSales` are not touched. The ledger on the state page is not touched; the coordinator adds box 2's sessions as Erik counts them. No change to `README.md`, `AGENTS.md`, `docs/charter.md`, `docs/constraints.md`, `docs/cut-list.md`, `docs/tooling-triggers.md` or `docs/handoffs/template.md`. The open items on `docs/state.md` stay open.
- Checked before the freeze, on 2026-12-08: in a scratch copy of the branch that adds this handoff, on SDK 11.0.100 with Docker 29.9.3 started as above, these exact files, placed with the command above, and the state-page rewrite run as above, gave every output above: the build had no warnings, and `dotnet test` reported 13 specs, the nine of stock singles and sell a single passing and the other four skipped as acceptance specs not yet passing. With the none-left check loosened by hand, `Refuses_when_none_are_left` failed and the run exited 2, so the specs can fail. A throwaway spec, not in this handoff, had two sessions fetch a listing with one on hand and each append a sale: the first save went through, the second threw `JasperFx.Events.EventStreamUnexpectedMaxEventIdException`, and the stream held two events. `dotnet run scripts/nuget-check.cs` printed the same pins as at box 2, pass 1's freeze: CritterWatch is still 2.0.0-alpha.1, so no Critter Stack pin moves, and Testcontainers.PostgreSql 4.17.0 is still the newest. `postgres:19.0` is still the newest PostgreSQL tag on Docker Hub.
- From earlier reports, still true: the cloud environment's GitHub tool appends a "Generated by Claude Code" footer to every pull request body it writes, the platform puts a two-line attribution header on top of it, and the environment's git identity is `Claude <noreply@anthropic.com>`. The environment also names its own working branch, `claude/project-thread-…`; the pass uses the branch this handoff names. None of these is a deviation. Do not work around them. The look-over thread keeps the header and footer out of the squash commit, and the squash merge carries Erik's name. A `dotnet` command may also log that it could not reach Microsoft's telemetry hosts; the environment variables above turn that off, and if it shows anyway it is not a deviation. Typing the placement command once inside a shell function, with `X` and `FILE` as its two arguments, and running `sha256sum -c` against the hashes above before check 2, are both fine, and neither is a deviation. To show an exit code, capture it straight after the command, before anything else prints.

## Constraints

- Touch nothing this handoff does not name. No behaviour beyond the appendices, no change to the specs of the other slices, no package reference or pin, no change to the CI workflow, no skill, no `.claude/` folder, and no change to `README.md`, `AGENTS.md`, `docs/charter.md`, `docs/constraints.md`, `docs/cut-list.md`, `docs/tooling-triggers.md` or `docs/handoffs/template.md`. The state-page rewrite is run once, as above, and on no other row.
- Use no skill.
- Do not edit this file. Do not merge. Commit messages and the pull request body carry no AI attribution.
- Every departure from this handoff, and every choice it left open, is one numbered deviation in the report.
- Stop clause: if a check cannot run at all (no SDK, no Docker), an image pull is still refused on a check's third run, a hash does not match after placing a file with the command above or running the state-page rewrite, or the build or the specs do not come out as checks 4 to 6 say, stop. Finish the report's Summary with what you found, push the branch and open the pull request, so the stop arrives as a report. A failing CI check is reported, not fixed.

---

## Appendix A — `src/CritterCards/Singles/Listing.cs`

````csharp
using System.Security.Cryptography;
using System.Text;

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

## Appendix B — `src/CritterCards/Singles/SellSingle.cs`

````csharp
using Marten;

namespace CritterCards.Singles;

/// <summary>Slice 3: the clerk sells one copy from a listing, at the listing's price.</summary>
public sealed record SellSingle(Guid ListingId);

public sealed record SingleSold(
    Guid ListingId,
    string Game,
    decimal Price,
    DateTimeOffset SoldAt);

public static class SellSingleHandler
{
    public static async Task Handle(
        SellSingle command, IDocumentSession session, TimeProvider clock, CancellationToken cancellation = default)
    {
        var stream = await session.Events.FetchForWriting<Listing>(command.ListingId, cancellation);

        if (stream.Aggregate is not { } listing)
            throw new Refused("That listing was never stocked.");
        if (listing.OnHand < 1)
            throw new Refused("None are left on that listing.");

        stream.AppendOne(new SingleSold(listing.Id, listing.Game, listing.Price, clock.GetUtcNow()));
        await session.SaveChangesAsync(cancellation);
    }
}
````

## Appendix C — `tests/CritterCards.Specs/SellSingleSpecs.cs`

````csharp
using Bobcat;
using Bobcat.TUnit;
using CritterCards.Singles;

namespace CritterCards.Specs;

[BobcatFeature("Sell a single"), BobcatScenario]
[BobcatSlice(SliceType = typeof(SellSingle), Chapter = "Shelf to counter sale")]
[NotInParallel(SpecStore.NotInParallelKey)]
public class SellSingleSpecs
{
    private static readonly Guid MossbackBadger = Listing.IdFor(
        Games.Thicket, "Mossback Badger", "Wildwood", Finish.NonFoil, Condition.NearMint);

    private static readonly DateTimeOffset Now = new(2026, 12, 8, 15, 30, 0, TimeSpan.Zero);

    private static SinglesStocked Stocked(decimal price, int count) =>
        new(MossbackBadger, Games.Thicket, "Mossback Badger", "Wildwood", Finish.NonFoil, Condition.NearMint, price, count);

    private static async Task Handle(SellSingle command)
    {
        await using var session = SpecStore.Store.LightweightSession();
        await SellSingleHandler.Handle(command, session, new FixedClock(Now));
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
        // Given SinglesStocked: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 3
        await SpecStore.Given(MossbackBadger, Stocked(2.50m, 3));

        // When SellSingle for that listing
        await Handle(new SellSingle(MossbackBadger));

        // Then SingleSold for that listing, game Thicket, at $2.50
        await Assert.That(await SpecStore.EventsOf(MossbackBadger)).IsEquivalentTo(
            new object[] { Stocked(2.50m, 3), new SingleSold(MossbackBadger, Games.Thicket, 2.50m, Now) });
    }

    [Test]
    public async Task Refuses_when_none_are_left()
    {
        // Given SinglesStocked: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 1
        // And SingleSold for that listing
        await SpecStore.Given(MossbackBadger, Stocked(2.50m, 1), new SingleSold(MossbackBadger, Games.Thicket, 2.50m, Now));

        // When SellSingle for that listing
        var sale = Handle(new SellSingle(MossbackBadger));

        // Then the command is refused and no event is appended
        await Assert.That(async () => await sale).Throws<Refused>();
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(2);
    }

    [Test]
    public async Task Refuses_a_listing_never_stocked()
    {
        // Given no listing was ever stocked
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(0);

        // When SellSingle for a listing id nothing has used
        var sale = Handle(new SellSingle(Guid.NewGuid()));

        // Then the command is refused and no event is appended
        await Assert.That(async () => await sale).Throws<Refused>();
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(0);
    }
}
````

## Appendix D — `docs/rulings.md`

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
- Box 1 closes, with its deliverable and all five of its good states met. Box 2 opens with good states of its own, starting with chapter 1's other three slices, and its plan goes on the state page. (Box 1 close, 2026-12-08; the option Claude recommended.)
- Box 1 spent five of its seven sessions: the PR 1 merge, the pass 2 handoff and pass 2; the charter cards and pass 3; the modelling session and the pass 4 handoff; pass 4, the pass 5 handoff and pass 5; and the retrospective, as box 1's close. (Box 1 close, 2026-12-08; the option Claude recommended.)
- The cap is three boxes in all. Box 2 finishes chapter 1 and does sealed product, and box 3 does trade-ins. (Box 1 close, 2026-12-08; the option Claude recommended.)
- The scope is in-store only: business done across the counter, selling and buying. This rewords the ruling that CritterCards covers in-store selling only, so that trade-ins fit it. (Box 1 close, 2026-12-08; the option Claude recommended.)
- Preorders and in-store events are parked on the cut list. Preorders come back when a sealed-product slice first needs a release date, and in-store events when exit is reached. (Box 1 close, 2026-12-08; the option Claude recommended.)
- `docs/constraints.md` stays open, carried from Erik's guide. (Box 1 close, 2026-12-08; Erik's own.)
- The copyright holder in `LICENSE` is Append Only LLC, Erik's LLC for software engineering work: "Copyright (c) 2026 Append Only LLC". (Box 1 close, 2026-12-08; not the option Claude recommended, given in Erik's words.)
- Box 2's first pass adds two single-file C# scripts: the NuGet check, and the state-page rewrite, which rewrites only the page's slice stages and ledger. Merging on a yes, starting a pass and the look-over stay by hand, marked due in `docs/tooling-triggers.md`. (Box 1 close, 2026-12-08; the option Claude recommended.)
- Only the look-over thread merges, on Erik's yes that names the pull request. No other thread merges, the one that opened the pull request included. (Box 1 close, 2026-12-08; the option Claude recommended.)
- The PostgreSQL image stays at the exact tag `postgres:19.0`, not the floating `postgres:19`, so a look-over runs the same PostgreSQL as its pass. (Box 1 close, 2026-12-08; the option Claude recommended.)
- Erik wants the specs on the latest major PostgreSQL and the latest major Testcontainers. Moving to a new major of either stays a ruled step. (Box 1 close, 2026-12-08; Erik's own. Checked that day: `main` already used both, PostgreSQL 19 and Testcontainers.PostgreSql 4.17.0.)
- Box 2 is seven sessions, with the six good states on the state page. Its deliverable is chapter 1 built end to end, and sealed product stocked and sold at the counter, with every slice's specs green. (Box 2 plan, 2026-12-08; the option Claude recommended.)
- Box 2's first pass writes box 1's close into the repo and adds the two scripts, and builds no slice. Sell a single comes next, in a handoff of its own. (Box 2 plan, 2026-12-08; the option Claude recommended.)
- The state-page rewrite takes its changes as arguments: a slice and its stage, or a box's next session with its date and outcome. (Box 2 plan, 2026-12-08; the option Claude recommended.)
- A pass is numbered within its box, so box 2's first pass is box 2, pass 1. A handoff shows each exit code it asks for as `$ echo $?` and its output, run straight after the command, and runs `dotnet` with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set. `docs/handoffs/template.md` says so, in its Done when and its report skeleton, and its list of what the cloud environment does that is not a deviation now also names the platform's attribution header and the environment's own branch name. (Box 2 plan, 2026-12-08; proposed in the box 2, pass 1 handoff, and ruled by its freeze.)
- A sale's time comes from a clock the handler is given: .NET's `TimeProvider`. Outside the specs it is the system clock, `TimeProvider.System`, and a spec hands the handler a clock fixed at a time it names. (Box 2 pass 2, 2026-12-08; the option Claude recommended.)
- The box 2, pass 2 handoff gives its code word for word, built and run green before the freeze, and Erik reviews that code in the handoff's pull request. (Box 2 pass 2, 2026-12-08; the option Claude recommended.)
- Two sales of a listing's last copy at the same moment are settled by the event store's version check: the second save fails and records nothing. No spec covers it in chapter 1. (Box 2 pass 2, 2026-12-08; proposed in the box 2, pass 2 handoff, and ruled by its freeze.)
- The pull request that freezes a slice's handoff sets the slice to Handed off on the state page, and the pass that builds it sets it to Green, each with `scripts/state-page.cs`. (Box 2 pass 2, 2026-12-08; proposed in the box 2, pass 2 handoff, and ruled by its freeze.)
````

## Appendix E — `docs/glossary.md`

````markdown
# Glossary

- **Acceptance spec.** A Bobcat spec written before the behaviour it describes. It runs every time; when it fails, Bobcat records the failure and the runner reports the spec skipped, so the build stays green.
- **Archive.** One of the closed projects: CritterMart, CritterBids or CritterCab.
- **Bobcat.** The JasperFx tool that renders tests as specifications and binds each to a slice of the Event Model. The specs reach it through its TUnit adapter, Bobcat.TUnit, and its source generator, Bobcat.Generators.
- **Bounded context.** A part of a domain with its own model and its own language, kept apart from the other parts. The term comes from domain-driven design; the archives use it.
- **Box.** A timebox counted in sessions. It has a session count, a good state named for each item, and one deliverable. It is cut, never extended.
- **Canvas.** The board the Event Model is drawn on.
- **Cap.** The most boxes CritterCards may spend: three, ruled when box 1 closed.
- **Card.** One decision put to Erik: one question, two to four options, the recommended one first.
- **Chapter.** A run of slices that tells one part of the shop's story in the Event Model.
- **CI.** Checks that GitHub runs on each pull request, from a workflow in the repo.
- **Clock.** Where a handler reads the time: .NET's `TimeProvider`. Outside the specs it is the system clock, `TimeProvider.System`; a spec hands the handler a clock fixed at a time it names.
- **Command.** A request to change what the shop records, such as StockSingles. A slice that takes a command ends in events.
- **Condition.** How worn a single is: near mint, lightly played, moderately played, heavily played or damaged.
- **Container.** A program that Docker runs apart from the rest of the machine, started from an image.
- **Coordinator.** The Claude project conversation that plans the work, starts each pass and looks it over.
- **Counter sale.** A sale to a customer in the shop.
- **Cut list.** The parked items, each with its trigger, kept in `docs/cut-list.md`.
- **Declared.** The second stage of a slice: it is in code, with its specs pending.
- **Deviation.** One departure from a handoff, or one choice the handoff left open, numbered in the report.
- **Docker.** The container engine that Testcontainers starts PostgreSQL in for the specs.
- **Due.** A row in `docs/tooling-triggers.md` whose trigger has fired, and whose work stays by hand on a ruling until its tool is built.
- **EC.** Evaluation Criteria: the quality bar for a skill's output, owned by Erik.
- **Event.** A fact the shop records, such as SinglesStocked, kept in the event store. An in-store event, such as a tournament, is not one: it is parked on the cut list.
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
- **Ledger.** The table on the state page of the sessions each box has spent, one row per session.
- **Listing.** One game, card, set, finish and condition on the shelf, with a price and a count on hand. A single on the shelf is a listing.
- **Listing id.** The id a listing's events are kept under. It is a name-based UUID derived from the listing's game, card, set, finish and condition, so the same five always give the same id.
- **Look-over.** The coordinator's check of a finished pass against its handoff's "Done when". It reruns the commands the handoff names, and ends in merge or hold.
- **Look-over thread.** A thread the coordinator starts to run a look-over and act for it. It is the only thread that merges, on Erik's yes that names the pull request.
- **Major.** The first number of a version, such as 19 in PostgreSQL 19.0. A new major may change what worked on the last.
- **Model invocation.** Claude loading a skill by its own choice, because a request seems to match it. `disable-model-invocation: true` turns it off.
- **Modelled.** The first stage of a slice: it is on the canvas.
- **Modelling session.** A session that models a chapter on the canvas. The first modelled chapter 1, as box 1's fourth good state.
- **NuGet check.** The script `scripts/nuget-check.cs`. It compares each pin with the newest versions on NuGet, and each floor a pinned package declares on another pinned package with that package's pin. It changes nothing.
- **On hand.** How many copies of a listing the shop holds: every count stocked, less one for each sale.
- **Oracle.** What says whether work is right. The charter names it.
- **Pass.** One implementing thread's work on one handoff.
- **Pending spec.** A spec in the Declared stage: an acceptance spec whose body holds its Given, When and Then as comments, and throws until its slice is built.
- **Pin.** An exact version, written in one place.
- **Pinned list.** Things that came up mid-box, one line each on the state page. It has nothing to do with version pins.
- **Preorder.** A customer reserving a product before its release date. Parked on the cut list.
- **Prerelease.** A version with a label after a hyphen, such as 7.0.0-rc.1, published ahead of its release. A stable version has no label.
- **Refused.** What happens to a command the shop will not take: nothing is recorded, and the reason is given.
- **Regression spec.** A spec whose slice is built. When it fails, the build fails. An acceptance spec becomes one when its slice is green.
- **Report.** What a pass writes back: its plan and projected spend, written before the work; then what was done under each of the handoff's headings; then a summary of what was verified, what deviated and what was spent.
- **Retrospective.** A short look back at a box or a slice, held in a thread, in chat only.
- **Ruled step.** A step taken only on a ruling, such as moving a pin.
- **Ruling.** Erik's decision, recorded as one entry in `docs/rulings.md`.
- **Script.** One file in `scripts/` for mechanical work the coordinator repeats: C#, a `.cs` file run with `dotnet run` on the SDK that `global.json` pins, by default, and Python only on a named reason, given in the script's first comment line.
- **Sealed product.** Unopened packs, boxes and decks, sold as they came from the maker.
- **Session.** One sitting of Erik's attention with a stated outcome. An unattended run does not count; reviewing it does.
- **Set.** The release a card was printed in.
- **Single.** One card sold by itself.
- **Skill.** A folder of instructions, with a `SKILL.md`, that Claude can load to do one kind of task.
- **Slice.** One unit of the Event Model that is specified, built and checked by itself. Its exact shape is set in the modelling session.
- **Spec.** A test, written before the code, that states what a slice must do.
- **Spend.** What a step costs, in seven currencies: wall-clock time, compute, Erik's attention, context and tokens, the record (what gets written to the repo), scope, and account usage (what it draws from the Claude plan).
- **Stage.** How far one slice has got: Modelled, Declared, Handed off or Green, in that order.
- **State-page rewrite.** The script `scripts/state-page.cs`. It sets one slice's stage, or adds one session to the ledger, on `docs/state.md`, and touches nothing else on the page.
- **Store credit.** Value the shop owes a customer, to be spent in the shop.
- **Stream.** The events of one listing, in the order they were recorded, kept in the event store under its listing id.
- **Testcontainers.** The library the specs use to start PostgreSQL in Docker for a spec run, and to remove it when the run ends.
- **Trade-in.** The shop buying cards from a customer, for cash or store credit.
- **Triage.** One row per skill, saying what it is for and Erik's verdict on it, written before any EC. Where the triage file lives is set when the first skill comes in.
- **Trigger.** The named event that reopens a parked item or moves a pin.
- **TUnit.** The test runner the specs run on.
- **Verified.** The part of a report's summary that gives each check its handoff names, as the command and its output.
- **Version check.** The event store's guard on a handler's save: if another save reached the same stream after the handler read it, the save fails and records nothing.
- **View.** What a screen reads, built from events, such as the shelf.
- **Wolverine.** The Critter Stack's framework for handling commands and messages, WolverineFx on NuGet. Not used until a slice needs it.
````

---

## Report skeleton

The pass writes `docs/handoffs/box-2-pass-2-report.md` in this form. Plan and Projected spend are committed before the work starts; the rest is written after it.

````markdown
# Box 2 · pass 2 — report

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
