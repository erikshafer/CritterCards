# Box 7, the repo's own skills

- **Covers:** box 7, which belonged to no version: the box 7, pass 1 handoff, pass 1, which brought in `handoff-lint`, the repo's first skill, and the box's close.
- **Held:** 2026-12-22, in the cloud thread "Close box 7".
- **Pull requests:** 61 (the pass 1 handoff) and 63 (pass 1). Pull request 62, the 409 post's claim check in `docs/notes/`, ran in the same days and was ruled outside box 7. The pull request that adds this file records the close.
- **Written:** 2026-12-22, from the thread, the same day. It holds Claude's takes only.
- **Rulings:** "Box 7 pass 1, 2026-12-21" for the box and the skill, and "Box 7's close, 2026-12-22".
- **Posts:** none yet.

It was held in the light form: Claude's takes, with no cards and no questions. The close also writes what box 7 owed: the row for `docs/notes/` in `AGENTS.md`, the dates of the six rulings its handoff's merge made, and rows on the README for the folders box 7 and pull request 62 added.

## What went well

- The EC came first, and held. Erik's EC were fixed in two drafts, the second taking every change an independent review asked, before any of the tool existed, and the hard ones were turned into a harness that failed with no tool, as check 3 showed. The tool was then written to pass it.
- The tool was attacked, not only tested. The handoff's thread wrote 14 seeded faults before the tool; an independent agent, given its source, wrote 22 more after, and the first rounds got past it, so it was reworked twice. A sweep then changed every structural line of the 16 clean handoffs one at a time: of 5,994 changed copies, 4,603 gave exactly one finding, none gave two, and the 1,391 that gave none were changes that place the same files.
- The pass was the shortest yet: 1 minute 27 seconds of work to its pull request and about 4 minutes in all, against 5 to 8 and 10 to 12 projected. Each look-over reran every check on Linux, with mawk, and got the handoff's hashes and output; this close reran the harness at `498971c`, 12 of 12 in 19 seconds.
- The hash check of a pass is one command now. `--against` with the pass's head gives same, different or absent for each file, where each earlier look-over typed its own `sha256sum` and diff.

## What it taught

- A freeze date is the day the handoff merges, in US Central, and a handoff that writes it ahead of time is guessing. Pull request 61 merged at 00:16 on 2026-12-21, so its six rulings and the triage row said 2026-12-20. The look-over found it at once, but neither the frozen handoff nor its pass could touch `docs/rulings.md`, so the fix waited for this close.
- A pass that places a file whole, by hash, holds that file until it merges. Box 7, pass 1 replaced `AGENTS.md`, so the 409 record, which needed a row there, landed without it and left the row to this close. A second pull request in flight beside a pass has to keep off every path in the pass's hash list.
- Turning model invocation off works as ruled: a thread that is to run the skill reads its `SKILL.md` and follows it, and the pass logged its one run that way. A handoff that names the skill counts as Erik naming it, so the pass and the look-over ran it with no message each.
- The harness needs the whole history. On a shallow clone it exits 2, "The eval run cannot finish", which is the right answer, and the reason it is not in CI.

## What slipped

- The freeze dates, fixed here.
- The ruling on seeded faults says they "were written by hand", then that 22 of them came from an agent. The words are as ruled, and this close does not change them.
- In the look-over of pull request 61, `dotnet run scripts/handoff-lint.cs` crashed twice, saying it could not find `handoff-lint.dll` under `/tmp/handoff-lint-evals-*/tool`, with exit 1 and no finding lines. It came after the harness had run and the tool's source had been touched; eight later tries did not repeat it, and it never came up in the handoff's own order of checks. Under `SKILL.md`, exit 1 reads as findings.

## Watch next

- No box is open, and what follows v2 is not ruled.
- `SKILL.md` has `--against` name the pass's head, not a later `main`. From this close on, `AGENTS.md` on `main` differs from box 7, pass 1's hash list, as it should; a check against `main` would report it different.
- The template does not yet have each handoff name `handoff-lint`. That waits for a small docs pull request and Erik's ruling.
- The critic skills, and with them the scores of the soft EC, wait. The tool's last rework has not met a new attack, so a new kind of fault may still get past it, or be found twice.
- The crash above: if exit 1 comes with no finding lines, it is not a finding. Run the tool again before reporting it.
- Carried: a save without an exclusive fetch that waits for its stream's row answers 500 after about 32 seconds, parked on the cut list with nothing fixed without a card; `FailOnAWrongStep` and the inline-view reads stay until Bobcat ships its two fixes.

## Skills used

None in this retrospective. Pass 1 ran `handoff-lint` once over its own handoff, read from its `SKILL.md`, and changed no file; its log is in the report. No JasperFx AI skill was used in box 7, since none of it is Critter Stack code.

## Put to Erik

Nothing on this retrospective. He said yes to the close: "Thanks. Sounds good; let's start the box 7 close now."
