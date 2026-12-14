# CritterCards

A reference project for the JasperFx Critter Stack: a trading-card shop's in-store system, modelled with Event Modeling and built one slice at a time.

CritterCards is a single shop, also called CritterCards, that sells cards from fictional games such as Thicket and Emberhowl. It covers what happens across the counter: stocking and selling singles and sealed product, and buying cards back from customers in trade-ins, for cash or store credit. Every fact the shop records is an event in [Marten](https://martendb.io), on PostgreSQL. Each slice was specified before it was built, and its specs are the measure of whether it works.

Its first version reached its exit on 2026-12-10, with all eleven slices built and every spec green. A second version is under way: it moves chapters 1 and 2 onto Wolverine and adds in-store events, such as tournaments, as chapter 4. Its goal and exit are in [`docs/charter.md`](docs/charter.md), and where it stands is in [`docs/state.md`](docs/state.md).

## Two styles side by side

- **Chapters 1 and 2 run on Marten alone.** Each command has a plain static handler that takes a Marten session, and its specs call it directly.
- **Chapter 3 runs on Marten under [Wolverine](https://wolverinefx.net).** Each command has a Wolverine handler that is also an HTTP endpoint, and its specs send it as a message, or post to it, through the shop's host, started with [Alba](https://jasperfx.github.io/alba/).

Views are Marten projections in both: inline, so they are never behind the till, except today's sales, an async projection built across every listing's stream.

## Build it and run the specs

You need:

- **The .NET SDK 11.0.101, exactly.** [`global.json`](global.json) pins it with roll-forward disabled, so no other version builds the repo.
- **Docker, running.** The specs start PostgreSQL in a container with Testcontainers, from the image `postgres:19.0`, once per run, and remove it when the run ends. Nothing else needs installing.

Then, at the repo root:

```sh
dotnet build CritterCards.slnx
dotnet test --solution CritterCards.slnx
```

The specs run on TUnit, through Bobcat's TUnit adapter, which records each spec as a specification and binds each spec class to its slice with `[BobcatSlice]`. Read the run's `total:` line as well as its exit code: a green run says `total: 62` and `succeeded: 62`. Each run also writes an HTML report under `TestResults/`. CI runs the same two commands on every pull request.

The shop's host, [`src/CritterCards/Program.cs`](src/CritterCards/Program.cs), is started only by the specs for now. It reads its connection string from `ConnectionStrings:Marten`. Running it outside the specs, in a Release build, is parked on the cut list.

## The slices

Eleven slices in three chapters, each with one spec class in [`tests/CritterCards.Specs`](tests/CritterCards.Specs).

**Chapter 1, shelf to counter sale:** a single's story, from the shelf to a sale at the counter. Code in [`src/CritterCards/Singles`](src/CritterCards/Singles).

| Slice | Spec class | Specs |
|---|---|---|
| Stock singles | `StockSinglesSpecs` | 6 |
| See the shelf | `ShelfListingSpecs` | 6 |
| Sell a single | `SellSingleSpecs` | 3 |
| See today's sales | `TodaysSalesSpecs` | 3 |

**Chapter 2, sealed product:** unopened packs, boxes and decks, from the shelf to a sale. Today's sales counts them too. Code in [`src/CritterCards/Sealed`](src/CritterCards/Sealed).

| Slice | Spec class | Specs |
|---|---|---|
| Stock sealed product | `StockSealedSpecs` | 6 |
| See sealed on the shelf | `SealedShelfSpecs` | 4 |
| Sell sealed product | `SellSealedSpecs` | 3 |

**Chapter 3, trade-ins:** the shop buys a stack of singles from a customer, for cash at 50% of each card's price or for store credit at 65%, and the customer spends that credit at the counter. Copies bought go onto the shelf. Code in [`src/CritterCards/TradeIns`](src/CritterCards/TradeIns) and [`src/CritterCards/Credit`](src/CritterCards/Credit).

| Slice | Spec class | Specs | Endpoint |
|---|---|---|---|
| Trade in for cash | `TradeInForCashSpecs` | 9 | `POST /trade-ins/cash` |
| Trade in for store credit | `TradeInForCreditSpecs` | 9 | `POST /trade-ins/credit` |
| See store credit | `StoreCreditSpecs` | 4 | `GET /store-credit/{phone}` |
| Sell for store credit | `SellForCreditSpecs` | 9 | `POST /sales/single-for-credit`, `POST /sales/sealed-for-credit` |

Sixty-two specs in all. A refused command records nothing and gives its reason, as a 400 with problem details over HTTP.

## Where things are

| Path | Holds |
|---|---|
| [`src/CritterCards`](src/CritterCards) | The shop: one file for each slice, the event store's setup in `EventStore.cs`, and the shop's settings, its time zone and trade-in rates, in `Shop.cs` |
| [`tests/CritterCards.Specs`](tests/CritterCards.Specs) | The specs: one file for each slice, with `SpecStore` for the PostgreSQL container and `ShopHost` for the host chapter 3's specs run on |
| [`docs/state.md`](docs/state.md) | Where the project stands: the boxes, the sessions spent, and each slice's stage |
| [`docs/charter.md`](docs/charter.md) | Why the project exists, its scope and its exit |
| [`docs/rulings.md`](docs/rulings.md) | Every decision, one entry each, with when it was made |
| [`docs/glossary.md`](docs/glossary.md) | Every term the docs use |
| [`docs/cut-list.md`](docs/cut-list.md) | What was parked, each with the trigger that would bring it back |
| [`docs/tooling-triggers.md`](docs/tooling-triggers.md) | Tools not built, each with its trigger |
| [`docs/handoffs`](docs/handoffs) | The frozen instructions each build pass worked from, and its report |
| [`docs/retros`](docs/retros) | One file for each retrospective: what went well, what it taught and what to watch |
| [`docs/brief`](docs/brief) | One page for each of the closed Critter Stack projects CritterCards drew on: domain facts, then past design choices |
| [`scripts`](scripts) | Two single-file C# scripts, run with `dotnet run`: the NuGet check and the state-page rewrite |
| [`Directory.Packages.props`](Directory.Packages.props) | Every package version, pinned in one place |
| [`AGENTS.md`](AGENTS.md) | The rules the project's Claude sessions work by |

## License

MIT. See [`LICENSE`](LICENSE).
