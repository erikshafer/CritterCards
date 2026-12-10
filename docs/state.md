# State

*Rewritten in place. Kept to one page. `scripts/state-page.cs` rewrites the slice stages and the ledger; the rest is rewritten by hand.*

## Box

Box 2 of three: seven sessions. Deliverable: chapter 1 built end to end, and sealed product stocked and sold at the counter, with every slice's specs green.

Box 1 closed on 2026-12-08 with its deliverable, the first slice built with its specs green, and all five of its good states met.

## Plan: box 2's good states, cut from the bottom

1. Box 1's close written into the repo, with the NuGet check and the state-page rewrite as scripts. Box 2, pass 1.
2. Sell a single built, with its specs green.
3. See the shelf built, with its specs green.
4. See today's sales built, with its specs green. Chapter 1 then runs from shelf to counter sale.
5. Sealed product researched, modelled on the canvas and declared in code, with its specs pending.
6. Sealed product's slices built, with their specs green.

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

## Open items

| Item | Trigger |
|---|---|
| CritterWatch 2.0.0-alpha.1 | Its next release; moving to it is a ruled step |
| WolverineFx.Marten and WolverineFx.Postgresql, not yet pinned | A project first needs them; they are pinned at the newest on NuGet |
| The PostgreSQL image, `postgres:19.0` | Its next patch or major release; moving it is a ruled step |
| `docs/constraints.md`, carried from Erik's guide | Erik shares the guide |

## Slice stages

Chapter 1, a single from shelf to counter sale, is built. Chapter 2, sealed product from shelf to counter sale, adds three slices, declared with their specs pending, and changes See today's sales: its spec "Counts sealed product too" is pending, while its other two specs are green.

| Slice | Spec class | Stage |
|---|---|---|
| Stock singles | `StockSinglesSpecs` | Green |
| See the shelf | `ShelfListingSpecs` | Green |
| Sell a single | `SellSingleSpecs` | Green |
| See today's sales | `TodaysSalesSpecs` | Green |
| Stock sealed product | `StockSealedSpecs` | Declared |
| See sealed on the shelf | `SealedShelfSpecs` | Declared |
| Sell sealed product | `SellSealedSpecs` | Declared |

## Pinned list

Empty.
