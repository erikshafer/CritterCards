# CritterCards

[![CI](https://github.com/erikshafer/CritterCards/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/erikshafer/CritterCards/actions/workflows/ci.yml)
[![License: MIT](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)
[![.NET 11](https://img.shields.io/badge/.NET-11.0-512BD4.svg)](global.json)

A reference project for the JasperFx Critter Stack: a trading-card shop's in-store system, modelled with Event Modeling and built one slice at a time.

CritterCards is a single shop, also called CritterCards, that sells cards from fictional games such as Thicket and Emberhowl. It covers what happens in the store: stocking and selling singles and sealed product, buying cards back from customers for cash or store credit, and running tournaments from the calendar to their prizes. Every fact the shop records is an event in [Marten](https://martendb.io), on PostgreSQL. Every command a clerk sends is a [Wolverine](https://wolverinefx.net) handler that is also an HTTP endpoint. Each slice was specified before it was built, and its specs are the measure of whether it works.

It is backend only. The shop is reached through its HTTP endpoints, and there is no till or other UI.

## What it shows

- **Wolverine's aggregate handler workflow**, also called the decider pattern, on every command that changes one stream: Wolverine loads the stream's aggregate with `[WriteAggregate]`, the handler's `Validate` refuses with a reason as problem details, and `Handle` returns the events to append. The ids come from the command through `FromMethod` where a slice needs one built from its fields.
- **Races decided, not crashed.** Two clerks selling the last copy, taking a tournament's last seat or paying from the same store credit each fetch the stream for exclusive writing. The second waits, then decides on what the first saved, and is refused with its reason as a 400 rather than shown a 500. Handlers that take two streams take them in one lock order across the shop.
- **Marten projections, inline and async.** The shelves, store credit and upcoming tournaments are inline single-stream projections, folded by one `Evolve`, so they are never behind the till. Today's sales is an async multi-stream projection that gathers the sales of every listing and sealed listing, and the entry fees of every tournament, into one document a day. The standings are read from the tournament's events when asked for, with `[ReadAggregate]`, and stored nowhere.
- **Views streamed straight from the store** with `StreamMany`, so a GET endpoint sends Marten's stored JSON without deserializing it.
- **Scheduled messages.** Scheduling a tournament schedules the close of its registration for its start time, kept in Wolverine's durable message store so it survives a restart.
- **Resiliency.** A message whose handler can't take a stream's lock in time is retried with cooldowns, then moved to the dead letter queue.
- **Specs in Bobcat's step vocabulary**, on TUnit, against the shop's real host started with [Alba](https://jasperfx.github.io/alba/), on PostgreSQL in a container started by Testcontainers. Each spec class is bound to its slice with `[BobcatSlice]`.

## The Event Model

Every slice was laid out on an Event Model before it was built. Here is the whole model, with time running down the page: each row is a slice, with the clerk's screen, the command it sends or the view it reads, and the events it records. Each chapter's own drawing, left to right as on the canvas, and its specs are in [`docs/event-model`](docs/event-model).

[![CritterCards' Event Model: twenty slices in four chapters, each with its screen, command or view, and events](docs/event-model/event-model.svg)](docs/event-model)

## Build it and run the specs

You need:

- **The .NET SDK 11.0.101, exactly.** [`global.json`](global.json) pins it with roll-forward disabled, so no other version builds the repo.
- **Docker, running.** The specs start PostgreSQL in a container with Testcontainers, from the image `postgres:19.0`, once per run, and remove it when the run ends. Nothing else needs installing.

Then, at the repo root:

```sh
dotnet build CritterCards.slnx
dotnet test --solution CritterCards.slnx
```

Read the run's `total:` line as well as its exit code: a green run says `total: 195` and `succeeded: 195`. CI runs the same two commands on every pull request and on every push to `main`.

The shop's host, [`src/CritterCards/Program.cs`](src/CritterCards/Program.cs), is started only by the specs for now. It reads its connection string from `ConnectionStrings:Marten`. Running it on its own, in a Release build, is parked on the [cut list](docs/cut-list.md) with the trigger that would bring it back.

## The slices

Twenty slices in four chapters, each with one spec class in [`tests/CritterCards.Specs`](tests/CritterCards.Specs). A refused command records nothing and gives its reason, as a 400 with problem details. A command that succeeds answers 204 with no body.

**Chapter 1, shelf to counter sale:** a single's story, from the shelf to a sale at the counter. Code in [`src/CritterCards/Singles`](src/CritterCards/Singles).

| Slice | Spec class | Specs | Endpoint |
|---|---|---|---|
| Stock singles | `StockSinglesSpecs` | 8 | `POST /stock/singles` |
| See the shelf | `ShelfListingSpecs` | 6 | `GET /shelf` |
| Sell a single | `SellSingleSpecs` | 6 | `POST /sales/single` |
| See today's sales | `TodaysSalesSpecs` | 6 | `GET /sales/today` |

**Chapter 2, sealed product:** unopened packs, boxes, starter decks and prerelease kits, from the shelf to a sale. Today's sales counts them too. Code in [`src/CritterCards/Sealed`](src/CritterCards/Sealed).

| Slice | Spec class | Specs | Endpoint |
|---|---|---|---|
| Stock sealed product | `StockSealedSpecs` | 8 | `POST /stock/sealed` |
| See sealed on the shelf | `SealedShelfSpecs` | 4 | `GET /shelf/sealed` |
| Sell sealed product | `SellSealedSpecs` | 6 | `POST /sales/sealed` |

**Chapter 3, trade-ins:** the shop buys a stack of singles from a customer, for cash at 50% of each card's price or for store credit at 65%, and the customer spends that credit at the counter. Copies bought go onto the shelf. Code in [`src/CritterCards/TradeIns`](src/CritterCards/TradeIns) and [`src/CritterCards/Credit`](src/CritterCards/Credit).

| Slice | Spec class | Specs | Endpoint |
|---|---|---|---|
| Trade in for cash | `TradeInForCashSpecs` | 10 | `POST /trade-ins/cash` |
| Trade in for store credit | `TradeInForCreditSpecs` | 11 | `POST /trade-ins/credit` |
| See store credit | `StoreCreditSpecs` | 6 | `GET /store-credit/{phone}` |
| Sell for store credit | `SellForCreditSpecs` | 13 | `POST /sales/single-for-credit`, `POST /sales/sealed-for-credit` |

**Chapter 4, in-store events:** a Swiss tournament from the calendar to its prizes. Players register for a cash fee or a buy-in of sealed product; registration closes by itself at the start, or the tournament does not fire and the fees are refunded; the shop pairs each round, takes each match's result and keeps the standings; and a cash-fee tournament pays its pool in store credit, shared by match points. Today's sales counts the entry fees, and store credit counts the prizes. Code in [`src/CritterCards/Tournaments`](src/CritterCards/Tournaments).

| Slice | Spec class | Specs | Endpoint |
|---|---|---|---|
| Schedule a tournament | `ScheduleTournamentSpecs` | 17 | `POST /tournaments` |
| See upcoming tournaments | `UpcomingTournamentsSpecs` | 5 | `GET /tournaments` |
| Register for a tournament | `RegisterForTournamentSpecs` | 12 | `POST /tournaments/registrations` |
| Close registration | `CloseRegistrationSpecs` | 7 | None: a scheduled message, sent when the tournament is scheduled |
| Pair a round | `PairRoundSpecs` | 17 | `POST /tournaments/rounds` |
| Report a match | `ReportMatchSpecs` | 14 | `POST /tournaments/matches` |
| Drop a player | `DropPlayerSpecs` | 13 | `POST /tournaments/drops` |
| See the pairings and standings | `StandingsSpecs` | 9 | `GET /tournaments/{id}/standings` |
| Finish a tournament | `FinishTournamentSpecs` | 17 | `POST /tournaments/finish` |

One hundred and ninety-five specs in all.

## How it was built

CritterCards was modelled with Event Modeling: each chapter's screens, commands, events and views were laid out in slices along a timeline before any code was written. Each slice then moved through four stages, Modelled, Declared (in code, with its specs pending), Handed off and Green (its specs pass), and the state page records where each one stands. The Event Model was drawn on a canvas, and each chapter of it is in [`docs/event-model`](docs/event-model), drawn from a snapshot of the canvas.

The work ran in timeboxes counted in sessions of attention, each with good states where it could stop and still be worth having. Its first version, chapters 1 to 3, reached its exit on 2026-12-10. Its second, which moved every slice onto Wolverine and added chapter 4, reached its exit on 2026-12-15.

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
| [`docs/brief`](docs/brief) | One page for each of the closed Critter Stack projects CritterCards drew on: domain facts, then past design choices |
| [`scripts`](scripts) | Three single-file C# scripts, run with `dotnet run`: the NuGet check, the state-page rewrite and the Event Model render |
| [`Directory.Packages.props`](Directory.Packages.props) | Every package version, pinned in one place |
| [`AGENTS.md`](AGENTS.md) | The rules the project's Claude sessions work by |

## Contributing

Questions, ideas and bug reports are welcome as issues. Read [CONTRIBUTING.md](CONTRIBUTING.md) before opening a pull request, and the [Code of Conduct](CODE_OF_CONDUCT.md). Report a security problem privately, as [SECURITY.md](SECURITY.md) says.

## License

MIT. See [`LICENSE`](LICENSE).
