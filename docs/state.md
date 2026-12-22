# State

*Rewritten in place. Kept to one page. `scripts/state-page.cs` rewrites the slice stages and the ledger; the rest is rewritten by hand.*

## Box

No box is open. What comes after v2 is not yet ruled.

Box 7 is closed, ruled on 2026-12-22, with its deliverable and its one good state met, in its one session: `handoff-lint`, the repo's first skill, which checks a handoff against the template and a pass's files against the handoff's hash list, in the repo with its hard EC green, 12 of 12 at `498971c`. It belonged to no version. Its handoff was merged as pull request 61 and its pass as pull request 63. Its retrospective is `docs/retros/box-7.md`.

V2 closed when box 6 did, on 2026-12-15, and is tagged `v2.0.0` at `51518f2`. `v2.1.0`, v2 on the pins moved on 2026-12-17, is tagged at `ba8fdde`.

Box 6 is closed, ruled on 2026-12-15, the last of v2's three, with its deliverable and all three of its good states met, in two of its three sessions. It readied CritterCards to be made public, and Erik made the repo public the same day. Its good states, cut from the bottom, were:

1. The public-release files on `main`: the README rewritten for v2, CI on every push to `main`, `SECURITY.md`, `CONTRIBUTING.md`, the Code of Conduct and two issue forms. Met by box 6's first pull request, 53.
2. The four gaps box 5 left, closed in one pass on Erik's PC, with every spec green. Met by box 6, pass 1, pull requests 56 and 57: 200 specs green at `65df466`.
3. Each chapter's Event Model in `docs/`. Met by pull request 54: each chapter drawn in `docs/event-model/` from a snapshot of the canvas, and the whole model on the README.

Its retrospective is `docs/retros/box-6.md`.

Box 5 is closed, ruled on 2026-12-14, with its one good state met at `fb80b65`, in three sessions: chapter 4, in-store events, built end to end in three passes, every slice Green. With pull requests 43 and 44, the calendar and registration: schedule a tournament, see upcoming tournaments, register for a tournament and close registration, with see today's sales counting entry fees. With pull requests 46 and 47, the night itself: pair a round, report a match, drop a player and see the pairings and standings. With pull requests 49 and 50, finish a tournament, with see store credit counting prizes. Four gaps it left open went into the next box's first handoff, and box 6, pass 1 closed them.

Box 4 is closed, ruled on 2026-12-14, with its deliverable and all six of its good states met, in four of its seven sessions: chapters 1 and 2 on Wolverine, each command with an HTTP endpoint and its specs green, in-store events modelled as chapter 4 and declared, the views on GET endpoints, and chapter 3's trade-ins on the newer idioms.

CritterCards' v1 reached exit when box 3 closed, on 2026-12-10: counter sales and trade-ins run end to end, with every slice's specs green. V2 reached its exit on 2026-12-15 and closed with box 6 the same day. Each version's goal, exit and cap are in `docs/charter.md`. The backlog is `docs/cut-list.md`, `docs/tooling-triggers.md` and the open items below, each row with its trigger.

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
| 4 | 1 | 2026-12-11 | The v2 plan and box 4's first pull request: good state 1 |
| 4 | 2 | 2026-12-11 | The three Wolverine passes, for chapter 1, chapter 2 and the views, their handoffs and merges: good states 2, 3 and 5 |
| 4 | 3 | 2026-12-12 | The Wolverine move retrospective and the in-store events modelling session, with in-store events declared: good state 4 |
| 4 | 4 | 2026-12-13 | The pass 4 handoff, pass 4, their merges, its retrospective and retrospectives in the repo: good state 6, and box 4's close |
| 5 | 1 | 2026-12-13 | Box 5's plan, the pass 1 handoff, pass 1, their merges and its retrospective |
| 5 | 2 | 2026-12-14 | The pass 2 handoff, pass 2, their merges and its retrospective |
| 5 | 3 | 2026-12-14 | The pass 3 handoff, pass 3, their merges and its retrospective: good state 1, and box 5's close |
| 6 | 1 | 2026-12-15 | The ruling on v2's exit, box 6's plan, box 6's first pull request and the Event Model in `docs/`: good states 1 and 3 |
| 6 | 2 | 2026-12-15 | The pass 1 handoff, pass 1, their merges, box 6's retrospective and its close: good state 2 |
| 7 | 1 | 2026-12-20 | The pass 1 handoff, pass 1, their merges, box 7's retrospective and its close: good state 1 |

## Open items

| Item | Trigger |
|---|---|
| WolverineFx.Postgresql, not yet pinned | A project first needs it; it is pinned at the newest on NuGet |
| The PostgreSQL image, `postgres:19.0` | Its next patch or major release; moving it is a ruled step |
| `docs/constraints.md`, carried from Erik's guide | Erik shares the guide |

## Slice stages

Chapter 1 tells a single's story, from shelf to counter sale, in four slices. Chapter 2 tells sealed product's, in three new slices, and changes See today's sales so that it counts sealed product sold too. Chapter 3 tells trade-ins', in four new slices, and changes See the shelf so that it counts copies traded in. Chapter 4 tells in-store events', a tournament from the calendar to its prizes, in nine new slices, and changes See store credit so that it counts prizes and See today's sales so that it counts cash entry fees. Each row gives the stage of the slice's latest change.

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
| Schedule a tournament | `ScheduleTournamentSpecs` | Green |
| See upcoming tournaments | `UpcomingTournamentsSpecs` | Green |
| Register for a tournament | `RegisterForTournamentSpecs` | Green |
| Close registration | `CloseRegistrationSpecs` | Green |
| Pair a round | `PairRoundSpecs` | Green |
| Report a match | `ReportMatchSpecs` | Green |
| Drop a player | `DropPlayerSpecs` | Green |
| See the pairings and standings | `StandingsSpecs` | Green |
| Finish a tournament | `FinishTournamentSpecs` | Green |

## Pinned list

Empty.
