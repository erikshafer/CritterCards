# State

*Rewritten in place. Kept to one page. `scripts/state-page.cs` rewrites the slice stages and the ledger; the rest is rewritten by hand.*

## Box

No box is open. CritterCards has reached exit: counter sales and trade-ins run end to end, with every slice's specs green.

Box 3, the last of three, closed on 2026-12-10 with its deliverable, trade-ins run end to end with every slice's specs green, and all five of its good states met, in five of its seven sessions. Box 2 closed on 2026-12-10 with all six of its good states met, and box 1 on 2026-12-08 with all five of its. After the close, on 2026-12-11, the pins moved to JasperFx's GA releases, with the specs green.

A v2 of CritterCards, if one comes, starts from the backlog left as it stands: `docs/cut-list.md`, `docs/tooling-triggers.md` and the open items below, each row with its trigger.

## Plan: box 3's good states, cut from the bottom, all five met

1. Box 2's close and box 3's plan written into the repo, with the pins moved and the specs green. Box 3's first pull request.
2. Trade-ins researched and modelled on the canvas as chapter 3, ruled on cards.
3. Trade-ins declared in code, with their specs pending.
4. A trade-in for cash built, with the singles bought going onto the shelf, and its specs green.
5. A trade-in for store credit built, with its specs green, and however credit is spent that the modelling session rules in.

## Ledger

| Box | Session | Date | Outcome |
|---|---|---|---|
| 1 | 1 | 2026-12-08 | The PR 1 merge, the pass 2 handoff and pass 2: good state 2 |
| 1 | 2 | 2026-12-08 | The charter cards and pass 3: good state 3 |
| 1 | 3 | 2026-12-08 | The modelling session and the pass 4 handoff |
| 1 | 4 | 2026-12-08 | Pass 4, the pass 5 handoff and pass 5: good states 4 and 5 |
| 1 | 5 | 2026-12-08 | The retrospective, as box 1's close |
| 2 | 1 | 2026-12-08 | The box 2 plan, the pass 1 handoff and pass 1: good state 1 |
| 2 | 2 | 2026-12-08 | The Sell a single handoff and pass 2 |
| 2 | 3 | 2026-12-08 | The PR 13 merge and Sell a single's retrospective: good state 2 |
| 2 | 4 | 2026-12-09 | The See the shelf handoff, pass 3, their merges and See the shelf's retrospective: good state 3 |
| 2 | 5 | 2026-12-09 | The See today's sales handoff, pass 4, their merges and See today's sales' retrospective: good state 4 |
| 2 | 6 | 2026-12-09 | The sealed product modelling session, with sealed product declared: good state 5 |
| 2 | 7 | 2026-12-10 | The sealed product handoff, pass 5, their merges and sealed product's retrospective: good state 6 |
| 3 | 1 | 2026-12-10 | The box 3 plan and box 3's first pull request: good state 1 |
| 3 | 2 | 2026-12-10 | The trade-ins modelling session, with trade-ins declared: good states 2 and 3 |
| 3 | 3 | 2026-12-10 | The trade in for cash handoff, pass 1, their merges and trade in for cash's retrospective: good state 4 |
| 3 | 4 | 2026-12-10 | The store credit handoff, pass 2, their merges and the store credit retrospective: good state 5 |
| 3 | 5 | 2026-12-10 | The box 3 retrospective and the closing pull request, as CritterCards' close |

## Open items

| Item | Trigger |
|---|---|
| WolverineFx.Postgresql, not yet pinned | A project first needs it; it is pinned at the newest on NuGet |
| The PostgreSQL image, `postgres:19.0` | Its next patch or major release; moving it is a ruled step |
| `docs/constraints.md`, carried from Erik's guide | Erik shares the guide |

## Slice stages

Chapter 1 tells a single's story, from shelf to counter sale, in four slices. Chapter 2 tells sealed product's, in three new slices, and changes See today's sales so that it counts sealed product sold too. Chapter 3 tells trade-ins', in four new slices, and changes See the shelf so that it counts copies traded in. Each row gives the stage of the slice's latest change.

| Slice | Spec class | Stage |
|---|---|---|
| Stock singles | `StockSinglesSpecs` | Green |
| See the shelf | `ShelfListingSpecs` | Green |
| Sell a single | `SellSingleSpecs` | Green |
| See today's sales | `TodaysSalesSpecs` | Green |
| Stock sealed product | `StockSealedSpecs` | Green |
| See sealed on the shelf | `SealedShelfSpecs` | Green |
| Sell sealed product | `SellSealedSpecs` | Green |
| Trade in for cash | `TradeInForCashSpecs` | Green |
| Trade in for store credit | `TradeInForCreditSpecs` | Green |
| See store credit | `StoreCreditSpecs` | Green |
| Sell for store credit | `SellForCreditSpecs` | Green |

## Pinned list

Empty.
