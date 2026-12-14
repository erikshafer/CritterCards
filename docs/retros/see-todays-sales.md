# See today's sales

- **Covers:** box 2, pass 4: see today's sales Green, and chapter 1 built end to end.
- **Held:** 2026-12-09, in the cloud thread "Look back on See today's sales".
- **Pull requests:** 16 and 17.
- **Written:** 2026-12-13, after the fact, from the thread. Erik's words are quoted; the rest summarizes Claude's posts.
- **Rulings:** the entries in `docs/rulings.md` marked "See today's sales retrospective, 2026-12-09".
- **Posts:** none yet.

## What went well

- The code matched the canvas. The spec checks a sale at 8:30 PM Central, already the next day in UTC, and counts it on the right day.
- Every pin was still the newest on NuGet.

## What it taught

- PR 17 was merged as a merge commit, 487f2f3, not a squash, so `main` carries the branch's three commits. Nothing in the repo's settings stopped it.
- The canvas fell behind again: slice 4 not marked Green, and the pass's two rulings, the async lag and the US Central day, not shown.
- One code path had no spec: today's sales with no sale counted today.

## Put to Erik

Four items with leans: who may merge and squash only, bringing the canvas in line, ledger session 5, and a spec for a quiet day. Erik answered: "1. A 2. Oh, interesting. Okay, I didn't catch this, I am glad you did. A. 3. A 4. 5. A", read as 4A.

The retrospective's thread made the four canvas edits. It could not change the repo's settings, so Erik turned off merge commits and rebase merging himself, and the thread confirmed squash was the only merge left.
