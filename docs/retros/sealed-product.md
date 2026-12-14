# Sealed product

- **Covers:** box 2, pass 5: sealed product Green, after its modelling session. Box 2's close.
- **Held:** 2026-12-09, in the cloud thread "Look back on sealed product".
- **Pull requests:** 18 to 20.
- **Written:** 2026-12-13, after the fact, from the thread. Erik's words are quoted; the rest summarizes Claude's posts.
- **Rulings:** the entries in `docs/rulings.md` marked "Sealed product retrospective, 2026-12-10".
- **Posts:** none yet.

## What went well

- Declaring sealed product in code inside the modelling PR paid off: the slice went from modelled to Green in one evening, with one handoff and one pass.
- Pass 5 took about 4 minutes. All 13 hashes matched, all 29 specs passed, and PR 20 merged at its first look-over.
- The handoff's mutation checks found the same gap See the shelf had, a listing going from 2 to 1, and it got its spec before the freeze.

## What it taught

- The declaring PR's list of specs left out that "one left" spec again, so the See the shelf lesson only came back one step later.
- Nobody had touched the canvas since sealed product was declared.
- NuGet published new versions within an hour of the freeze, which made the pass report a deviation.
- In a scratch copy, the specs passed on Marten 10.0.0 and WolverineFx 7.0.0-rc.10, which also share one JasperFx version.

## Put to Erik

Five items with leans: the pins, box 2's last ledger row, the canvas with a standing rule to bring it in line at Green, NuGet versions after a freeze as findings, and box 2's close. Erik answered: "all As". The thread brought the canvas in line.
