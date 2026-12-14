# Box 3, as CritterCards' close

- **Covers:** box 3 as a whole, and CritterCards v1 against the charter's exit. Box 3's close.
- **Held:** 2026-12-10, in the cloud thread "Close CritterCards with the box 3 retro".
- **Pull requests:** 21 to 27; the closing pull request, 28, wrote its rulings.
- **Written:** 2026-12-13, after the fact, from the thread. Erik's words are quoted; the rest summarizes Claude's posts.
- **Rulings:** the entries in `docs/rulings.md` marked "Box 3 retrospective, 2026-12-10".
- **Posts:** none yet.

Exit was reached: all 11 slices Green on `main` at 118a285, with 62 specs. Box 3 met its five good states in 4 of its 7 sessions.

## What went well

- On Erik's call, Wolverine and Alba came in with trade in for cash and carried all four chapter 3 slices. The repo shows Marten on its own in chapters 1 and 2, and Marten under Wolverine in chapter 3.
- Writing and building on Erik's PC with the skills worked, and every skill run was logged.
- The look-over earned its keep: it held PR 26 for a real flake, two async daemons on one store, failing 3 runs in 16.

## What slipped

- PR 23 merged minutes before its hold arrived, and PR 24 had to patch the frozen handoff afterwards. The ruling that only the look-over merges fixed that.
- "Use no skill" came in with the footing handoff and had no ruling behind it until the trade in for cash retrospective caught it.
- Docker stalled the work twice: Docker Desktop off on Erik's PC, and the cloud's dockerd dying between turns.
- Losing the race for a last copy, or for the same credit, still gave a 500. The Marten snapshot error went to its own repro thread.
- CI runs only on pull requests, so `main` itself never runs; it is green because each squash's tree is identical to its PR's head.

## Put to Erik

Six cards: close now with moving chapters 1 and 2 onto Wolverine parked, where in-store events go, the cut list as the v2 backlog, The Burrow's row, the close's own ledger row, and a README for readers. Erik picked Claude's lean on all six.
