# Box 5, pass 2

- **Covers:** box 5, pass 2: chapter 4's night itself. Pair a round, report a match, drop a player and see the pairings and standings.
- **Held:** 2026-12-14, in the cloud thread "Look back on box 5, pass 2".
- **Pull requests:** 46 (the handoff) and 47 (the pass).
- **Written:** 2026-12-14, from the thread, the same day. It holds Claude's takes only.
- **Rulings:** none of its own. The pass's rulings are labelled "Box 5 pass 2 handoff, 2026-12-14" and "Box 5 pass 2, 2026-12-14".
- **Posts:** none yet.

It was held in the light form: Claude's takes, with no cards and no questions on the pass. The thread brought the canvas in line with the four slices as built: their titles now read Green, their specs carry the names and the seven added specs the pass ruled, the grey answer on dropping out no longer says drops are parked, and the grey answers the four slices rest on (scores, players' names, the tiebreakers' fine print) are filled from the rulings, with pairing and rounds amended as the pass ruled. The description says slices 12 to 19 are Green and the standings are read live.

## What went well

- Two lessons from earlier retrospectives were applied without being asked for again. Each command that writes the tournament got its own race spec: a drop made while the round is paired, two tables reported at once, and a drop made as the next round is paired. And the standings are read live from the tournament with `[ReadAggregate]`, so there is no projection and no `IncludeType` list to leave partial, which is the failure pass 1's retrospective found twice.
- The `Draw` seam made round 1 exact. The shop shuffles; the specs' host seats players in reverse order of registration, so round 1's specs name their tables, and a handler that skipped the draw fails them.
- The checks held three times over. The handoff writer, the PR 46 look-over and the PR 47 look-over each ran the suite 20 more times and got the same 185 specs (170 passing, 15 pending) every time. The PR 46 look-over also ran pairing for 17 to 513 players, with drops: at most 28 ms a round and no rematch.
- A skill's review changed the code before the freeze, for the better: the guards of report a match and drop a player now check for the one stage they require instead of listing the stages they refuse, so a new stage cannot slip through.
- The build took about 3 minutes to its pull request (17:04:19 to 17:07:36 UTC) and about 5 and a half in all, to its report's commit at 17:09:37, against 8 to 12 projected for the whole pass; the report's own "about 7 minutes" miscounts its times. It had one deviation, the same as pass 1's: check output was saved to files outside the repo.
- Pass 1's stale `ShopHost.cs` comment was fixed, as its retrospective asked.

## What it taught

- Hand-made breaks were the most useful check of the pass. Of 67 in all (21 by the handoff writer, 26 and 20 by the two look-overs), ten stayed green, nine of them different. Two cannot be observed: report a match's two guards swapped, and `Program.cs`'s `Draw` registration removed, since Wolverine creates a `Draw` itself. The other six are real gaps in the specs, though the code is right on each: shares not rounded, a 2-2 slip accepted, the standings showing round 1's tables instead of the latest round's, a round paired ahead of the next one, negative game counts, and the "next round" check (its spec passes because the unreported-match check refuses first). The ninth, leaving out the third tiebreaker, the handoff named itself, and the PR 46 look-over found it again. Green breaks make a good to-do list for the next handoff.
- Choices put in a message do not get answered in it. The handoff writer asked its three questions (the draw's seam, live standings, a rematch only as a last resort) in a thread message, not on cards. Erik answered them an hour later by tapping the look-over's "Take the leans, merge PR 46", which bundled the three leans and the merge into one tap. It worked, and the rulings say the leans were ruled by the freeze, but AGENTS.md asks for a card per decision, and a card at the time would have settled them before the look-over started.
- A read endpoint in the aggregate handler workflow still opens a write session. Wolverine's generated code for `[ReadAggregate]` builds an outboxed session and saves with nothing pending. It is harmless and costs a little; it is worth knowing when reading the generated code.
- A spec can belong to one slice and act through another. Two drop specs, "Leaves a dropped player out of later rounds" (it pairs round 2) and "Keeps a dropped player in the standings" (it reads them), are bound to drop a player while their act is another slice's. Bobcat's generated Event Model will show them that way, and the canvas now says so.

## What slipped

- `PairRound.cs`'s summary still says "no rematches", which the pass's ruling amended to "no rematch while any other pairing is left". `Swiss.cs` says it right. This is the second pass in a row whose frozen code kept a comment from before a change made while drafting; after a ruling changes, the appendices are worth searching for its old wording.
- The report says Erik's review was requested on PR 47; GitHub shows only the assignment.

## Watch in pass 3

- Specs for the six gaps above, and the `PairRound.cs` comment.
- Drops can leave fewer than two players. Pairing then refuses, and finish refuses while a round is still to pair, so such a tournament cannot finish. Pass 3's finish has to settle it.
- `PrizeAwarded` joins store credit's `IncludeType` list, with a spec for it, and finishing writes many credit streams at once, so their lock order has to be settled on purpose.
- Not measured: which exception Marten 10.1.0 throws on a lock timeout. The concurrency skill also notes the retry cooldowns (0.5, 2.5 and 10 seconds) are longer than its rule of thumb for `RetryWithCooldown`, which holds the listener while it waits. Both are as ruled; neither has a spec.

## Skills used

Writing the handoff ran three reviews; one changed the guards of `ReportMatch.cs` and `DropPlayer.cs`. The pass ran four over the placed code and changed nothing. The skills were `critterstack-sdd-bobcat-authoring`, `marten-aggregate-handler-workflow`, `wolverine-http-marten-integration` and `critterstack-troubleshooting-concurrency`. Their logs are in the handoff and the report.

## Put to Erik

Nothing on this retrospective. On the pass, the three choices above were answered by his tap on the PR 46 look-over's card, "Take the leans, merge PR 46", and PR 47 merged on his tap of "Merge PR 47".
