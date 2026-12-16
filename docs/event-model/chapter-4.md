# Chapter 4: a tournament, from the calendar to its prizes, rounds and all

*Written by `scripts/event-model.cs` from `board.json`, the canvas's snapshot. Do not edit it by hand.*

In-store events: the shop runs tournaments on its floor, rounds included. **Slices 12 to 20, today's sales with entry fees and store credit with prizes run on Wolverine with their specs green (box 5, passes 1 to 3; box 6, pass 1 closed four gaps they left). Every card is ruled; the grey answers at the bottom were proposed, and ruled by the merge of the pull request that declared them.** The clerk schedules a tournament for a game the shop sells, with a start, seats, a minimum to fire and an entry: a cash fee, or a buy-in of sealed product, such as a booster pack, a draft's three packs or a prerelease kit. The calendar shows each tournament still open, with its seats left. A player registers by phone and name at the counter, paying the fee, which today's sales counts as an entry, or buying the buy-in, sold as at the counter. At the start time, a Wolverine scheduled message closes registration, or calls the tournament off under its minimum and refunds cash fees. The shop pairs each round itself, Swiss style: round 1 by a random draw, later rounds by match points, no rematch while any other pairing is left, and a bye for an odd player, with enough rounds to leave one player unbeaten. The clerk reports each match from its slip and may correct it until the next round is paired, a player may drop between rounds, and the standings, read live from the tournament's events, rank players by match points, then opponents' match-win %, then game-win %. After the last round, or once drops leave fewer than two players still in, a cash-fee tournament shares its whole pool in store credit by match points, dropped players included, each prize rounded down to the cent, in one save that takes each player's credit in order of customer id; See store credit (slice 10) counts prizes. A tournament is one stream, decided in Wolverine's aggregate handler workflow. Code calls it a Tournament, since an Event is a fact in the event store. Colours as in chapter 1, **gray** is an automation.

![Chapter 4's Event Model](chapter-4.svg)

## 12 · Schedule a tournament · Green

- Clerk's screen: **Schedule a tournament** (screen): game · name · starts at · seats · entry: a fee or a buy-in · Schedule
- Command or view: **ScheduleTournament** (command): tournament id, game, name, starts at, seats, minimum to fire; entry: a cash fee, or a count of one sealed listing
- Events: **TournamentScheduled** (event): tournament id, game, name, starts at, seats, minimum to fire, entry, scheduled at

### Specs

**Schedules a tournament.** Given nothing. When ScheduleTournament: Thicket, Friday Thicket, starting 18 December 2026 at 7:00 PM, 16 seats, a minimum of 4, $10.00 entry. Then TournamentScheduled, and CloseRegistration scheduled for 7:00 PM that day.

**Schedules one with a buy-in.** Given SealedStocked: Thicket, Wildwood, booster pack. When ScheduleTournament: Wildwood Draft, 8 seats, entry 3 of those booster packs. Then TournamentScheduled.

**Allows a free tournament.** When ScheduleTournament with a $0.00 entry. Then TournamentScheduled.

**Refuses a bad tournament,** one spec a reason: a game the shop does not sell, no name, an entry that is neither a fee nor a buy-in, an entry fee under $0.00, a buy-in of a sealed listing never stocked or of another game, a buy-in count under 1, fewer than 2 seats, a minimum under 2 or above the seats, a start that has passed, a tournament id already used. Then refused, and nothing is recorded or scheduled.

**Answers over HTTP.** POST /tournaments answers 204 for a tournament scheduled, and 400 with the reason for one refused, recording nothing.

## 13 · See upcoming tournaments · Green

- Clerk's screen: **Calendar** (screen): upcoming tournaments: game · name · starts at · entry · seats left
- Command or view: **Upcoming tournaments** (view): each still open: game, name, starts at, entry, seats and seats taken; inline

### Specs, each a GET /tournaments, which answers 200

**Lists each tournament open for registration.** Given TournamentScheduled: Friday Thicket, $10.00, 16 seats, then PlayerRegistered twice. Then it lists Friday Thicket, 18 December at 7:00 PM, $10.00, 14 seats left.

**Lists them by start.** Given Emberhowl Sunday on 20 December, then Friday Thicket on 18 December. Then Friday Thicket comes first.

**Leaves out a tournament once registration closes.** Given TournamentScheduled, then RegistrationClosed. Then it lists none.

**Leaves out a tournament called off.** Given TournamentScheduled, then TournamentDidNotFire. Then it lists none.

**Lists none when none are scheduled.** Given nothing. Then an empty list.

## 14 · Register for a tournament · Green

- Clerk's screen: **Register** (screen): pick a tournament · player's phone and name · take the fee or ring up the buy-in · Register
- Command or view: **RegisterForTournament** (command): tournament id, player's phone, player's name
- Events: **PlayerRegistered** (event): tournament id, customer id, player's name, entry paid, registered at; **SealedSold** (event): for a buy-in, one for each item, as at the counter

### Specs

**Registers a player.** Given TournamentScheduled: Friday Thicket, $10.00, 16 seats. When RegisterForTournament: Friday Thicket, 555-0142, Robin. Then PlayerRegistered: that customer, Robin, $10.00 paid.

**Sells the buy-in.** Given SealedStocked: Wildwood booster packs, 5 at $5.00, and TournamentScheduled: Wildwood Draft, entry 3 of them. When RegisterForTournament. Then PlayerRegistered: 3 packs paid, and SealedSold 3 times at $5.00.

**Refuses when no seats are left,** or too few of the buy-in are left on the shelf.

**Refuses once registration has closed.**

**Refuses a player already registered,** however their phone is written.

**Refuses a bad registration,** one spec a reason: no phone, no name, a tournament never scheduled. Then refused, and nothing is recorded.

**Gives the last seat to one of two clerks.** Two clerks register different players for the last seat at once: one waits, then is refused with its reason.

**Answers over HTTP.** POST /tournaments/registrations answers 204 for a player registered, and 400 with the reason for one refused.

## 15 · Close registration · Green

- Clerk's screen: **At the start time** (automation): Wolverine's scheduled message, sent when slice 12 scheduled the tournament
- Command or view: **CloseRegistration** (command): tournament id
- Events: **RegistrationClosed** (event): tournament id, players, closed at; **TournamentDidNotFire** (event): under its minimum: tournament id, players, cash fees refunded, at

### Specs

**Closes registration at the start.** Given TournamentScheduled, minimum 4, then PlayerRegistered 5 times. When CloseRegistration arrives. Then RegistrationClosed: 5 players.

**Calls off a tournament short of its minimum.** Given minimum 4, and 3 players registered at $10.00. When CloseRegistration arrives. Then TournamentDidNotFire: 3 players, $30.00 in cash fees refunded. A buy-in's player keeps the product.

**Does nothing the second time.** Given RegistrationClosed, or TournamentDidNotFire. When CloseRegistration arrives again. Then nothing is recorded.

**Counts a registration saved as registration closes.** Given 3 players registered, and another clerk saving a fourth. When CloseRegistration arrives. Then it waits, and RegistrationClosed: 4 players.

**Closes when the scheduled close arrives.** Given a tournament just scheduled. When its scheduled CloseRegistration runs. Then it is decided: here TournamentDidNotFire, with no players.

No HTTP spec: nobody sends it but the shop itself. That it is scheduled for the start is slice 12's spec.

## 16 · Pair a round · Green

- Clerk's screen: **Pair the round** (screen): the next round · Pair · post the tables
- Command or view: **PairRound** (command): tournament id, round
- Events: **RoundPaired** (event): tournament id, round, tables of two customer ids each, the bye if any, paired at

### Specs

**Pairs round 1 by the draw.** Given 4 players registered and RegistrationClosed. When PairRound: 1. Then RoundPaired: Jordan v Alex, Sam v Robin, as the specs' draw seats them, in reverse order of registration; the shop's draw shuffles.

**Gives the bye when the count is odd.** Given 5 players. Then two tables, and the last seated, Robin, takes the bye, counted as a match won 2–0.

**Pairs later rounds by match points.** Given round 1: Robin beat Sam, Alex beat Jordan. When PairRound: 2. Then Robin v Alex, Jordan v Sam.

**Never pairs two players a second time,** in round 3 of six players, and **never gives one player a second bye,** in round 3 of five.

**Pairs a rematch only when no other pairing is left,** as in a two-player tournament's round 2.

**Leaves out a player dropped as the round is paired.** Another clerk drops Robin as round 2 is paired: it waits, then pairs without Robin.

**Refuses a round out of turn,** one spec a reason: registration still open, fewer than two players, a match of the round before unreported, a round already paired, a round past the last, a tournament never scheduled or already finished.

**Answers over HTTP.** POST /tournaments/rounds answers 204 for a round paired, and 400 with the reason for one refused.

## 17 · Report a match · Green

- Clerk's screen: **Match slip** (screen): round · table · games each player won · Report
- Command or view: **ReportMatch** (command): tournament id, round, table, games won by each player
- Events: **MatchReported** (event): tournament id, round, table, games won by each player, reported at; **MatchCorrected** (event): a table reported again before the next round is paired: round, table, games won, corrected at

### Specs

**Reports a win.** Given round 1 paired, table 1: Robin and Sam. When ReportMatch: round 1, table 1, 2–1. Then MatchReported: Robin wins, 2–1.

**Reports a draw.** When ReportMatch: 1–1. Then MatchReported, a draw.

**Corrects a result before the next round.** Given MatchReported: table 1, Robin wins 2–1. When ReportMatch: table 1, Sam wins 2–1. Then MatchCorrected: Sam wins 2–1.

**Records two tables reported at once.** Another clerk reports table 2 as table 1 is reported: it waits, and the round has both results.

**Refuses a bad result,** one spec a reason: a round not paired, a table not in it, a table whose next round is already paired, a score no best-of-three match ends on, a slip of 2–2, a negative game count for either player, a tournament never scheduled or already finished. Then refused, and nothing is recorded.

**Answers over HTTP.** POST /tournaments/matches answers 204 for a match reported or corrected, and 400 with the reason for one refused.

## 18 · Drop a player · Green

- Clerk's screen: **Drop** (screen): pick a player · Drop, between rounds
- Command or view: **DropPlayer** (command): tournament id, player's phone
- Events: **PlayerDropped** (event): tournament id, customer id, after round, dropped at

### Specs

**Drops a player between rounds.** Given 4 players, round 1 paired and reported. When DropPlayer: 555-0142. Then PlayerDropped after round 1.

**Leaves a dropped player out of later rounds.** Given Robin dropped after round 1, of 4 players. When PairRound: 2. Then one table and a bye, with Robin at neither. It acts with slice 16's command.

**Keeps a dropped player in the standings,** ranked on the results they played and marked dropped. It acts with slice 19's read.

**Refuses a drop made as the next round is paired.** Another clerk pairs round 2 as Robin is dropped: it waits, then 400, "A player drops between rounds, and round 2 is under way."

**Refuses a bad drop,** one spec a reason: no phone, a player not registered, a player already dropped, a round paired but not all reported, a tournament whose round 1 is not yet paired, never scheduled or already finished. Then refused, and nothing is recorded.

**Answers over HTTP.** POST /tournaments/drops answers 204 for a player dropped, and 400 with the reason for one refused.

## 19 · See the pairings and standings · Green

- Clerk's screen: **Pairings and standings** (screen): this round's tables · each player's points and record, ranked
- Command or view: **Standings** (view): each player by name: match points, record, opponents' match-win %, game-win %, dropped or not; this round's tables, as reported or corrected; read live from the tournament's events, not stored

### Specs, each a GET /tournaments/{id}/standings, read live from the tournament's events

**Shows this round's tables.** Given RoundPaired: round 1, two tables. Then 200, both tables by the players' names, none reported.

**Ranks players by match points.** Given round 1: Robin beat Sam 2–0, Alex and Jordan drew 1–1. Then Robin 3, Alex 1, Jordan 1, Sam 0.

**Ranks on a corrected result.** Given Robin beat Sam 2–1, corrected to Sam 2–1. Then Sam 3 comes first, and table 1 shows 1–2.

**Breaks ties by opponents' match-win %, then game-win %.** Two rounds of six players, where the two disagree: Jordan's opponents won more, so Jordan ranks above Casey, though Casey won more games; Sam and Alex, level on opponents, go by game-win %.

**Counts a bye as a match won 2–0.** Casey's bye: 3 points, game-win 100%.

**Answers 404 for a tournament never scheduled.**

## 20 · Finish a tournament · Green

- Clerk's screen: **Finish** (screen): after the last round is reported, or once drops leave fewer than two still in · Pay prizes
- Command or view: **FinishTournament** (command): tournament id
- Events: **TournamentFinished** (event): tournament id, prize pool, finished at; **PrizeAwarded** (event): on each player's credit stream: customer id, tournament id, match points, credit, awarded at

### Specs

**Shares the pool by match points.** Given TournamentScheduled: $10.00, 16 seats; 8 players registered; all three rounds reported, ending one 3–0, three 2–1, three 1–2 and one 0–3. When FinishTournament. Then TournamentFinished: pool $80.00, and PrizeAwarded: $20.00 to the 3–0, $13.33 to each 2–1, $6.66 to each 1–2, and none to the 0–3.

**Rounds each prize down to the cent.** $79.97 of $80.00 is paid; the rest stays with the shop.

**Pays equal records equally,** whatever their tiebreakers. **Pays a player who dropped,** on the match points they earned.

**Pays the last-ranked player on the points they earned.** Four players, $40.00, two rounds: 6, 3, 1 and 1 match points. Then $21.81, $10.90, and $3.63 to each player on 1.

**Pays on points earned once drops leave fewer than two players.** Round 1 reported, then three of four drop: it finishes, $20.00 each to the two who won.

**Three race specs.** Pays a prize on top of a sale for credit made as it finishes: $5.20 less $2.50 plus $13.33, $16.03. Pays a prize on top of a first store credit issued as it finishes: a trade-in starts the player's credit first, the finish meets it at the save and is tried again, $5.20 plus $13.33, $18.53. Pays on a result reported as it finishes. Where a stream is held, the finish waits for the lock, then decides.

**Awards no credit for a free or a buy-in tournament.** Then TournamentFinished, and no PrizeAwarded.

**Refuses,** one spec a reason: a round still to pair while two or more are still in, a match unreported, already finished, never scheduled, did not fire, registration still open. Nothing is recorded.

**Answers over HTTP.** 204 when finished; 400 with the reason when refused.

## 10 · See store credit, with prizes · Green

- Clerk's screen: **Store credit** (screen): look up a customer by phone · their balance
- Command or view: **Store credit** (view): one customer's balance: credit issued and prizes awarded, less credit spent

### Specs, added to `StoreCreditSpecs`

**Counts prizes.** Given StoreCreditIssued: $5.20, then PrizeAwarded: $10.00, both for 555-0142. Then store credit for 555-0142: $15.20.

**Spends prize credit like any other.** Given PrizeAwarded: $10.00, then StoreCreditSpent: $2.50, both for 555-0142. Then store credit for 555-0142: $7.50.

The projection names PrizeAwarded with `IncludeType`, beside StoreCreditIssued and StoreCreditSpent; leaving any of the three off fails specs.

## 4 · See today's sales, with entry fees · Green

- Clerk's screen: **Till** (screen): today's singles, sealed product and entry fees, and takings
- Command or view: **Today's sales** (view): singles, sealed and entries sold on the shop's day and their total; a cash fee from PlayerRegistered, less fees refunded when a tournament does not fire

### Specs, added to `TodaysSalesSpecs`, each a GET /sales/today

**Counts entry fees.** Given SingleSold: $2.50, and PlayerRegistered with a $10.00 fee, both today. Then 1 single, 1 entry, $12.50.

**Takes off fees refunded.** Given PlayerRegistered at $10.00 three times, then TournamentDidNotFire refunding $30.00, all today. Then 0 entries, $0.00.

**Counts a buy-in once,** as the sealed product sold, not as an entry.

## Open questions: in-store events

| Question | Answer |
|---|---|
| What does chapter 4 cover? | A tournament from the calendar to its prizes, rounds included: the shop pairs each round, takes each match's result and keeps the standings. Ruled 2026-12-12. |
| How does a player register and pay? | A cash fee, or a buy-in of sealed product (a pack, a draft's 3 packs, a prerelease kit) sold at registration as at the counter. Ruled 2026-12-12. |
| What are the prizes? | A cash-fee tournament's whole pool in store credit, shared in proportion to match points, so equal records get equal credit, each rounded down to the cent; a buy-in tournament pays none yet; prizes from the sealed shelf are parked. Ruled 2026-12-12. |
| When does registration close? | At the start time, by a Wolverine scheduled message that records RegistrationClosed; round 1 waits for it. Ruled 2026-12-12. |
| Who is the player? | A customer, by the digits of their phone, as for store credit; events keep only the customer id, plus the name they give. One seat a phone. Ruled 2026-12-12; built in box 5, pass 1. |
| Is an entry fee a sale on today's sales? | Yes: a cash fee counts as an entry on today's sales, less fees refunded; a buy-in counts once, as sealed sold. Ruled 2026-12-12. |
| What if two clerks take the last seat? | One waits, then is refused with its reason, as the loser of every sale's race is. Ruled 2026-12-12; built in box 5, pass 1. |
| Can a tournament be cancelled, or a player drop out? | A player may drop between rounds: slice 18. Cancelling a tournament by hand, withdrawing before the start with a refund, a waitlist and late registration after the start are parked on the cut list. Ruled 2026-12-12; drops built in box 5, pass 2. |
| Which games and formats? | Any game the shop sells; the format is part of the tournament's name, not modelled. Ruled 2026-12-12; built in box 5, pass 1. |
| Prereleases, or prizes paid in packs? | A prerelease kit is a fourth kind of sealed product, for buy-ins; prizes taken from the sealed shelf are parked. Ruled 2026-12-12; the kind declared with chapter 4. |
| Why a new event for prize credit? | StoreCreditIssued names the trade-in it pays for; PrizeAwarded names the tournament and the match points it pays for, on the same credit stream. Ruled 2026-12-12; built in box 5, pass 3. |
| How does the shop pair a round? | Swiss: round 1 by a random draw, later rounds by match points, no rematch while any other pairing is left, a bye for an odd player counted as a 2–0 win. Ruled 2026-12-12; the rematch rule amended 2026-12-14; built in box 5, pass 2. |
| How many rounds, and how are standings ranked? | Enough rounds to leave one player unbeaten (up to 4 players: 2, up to 8: 3, up to 16: 4, and one more each time they double: up to 32, 5); 3 points a win, 1 a draw; ties by opponents' match-win %, then game-win %; no top-8 cut. Ruled 2026-12-12, past 16 players 2026-12-14; built in box 5, pass 2. |
| Can a player drop out between rounds? | Yes, between rounds: no refund, left out of later pairings, still ranked on the results they played. Ruled 2026-12-12; built in box 5, pass 2. |
| What scores can a match slip carry? | Best of three: 2–0, 2–1 or 1–0 for a win, 1–1 or 0–0 for a draw. Ruled 2026-12-12; built in box 5, pass 2. |
| How do pairings name a player? | By the name they give at registration, kept on PlayerRegistered; their phone stays out of events. Ruled 2026-12-12; built in box 5, pass 2. |
| What are the tiebreakers' fine print? | Each opponent's match-win % floored at 33%, their game-win % not; a bye is no opponent; opponents' game-win % third; then earlier registration; each share rounded to four places before ranking; the bye goes to the lowest-ranked player who has not had one. Ruled 2026-12-12 and 2026-12-14; built in box 5, pass 2. |
| What if too few register? | Each tournament has a minimum to fire; under it, the scheduled close records that it did not fire and refunds cash fees, and a buy-in's player keeps the product. Ruled 2026-12-12. |
| Can a reported result be corrected? | Yes, until the next round is paired, recorded as a correction; after that it stands. Ruled 2026-12-12; built in box 5, pass 2. |
| Is a player who dropped still paid? | Yes, on the match points they earned, into their store credit. Ruled 2026-12-12; built in box 5, pass 3. |
