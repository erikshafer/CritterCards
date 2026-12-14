# Box 4, pass 4

- **Covers:** box 4, pass 4: chapter 3's trade-ins and store credit view on the newer idioms. Good state 6.
- **Held:** 2026-12-13, in the cloud thread "Look back on box 4, pass 4".
- **Pull requests:** 40 and 41.
- **Written:** 2026-12-13, from the thread, the same evening. It holds Claude's takes; nothing in it is a ruling.
- **Rulings:** none.
- **Posts:** none yet.

Erik asked for this format: "a short retro where I am not really inputting anything, I rather have a collection of your takes, notes, thoughts, etc. Brief, and then I review it, and move on." There were no cards and no questions.

## What went well

- The handoff writer measured before defending its own lean. It wanted to keep `MartenOps.Append`, and the race experiment then caught a real lost update on `main`: $6.82 stored where the events gave $4.32. One `[WriteAggregate]` turned that race into a clean 409. The look-over's mutation that puts `main`'s handler back reproduces the old bug on demand.
- The build was boring in the good way: about 8 minutes, every hash matched, and 174 specs as 79 passed, 95 pending, 0 failed on all 20 extra runs.

## What it taught

- The bug sat on `main` from box 3 through every look-over, because race specs were only ever written for listings. The credit stream had two writers, and only one of them locked. Rule of thumb: any stream two commands write gets its own race spec.
- Lock order, listing then credit, is now a real invariant, and a ruling is the only place it is written down. It is also why the exclusive fetch deadlocked.

## Watch in chapter 4

- `PrizeAwarded` adds a third writer to the credit stream, and finishing a tournament may write many credit streams at once. That brings the lock-order question back, so the handoff should settle it on purpose.
- `PrizeAwarded` has to join the `IncludeType` list. The mutations showed a partial list is worse than none: drop one type and balances go wrong, drop both and every spec stays green.
- The scheduled message that closes registration is probably the first command to arrive as a real bus message. That is the trigger on the parked lock-timeout row, and this pass's no-retry gap sits beside it.

## Loose ends

- The handler's summary comment is true only over HTTP. No spec checks the 409's detail, the identity map, or its precondition that handlers only append. The deadlock window between a trade-in and a sale for credit is unmeasured.
- While the 95 pending specs print reports, every pass will hit GitHub's 64 KB limit on a PR body. One template line would cover it.
- NuGet had WolverineFx and WolverineFx.Bobcat 7.1.1, Marten 10.1.0 and Bobcat.TUnit 1.3.8. The Bobcat versions are exactly the triggers for dropping the two Bobcat workarounds; whether they carry the fixes was not checked.
