# Sell a single

- **Covers:** box 2, pass 1 (box 1's close and two scripts) and pass 2 (sell a single Green).
- **Held:** 2026-12-08, in the cloud thread "Look back on Sell a single".
- **Pull requests:** 10 to 13.
- **Written:** 2026-12-13, after the fact, from the thread. Erik's words are quoted; the rest summarizes Claude's posts.
- **Rulings:** the entries in `docs/rulings.md` marked "Sell a single retrospective, 2026-12-08".
- **Posts:** none yet.

## What went well

- The handoff gave the code word for word, built green before the freeze, broke the none-left check on purpose to prove the specs catch it, and tried the two-clerks race.
- Machine time was small: the handoff about 6 minutes, the pass 5, each look-over 2. Most of the elapsed time was waiting on Erik.
- The exit-code fix from the box 1 retrospective worked: pass 2 did not deviate on it.
- Cards were lighter: two for the slice.

## What it taught

- Two rulings came in through PR 12's freeze rather than a card. Five rulings had been made by a freeze so far, and they are easy to approve without noticing.
- The report naming a CI run one commit behind the head came up in both look-overs: a gap in the template, not a slip by the pass.
- Projected spend was still high, about 2 to 3 times actual, down from 3 to 10.

## Friction

- A yes without a PR name cost a confirm card again (PR 10, after PR 6).
- Claude asked Erik the same question four ways in ten minutes: it offered the retrospective as optional after he had made it the rule.

## Put to Erik

Six loose ends: who merges a handoff PR, box 2's empty ledger, per-slice retrospectives against the session budget, newest versions against the CritterWatch train, the two box 1 questions still unanswered, and the last-copy race showing a technical error.

Erik answered:

> 1. We can amend. My preference is whatever makes the most sense from a planning + engineering + project management standpoint; which is to say, we minimize mistakes and misunderstandings
> 2. Well, maybe we should do that then.
> 3. Do we have any formal retrospectives in our lifecycles, or just this informal one I asked for today?
> 4. Well, I am trying to give you a perspective of the future. I was saying, if there's any potential issues with versions or something being in alpha, that's okay. We should identify it, but don't nix it immediately.
> 5. I am thinking about this.... Your thoughts?
> 6. THat's probably a good idea.

Claude answered that no formal retrospective was ruled, only the glossary's entry; that the five runs each catch a different mistake and are worth keeping; and that about two cards a slice felt right. It then put four cards in words, and Erik answered "1. A 2. A 3. A 4. A". Card 3 made the per-slice retrospective a ruled step, held in chat only.
