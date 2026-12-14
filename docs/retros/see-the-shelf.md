# See the shelf

- **Covers:** box 2, pass 3: see the shelf Green.
- **Held:** 2026-12-09, in the cloud thread "Look back on See the shelf".
- **Pull requests:** 14 and 15.
- **Written:** 2026-12-13, after the fact, from the thread. Erik's words are quoted; the rest summarizes Claude's posts.
- **Rulings:** the entries in `docs/rulings.md` marked "See the shelf retrospective, 2026-12-09".
- **Posts:** none yet.

## What went well

- The canvas and the code matched: the view's fields, the three specs word for word, and the shelf as an inline projection.
- Before the freeze, the handoff broke the code once on purpose to prove the specs can fail.
- The pass took 10 minutes against 15 to 25 projected, and both PRs merged within an hour.

## What it taught

- Nothing guarded the rule that takes a listing off the shelf when its last copy sells. `ShouldDelete` with `OnHand <= 1` is right only because Marten checks it before applying the sale, which Marten's docs do not say. The specs sold 3 to 2 and 1 to 0, where either order passes; only a 2 to 1 spec would catch a change.
- The canvas had drifted: two open questions (how a price is written, which conditions a single can have) were still grey guesses that three slices rested on, and its description still said "Draft".
- Two deviations come back every pass: NuGet's newest stable lines moving after a freeze, and a PR opened with a placeholder body so CI runs.

## Put to Erik

Three items with leans. Erik asked: "I want you to defend your top recommendation over the alternatives. I need more reasoning and clarity." Claude argued each lean against each alternative and added a fourth option to item 1.

Erik then asked whether the threads could use JasperFx's ai-skills. He explained they are a paid product he holds as a core team member and that he would not upload them, and corrected Claude's reading: "ideally we *do* use the skills, but we cannot put the skills in the cloud. ... We should, but we can't." On a Remote Control session on his PC he said: "I am not opposed to 4C. This machine is on most the day anyways." Then: "For now, let's heavily lean on the documents (ala Context7 or the official docs websites). Okay?" The project's cloud environment was given the three docs sites.

He answered: "Yes that is the read for 4. That is my answer. 1. A 2. A 3. A", so 1A, 2A, 3A and 4D: docs only for now, with Remote Control parked.
