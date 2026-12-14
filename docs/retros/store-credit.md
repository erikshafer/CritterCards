# Store credit

- **Covers:** box 3, pass 2: trade in for store credit, see store credit and the sales for credit Green, on Wolverine. Every slice Green.
- **Held:** 2026-12-10, in the cloud thread "Look back on store credit".
- **Pull requests:** 26 and 27.
- **Written:** 2026-12-13, after the fact, from the thread. Erik's words are quoted; the rest summarizes Claude's posts.
- **Rulings:** the entries in `docs/rulings.md` marked "Store credit retrospective, 2026-12-10".
- **Posts:** none yet.

Erik asked for "a short store credit retro". It put its items as six decision cards.

## What it taught

- A sale for credit that loses a race gets a 500, both for a listing's last copy and for two sales spending the same credit. The version check still does its job: the credit is never spent twice. The cut list's "None are left" row, read word for word, did not cover it.
- Drafting the handoff hit a Marten error: `Projections.Snapshot<StoreCredit>(SnapshotLifecycle.Inline)` threw `ArgumentNullException` from `MakeGenericType` for a document keyed by `Identity(...)` with no `Id` member. No public issue matched it.
- The skills named newer idioms: `[WriteAggregate]`, one `Evolve`, `UseIdentityMapForAggregates` and Bobcat's step vocabulary. The hand-written load was a ruled choice, since `[WriteAggregate]` could not derive a customer id from a phone.
- Two lessons cost time: Docker Desktop not running on Erik's PC caused a deviation, and a change to the shared spec host flaked a spec that the look-over caught, not the handoff.

## Put to Erik

Six cards: widening the "None are left" row, a minimal Marten repro on Erik's PC, what to do with the skills' style notes, ledger session 4, two template lines, and the box 3 retrospective next as CritterCards' close. Erik picked Claude's lean on all six. The thread had already brought chapter 3 on the canvas in line, with every spec named one for one as the code has it.

The Marten repro later became JasperFx/marten#6275.
