# Trade in for cash

- **Covers:** box 3, pass 1: trade in for cash Green, the first slice on Wolverine.
- **Held:** 2026-12-10, in the cloud thread "Look back on trade in for cash".
- **Pull requests:** 23 to 25.
- **Written:** 2026-12-13, after the fact, from the thread. Erik's words are quoted; the rest summarizes Claude's posts.
- **Rulings:** the entries in `docs/rulings.md` marked "Trade in for cash retrospective, 2026-12-10".
- **Posts:** none yet.

Erik asked for "a short retro to settle that and go over anything else": the "Use no skill" line he had questioned in the PR 25 look-over. This retrospective put its items as six decision cards rather than cards in words.

## What it taught

- "Use no skill" was not Erik's wording. It came from the very first footing handoff (ef9ea6e, 2026-12-07), when passes ran in the cloud and no skill was triaged, and PR 6 copied it into the template. No ruling backed it.
- A handoff PR could still be merged by the thread that wrote it before its look-over said merge: one owner for every merge removes the race by design.
- The skills named a 201 with a Location and production settings for the endpoint, which a cloud thread could not weigh without them.
- Pass 1 cost a rerun or a note on two checks: one compared against a local `main` that was behind, and one tripped on Windows line endings now that passes run on Erik's PC.

## Put to Erik

Six cards: how threads use the JasperFx skills and where the log lives, who merges a handoff PR, where the 201 and production settings get ruled, "Answers over http" on the canvas as a spec, ledger session 3, and the two check fixes for the template. Erik picked Claude's lean on all six. The thread had already brought chapter 3 on the canvas in line with what was built.
