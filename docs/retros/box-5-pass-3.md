# Box 5, pass 3

- **Covers:** box 5, pass 3: chapter 4's end. Finish a tournament, and see store credit counting prizes. It is the last of box 5's three passes.
- **Held:** 2026-12-14, in the cloud thread "Look back on box 5, pass 3".
- **Pull requests:** 49 (the handoff) and 50 (the pass).
- **Written:** 2026-12-14, from the thread, the same day. It holds Claude's takes only.
- **Rulings:** none of its own. The pass's rulings are labelled "Box 5 pass 3 handoff, 2026-12-14" and "Box 5 pass 3, 2026-12-14".
- **Posts:** none yet.

It was held in the light form: Claude's takes, with no cards and no questions on the pass. The thread brought the canvas in line with the two slices as built: their titles now read Green, finish a tournament's specs carry the 17 built (the early finish, the two race specs and the refusal of a tournament still open for registration among them), its screen says it can finish once drops leave fewer than two players still in, and store credit's specs note the `IncludeType` list. The last four grey answers (games and formats, prerelease kits, why prize credit is its own event, and whether a player who dropped is paid) are filled from the rulings, so every open question on chapter 4 now has its answer. The description says slices 12 to 20 are Green, with the early finish and the lock order.

## What went well

- The choices went on cards. The handoff writer put its two (how a tournament ends when drops leave fewer than two players, and how the finish takes the players' credit) on cards three minutes into drafting, each with a lean, and drafted on the leans, as pass 2's retrospective asked.
- Pass 3 paid what pass 2 left it. Each of the six gaps the pass 2 look-overs found got a spec, the third tiebreaker got one too (found by a search over random results), `PairRound.cs`'s summary was fixed, and `PrizeAwarded` joined store credit's `IncludeType` list with specs that fail when any of its three events is left off.
- Each stream the finish writes has a race spec, as box 4, pass 4's retrospective asked of every stream two commands write: a result reported on the tournament as it finishes, and a sale for credit holding a player's credit, which the finish waits for and then pays on top of ($5.20 less $2.50 plus $13.33, $16.03).
- The 15 pending specs pass, and no spec class carries an acceptance or pending marker any more: 195 specs, all passing. The handoff writer ran the suite 21 times in a row, each look-over 20 more, and CI at PR 50's heads; every run gave 195 of 195. PR 49's CI, on a docs-only change, ran main's 185 with the 15 pending.
- The handoff took about 24 minutes to its pull request (20:31 to 20:55 UTC). The build took 3 minutes 17 seconds to its pull request (21:26:15 to 21:29:32 UTC) and about 6 in all, against 4 to 6 and 10 to 13 projected. Its one deviation, check 7 run over saved output, is one the handoff's "From earlier reports" arguably allows.

## What it taught

- A lock order is ruled, not specified. Of about 76 hand-made breaks over three rounds (24 by the handoff writer, 23 and 29 by the two look-overs), seven stayed green, five of them different. Two cannot be seen by a spec of one finish: the credit fetched in another order (found twice), which only two finishes paying the same players in opposite orders would catch, with a deadlock; and the credit fetched for a finish that is then refused, which only holds the locks a moment longer. The order now lives in a ruling and in the glossary's "Lock order", across tournaments, listings, sealed listings and store credit.
- Where a second stream comes in decides what Wolverine does with a returned event. Here the credit streams arrive inside `PrizeCredit`, from `LoadAsync`, so Wolverine sees one aggregate parameter and appends the returned `TournamentFinished` to the tournament. Box 5, pass 1's drafting found that a second `IEventStream` parameter on `Handle` makes a returned event cascade as a message instead. Both are read from the generated code, not the docs.
- Green breaks are the next handoff's to-do list again: the three real gaps are under What slipped.
- Cards still did not get a tap. Erik wrote "PR LGTM. It has my yes for merging PR 49." in the handoff thread, and neither card was answered; the handoff thread said so and kept both leans. The rulings record each as "ruled by the handoff's freeze unless he picks another", so both leans stand: finish on the points earned once every round paired is reported, and one save with each player's credit taken in order of customer id. That is the rulings' own wording, not a choice Erik stated.

## What slipped

- The frozen handoff repeated pass 2's miscount. Its First paragraph says pass 2 took "about 7 minutes of work to its pull request, and about 13 in all", the PR 47 report's figures, which pass 2's retrospective had already corrected on `main`, at the handoff's own base. It only fed the projection, and the pass projected from the real times. The pass's own report then first wrote "about 7 minutes" for itself too, and fixed it in a fourth commit.
- The reports of PRs 47 and 50 say Erik's review was requested; GitHub shows only the assignment. Both pull requests were opened under Erik's account, on his PC, and GitHub does not let a pull request's author be asked to review it, so the request cannot succeed. A report should say that, not claim it.
- Three spec gaps, the code right on each:
  - The finish refuses a round still to pair while `StillIn.Count >= 2`; changed to `> 2`, no spec fails, since none has exactly two players still in with a round left to pair.
  - Report a match refuses a negative game count, but the spec reports 2 and −1, so a break that checks only the second player's count stays green.
  - Leaving the last-ranked player out of the prize maths stays green, since every paying spec's bottom player has no match points.
- No bus policy for two writers starting a first credit stream. A player who has never had store credit has no stream, so no row to lock: a finish and a trade-in for store credit that start it at once meet at the save, where one gets `EventStreamUnexpectedMaxEventIdException`, a `ConcurrencyException`. `Program.cs` retries only `StreamLockedException` on the bus. The finish carries no version, so a retry would decide afresh and succeed. It is rare, and no spec covers it.

## Watch next

- The three gaps above and the bus retry for a first credit stream, for whichever handoff next touches tournaments or store credit.
- Any new handler that takes two streams exclusively has to fit the ruled lock order.
- Carried from earlier passes: which exception Marten 10.1.0 throws on a lock timeout, unmeasured; the retry cooldowns, longer than the concurrency skill's rule of thumb, as ruled; `FailOnAWrongStep` and inline-view reads kept off `ThenReadModel` until Bobcat ships its fixes.
- All three of box 5's passes are merged. Whether box 5 closes, and its session count and good states, are Erik's to rule.

## Skills used

Writing the handoff ran three reviews, none of which changed a file; the concurrency review found the first-credit-stream case above. The pass ran four over the placed code and changed nothing. The skills were `critterstack-sdd-bobcat-authoring`, `marten-aggregate-handler-workflow`, `wolverine-http-marten-integration` and `critterstack-troubleshooting-concurrency`. Their logs are in the handoff and the report.

## Put to Erik

Nothing on this retrospective. On the pass, the two cards had no tap and stand on their leans as the rulings record; PR 49 merged on his words above, and PR 50 on his tap of "Merge PR 50".
