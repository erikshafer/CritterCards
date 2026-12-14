# State

*Rewritten in place. Kept to one page. `scripts/state-page.cs` rewrites the slice stages and the ledger; the rest is rewritten by hand.*

## Box

Box 4, the first of v2's three, has met all six of its good states, the last with pull request 41. It has seven sessions and one deliverable: chapters 1 and 2 on Wolverine, each command with an HTTP endpoint and its specs green, and in-store events modelled as chapter 4 and declared. Its close is not yet ruled: the ledger holds its first three sessions, and the sessions it spent after them wait for Erik's count.

Box 5 builds in-store events, in the three passes below. Its first pass is merged, with pull request 44: schedule a tournament, see upcoming tournaments, register for a tournament and close registration are Green, and see today's sales counts entry fees. Box 5's sessions and good states are not yet ruled.

CritterCards' v1 reached exit when box 3 closed, on 2026-12-10: counter sales and trade-ins run end to end, with every slice's specs green. V2's goal, exit and cap are in `docs/charter.md`. Its backlog is `docs/cut-list.md`, `docs/tooling-triggers.md` and the open items below, each row with its trigger.

## Plan: box 4's good states, cut from the bottom

1. V2's plan written into the repo: its goal, exit, cap and box 4's good states. Box 4's first pull request.
2. Stock singles and sell a single on Wolverine, each with an HTTP endpoint, in the aggregate handler workflow wherever it fits, and their specs green. A sale that loses the race for a listing's last copy, or for a customer's store credit, is refused with its reason, for sell a single and for chapter 3's two sales for store credit.
3. Stock sealed product and sell sealed product the same, with their specs green.
4. In-store events researched and modelled on the canvas as chapter 4, ruled on cards, and declared in code with their specs pending.
5. See the shelf, see sealed on the shelf and see today's sales each answer a GET endpoint on Wolverine, with their specs in Bobcat's step vocabulary and green.
6. Chapter 3's trade-ins and store credit view on the newer idioms: trade in for cash and trade in for store credit in the aggregate handler workflow wherever it fits, store credit folded by one `Evolve`, and their three spec classes in Bobcat's step vocabulary, green.

## Plan: box 5's three passes

Ruled on a card while box 5, pass 1's handoff was drafted: "Three passes, your lean." They follow a tournament's own story.

1. The calendar and registration: schedule a tournament, see upcoming tournaments, register for a tournament and close registration, with today's sales counting entry fees: the 40 specs declared and four more. Green, with pull requests 43 and 44.
2. The night itself: pair a round, report a match, drop a player and see the pairings and standings, 40 specs.
3. Finish a tournament, with store credit counting prizes, 15 specs.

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

## Open items

| Item | Trigger |
|---|---|
| WolverineFx.Postgresql, not yet pinned | A project first needs it; it is pinned at the newest on NuGet |
| The PostgreSQL image, `postgres:19.0` | Its next patch or major release; moving it is a ruled step |
| `docs/constraints.md`, carried from Erik's guide | Erik shares the guide |

## Slice stages

Chapter 1 tells a single's story, from shelf to counter sale, in four slices. Chapter 2 tells sealed product's, in three new slices, and changes See today's sales so that it counts sealed product sold too. Chapter 3 tells trade-ins', in four new slices, and changes See the shelf so that it counts copies traded in. Chapter 4 tells in-store events', a tournament from the calendar to its prizes, in nine new slices, and changes See store credit so that it counts prizes and See today's sales so that it counts cash entry fees; those two stay Green until their build handoff is frozen, with their new specs pending on the method. Each row gives the stage of the slice's latest change.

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
| Pair a round | `PairRoundSpecs` | Declared |
| Report a match | `ReportMatchSpecs` | Declared |
| Drop a player | `DropPlayerSpecs` | Declared |
| See the pairings and standings | `StandingsSpecs` | Declared |
| Finish a tournament | `FinishTournamentSpecs` | Declared |

## Pinned list

Empty.
