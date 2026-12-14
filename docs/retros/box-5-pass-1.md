# Box 5, pass 1

- **Covers:** box 5, pass 1: chapter 4's calendar and registration. Schedule a tournament, see upcoming tournaments, register for a tournament and close registration, with today's sales counting entry fees.
- **Held:** 2026-12-14, in the cloud thread "Look back on box 5, pass 1".
- **Pull requests:** 43 (the handoff) and 44 (the pass).
- **Written:** 2026-12-14, from the thread, the same night. It holds Claude's takes, and the two rulings on box 4's close that Erik gave in the thread.
- **Rulings:** "Box 5 pass 1 retrospective, 2026-12-14": box 4's close, and box 4's fourth session and box 5's first on the ledger.
- **Posts:** none yet.

It was held in the light form Erik asked for at box 4, pass 4's retrospective: Claude's takes, with no cards and no questions on the pass. The thread brought the canvas in line with the five slices as built: their titles now read Green, and the four specs the handoff added are written on it.

## What went well

- Choices were measured before they were ruled. A lock on a tournament was held for 34 seconds on Erik's PC: with the retry policy the close took the lock once it was free and counted the registration saved in the meantime; without it, the close failed and recorded nothing. Erik then asked for a check of Wolverine's and Marten's own docs before the freeze, and it found nothing against the plan.
- That check turned up one real fact: on Marten 10, `StreamLockedException` is a kind of `ConcurrencyException`. The policy names only the narrower type on purpose, so a command that failed on an expected version, which no retry can fix, is not retried.
- The handoff writer's own mutations found a gap before the freeze: leaving one event out of the calendar's `IncludeType` list went unnoticed by every spec. Close and register now check the calendar too.
- The build took about 10 minutes against 12 to 20 projected. The look-over reran every check, ran the suite 20 more times, and got the same answers each time.

## What it taught

- Three of the look-over's thirteen mutations stay green, and that is by design, not a hole: leaving out every `IncludeType` line, leaving out the retry line, and leaving out `AlwaysMakeScheduledMessagesDurable`. The first works because `Evolve` alone folds every event; only a partial list goes wrong. The second would need a spec that holds a lock for over 30 seconds. The third is WolverineFx 7's default. Each is guarded by a ruling, not a spec, and that is worth knowing when reading the suite as the spec of the shop.
- A partial `IncludeType` list being worse than none has now turned up on two projections, store credit and the calendar. A projection that names any event with `IncludeType` should have a spec that fails for each one left out.
- A scheduled message follows the host's clock, not the wall clock: a close scheduled after the specs' clock but before the real one did not fire. That is what makes the close testable, and it is also why production must run on the real clock.
- After its retries, a close run with `InvokeAsync`, as the specs run it, throws to its caller; a close that arrives queued, as it does in the shop, goes to the dead letter queue. The specs walk the first path, and Wolverine's docs describe the second.
- Registration closes when the close runs, not at the exact start. The close is picked up by polling every few seconds, so a registration in those seconds is accepted and counted. That suits a shop counter.

## What slipped

- `ShopHost.cs` was frozen with a summary comment from an approach the handoff writer dropped mid-draft (catching up the host's daemon, which stalled after Bobcat's reset between specs). The PR 43 look-over caught it; the pass placed it as written, and pass 2's handoff is to fix it. When an approach changes during drafting, the appendices are worth searching for the old one.
- The 64 KB limit on a pull request body hit again, as the last retrospective expected: check 6's 55 acceptance reports came to about 69 KB. No template line was added. The problem shrinks on its own as pending specs go green, from 55 now to 15 after pass 2.
- `wolverine-diagnostics describe` exited 1 partway through and printed the shell's environment. The pass deleted its output. That command's output should never go into a report or a pull request.

## Watch in pass 2

- Fix the stale `ShopHost.cs` comment.
- Round 1 is paired at random, so the specs need a seam for it.
- The standings are an inline view, so they keep being read over their endpoint while `ThenReadModel` waits on every async shard.
- On the canvas, the grey answer to "Can a tournament be cancelled, or a player drop out?" still says drops are parked; they became slice 18. It is pass 2's slice to put right.
- Not measured yet: two clerks scheduling the same new tournament id at once, and whether a close that is being retried survives a host restart.

## Watch in pass 3

- `PrizeAwarded` joins store credit's `IncludeType` list, and finishing a tournament writes many credit streams at once, so their lock order has to be settled on purpose.

## Skills used

Writing the handoff ran ten reviews over the drafted code; the pass ran six over the placed code. None changed a file. The skills were `wolverine-messaging-scheduled-messages`, `critterstack-sdd-bobcat-authoring`, `wolverine-testing-integration-marten`, `wolverine-messaging-resiliency-policies`, `marten-aggregate-handler-workflow`, `critterstack-troubleshooting-concurrency`, `marten-projections-multi-stream`, `marten-projections-single-stream` and `wolverine-http-marten-integration`. Their logs are in the handoff and the report.

## Put to Erik

After the takes, Erik wrote: "I think we're good to close Box 4 now; what are your suggestions on the sessions it should count?" His first words rule the close. On a card, he picked the count Claude recommended: one session, 4·4, for pass 4's handoff, pass 4, their merges, its retrospective and retrospectives in the repo, so box 4 spent four of its seven sessions; and 5·1 for box 5's plan and pass 1, the same night. The other options were two box 4 sessions, splitting 2026-12-13's morning from its evening, and counting the whole night in box 4.
