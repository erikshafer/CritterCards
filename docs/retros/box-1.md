# Box 1 so far

- **Covers:** box 1, passes 1 to 5: the footing, the experience brief, the charter, chapter 1 declared, and stock singles Green. Box 1's close.
- **Held:** 2026-12-08, in the cloud thread "Look back on box 1 so far".
- **Pull requests:** 1 to 9.
- **Written:** 2026-12-13, after the fact, from the thread. Erik's words are quoted; the rest summarizes Claude's posts.
- **Rulings:** the entries in `docs/rulings.md` marked "Box 1 close, 2026-12-08".
- **Posts:** none yet.

Erik asked for "a very high-level retrospective in a thread. All in chat; I am not asking for it to be in some retro.md necessarily." He wanted to reread what was done, what was decided or deviated from, and how each unit of work went.

## What went well

- The handoff, pass and look-over loop: every pass passed on its first try, and every look-over said merge. Frozen appendices with hashes made a pass almost mechanical.
- Modelling was the strongest session. Researching before carding paid off: listing ids are keyed the way TCGplayer keys its SKUs.
- The pass 5 handoff built a Docker Hub mirror in, and the pass pulled cleanly: the handoff writer took on the environment's risk.

## What it taught

- Every pass deviation came from something the handoff left unsaid, not from a pass going off-script: how to show an exit code, throwaway Python, extra hash checks, reading beyond the handoff, nuspec floors printed once per TFM.
- The loop's cost: stock singles ran green five times (handoff, pass, look-over, CI twice). One cheaper option named was to let the look-over rely on CI and the hash check.
- Projected spend ran 3 to 10 times too high.
- The charter took 15 cards where its agenda planned 12.

## Friction

- The cloud gh tool's footer and the platform header on PR bodies; commits authored as Claude until the squash.
- Merges went through threads, and twice two threads raced to merge one PR (PRs 3 and 9).
- State lived across memory notes and threads, and a pass 3 restart was nearly started after PR 5 had merged.
- PostgreSQL: Erik first said 18, a check found 19 out, and he moved to 19 to find bugs as a core team member. One extra card.
- Many cards, some arriving four at once, and one confirm card after a yes that did not name its PR.
- A separate look-over thread per pass: 14 threads for 5 passes.

## Put to Erik

Nine open items, as cards in words: closing box 1, the ledger, the cap, how trade-ins fit the scope, parking preorders and events, `docs/constraints.md`, the LICENSE holder, the tooling triggers that had fired, and whether the image tag floats. Claude also asked whether running each slice five times is worth it, and whether the number of cards felt right.

Erik first replied on versions: "I want to use the latest major Postgres version. I want to use the latest major Testcontainers version." Main already had both: `postgres:19.0` and Testcontainers.PostgreSql 4.17.0.

On the items he answered:

> Nearly A for all of them.
>
> Leave 6 open.
> 7 should be: "Copyright (c) 2026 Append Only LLC" as that is my LLC for software engineering purposes
