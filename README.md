# CritterCards

[![CI](https://github.com/erikshafer/CritterCards/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/erikshafer/CritterCards/actions/workflows/ci.yml)
[![License: MIT](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)
[![.NET 11](https://img.shields.io/badge/.NET-11.0-512BD4.svg)](global.json)

An event-sourced reference app for the JasperFx Critter Stack, [Marten](https://martendb.io) and [Wolverine](https://wolverinefx.net) on .NET and PostgreSQL: a trading-card shop's in-store system, modelled with [Event Modeling](https://eventmodeling.org) and built one vertical slice at a time.

- **Where it stands:** twenty slices in four chapters, with 200 specs green. V2 is finished, and its latest release is [v2.1.0](https://github.com/erikshafer/CritterCards/releases/tag/v2.1.0).
- **What to expect:** it is backend only. The shop is reached through its HTTP endpoints, there is no till or other UI, and for now it [runs through its specs](#build-it-and-run-the-specs): nothing here is deployed, and there is no `dotnet run` step.
- **Built on:** .NET 11, Marten 10, Wolverine 7, [Alba](https://jasperfx.github.io/alba/) 9, [Bobcat](https://github.com/JasperFx/bobcat) and [TUnit](https://github.com/thomhurst/TUnit), against PostgreSQL 19. Every package version is pinned in [`Directory.Packages.props`](Directory.Packages.props).

CritterCards is one shop that sells cards from fictional games such as Thicket and Emberhowl. It covers what happens in the store: stocking and selling singles and sealed product, buying cards back from customers for cash or store credit, and running tournaments from the calendar to their prizes. It uses event sourcing throughout: every fact the shop records is an event in Marten, on PostgreSQL, and its shelves, sales and standings are views built from those events, CQRS style. Every command a clerk sends is a Wolverine handler that is also an HTTP endpoint. Each slice was specified before it was built, and its specs are the measure of whether it works.

## Start here

One slice, read in this order, shows how the whole shop is put together:

1. **The model.** [Chapter 1's Event Model](docs/event-model/chapter-1.md) has four slices, each with its screen, its command or view, its events and its specs as given, when, then.
2. **A slice.** [`SellSingle.cs`](src/CritterCards/Singles/SellSingle.cs) holds Sell a single's command, its event and its handler in one file of about forty lines.
3. **What it decides on.** [`Listing.cs`](src/CritterCards/Singles/Listing.cs) is the aggregate, folded from its stream's events by one `Evolve`.
4. **Its specs.** [`SellSingleSpecs.cs`](tests/CritterCards.Specs/SellSingleSpecs.cs) has six, the race for the last copy included.
5. **The setup.** [`EventStore.cs`](src/CritterCards/EventStore.cs) sets up Marten and its projections, and [`Program.cs`](src/CritterCards/Program.cs) sets up Wolverine.

Every other slice has the same shape. [The slices](#the-slices) below links each one to its file and its specs.

## A slice in code

This is Sell a single, from [`SellSingle.cs`](src/CritterCards/Singles/SellSingle.cs), with its comments left out:

```csharp
public sealed record SellSingle(Guid ListingId);

public sealed record SingleSold(
    Guid ListingId,
    string Game,
    decimal Price,
    DateTimeOffset SoldAt);

public static class SellSingleHandler
{
    public const string NeverStocked = "That listing was never stocked.";

    public const string NoneLeft = "None are left on that listing.";

    public static ProblemDetails Validate(Listing listing) =>
        listing.OnHand < 1
            ? new ProblemDetails { Detail = NoneLeft, Status = 400 }
            : WolverineContinue.NoProblems;

    [WolverinePost("/sales/single"), EmptyResponse]
    public static SingleSold Handle(
        SellSingle command,
        [WriteAggregate(
            LoadStyle = ConcurrencyStyle.Exclusive,
            OnMissing = OnMissing.ProblemDetailsWith400,
            MissingMessage = NeverStocked)] Listing listing,
        TimeProvider clock) =>
        new(listing.Id, listing.Game, listing.Price, clock.GetUtcNow());
}
```

That is the whole slice. Wolverine fetches the listing's stream for exclusive writing and holds it until the sale is saved, refuses a listing that was never stocked, runs `Validate`, then `Handle`, appends the event `Handle` returns, and saves. The handler opens no session, saves nothing itself and has no controller: the one class is a message handler and `POST /sales/single`.

Two of its specs, from [`SellSingleSpecs.cs`](tests/CritterCards.Specs/SellSingleSpecs.cs):

```csharp
[Test]
public async Task Sells_one_at_the_listings_price()
{
    await GivenEvents<Listing>(MossbackBadger, Stocked(3));

    await WhenInvoked(new SellSingle(MossbackBadger));

    ThenEvents(Sold());
}

[Test]
public async Task Refuses_the_sale_that_loses_the_race_for_the_last_copy()
{
    await GivenEvents<Listing>(MossbackBadger, Stocked(1));

    await using (await AnotherClerk.Records<Listing>(MossbackBadger, Sold()))
        await WhenPosted(new SellSingle(MossbackBadger), "/sales/single");

    ThenResponseIs(400);
    ThenRefusedWith("None are left on that listing.");
    ThenNoEvents();
}
```

The first sends the command through Wolverine as a message. The second posts it over HTTP while another clerk's sale of the last copy holds the listing, with [`AnotherClerk`](tests/CritterCards.Specs/AnotherClerk.cs): the sale waits, then is refused with its reason, a 400 and not a 500. Both run against the shop's real host and a real PostgreSQL.

## Build it and run the specs

The specs are how the shop runs for now. They start its real host, [`src/CritterCards/Program.cs`](src/CritterCards/Program.cs), with Alba, and send it commands as messages and over HTTP. Running the host on its own, in a Release build, is parked on the [cut list](docs/cut-list.md) with the trigger that would bring it back.

You need:

- **The .NET SDK 11.0.101, exactly.** [`global.json`](global.json) pins it with roll-forward disabled, so no other version builds the repo.
- **Docker, running.** The specs start PostgreSQL in a container with Testcontainers, from the image `postgres:19.0`, once per run, and remove it when the run ends. Nothing else needs installing.

Then:

```sh
git clone https://github.com/erikshafer/CritterCards.git
cd CritterCards
dotnet build CritterCards.slnx
dotnet test --solution CritterCards.slnx
```

A green run ends with `total: 200` and `succeeded: 200`. The specs take under a minute once the PostgreSQL image is on your machine. CI runs the same build and specs on every pull request and on every push to `main`.

To run one slice's specs, name its spec class:

```sh
dotnet test --solution CritterCards.slnx --treenode-filter "/*/*/SellSingleSpecs/*"
```

The host reads its connection string from `ConnectionStrings:Marten`, which the specs give it.

## What it shows

- **Wolverine's [aggregate handler workflow](https://wolverinefx.net/guide/durability/marten/event-sourcing.html)**, also called the decider pattern, on every command that changes one stream: Wolverine loads the stream's aggregate with `[WriteAggregate]`, the handler's `Validate` refuses with a reason as problem details, and `Handle` returns the events to append. The ids come from the command through `FromMethod` where a slice needs one built from its fields. See [`SellSingle.cs`](src/CritterCards/Singles/SellSingle.cs), and [`StockSingles.cs`](src/CritterCards/Singles/StockSingles.cs) for `FromMethod`.
- **Races decided, not crashed.** Two clerks selling the last copy, taking a tournament's last seat or paying from the same store credit each fetch the stream for exclusive writing. The second waits, then decides on what the first saved, and is refused with its reason as a 400 rather than shown a 500. Handlers that take two streams take them in one lock order across the shop. See [`SellForCredit.cs`](src/CritterCards/Credit/SellForCredit.cs) and [`FinishTournament.cs`](src/CritterCards/Tournaments/FinishTournament.cs).
- **Marten [projections](https://martendb.io/events/projections/), inline and async.** The shelves, store credit and upcoming tournaments are inline single-stream projections, so they are never behind the till: the shelves with `Create` and `Apply` methods in [`ShelfListing.cs`](src/CritterCards/Singles/ShelfListing.cs), and store credit folded by one `Evolve` in [`StoreCredit.cs`](src/CritterCards/Credit/StoreCredit.cs). Today's sales, in [`TodaysSales.cs`](src/CritterCards/Singles/TodaysSales.cs), is an async multi-stream projection that gathers the sales of every listing and sealed listing, and the entry fees of every tournament, into one document a day. The standings, in [`Standings.cs`](src/CritterCards/Tournaments/Standings.cs), are read from the tournament's events when asked for, with `[ReadAggregate]`, and stored nowhere.
- **Views streamed straight from the store** with `StreamMany`, so a GET endpoint sends Marten's stored JSON without deserializing it. See the endpoint at the foot of [`ShelfListing.cs`](src/CritterCards/Singles/ShelfListing.cs).
- **Scheduled messages.** Scheduling a tournament schedules the close of its registration for its start time, kept in Wolverine's durable message store so it survives a restart. See [`ScheduleTournament.cs`](src/CritterCards/Tournaments/ScheduleTournament.cs) and [`CloseRegistration.cs`](src/CritterCards/Tournaments/CloseRegistration.cs).
- **Resiliency.** A message whose handler can't take a stream's lock in time is retried with cooldowns, then moved to the dead letter queue. So is one that loses the race to start a customer's first store credit, such as a tournament's finish beaten by a trade-in, and it then records on top of the winner. The same rules cover the HTTP endpoints, within Wolverine's two-second budget for retrying a request; a race still lost after that is a 409, and so is a lock the request can't take in time. See [`Program.cs`](src/CritterCards/Program.cs).
- **Specs in Bobcat's step vocabulary**, on TUnit, against the shop's real host started with Alba, on PostgreSQL in a container started by [Testcontainers](https://dotnet.testcontainers.org/). Bobcat is JasperFx's spec-driven integration testing framework, and each spec class is bound to its slice with `[BobcatSlice]`. See [`ShopSpec.cs`](tests/CritterCards.Specs/ShopSpec.cs), [`ShopHost.cs`](tests/CritterCards.Specs/ShopHost.cs) and [`SpecStore.cs`](tests/CritterCards.Specs/SpecStore.cs).

## The Event Model

Every slice was laid out on an Event Model before it was built. Here is the whole model, with time running down the page: each row is a slice, with the clerk's screen, the command it sends or the view it reads, and the events it records. White is a clerk's screen, blue a command, green a view and orange an event, and the gray block with six sides is an automation, a step the shop takes by itself. The Green beside each slice is its stage: its specs pass. Each chapter's own drawing, left to right as on the canvas, and its specs are in [`docs/event-model`](docs/event-model).

[![CritterCards' Event Model: twenty slices in four chapters, each with its screen, command or view, and events](docs/event-model/event-model.svg)](docs/event-model)

## The slices

Twenty slices in four chapters. Each slice links to its one file in [`src/CritterCards`](src/CritterCards), and each spec class to its one file in [`tests/CritterCards.Specs`](tests/CritterCards.Specs). A refused command records nothing and gives its reason, as a 400 with problem details. A body that can't be read as JSON answers 422. A command that succeeds answers 204 with no body.

**Chapter 1, shelf to counter sale:** a single's story, from the shelf to a sale at the counter.

| Slice | Spec class | Specs | Endpoint |
|---|---|---|---|
| [Stock singles](src/CritterCards/Singles/StockSingles.cs) | [`StockSinglesSpecs`](tests/CritterCards.Specs/StockSinglesSpecs.cs) | 8 | `POST /stock/singles` |
| [See the shelf](src/CritterCards/Singles/ShelfListing.cs) | [`ShelfListingSpecs`](tests/CritterCards.Specs/ShelfListingSpecs.cs) | 6 | `GET /shelf` |
| [Sell a single](src/CritterCards/Singles/SellSingle.cs) | [`SellSingleSpecs`](tests/CritterCards.Specs/SellSingleSpecs.cs) | 6 | `POST /sales/single` |
| [See today's sales](src/CritterCards/Singles/TodaysSales.cs) | [`TodaysSalesSpecs`](tests/CritterCards.Specs/TodaysSalesSpecs.cs) | 6 | `GET /sales/today` |

**Chapter 2, sealed product:** unopened packs, boxes, starter decks and prerelease kits, from the shelf to a sale. Today's sales counts them too.

| Slice | Spec class | Specs | Endpoint |
|---|---|---|---|
| [Stock sealed product](src/CritterCards/Sealed/StockSealed.cs) | [`StockSealedSpecs`](tests/CritterCards.Specs/StockSealedSpecs.cs) | 8 | `POST /stock/sealed` |
| [See sealed on the shelf](src/CritterCards/Sealed/SealedShelfListing.cs) | [`SealedShelfSpecs`](tests/CritterCards.Specs/SealedShelfSpecs.cs) | 4 | `GET /shelf/sealed` |
| [Sell sealed product](src/CritterCards/Sealed/SellSealed.cs) | [`SellSealedSpecs`](tests/CritterCards.Specs/SellSealedSpecs.cs) | 6 | `POST /sales/sealed` |

**Chapter 3, trade-ins:** the shop buys a stack of singles from a customer, for cash at 50% of each card's price or for store credit at 65%, and the customer spends that credit at the counter. Copies bought go onto the shelf.

| Slice | Spec class | Specs | Endpoint |
|---|---|---|---|
| [Trade in for cash](src/CritterCards/TradeIns/TradeInForCash.cs) | [`TradeInForCashSpecs`](tests/CritterCards.Specs/TradeInForCashSpecs.cs) | 10 | `POST /trade-ins/cash` |
| [Trade in for store credit](src/CritterCards/TradeIns/TradeInForCredit.cs) | [`TradeInForCreditSpecs`](tests/CritterCards.Specs/TradeInForCreditSpecs.cs) | 12 | `POST /trade-ins/credit` |
| [See store credit](src/CritterCards/Credit/StoreCredit.cs) | [`StoreCreditSpecs`](tests/CritterCards.Specs/StoreCreditSpecs.cs) | 6 | `GET /store-credit/{phone}` |
| [Sell for store credit](src/CritterCards/Credit/SellForCredit.cs) | [`SellForCreditSpecs`](tests/CritterCards.Specs/SellForCreditSpecs.cs) | 13 | `POST /sales/single-for-credit`, `POST /sales/sealed-for-credit` |

**Chapter 4, in-store events:** a Swiss tournament from the calendar to its prizes. Players register for a cash fee or a buy-in of sealed product; registration closes by itself at the start, or the tournament does not fire and the fees are refunded; the shop pairs each round, takes each match's result and keeps the standings; and a cash-fee tournament pays its pool in store credit, shared by match points. Today's sales counts the entry fees, and store credit counts the prizes.

| Slice | Spec class | Specs | Endpoint |
|---|---|---|---|
| [Schedule a tournament](src/CritterCards/Tournaments/ScheduleTournament.cs) | [`ScheduleTournamentSpecs`](tests/CritterCards.Specs/ScheduleTournamentSpecs.cs) | 17 | `POST /tournaments` |
| [See upcoming tournaments](src/CritterCards/Tournaments/UpcomingTournament.cs) | [`UpcomingTournamentsSpecs`](tests/CritterCards.Specs/UpcomingTournamentsSpecs.cs) | 5 | `GET /tournaments` |
| [Register for a tournament](src/CritterCards/Tournaments/RegisterForTournament.cs) | [`RegisterForTournamentSpecs`](tests/CritterCards.Specs/RegisterForTournamentSpecs.cs) | 12 | `POST /tournaments/registrations` |
| [Close registration](src/CritterCards/Tournaments/CloseRegistration.cs) | [`CloseRegistrationSpecs`](tests/CritterCards.Specs/CloseRegistrationSpecs.cs) | 7 | None: a scheduled message, sent when the tournament is scheduled |
| [Pair a round](src/CritterCards/Tournaments/PairRound.cs) | [`PairRoundSpecs`](tests/CritterCards.Specs/PairRoundSpecs.cs) | 17 | `POST /tournaments/rounds` |
| [Report a match](src/CritterCards/Tournaments/ReportMatch.cs) | [`ReportMatchSpecs`](tests/CritterCards.Specs/ReportMatchSpecs.cs) | 15 | `POST /tournaments/matches` |
| [Drop a player](src/CritterCards/Tournaments/DropPlayer.cs) | [`DropPlayerSpecs`](tests/CritterCards.Specs/DropPlayerSpecs.cs) | 13 | `POST /tournaments/drops` |
| [See the pairings and standings](src/CritterCards/Tournaments/Standings.cs) | [`StandingsSpecs`](tests/CritterCards.Specs/StandingsSpecs.cs) | 9 | `GET /tournaments/{id}/standings` |
| [Finish a tournament](src/CritterCards/Tournaments/FinishTournament.cs) | [`FinishTournamentSpecs`](tests/CritterCards.Specs/FinishTournamentSpecs.cs) | 20 | `POST /tournaments/finish` |

Two hundred specs in all.

## What it leaves out

CritterCards is a reference to read and to run through its specs, not a shop's system ready to deploy. It has:

- **No UI.** It is backend only: a clerk's screens are on the Event Model and nowhere else.
- **No host run on its own.** The specs start the host. Running it in a Release build, with production settings, is parked.
- **No sign-in.** Whoever calls an endpoint is the clerk.
- **No payments.** A sale records its price and today's sales adds it up, but nothing is charged and no cash drawer is counted.
- **One shop, in the store.** There is no selling online and no second shop.

Everything parked, such as preorders, a sale of several items and changing a listing's price, is on the [cut list](docs/cut-list.md), each with the trigger that would bring it back. So are the gaps known in what is built, such as two clerks stocking one listing at once.

## How it was built

CritterCards was modelled with Event Modeling: each chapter's screens, commands, events and views were laid out in slices along a timeline before any code was written. Each slice then moved through four stages, Modelled, Declared (in code, with its specs pending), Handed off and Green (its specs pass), and the [state page](docs/state.md) records where each one stands. The Event Model was drawn on a canvas, and each chapter of it is in [`docs/event-model`](docs/event-model), drawn from a snapshot of the canvas.

The work ran in short timeboxes, each planned with points where it could stop and still be worth having. The first version, chapters 1 to 3, was finished on 2026-12-10 and is tagged [v1.0.0](https://github.com/erikshafer/CritterCards/releases/tag/v1.0.0). There, chapters 1 and 2 run on Marten alone, so [comparing it with `main`](https://github.com/erikshafer/CritterCards/compare/v1.0.0...main) shows what moving a slice onto Wolverine changed. The second version, which moved every slice onto Wolverine and added chapter 4, was finished on 2026-12-15 and is tagged [v2.0.0](https://github.com/erikshafer/CritterCards/releases/tag/v2.0.0). [v2.1.0](https://github.com/erikshafer/CritterCards/releases/tag/v2.1.0) moves it to newer versions of the Critter Stack, with no new slice.

CritterCards was built by Erik Shafer with AI assistance. Specifically, Erik brought the ideas, the high-level design and code examples, then worked with Claude, which drafted the outputs for each step, such as plans, handoffs and decision cards, while Erik made or approved every decision and each one was recorded as a ruling. Each build pass works from a frozen handoff (finished, and never edited again) on its own branch and opens a pull request, and a separate look-over reruns its checks before Erik says yes to the merge. It's worth calling out that the coding passes ran locally on Erik's machine, which has the [Critter Stack AI Skills](https://ai-skills.jasperfx.net/) installed, a commercial product from JasperFX Software LLC. The skills themselves are not in this repo, since they are JasperFX's product. Every handoff, report, retrospective and ruling is kept under [`docs/`](docs), so the reasoning behind each choice can be read alongside the code. [`AGENTS.md`](AGENTS.md) holds the rules the Claude sessions work by.

## Where things are

| Path | Holds |
|---|---|
| [`src/CritterCards`](src/CritterCards) | The shop: one folder for each part of its story and one file for each slice, the event store's setup in `EventStore.cs`, the host in `Program.cs`, and the shop's settings, its time zone and trade-in rates, in `Shop.cs` |
| [`tests/CritterCards.Specs`](tests/CritterCards.Specs) | The specs: one file for each slice, with `SpecStore` for the PostgreSQL container, `ShopHost` for the host and `ShopSpec` for the specs' shared steps |
| [`docs/state.md`](docs/state.md) | Where the project stands: the boxes, the sessions spent, and each slice's stage |
| [`docs/charter.md`](docs/charter.md) | Why the project exists, its scope and its exits |
| [`docs/rulings.md`](docs/rulings.md) | Every decision, one entry each, with when it was made |
| [`docs/glossary.md`](docs/glossary.md) | Every term the docs use |
| [`docs/cut-list.md`](docs/cut-list.md) | What was parked, each with the trigger that would bring it back |
| [`docs/tooling-triggers.md`](docs/tooling-triggers.md) | Tools not built, each with its trigger |
| [`docs/event-model`](docs/event-model) | The Event Model: each chapter drawn as on the canvas, with its slices, specs and open questions, and a snapshot of the canvas it is drawn from |
| [`docs/handoffs`](docs/handoffs) | The frozen instructions each build pass worked from, and its report |
| [`docs/retros`](docs/retros) | One file for each retrospective: what went well, what it taught and what to watch |
| [`docs/notes`](docs/notes) | Notes from outside the project, such as a check of a blog post's claims against CritterCards, each beside the record of what was measured for it |
| [`docs/skills`](docs/skills) | The triage of the repo's own skills, and each skill's evaluation criteria (EC) and eval set |
| [`docs/brief`](docs/brief) | One page for each of the closed Critter Stack projects CritterCards drew on: domain facts, then past design choices |
| [`scripts`](scripts) | Five single-file C# scripts, run with `dotnet run`: the NuGet check, the state-page rewrite, the Event Model render, and `handoff-lint` with the harness that checks it against its EC |
| [`.claude/skills`](.claude/skills) | The repo's own skills, each a `SKILL.md`: for now `handoff-lint`, which checks a handoff against the template and a pass's files against its hash list |
| [`Directory.Packages.props`](Directory.Packages.props) | Every package version, pinned in one place |
| [`AGENTS.md`](AGENTS.md) | The rules the project's Claude sessions work by |

## Further reading

- [Aggregate Handlers and Event Sourcing](https://wolverinefx.net/guide/durability/marten/event-sourcing.html), Wolverine's guide to the workflow nearly every command here uses.
- [Event Modeling with the Critter Stack](https://wolverinefx.net/tutorials/event-modeling.html), Wolverine's tutorial.
- [Projections](https://martendb.io/events/projections/) in Marten's docs.
- [eventmodeling.org](https://eventmodeling.org), where Event Modeling is described.

## Contributing

Questions, ideas and bug reports are welcome as issues. Read [CONTRIBUTING.md](CONTRIBUTING.md) before opening a pull request, and the [Code of Conduct](CODE_OF_CONDUCT.md). Report a security problem privately, as [SECURITY.md](SECURITY.md) says.

## License

MIT. See [`LICENSE`](LICENSE).
