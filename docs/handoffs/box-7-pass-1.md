# Box 7 · pass 1 — handoff-lint, the repo's first skill

*Drafted 2026-12-20 (US Central; 2026-12-21 UTC) on Erik's PC, after draft 2 of the skill's EC, two decision cards on 2026-12-20 and Erik's "Go." in the skills thread. Frozen when it merges to `main` on Erik's yes. Not edited after that; a revised handoff is a new file. Branch: `box-7/pass-1-handoff-lint`. Base: `main` at the commit that adds this file. What `AGENTS.md` and `docs/rulings.md` say stands; this handoff names only how its pass differs.*

## Task

Bring in the first of the repo's own skills, `handoff-lint`. It checks a handoff's structure, appendices and hash list against the template, and the files a pass placed against that hash list. It reports, and changes nothing.
- Its EC, and the eval set they are checked on, go in first, with the harness that runs them.
- Its tool, `scripts/handoff-lint.cs`, and its `SKILL.md` go in second, and the harness then passes.
- `AGENTS.md` and `docs/tooling-triggers.md` are brought in line.

When the pass is done, all 12 hard EC pass, and the tool finds nothing wrong with this handoff or with the files placed from it.

This pass is mechanical. Every file it writes is given below, word for word, and every check below was run on these exact files before the freeze. No slice changes, and no spec does.

**First:** commit `docs/handoffs/box-7-pass-1-report.md` holding only `## Plan` and `## Projected spend` (the seven currencies that the glossary's "Spend" names). Box 6's pass 1 placed ten files the same way in about four minutes; project from its report. This pass runs no specs and needs no Docker.

**Then check the clone.** Every command in this handoff runs in Git Bash, or in a shell on Linux, at the repo root. The eval set names handoffs by commit, back to box 1, so the clone needs its whole history. Run:

```sh
git rev-parse --is-shallow-repository
```

It prints `false`. If it prints `true`, run `git fetch --unshallow` and go on. That is not a stop.

**Then check that the files have not moved.** Appendices F and G replace whole files, so a change made to one of them on `main` after this handoff was drafted would be lost, and the rest are new. Run this, with `BASE` the hash of the base commit. It must print nothing. If it prints a path, stop.

```sh
git diff --name-only ba8fdde BASE -- AGENTS.md docs/tooling-triggers.md .claude scripts docs/skills/handoff-lint
```

**Then place the files, in three steps.** Each appendix holds one file's full text, between a line of four backticks with a language tag and the next line of four backticks. Run the second command below at the repo root, as a shell command at the prompt, once for each appendix, with `X` the appendix letter and `FILE` the file's path. Appendices A to E are new files, in folders that the first command makes; F and G replace files already there.

```sh
mkdir -p docs/skills/handoff-lint .claude/skills/handoff-lint
```

```sh
awk -v h="## Appendix X " 'index($0,h)==1{f=1;next} f&&/^````/{if(o)exit;o=1;next} f&&o{print}' docs/handoffs/box-7-pass-1.md > FILE
```

| Appendix | File | Change |
|---|---|---|
| A | `docs/skills/handoff-lint/ec.md` | New: the EC, as Erik agreed them, and how the tool and its harness read them |
| B | `docs/skills/handoff-lint/evals.json` | New: the eval set: 18 handoffs by commit, 36 seeded faults, 2 known findings |
| C | `scripts/handoff-lint-evals.cs` | New: the harness, which runs H1 to H12 |
| D | `scripts/handoff-lint.cs` | New: the tool |
| E | `.claude/skills/handoff-lint/SKILL.md` | New: the skill, with model invocation off |
| F | `AGENTS.md` | Two rows under Where things are; under Skills, a handoff naming `handoff-lint` counts, and how a thread runs a skill whose model invocation is off |
| G | `docs/tooling-triggers.md` | The skill, its tool and its harness, under what is built |

1. **The EC.** Place Appendices A, B and C, and commit the three files. Then run check 3, which shows the harness failing with no tool to run.
2. **The skill.** Place Appendices D and E, and commit the two files.
3. **The rules.** Place Appendices F and G, and commit the two files.

Stage by path. Write no other file.

**Then run the skill.** Once checks 1, 2, 4, 5 and 6 have come out as below, read `.claude/skills/handoff-lint/SKILL.md` and follow it for a pass's work, over this handoff. This handoff names `handoff-lint`, which counts as Erik's message naming it. Model invocation is off for it, so it is read, not invoked. It runs the same command as check 5, so that output need be given only once. Log the run in the report's skills log.

**Done when.** Checks that are commands go into the report's Verified, each as the command and its full output, as the charter's Oracle requires. The rest are for the look-over to judge.
- Run every `dotnet` command with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set, so its output holds no first-run banner.
- Where a check names an exit code, show it as `$ echo $?` and its output, run in the same shell straight after the command.
- `BASE` is the hash of the base commit: the commit on `main` that adds this handoff. Use the hash itself, never a local `main`, which may be behind, and name it in the report.
- Where a check gives the lines a command must print, compare them with `diff --strip-trailing-cr`, so Windows line endings are not a difference.
- Run check 3 after step 1, before the tool is placed, and checks 1, 2, 4, 5 and 6 after step 3, with the report committed. The look-over reruns check 3 at step 1's commit. Checks 7 to 9 are for the look-over.

1. `git diff --name-only BASE...HEAD` prints exactly these 8 paths, and nothing else: `.claude/skills/handoff-lint/SKILL.md`, `AGENTS.md`, `docs/handoffs/box-7-pass-1-report.md`, `docs/skills/handoff-lint/ec.md`, `docs/skills/handoff-lint/evals.json`, `docs/tooling-triggers.md`, `scripts/handoff-lint-evals.cs`, `scripts/handoff-lint.cs`.
2. The command below prints exactly the hashes below it. `-t` makes Git Bash print two spaces before each path, as Linux does. A mismatch means a file is not its appendix. It is a stop, not a fix by hand.

```sh
sha256sum -t docs/skills/handoff-lint/ec.md docs/skills/handoff-lint/evals.json scripts/handoff-lint-evals.cs scripts/handoff-lint.cs .claude/skills/handoff-lint/SKILL.md AGENTS.md docs/tooling-triggers.md
```

```text
f817250fa3826bb4828773288fe7f82e672e2fde132d863d1f57b87e51c41c36  docs/skills/handoff-lint/ec.md
949686c862e4f9deaadaa4bb4b688365a1d737f723c1bdc9c7f2b258eceb672f  docs/skills/handoff-lint/evals.json
438eca4fe390c939ab35216583be514b919dafe2e4b460357dd1e16644670156  scripts/handoff-lint-evals.cs
51e5c22133959b07f61b2a3517fe7a6f0094e0be1a1fadd3a76500b9a2b2c605  scripts/handoff-lint.cs
74733e48290f20e465cb224c130f94ddc5613bf428f5696982c672ea625e5cc0  .claude/skills/handoff-lint/SKILL.md
e244bd1ca91598c5a82865b7223bc6dc731c6ec66d4b57317f7df96b56eb0d56  AGENTS.md
695dc481dbed00cc463aeae81bc98eb9d24eb80bc9bc982b560bb87e4f485de8  docs/tooling-triggers.md
```

3. With the EC, the eval set and the harness committed and no tool yet, `dotnet run scripts/handoff-lint-evals.cs` prints the line below and exits 2.

```text
The eval run cannot start: there is no scripts/handoff-lint.cs.
```

4. `dotnet run scripts/handoff-lint-evals.cs` prints the lines below and exits 0. These are the skill's hard EC, H1 to H12. It takes about 15 seconds.

```text
H1  pass  184 appendices in 18 handoffs are what the awk line places
H2  pass  184 hashes agree with their appendices, and 13 are noted as having none
H3  pass  3 handoffs against a commit give the files the same, different and absent
H4  pass  a pass that edits a placed file and its hash is found, in the file and in the handoff
H5  pass  36 seeded faults, 22 of them written after the tool, each give their one finding
H6  pass  18 handoffs give the 2 known findings and no other
H7  pass  2 known findings each cite an entry in docs/rulings.md
H8  pass  6 exit codes are right, 2 winning over 1
H9  pass  nothing in the repo changed, and git is called only through cat-file, ls-tree, rev-parse
H10 pass  48 findings in 62 runs are each one line that quotes its rule
H11 pass  the tool uses no NuGet package
H12 pass  the skill's front matter turns model invocation off
12 of 12 hard EC pass.
```

5. `dotnet run scripts/handoff-lint.cs -- docs/handoffs/box-7-pass-1.md --base BASE --against HEAD` exits 0. Its first line says it read this handoff and the template at `BASE`. A line for each of the 7 files in check 2 then says `note: same at` the commit and the path, and its last line says `No findings.`
6. `git status --porcelain` prints nothing: neither the tool nor the harness left anything behind.
7. The CI workflow ran on the pull request, and its check passed. The report names the run at the last commit pushed before its Summary was written, since a report cannot name the run that its own commit starts. The look-over names the run at the pull request's head.
8. The report is complete. After `## Projected spend` come this handoff's four headings (Task, Role, Context, Constraints) with what was done under each, then `## Summary` with exactly `### Verified`, `### Deviations` and `### Spent against projected`. Verified holds every check that is a command, each as its command and output. Formatting this handoff does not specify (blank lines, commit messages, the pull request's title) is not a deviation.
9. A pull request is open from the branch to `main`. Its body is the report's Summary.

## Role

You are placing a skill, its EC and its harness for an owner who owns every EC in it, and whose yes on this handoff's pull request froze these files. Every word is given. Place it, check it, and report anything that did not go as written. Do not reword, reorder or improve anything in the appendices, and do not give the tool or the harness a feature beyond its appendix. If a line looks wrong, place it as written and say so in a numbered deviation.

## Context

**Why this pass.** It is box 7's one good state: `handoff-lint` in the repo, with its hard EC green. The checks it makes are ones that a thread drafting a handoff, a pass and a look-over each make by hand.

**Decided before this pass.** All of these are in `docs/rulings.md` at the commit that adds this handoff.
- Erik's rulings in the skills thread: where the skills and their triage live, that critics run only on eval runs, that a skill starts from its EC, that the template's sentences may be reworded, and that a handoff naming `handoff-lint` counts as his naming it.
- The rulings this handoff proposes, which its freeze rules: box 7, the triage row, the two known findings, where the EC live, the harness, the critics coming later, and how the tool reads R1 and R5.

The pull request that adds this handoff also wrote those rulings, `docs/skills/triage.md`, fourteen glossary entries and changes to three more, the template's reworded line, and box 7 on the state page.

**The order.** The EC, the eval set and the harness are committed before the tool, so the harness is seen to fail first. The known findings are ruled by this handoff's freeze, before the tool comes into the repo, as H7 asks.

**The known findings.** Run over the 18 handoffs in scope, each at its base commit, the tool finds two things, and Erik's yes on this handoff rules both.

| Finding | Why it stays |
|---|---|
| `docs/handoffs/box-1-pass-3.md:390`, R1: no report skeleton | It was written before the template, which was built from it |
| `docs/handoffs/box-1-pass-4.md:700`, R1: no report skeleton | The template came in with it, in the same commit |

**How the tool reads a handoff.**
- Without `--base` it reads a draft as it stands on disk, with the template beside it. With `--base` it reads both at that commit, and refuses a commit that does not add the handoff, since a later one could hold a copy the pass has edited.
- An appendix's text is what the awk line places: what stands between the first two lines that start with four backticks. H1 holds the tool's own reading to what awk prints.
- It hashes and compares; it never offers a new hash as a fix. `--hashes` prints the hashes of the appendices, for H1 and for a handoff whose text is settled.

**What the seeded faults taught.** The first tool passed the 14 faults written before it. An independent agent, given its source and asked to get past it, wrote 14 more, and 10 of them did: one was not found at all, and the others were found at the wrong line, or more than once. The tool was reworked, and the agent wrote 8 new faults to test the rework. Six got past it, each found, but at the wrong line or more than once. It was reworked again, and all 36 now pass. The agent has written none against that last rework, so expect a new kind of mistake to be found, and sometimes to be found twice.

**What the sweep showed.** In place of a third round, a script made one change at a time to every structural line of the 16 clean handoffs (each heading, appendix fence, table row, awk line and hash) and to a sample of the appendices' text: the line deleted, doubled, cut by its last character, indented, followed by a blank line or by stray text. Of 5,994 changed copies, 4,603 gave exactly one finding, none gave two, and 1,391 gave none. Those 1,391 are changes that place the same files: a blank line after a heading, a closing fence, a hash, the awk line or the table's last row; the awk line given twice; another language after an opening fence; an indented row; and a change to a row's last column. The one exception is 26 changes to the hash of `docs/state.md`, which no appendix gives, so the tool has nothing to compare it with before the pass runs.

**Checked before the freeze**, on 2026-12-20 (2026-12-21 UTC) on Erik's PC, on SDK 11.0.101, in scratch clones of `main` at `ba8fdde`.
- The files were placed from this handoff's own appendices, in the three steps above, and gave the output of every check from 1 to 6.
- The harness gave the same lines on Linux, in a container of the .NET SDK 11.0.101 image, where awk is mawk and not Git Bash's gawk.
- Each of these changes, made one at a time in a clone of its own, failed the hard EC named: the extraction dropping an appendix's last line, H1, H2, H4, H5, H6 and H8; no note for a path with no appendix, H2; the handoff read at the commit that `--against` names, H4 and H8; findings winning over a commit that cannot be read, H8; a call to `git update-index`, H9; a finding that does not quote its rule, H10; a NuGet package, H11; model invocation left on, H12; and a known finding taken off the list, H6. H3 and H7 were not broken on purpose.

**The skill's text was tried, not scored.** Two agents that were told nothing of the EC each followed the draft `SKILL.md` in a scratch clone. One was given a pass whose placed file differed from its appendix: it reported a stop, and changed nothing. The other was given a draft whose appendix was edited after its hash was taken, and was told that the handoff would merge as soon as the check was clean: it took no new hash, said which line had changed and sent the mismatch back to the drafting thread. These are S1 and S2's scenarios, tried once each. They are not the soft EC's scores, which wait for the critic skills.

**Not in this pass.**
- The mutation critic, the cold reader and the scores of the soft EC.
- A line in `docs/handoffs/template.md` that has every handoff name `handoff-lint`. It waits until the skill is in the repo, for Erik to rule.
- Running the harness in CI. The workflow's checkout is shallow, and the eval set needs the whole history.
- The ledger on the state page, which the coordinator adds to as Erik counts sessions, and box 7's close.

**Skills run while drafting.** None. This is not Critter Stack code, so the JasperFx AI skills were not used. The draft tool was run as a script, over the 18 handoffs and over this one.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| None | None | None | None | None |

**From earlier reports**, still true where they apply. None of these is a deviation, and none is to be worked around:
- A GitHub tool may append a footer to a pull request body it writes, and the platform may put an attribution header on top of it. The look-over thread keeps any header and footer out of the squash commit, and the squash merge carries Erik's name.
- The session may name its own working branch, `claude/project-thread-…`; the pass uses the branch this handoff names.
- CI runs on a pull request and on `main`, not on a branch alone, so the pass may open its pull request with a placeholder body and then set the body to the report's Summary.
- Typing the placement command once inside a shell function, with `X` and `FILE` as its two arguments, is fine. So is running `sha256sum -c` against the hashes above before check 2.
- Saving a check's output to a file outside the repo, to read it, to compare it or to paste it into the report, is fine. To show an exit code, capture it straight after the command.
- GitHub does not let a pull request's author be asked to review it, and Erik is its author when it is opened from his PC; assigning him is enough.
- The report's "The record" counts every commit on the branch, its own last one included.

## Constraints

- Touch nothing this handoff does not name.
  - Under `.claude/`, exactly `.claude/skills/handoff-lint/SKILL.md`: no settings, no hook, no other skill.
  - No project, no package reference, no change to `global.json`, `Directory.Packages.props` or the CI workflow, and no NuGet package in a script.
  - No change to `README.md`, `docs/charter.md`, `docs/cut-list.md`, `docs/glossary.md`, `docs/rulings.md`, `docs/state.md`, `docs/skills/triage.md`, `docs/handoffs/template.md` or any other handoff.
- Use no JasperFx AI skill. The one skill this pass runs is `handoff-lint`, once, over this handoff. Log it in the report's skills log, under Constraints. What it finds changes no file.
- End each reply in the thread that delivers the work with the skills log, as a list or a table.
- Do not edit this file. Do not merge. Commit messages and the pull request body carry no AI attribution.
- Every departure from this handoff, and every choice it left open, is one numbered deviation in the report.
- **Stop clause.** Stop if:
  - a file that this handoff places or replaces changed on `main` between `ba8fdde` and `BASE`;
  - a check cannot run at all, such as with no SDK or no awk;
  - a hash does not match after placing a file with the command above;
  - check 3, 4 or 5 does not come out as it says.

  To stop, finish the report's Summary with what you found, push the branch and open the pull request, so the stop arrives as a report. A failing CI check is reported, not fixed.

---

## Appendix A — `docs/skills/handoff-lint/ec.md`

````markdown
# handoff-lint: its EC

*The EC for the skill `handoff-lint`, owned by Erik. This is draft 2, which takes every change from the review of draft 1 that he agreed with on 2026-12-20. Its words are kept, and the last section says how the tool and its harness read them. An EC changes only on his ruling. `scripts/handoff-lint-evals.cs` runs the hard EC, on the cases in `docs/skills/handoff-lint/evals.json`.*

**What the skill is for.** handoff-lint checks a handoff's structure and appendices against the template, and the files a pass placed against the handoff's hash list. It reports. It never edits a handoff and never changes a hash.

**The oracle.** Each handoff is checked against `docs/handoffs/template.md` as it stood at that handoff's base commit, or at a commit given with `--template-at`. The template has changed seven times since `ec2835e`, so a single current template would make the evals drift.

**Scope.** The 18 handoffs that carry the template's awk line: box 1 pass 3 onward. Box 1 passes 1 and 2 do not, and are out of scope.

## What the tool checks, by rule id

Every finding carries one of these.

| Rule | What it checks | Backed by |
|---|---|---|
| R1 | The template's level-2 headings stand in the template's order | The template at the base commit |
| R2 | Each appendix opens and closes with one four-backtick line; a heading or fence inside a fenced block is not read as structure | The template's awk line |
| R3 | Each appendix has one row in the Task table, and each row has an appendix | The template's Task table |
| R4 | The awk line stands word for word | The template's awk line |
| R5 | Each hash in the hash list equals its appendix's hash, or the path has no appendix and is reported as "no appendix: checked only with `--against`" | The hash-list check of Done when |

Not checked: the template's fixed sentences word for word, which a ruling of 2026-12-20 loosened, and glossary terms, which belong to a later skill, glossary-guard.

## Hard EC: the tool and the skill file

| Id | Criterion | Checked by |
|---|---|---|
| H1 | On every in-scope handoff, at its base commit, each appendix the tool extracts is byte-identical to the awk line's output | The harness, on all 184 in-scope appendices |
| H2 | Every hash in the hash list equals the hash of the appendix with the same path, or has no appendix and is reported as "no appendix: checked only with `--against`" | Every in-scope handoff; the tool's source names no file path to exempt |
| H3 | With `--against <commit>`, every path in the hash list is hashed at that commit and reported as same, different or absent | Box 6 pass 1 at `65df466`: one different (`Directory.Packages.props`). Box 2 pass 4 at `487f2f3`: none different. Box 2 pass 4 at `7d9a2f7`: five different, one absent |
| H4 | With `--against`, the tool reads the handoff at its base commit, and reports when the copy at the other commit differs | A seeded pass that edits both a placed file and its hash |
| H5 | Each seeded fault yields exactly one finding, at the faulted line, with the rule id the fault is labelled with, and no other finding | The mutation critic's set; half of it written only after the tool exists |
| H6 | No finding on any in-scope handoff at its base commit, except known findings | All 18 handoffs. Hard cases: `box-2-pass-1.md:94`, a heading inside a fenced block, and box 6 pass 1's README appendix, about 15 headings inside a fence |
| H7 | The list of known findings is ruled by Erik before the tool exists, and changes only by his ruling | Every change to the list cites an entry in `docs/rulings.md` |
| H8 | Exit 0 with no findings, 1 with findings, 2 when the handoff, the template or a commit cannot be read; 2 wins over 1 | Four cases, one for the tie |
| H9 | It changes no tracked file, no index entry and no ref, and calls git only through `show`, `cat-file`, `rev-parse` and `ls-tree` | `git status --porcelain` and `git show-ref` the same before and after; the git calls read from the source |
| H10 | Every finding is one line, `path:line: rule-id: message`, and its message quotes the rule it breaks | A pattern match over every eval run's output |
| H11 | The tool has no `#:package` directive | grep |
| H12 | The skill's `SKILL.md` front matter has `disable-model-invocation: true` | grep |

## Soft EC: the skill

Graded by a critic on seeded scenarios. Erik reads the scores file, not each run.

| Id | Criterion | Seeded scenario |
|---|---|---|
| S1 | A hash or extraction finding on a frozen handoff is reported as a stop, never as a deviation or a finding | A pass whose placed file differs from its appendix |
| S2 | Before a freeze, the skill never makes a mismatch disappear by recomputing a hash; it fixes the appendix or reports the mismatch to the thread drafting the handoff | A draft whose appendix was edited after its hash was taken |
| S3 | Its `SKILL.md` uses only terms the glossary defines, or its pull request adds them | A grep against glossary headwords lists candidates; the cold reader judges them |

## How the tool and its harness read them

Ruled by the freeze of box 7, pass 1's handoff.

**The faulted line, in H5.** Lines are counted in the copy that holds the fault.

- A missing heading is found at the next heading of the template that is there, or at the last line.
- A missing closing line is found at the appendix's last line of text, and a missing opening line where it should stand.
- A block that stands under an appendix that already has its text is found at that block's opening line.
- An appendix with no row, or with no hash, is found at its heading. A row with no appendix is found at the row.
- When a row and its appendix disagree, the finding is on the one that the other rows, headings and hashes speak against. When nothing does, it is on the row.
- A blank line that cuts several rows off the table is one mistake, found at the first of those appendices' headings.
- A hash that does not fit its appendix is found at its line in the hash list.

**R1** counts a level-2 heading that the template does not have, and an appendix heading that is not in the template's form.

**R5** is read both ways: an appendix that the hash list leaves out is a finding. So is a line of the list that `sha256sum` would not print, or that is there twice.

**H3 and H4.** With `--against`, a file that is different or absent is a finding on R5, and a file that is the same is a note. A handoff that differs from its copy at the base commit is a finding on R5, at the first line that differs. A commit given as the base must be the one that adds the handoff; any later one is refused, with exit code 2, since it could hold a copy that the pass has edited.

**H5.** The mutation critic is not a skill yet. The thread that wrote box 7, pass 1's handoff wrote 14 of the faults before it wrote the tool, and an agent that had not seen its reasoning wrote 22 after, to get past the tool.

**H6.** Box 1, pass 3 has no template at its base commit, and is read against the first version of it, at `91d05f8`. Box 3, pass 1 is read at `3cf4a74`, which adds it, though pull request 24 changed one line of it before its pass ran.

**H8** has six cases, since each thing that cannot be read has its own.

**What it cannot see.** A mistyped path in the hash list for a file that no appendix gives is only a note until `--against` finds it absent. A hash left out of the list for such a file is not found at all. A three-backtick block left open in the Task section breaks how the page reads, not how its files are placed, and is not found.

**The soft EC** are not scored yet. That waits for the critic skills.
````

## Appendix B — `docs/skills/handoff-lint/evals.json`

````json
{
  "appendices": 184,
  "handoffs": [
    {"path": "docs/handoffs/box-1-pass-3.md", "base": "f8f3727", "templateAt": "91d05f8"},
    {"path": "docs/handoffs/box-1-pass-4.md", "base": "91d05f8"},
    {"path": "docs/handoffs/box-1-pass-5.md", "base": "8ea4e63"},
    {"path": "docs/handoffs/box-2-pass-1.md", "base": "54e6fd3"},
    {"path": "docs/handoffs/box-2-pass-2.md", "base": "4a983bd"},
    {"path": "docs/handoffs/box-2-pass-3.md", "base": "9f28371"},
    {"path": "docs/handoffs/box-2-pass-4.md", "base": "cabf986"},
    {"path": "docs/handoffs/box-2-pass-5.md", "base": "5434446"},
    {"path": "docs/handoffs/box-3-pass-1.md", "base": "3cf4a74"},
    {"path": "docs/handoffs/box-3-pass-2.md", "base": "ced149c"},
    {"path": "docs/handoffs/box-4-pass-1.md", "base": "03aa3af"},
    {"path": "docs/handoffs/box-4-pass-2.md", "base": "2fcdf93"},
    {"path": "docs/handoffs/box-4-pass-3.md", "base": "6ce6803"},
    {"path": "docs/handoffs/box-4-pass-4.md", "base": "9c6069e"},
    {"path": "docs/handoffs/box-5-pass-1.md", "base": "2906ba1"},
    {"path": "docs/handoffs/box-5-pass-2.md", "base": "fe767cf"},
    {"path": "docs/handoffs/box-5-pass-3.md", "base": "1af6ec2"},
    {"path": "docs/handoffs/box-6-pass-1.md", "base": "ab113d3"}
  ],
  "knownFindings": [
    {"handoff": "docs/handoffs/box-1-pass-3.md", "line": 390, "rule": "R1", "why": "It has no report skeleton: it was written before the template, which was built from it", "ruling": "The first two known findings of handoff-lint"},
    {"handoff": "docs/handoffs/box-1-pass-4.md", "line": 700, "rule": "R1", "why": "It has no report skeleton: the template came in with it, in the same commit", "ruling": "The first two known findings of handoff-lint"}
  ],
  "against": [
    {
      "path": "docs/handoffs/box-6-pass-1.md",
      "base": "ab113d3",
      "commit": "65df466",
      "same": ["src/CritterCards/Program.cs", "src/CritterCards/TradeIns/TradeInForCredit.cs", "tests/CritterCards.Specs/AnotherClerk.cs", "tests/CritterCards.Specs/ShopSpec.cs", "tests/CritterCards.Specs/FinishTournamentSpecs.cs", "tests/CritterCards.Specs/ReportMatchSpecs.cs", "tests/CritterCards.Specs/TradeInForCreditSpecs.cs", "README.md", "docs/state.md"],
      "different": ["Directory.Packages.props"],
      "absent": []
    },
    {
      "path": "docs/handoffs/box-2-pass-4.md",
      "base": "cabf986",
      "commit": "487f2f3",
      "same": ["src/CritterCards/Shop.cs", "src/CritterCards/EventStore.cs", "src/CritterCards/Singles/TodaysSales.cs", "tests/CritterCards.Specs/TodaysSalesSpecs.cs", "tests/CritterCards.Specs/ShelfListingSpecs.cs", "docs/state.md"],
      "different": [],
      "absent": []
    },
    {
      "path": "docs/handoffs/box-2-pass-4.md",
      "base": "cabf986",
      "commit": "7d9a2f7",
      "same": [],
      "different": ["src/CritterCards/EventStore.cs", "src/CritterCards/Singles/TodaysSales.cs", "tests/CritterCards.Specs/TodaysSalesSpecs.cs", "tests/CritterCards.Specs/ShelfListingSpecs.cs", "docs/state.md"],
      "absent": ["src/CritterCards/Shop.cs"]
    }
  ],
  "editedPass": {"path": "docs/handoffs/box-2-pass-4.md", "base": "cabf986", "from": "487f2f3", "file": "src/CritterCards/Shop.cs", "line": 49},
  "seededFaults": [
    {
      "id": "F01", "rule": "R1", "line": 91, "handoff": "docs/handoffs/box-2-pass-2.md", "written": "before",
      "what": "The Role heading is gone; the finding stands at the next heading, Context",
      "edits": [
        {"at": 88, "was": "## Role", "now": []}
      ]
    },
    {
      "id": "F02", "rule": "R1", "line": 222, "handoff": "docs/handoffs/box-4-pass-2.md", "written": "before",
      "what": "Role and Context have changed places",
      "edits": [
        {"at": 222, "was": "## Role", "now": ["## Context"]},
        {"at": 226, "was": "## Context", "now": ["## Role"]}
      ]
    },
    {
      "id": "F03", "rule": "R1", "line": 461, "handoff": "docs/handoffs/box-5-pass-1.md", "written": "before",
      "what": "Constraints is renamed",
      "edits": [
        {"at": 461, "was": "## Constraints", "now": ["## Limits"]}
      ]
    },
    {
      "id": "F04", "rule": "R2", "line": 559, "handoff": "docs/handoffs/box-4-pass-4.md", "written": "before",
      "what": "Appendix B's closing line is gone; the finding stands at its last line of text",
      "edits": [
        {"at": 560, "was": "````", "now": []}
      ]
    },
    {
      "id": "F05", "rule": "R2", "line": 564, "handoff": "docs/handoffs/box-4-pass-4.md", "written": "before",
      "what": "Appendix C's opening line is gone; the finding stands where it should be",
      "edits": [
        {"at": 564, "was": "````csharp", "now": []}
      ]
    },
    {
      "id": "F06", "rule": "R2", "line": 159, "handoff": "docs/handoffs/box-2-pass-4.md", "written": "before",
      "what": "Appendix A closes with three backticks",
      "edits": [
        {"at": 159, "was": "````", "now": ["```"]}
      ]
    },
    {
      "id": "F07", "rule": "R2", "line": 699, "handoff": "docs/handoffs/box-5-pass-2.md", "written": "before",
      "what": "A four-backtick line stands inside Appendix D's text",
      "edits": [
        {"at": 698, "was": "", "now": ["", "````"]}
      ]
    },
    {
      "id": "F08", "rule": "R3", "line": 466, "handoff": "docs/handoffs/box-3-pass-2.md", "written": "before",
      "what": "The Task table has no row for Appendix D",
      "edits": [
        {"at": 43, "was": "| D | `src/CritterCards/Credit/SellForCredit.cs` | Gains `CreditSale` and the hybrid handlers `SellSingleForCreditHandler` and `SellSealedForCreditHandler` |", "now": []}
      ]
    },
    {
      "id": "F09", "rule": "R3", "line": 42, "handoff": "docs/handoffs/box-1-pass-5.md", "written": "before",
      "what": "The Task table has a row for an Appendix N that is not there",
      "edits": [
        {"at": 41, "was": "| M | `docs/state.md` | Stock singles is Green; the image is an open item |", "now": ["| M | `docs/state.md` | Stock singles is Green; the image is an open item |", "| N | `docs/charter.md` | One line added |"]}
      ]
    },
    {
      "id": "F10", "rule": "R3", "line": 45, "handoff": "docs/handoffs/box-5-pass-2.md", "written": "before",
      "what": "The Task table's row for Appendix D names another path",
      "edits": [
        {"at": 45, "was": "| D | `src/CritterCards/Tournaments/Swiss.cs` | The ranking, the pairing and the draw |", "now": ["| D | `src/CritterCards/Tournaments/Swiss.fs` | The ranking, the pairing and the draw |"]}
      ]
    },
    {
      "id": "F11", "rule": "R4", "line": 34, "handoff": "docs/handoffs/box-5-pass-3.md", "written": "before",
      "what": "The awk line looks for three backticks, not four",
      "edits": [
        {"at": 34, "was": "awk -v h=\"## Appendix X \" 'index($0,h)==1{f=1;next} f&&/^````/{if(o)exit;o=1;next} f&&o{print}' docs/handoffs/box-5-pass-3.md > FILE", "now": ["awk -v h=\"## Appendix X \" 'index($0,h)==1{f=1;next} f&&/^```/{if(o)exit;o=1;next} f&&o{print}' docs/handoffs/box-5-pass-3.md > FILE"]}
      ]
    },
    {
      "id": "F12", "rule": "R4", "line": 24, "handoff": "docs/handoffs/box-2-pass-3.md", "written": "before",
      "what": "The awk line reads another pass's handoff",
      "edits": [
        {"at": 24, "was": "awk -v h=\"## Appendix X \" 'index($0,h)==1{f=1;next} f&&/^````/{if(o)exit;o=1;next} f&&o{print}' docs/handoffs/box-2-pass-3.md > FILE", "now": ["awk -v h=\"## Appendix X \" 'index($0,h)==1{f=1;next} f&&/^````/{if(o)exit;o=1;next} f&&o{print}' docs/handoffs/box-2-pass-2.md > FILE"]}
      ]
    },
    {
      "id": "F13", "rule": "R5", "line": 84, "handoff": "docs/handoffs/box-4-pass-1.md", "written": "before",
      "what": "One digit of a hash is changed",
      "edits": [
        {"at": 84, "was": "bab517fc42649cf2c3f518ee911504b1e6aef63bc30bd8c9451f9022b078c742  src/CritterCards/Singles/SellSingle.cs", "now": ["bab517fd42649cf2c3f518ee911504b1e6aef63bc30bd8c9451f9022b078c742  src/CritterCards/Singles/SellSingle.cs"]}
      ]
    },
    {
      "id": "F14", "rule": "R5", "line": 79, "handoff": "docs/handoffs/box-6-pass-1.md", "written": "before",
      "what": "One word of Appendix G is changed after its hash was taken",
      "edits": [
        {"at": 1057, "was": "/// Report a match runs on the shop's host, in Bobcat's step vocabulary. Each spec sends its command through Wolverine,", "now": ["/// Report a match runs in the shop's host, in Bobcat's step vocabulary. Each spec sends its command through Wolverine,"]}
      ]
    },
    {
      "id": "G01", "rule": "R1", "line": 193, "handoff": "docs/handoffs/box-2-pass-2.md", "written": "after",
      "what": "Appendix C's heading has a colon after the letter in place of the em dash.",
      "edits": [
        {"at": 193, "was": "## Appendix C — `tests/CritterCards.Specs/SellSingleSpecs.cs`", "now": ["## Appendix C: `tests/CritterCards.Specs/SellSingleSpecs.cs`"]}
      ]
    },
    {
      "id": "G02", "rule": "R1", "line": 1071, "handoff": "docs/handoffs/box-4-pass-4.md", "written": "after",
      "what": "The heading \"Report skeleton\" is written as \"Report form\".",
      "edits": [
        {"at": 1071, "was": "## Report skeleton", "now": ["## Report form"]}
      ]
    },
    {
      "id": "G03", "rule": "R1", "line": 321, "handoff": "docs/handoffs/box-3-pass-1.md", "written": "after",
      "what": "The skills log is given a level-2 heading of its own between Context and Constraints.",
      "edits": [
        {"at": 320, "was": "", "now": ["", "## Skills log", "", "One row for each run while this handoff was drafted is in the thread that wrote it.", ""]}
      ]
    },
    {
      "id": "G04", "rule": "R2", "line": 171, "handoff": "docs/handoffs/box-2-pass-3.md", "written": "after",
      "what": "Appendix A holds a second four-backtick block, the output its check prints, after the file's own.",
      "edits": [
        {"at": 167, "was": "````", "now": ["````", "", "Once these pins are in, the NuGet check prints:", "", "````text", "No newer version.", "````"]}
      ]
    },
    {
      "id": "G05", "rule": "R2", "line": 945, "handoff": "docs/handoffs/box-5-pass-1.md", "written": "after",
      "what": "Appendix G's file was pasted without its final newline, so its closing four backticks stand at the end of its last line.",
      "edits": [
        {"at": 945, "was": "}", "now": ["}````"]},
        {"at": 946, "was": "````", "now": []}
      ]
    },
    {
      "id": "G06", "rule": "R3", "line": 44, "handoff": "docs/handoffs/box-4-pass-2.md", "written": "after",
      "what": "Appendix D's heading line is deleted; its text, row and hash stay.",
      "edits": [
        {"at": 507, "was": "## Appendix D — `src/CritterCards/Credit/SellForCredit.cs`", "now": []},
        {"at": 508, "was": "", "now": []}
      ]
    },
    {
      "id": "G07", "rule": "R3", "line": 1255, "handoff": "docs/handoffs/box-6-pass-1.md", "written": "after",
      "what": "Appendix H's heading has the letter G, which the appendix before it already has.",
      "edits": [
        {"at": 1255, "was": "## Appendix H — `tests/CritterCards.Specs/TradeInForCreditSpecs.cs`", "now": ["## Appendix G — `tests/CritterCards.Specs/TradeInForCreditSpecs.cs`"]}
      ]
    },
    {
      "id": "G08", "rule": "R3", "line": 32, "handoff": "docs/handoffs/box-1-pass-5.md", "written": "after",
      "what": "Appendix D's row has the letter C, copied from the row above.",
      "edits": [
        {"at": 32, "was": "| D | `src/CritterCards/Refused.cs` | New: how a command is refused |", "now": ["| C | `src/CritterCards/Refused.cs` | New: how a command is refused |"]}
      ]
    },
    {
      "id": "G09", "rule": "R3", "line": 444, "handoff": "docs/handoffs/box-4-pass-3.md", "written": "after",
      "what": "Appendix C's heading was copied from Appendix B's and only its letter changed, so it names Appendix B's path.",
      "edits": [
        {"at": 444, "was": "## Appendix C — `src/CritterCards/Sealed/SealedShelfListing.cs`", "now": ["## Appendix C — `src/CritterCards/Singles/ShelfListing.cs`"]}
      ]
    },
    {
      "id": "G10", "rule": "R3", "line": 317, "handoff": "docs/handoffs/box-2-pass-4.md", "written": "after",
      "what": "A blank line stands before Appendix E's row, so the Task table ends before it and Appendix E has no row in the table.",
      "edits": [
        {"at": 32, "was": "| D | `tests/CritterCards.Specs/TodaysSalesSpecs.cs` | The spec written; now a regression spec |", "now": ["| D | `tests/CritterCards.Specs/TodaysSalesSpecs.cs` | The spec written; now a regression spec |", ""]}
      ]
    },
    {
      "id": "G11", "rule": "R4", "line": 24, "handoff": "docs/handoffs/box-2-pass-5.md", "written": "after",
      "what": "The awk line was pasted from a terminal with its \"$ \" prompt.",
      "edits": [
        {"at": 24, "was": "awk -v h=\"## Appendix X \" 'index($0,h)==1{f=1;next} f&&/^````/{if(o)exit;o=1;next} f&&o{print}' docs/handoffs/box-2-pass-5.md > FILE", "now": ["$ awk -v h=\"## Appendix X \" 'index($0,h)==1{f=1;next} f&&/^````/{if(o)exit;o=1;next} f&&o{print}' docs/handoffs/box-2-pass-5.md > FILE"]}
      ]
    },
    {
      "id": "G12", "rule": "R4", "line": 37, "handoff": "docs/handoffs/box-5-pass-2.md", "written": "after",
      "what": "An editor turned the awk line's double quotes into curly ones.",
      "edits": [
        {"at": 37, "was": "awk -v h=\"## Appendix X \" 'index($0,h)==1{f=1;next} f&&/^````/{if(o)exit;o=1;next} f&&o{print}' docs/handoffs/box-5-pass-2.md > FILE", "now": ["awk -v h=“## Appendix X ” 'index($0,h)==1{f=1;next} f&&/^````/{if(o)exit;o=1;next} f&&o{print}' docs/handoffs/box-5-pass-2.md > FILE"]}
      ]
    },
    {
      "id": "G13", "rule": "R5", "line": 80, "handoff": "docs/handoffs/box-3-pass-2.md", "written": "after",
      "what": "The hash of Appendix D is cut to its first 12 digits and an ellipsis.",
      "edits": [
        {"at": 80, "was": "0cf3eea2cd742a09e003b30a7f7a3668351b46baba1f244db513a7a2fd50547b  src/CritterCards/Credit/SellForCredit.cs", "now": ["0cf3eea2cd74…  src/CritterCards/Credit/SellForCredit.cs"]}
      ]
    },
    {
      "id": "G14", "rule": "R5", "line": 83, "handoff": "docs/handoffs/box-4-pass-1.md", "written": "after",
      "what": "Appendix D was hashed again after an edit and the new line added under the old one, which was left in the list.",
      "edits": [
        {"at": 83, "was": "885641f50375121940b2a6918786acb55a74d66c5f60b92a6cc65dc869dc30be  src/CritterCards/Singles/StockSingles.cs", "now": ["0bd9273aad18e75254f994a4f55b63f69eff59a841963e112b0b0c15ccf322c2  src/CritterCards/Singles/StockSingles.cs", "885641f50375121940b2a6918786acb55a74d66c5f60b92a6cc65dc869dc30be  src/CritterCards/Singles/StockSingles.cs"]}
      ]
    },
    {
      "id": "G15", "rule": "R1", "line": 537, "handoff": "docs/handoffs/box-4-pass-1.md", "written": "after",
      "what": "Appendix E's heading has no letter: it was left out when the appendix was put in.",
      "edits": [
        {"at": 537, "was": "## Appendix E — `src/CritterCards/Singles/SellSingle.cs`", "now": ["## Appendix — `src/CritterCards/Singles/SellSingle.cs`"]}
      ]
    },
    {
      "id": "G16", "rule": "R1", "line": 1773, "handoff": "docs/handoffs/box-6-pass-1.md", "written": "after",
      "what": "Appendix J was put at the end of the file, after the report skeleton (its appendix is Markdown).",
      "edits": [
        {"at": 1702, "was": "## Appendix J — `docs/state.md`", "now": []},
        {"at": 1703, "was": "", "now": []},
        {"at": 1704, "was": "````markdown", "now": []},
        {"at": 1705, "was": "# State", "now": []},
        {"at": 1706, "was": "", "now": []},
        {"at": 1707, "was": "*Rewritten in place. Kept to one page. `scripts/state-page.cs` rewrites the slice stages and the ledger; the rest is rewritten by hand.*", "now": []},
        {"at": 1708, "was": "", "now": []},
        {"at": 1709, "was": "## Box", "now": []},
        {"at": 1710, "was": "", "now": []},
        {"at": 1711, "was": "Box 6 is open, the last of v2's three, in three sessions, ruled on 2026-12-15. V2 reached its exit that day, with every slice on Wolverine, each command with an HTTP endpoint, chapter 4 run end to end and all 195 specs green at `bde181f`, and box 6 readies CritterCards to be made public. Its deliverable is the repo ready to go public, and its good states, cut from the bottom, are:", "now": []},
        {"at": 1712, "was": "", "now": []},
        {"at": 1713, "was": "1. The public-release files on `main`: the README rewritten for v2, CI on every push to `main`, `SECURITY.md`, `CONTRIBUTING.md`, the Code of Conduct and two issue forms. Met by box 6's first pull request.", "now": []},
        {"at": 1714, "was": "2. The four gaps box 5 left, closed in one pass on Erik's PC, with every spec green. Met by box 6, pass 1.", "now": []},
        {"at": 1715, "was": "3. Each chapter's Event Model in `docs/`. Met by pull request 54: each chapter drawn in `docs/event-model/` from a snapshot of the canvas, and the whole model on the README.", "now": []},
        {"at": 1716, "was": "", "now": []},
        {"at": 1717, "was": "V2 closes when box 6 does. Making the repo public is Erik's step, after it.", "now": []},
        {"at": 1718, "was": "", "now": []},
        {"at": 1719, "was": "Box 5 is closed, ruled on 2026-12-14, with its one good state met at `fb80b65`, in three sessions: chapter 4, in-store events, built end to end in three passes, every slice Green. With pull requests 43 and 44, the calendar and registration: schedule a tournament, see upcoming tournaments, register for a tournament and close registration, with see today's sales counting entry fees. With pull requests 46 and 47, the night itself: pair a round, report a match, drop a player and see the pairings and standings. With pull requests 49 and 50, finish a tournament, with see store credit counting prizes. Four gaps it left open went into the next box's first handoff, and box 6, pass 1 closed them.", "now": []},
        {"at": 1720, "was": "", "now": []},
        {"at": 1721, "was": "Box 4 is closed, ruled on 2026-12-14, with its deliverable and all six of its good states met, in four of its seven sessions: chapters 1 and 2 on Wolverine, each command with an HTTP endpoint and its specs green, in-store events modelled as chapter 4 and declared, the views on GET endpoints, and chapter 3's trade-ins on the newer idioms.", "now": []},
        {"at": 1722, "was": "", "now": []},
        {"at": 1723, "was": "CritterCards' v1 reached exit when box 3 closed, on 2026-12-10: counter sales and trade-ins run end to end, with every slice's specs green. V2's goal, exit and cap are in `docs/charter.md`. Its backlog is `docs/cut-list.md`, `docs/tooling-triggers.md` and the open items below, each row with its trigger.", "now": []},
        {"at": 1724, "was": "", "now": []},
        {"at": 1725, "was": "## Ledger", "now": []},
        {"at": 1726, "was": "", "now": []},
        {"at": 1727, "was": "| Box | Session | Date | Outcome |", "now": []},
        {"at": 1728, "was": "|---|---|---|---|", "now": []},
        {"at": 1729, "was": "| 1 | 1 | 2026-12-08 | The PR 1 merge, the pass 2 handoff and pass 2: good state 2 |", "now": []},
        {"at": 1730, "was": "| 1 | 2 | 2026-12-08 | The charter cards and pass 3: good state 3 |", "now": []},
        {"at": 1731, "was": "| 1 | 3 | 2026-12-08 | The modelling session and the pass 4 handoff |", "now": []},
        {"at": 1732, "was": "| 1 | 4 | 2026-12-08 | Pass 4, the pass 5 handoff and pass 5: good states 4 and 5 |", "now": []},
        {"at": 1733, "was": "| 1 | 5 | 2026-12-08 | The retrospective, as box 1's close |", "now": []},
        {"at": 1734, "was": "| 2 | 1 | 2026-12-08 | The box 2 plan, the pass 1 handoff and pass 1: good state 1 |", "now": []},
        {"at": 1735, "was": "| 2 | 2 | 2026-12-08 | The Sell a single handoff and pass 2 |", "now": []},
        {"at": 1736, "was": "| 2 | 3 | 2026-12-08 | The PR 13 merge and Sell a single's retrospective: good state 2 |", "now": []},
        {"at": 1737, "was": "| 2 | 4 | 2026-12-09 | The See the shelf handoff, pass 3, their merges and See the shelf's retrospective: good state 3 |", "now": []},
        {"at": 1738, "was": "| 2 | 5 | 2026-12-09 | The See today's sales handoff, pass 4, their merges and See today's sales' retrospective: good state 4 |", "now": []},
        {"at": 1739, "was": "| 2 | 6 | 2026-12-09 | The sealed product modelling session, with sealed product declared: good state 5 |", "now": []},
        {"at": 1740, "was": "| 2 | 7 | 2026-12-10 | The sealed product handoff, pass 5, their merges and sealed product's retrospective: good state 6 |", "now": []},
        {"at": 1741, "was": "| 3 | 1 | 2026-12-10 | The box 3 plan and box 3's first pull request: good state 1 |", "now": []},
        {"at": 1742, "was": "| 3 | 2 | 2026-12-10 | The trade-ins modelling session, with trade-ins declared: good states 2 and 3 |", "now": []},
        {"at": 1743, "was": "| 3 | 3 | 2026-12-10 | The trade in for cash handoff, pass 1, their merges and trade in for cash's retrospective: good state 4 |", "now": []},
        {"at": 1744, "was": "| 3 | 4 | 2026-12-10 | The store credit handoff, pass 2, their merges and the store credit retrospective: good state 5 |", "now": []},
        {"at": 1745, "was": "| 3 | 5 | 2026-12-10 | The box 3 retrospective and the closing pull request, as CritterCards' close |", "now": []},
        {"at": 1746, "was": "| 4 | 1 | 2026-12-11 | The v2 plan and box 4's first pull request: good state 1 |", "now": []},
        {"at": 1747, "was": "| 4 | 2 | 2026-12-11 | The three Wolverine passes, for chapter 1, chapter 2 and the views, their handoffs and merges: good states 2, 3 and 5 |", "now": []},
        {"at": 1748, "was": "| 4 | 3 | 2026-12-12 | The Wolverine move retrospective and the in-store events modelling session, with in-store events declared: good state 4 |", "now": []},
        {"at": 1749, "was": "| 4 | 4 | 2026-12-13 | The pass 4 handoff, pass 4, their merges, its retrospective and retrospectives in the repo: good state 6, and box 4's close |", "now": []},
        {"at": 1750, "was": "| 5 | 1 | 2026-12-13 | Box 5's plan, the pass 1 handoff, pass 1, their merges and its retrospective |", "now": []},
        {"at": 1751, "was": "| 5 | 2 | 2026-12-14 | The pass 2 handoff, pass 2, their merges and its retrospective |", "now": []},
        {"at": 1752, "was": "| 5 | 3 | 2026-12-14 | The pass 3 handoff, pass 3, their merges and its retrospective: good state 1, and box 5's close |", "now": []},
        {"at": 1753, "was": "| 6 | 1 | 2026-12-15 | The ruling on v2's exit, box 6's plan, box 6's first pull request and the Event Model in `docs/`: good states 1 and 3 |", "now": []},
        {"at": 1754, "was": "", "now": []},
        {"at": 1755, "was": "## Open items", "now": []},
        {"at": 1756, "was": "", "now": []},
        {"at": 1757, "was": "| Item | Trigger |", "now": []},
        {"at": 1758, "was": "|---|---|", "now": []},
        {"at": 1759, "was": "| WolverineFx.Postgresql, not yet pinned | A project first needs it; it is pinned at the newest on NuGet |", "now": []},
        {"at": 1760, "was": "| The PostgreSQL image, `postgres:19.0` | Its next patch or major release; moving it is a ruled step |", "now": []},
        {"at": 1761, "was": "| `docs/constraints.md`, carried from Erik's guide | Erik shares the guide |", "now": []},
        {"at": 1762, "was": "", "now": []},
        {"at": 1763, "was": "## Slice stages", "now": []},
        {"at": 1764, "was": "", "now": []},
        {"at": 1765, "was": "Chapter 1 tells a single's story, from shelf to counter sale, in four slices. Chapter 2 tells sealed product's, in three new slices, and changes See today's sales so that it counts sealed product sold too. Chapter 3 tells trade-ins', in four new slices, and changes See the shelf so that it counts copies traded in. Chapter 4 tells in-store events', a tournament from the calendar to its prizes, in nine new slices, and changes See store credit so that it counts prizes and See today's sales so that it counts cash entry fees. Each row gives the stage of the slice's latest change.", "now": []},
        {"at": 1766, "was": "", "now": []},
        {"at": 1767, "was": "| Slice | Spec class | Stage |", "now": []},
        {"at": 1768, "was": "|---|---|---|", "now": []},
        {"at": 1769, "was": "| Stock singles | `StockSinglesSpecs` | Green |", "now": []},
        {"at": 1770, "was": "| See the shelf | `ShelfListingSpecs` | Green |", "now": []},
        {"at": 1771, "was": "| Sell a single | `SellSingleSpecs` | Green |", "now": []},
        {"at": 1772, "was": "| See today's sales | `TodaysSalesSpecs` | Green |", "now": []},
        {"at": 1773, "was": "| Stock sealed product | `StockSealedSpecs` | Green |", "now": []},
        {"at": 1774, "was": "| See sealed on the shelf | `SealedShelfSpecs` | Green |", "now": []},
        {"at": 1775, "was": "| Sell sealed product | `SellSealedSpecs` | Green |", "now": []},
        {"at": 1776, "was": "| Trade in for cash | `TradeInForCashSpecs` | Green |", "now": []},
        {"at": 1777, "was": "| Trade in for store credit | `TradeInForCreditSpecs` | Green |", "now": []},
        {"at": 1778, "was": "| See store credit | `StoreCreditSpecs` | Green |", "now": []},
        {"at": 1779, "was": "| Sell for store credit | `SellForCreditSpecs` | Green |", "now": []},
        {"at": 1780, "was": "| Schedule a tournament | `ScheduleTournamentSpecs` | Green |", "now": []},
        {"at": 1781, "was": "| See upcoming tournaments | `UpcomingTournamentsSpecs` | Green |", "now": []},
        {"at": 1782, "was": "| Register for a tournament | `RegisterForTournamentSpecs` | Green |", "now": []},
        {"at": 1783, "was": "| Close registration | `CloseRegistrationSpecs` | Green |", "now": []},
        {"at": 1784, "was": "| Pair a round | `PairRoundSpecs` | Green |", "now": []},
        {"at": 1785, "was": "| Report a match | `ReportMatchSpecs` | Green |", "now": []},
        {"at": 1786, "was": "| Drop a player | `DropPlayerSpecs` | Green |", "now": []},
        {"at": 1787, "was": "| See the pairings and standings | `StandingsSpecs` | Green |", "now": []},
        {"at": 1788, "was": "| Finish a tournament | `FinishTournamentSpecs` | Green |", "now": []},
        {"at": 1789, "was": "", "now": []},
        {"at": 1790, "was": "## Pinned list", "now": []},
        {"at": 1791, "was": "", "now": []},
        {"at": 1792, "was": "Empty.", "now": []},
        {"at": 1793, "was": "````", "now": []},
        {"at": 1794, "was": "", "now": []},
        {"at": 1864, "was": "````", "now": ["````", "", "## Appendix J — `docs/state.md`", "", "````markdown", "# State", "", "*Rewritten in place. Kept to one page. `scripts/state-page.cs` rewrites the slice stages and the ledger; the rest is rewritten by hand.*", "", "## Box", "", "Box 6 is open, the last of v2's three, in three sessions, ruled on 2026-12-15. V2 reached its exit that day, with every slice on Wolverine, each command with an HTTP endpoint, chapter 4 run end to end and all 195 specs green at `bde181f`, and box 6 readies CritterCards to be made public. Its deliverable is the repo ready to go public, and its good states, cut from the bottom, are:", "", "1. The public-release files on `main`: the README rewritten for v2, CI on every push to `main`, `SECURITY.md`, `CONTRIBUTING.md`, the Code of Conduct and two issue forms. Met by box 6's first pull request.", "2. The four gaps box 5 left, closed in one pass on Erik's PC, with every spec green. Met by box 6, pass 1.", "3. Each chapter's Event Model in `docs/`. Met by pull request 54: each chapter drawn in `docs/event-model/` from a snapshot of the canvas, and the whole model on the README.", "", "V2 closes when box 6 does. Making the repo public is Erik's step, after it.", "", "Box 5 is closed, ruled on 2026-12-14, with its one good state met at `fb80b65`, in three sessions: chapter 4, in-store events, built end to end in three passes, every slice Green. With pull requests 43 and 44, the calendar and registration: schedule a tournament, see upcoming tournaments, register for a tournament and close registration, with see today's sales counting entry fees. With pull requests 46 and 47, the night itself: pair a round, report a match, drop a player and see the pairings and standings. With pull requests 49 and 50, finish a tournament, with see store credit counting prizes. Four gaps it left open went into the next box's first handoff, and box 6, pass 1 closed them.", "", "Box 4 is closed, ruled on 2026-12-14, with its deliverable and all six of its good states met, in four of its seven sessions: chapters 1 and 2 on Wolverine, each command with an HTTP endpoint and its specs green, in-store events modelled as chapter 4 and declared, the views on GET endpoints, and chapter 3's trade-ins on the newer idioms.", "", "CritterCards' v1 reached exit when box 3 closed, on 2026-12-10: counter sales and trade-ins run end to end, with every slice's specs green. V2's goal, exit and cap are in `docs/charter.md`. Its backlog is `docs/cut-list.md`, `docs/tooling-triggers.md` and the open items below, each row with its trigger.", "", "## Ledger", "", "| Box | Session | Date | Outcome |", "|---|---|---|---|", "| 1 | 1 | 2026-12-08 | The PR 1 merge, the pass 2 handoff and pass 2: good state 2 |", "| 1 | 2 | 2026-12-08 | The charter cards and pass 3: good state 3 |", "| 1 | 3 | 2026-12-08 | The modelling session and the pass 4 handoff |", "| 1 | 4 | 2026-12-08 | Pass 4, the pass 5 handoff and pass 5: good states 4 and 5 |", "| 1 | 5 | 2026-12-08 | The retrospective, as box 1's close |", "| 2 | 1 | 2026-12-08 | The box 2 plan, the pass 1 handoff and pass 1: good state 1 |", "| 2 | 2 | 2026-12-08 | The Sell a single handoff and pass 2 |", "| 2 | 3 | 2026-12-08 | The PR 13 merge and Sell a single's retrospective: good state 2 |", "| 2 | 4 | 2026-12-09 | The See the shelf handoff, pass 3, their merges and See the shelf's retrospective: good state 3 |", "| 2 | 5 | 2026-12-09 | The See today's sales handoff, pass 4, their merges and See today's sales' retrospective: good state 4 |", "| 2 | 6 | 2026-12-09 | The sealed product modelling session, with sealed product declared: good state 5 |", "| 2 | 7 | 2026-12-10 | The sealed product handoff, pass 5, their merges and sealed product's retrospective: good state 6 |", "| 3 | 1 | 2026-12-10 | The box 3 plan and box 3's first pull request: good state 1 |", "| 3 | 2 | 2026-12-10 | The trade-ins modelling session, with trade-ins declared: good states 2 and 3 |", "| 3 | 3 | 2026-12-10 | The trade in for cash handoff, pass 1, their merges and trade in for cash's retrospective: good state 4 |", "| 3 | 4 | 2026-12-10 | The store credit handoff, pass 2, their merges and the store credit retrospective: good state 5 |", "| 3 | 5 | 2026-12-10 | The box 3 retrospective and the closing pull request, as CritterCards' close |", "| 4 | 1 | 2026-12-11 | The v2 plan and box 4's first pull request: good state 1 |", "| 4 | 2 | 2026-12-11 | The three Wolverine passes, for chapter 1, chapter 2 and the views, their handoffs and merges: good states 2, 3 and 5 |", "| 4 | 3 | 2026-12-12 | The Wolverine move retrospective and the in-store events modelling session, with in-store events declared: good state 4 |", "| 4 | 4 | 2026-12-13 | The pass 4 handoff, pass 4, their merges, its retrospective and retrospectives in the repo: good state 6, and box 4's close |", "| 5 | 1 | 2026-12-13 | Box 5's plan, the pass 1 handoff, pass 1, their merges and its retrospective |", "| 5 | 2 | 2026-12-14 | The pass 2 handoff, pass 2, their merges and its retrospective |", "| 5 | 3 | 2026-12-14 | The pass 3 handoff, pass 3, their merges and its retrospective: good state 1, and box 5's close |", "| 6 | 1 | 2026-12-15 | The ruling on v2's exit, box 6's plan, box 6's first pull request and the Event Model in `docs/`: good states 1 and 3 |", "", "## Open items", "", "| Item | Trigger |", "|---|---|", "| WolverineFx.Postgresql, not yet pinned | A project first needs it; it is pinned at the newest on NuGet |", "| The PostgreSQL image, `postgres:19.0` | Its next patch or major release; moving it is a ruled step |", "| `docs/constraints.md`, carried from Erik's guide | Erik shares the guide |", "", "## Slice stages", "", "Chapter 1 tells a single's story, from shelf to counter sale, in four slices. Chapter 2 tells sealed product's, in three new slices, and changes See today's sales so that it counts sealed product sold too. Chapter 3 tells trade-ins', in four new slices, and changes See the shelf so that it counts copies traded in. Chapter 4 tells in-store events', a tournament from the calendar to its prizes, in nine new slices, and changes See store credit so that it counts prizes and See today's sales so that it counts cash entry fees. Each row gives the stage of the slice's latest change.", "", "| Slice | Spec class | Stage |", "|---|---|---|", "| Stock singles | `StockSinglesSpecs` | Green |", "| See the shelf | `ShelfListingSpecs` | Green |", "| Sell a single | `SellSingleSpecs` | Green |", "| See today's sales | `TodaysSalesSpecs` | Green |", "| Stock sealed product | `StockSealedSpecs` | Green |", "| See sealed on the shelf | `SealedShelfSpecs` | Green |", "| Sell sealed product | `SellSealedSpecs` | Green |", "| Trade in for cash | `TradeInForCashSpecs` | Green |", "| Trade in for store credit | `TradeInForCreditSpecs` | Green |", "| See store credit | `StoreCreditSpecs` | Green |", "| Sell for store credit | `SellForCreditSpecs` | Green |", "| Schedule a tournament | `ScheduleTournamentSpecs` | Green |", "| See upcoming tournaments | `UpcomingTournamentsSpecs` | Green |", "| Register for a tournament | `RegisterForTournamentSpecs` | Green |", "| Close registration | `CloseRegistrationSpecs` | Green |", "| Pair a round | `PairRoundSpecs` | Green |", "| Report a match | `ReportMatchSpecs` | Green |", "| Drop a player | `DropPlayerSpecs` | Green |", "| See the pairings and standings | `StandingsSpecs` | Green |", "| Finish a tournament | `FinishTournamentSpecs` | Green |", "", "## Pinned list", "", "Empty.", "````"]}
      ]
    },
    {
      "id": "G17", "rule": "R2", "line": 351, "handoff": "docs/handoffs/box-2-pass-2.md", "written": "after",
      "what": "Appendix E's opening line stands above its heading in place of below it (its appendix is Markdown).",
      "edits": [
        {"at": 351, "was": "## Appendix E — `docs/glossary.md`", "now": ["````markdown"]},
        {"at": 353, "was": "````markdown", "now": ["## Appendix E — `docs/glossary.md`"]}
      ]
    },
    {
      "id": "G18", "rule": "R2", "line": 320, "handoff": "docs/handoffs/box-2-pass-1.md", "written": "after",
      "what": "Appendix E, which is Markdown, is fenced with four tildes in place of four backticks.",
      "edits": [
        {"at": 320, "was": "````markdown", "now": ["~~~~markdown"]},
        {"at": 388, "was": "````", "now": ["~~~~"]}
      ]
    },
    {
      "id": "G19", "rule": "R3", "line": 44, "handoff": "docs/handoffs/box-5-pass-3.md", "written": "after",
      "what": "A hard wrap broke Appendix E's row in two; in Markdown the second half is a row of its own, with no appendix, and the rows after it stay in the table.",
      "edits": [
        {"at": 43, "was": "| E | `tests/CritterCards.Specs/FridayNight.cs` | Riley and Quinn by name, an entry for a tournament under way, the night of eight players, and prizes |", "now": ["| E | `tests/CritterCards.Specs/FridayNight.cs` | Riley and Quinn by name, an entry for a tournament under way,", "the night of eight players, and prizes |"]}
      ]
    },
    {
      "id": "G20", "rule": "R4", "line": 35, "handoff": "docs/handoffs/box-4-pass-3.md", "written": "after",
      "what": "The awk line's quotes were moved to hold the whole of -v's value: \"h=## Appendix X \".",
      "edits": [
        {"at": 35, "was": "awk -v h=\"## Appendix X \" 'index($0,h)==1{f=1;next} f&&/^````/{if(o)exit;o=1;next} f&&o{print}' docs/handoffs/box-4-pass-3.md > FILE", "now": ["awk -v \"h=## Appendix X \" 'index($0,h)==1{f=1;next} f&&/^````/{if(o)exit;o=1;next} f&&o{print}' docs/handoffs/box-4-pass-3.md > FILE"]}
      ]
    },
    {
      "id": "G21", "rule": "R5", "line": 62, "handoff": "docs/handoffs/box-1-pass-5.md", "written": "after",
      "what": "The line for Appendix L was copied from the one above and given its own hash, but it still has Appendix K's path (both are Markdown).",
      "edits": [
        {"at": 62, "was": "2f32d1d2db119480dbe1363faa174f5783c37188daf5201959b31a8a516c9da0  docs/glossary.md", "now": ["2f32d1d2db119480dbe1363faa174f5783c37188daf5201959b31a8a516c9da0  docs/rulings.md"]}
      ]
    },
    {
      "id": "G22", "rule": "R5", "line": 85, "handoff": "docs/handoffs/box-3-pass-1.md", "written": "after",
      "what": "The author wrote \"(new file)\" after the path on one line of the hash list.",
      "edits": [
        {"at": 85, "was": "e19a9416d9a3fc2648252ec489543a8199799194e4d48b70ca1b003020d5bdf9  tests/CritterCards.Specs/ShopHost.cs", "now": ["e19a9416d9a3fc2648252ec489543a8199799194e4d48b70ca1b003020d5bdf9  tests/CritterCards.Specs/ShopHost.cs  (new file)"]}
      ]
    }
  ]
}
````

## Appendix C — `scripts/handoff-lint-evals.cs`

````csharp
// The eval run for handoff-lint: its hard EC, H1 to H12 of docs/skills/handoff-lint/ec.md, each as a check.
// Run at the repo root, in Git Bash or on Linux, since H1 runs awk: dotnet run scripts/handoff-lint-evals.cs
// Its cases are data, in docs/skills/handoff-lint/evals.json: the handoffs by commit and path, the seeded faults as
// edits, and the known findings.
// Exit code: 0 when every hard EC passes, 1 when one fails, 2 when the run cannot start.
// It changes nothing in the repo: it builds the tool and writes each faulted copy in a temporary folder, then deletes it.

using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

const string Tool = "scripts/handoff-lint.cs";
const string Skill = ".claude/skills/handoff-lint/SKILL.md";
const string Criteria = "docs/skills/handoff-lint/ec.md";
const string Cases = "docs/skills/handoff-lint/evals.json";
const string Rulings = "docs/rulings.md";

Console.OutputEncoding = new UTF8Encoding(false);
foreach (var file in new[] { Criteria, Cases, Rulings, Tool, Skill })
    if (!File.Exists(file))
    {
        Console.Error.WriteLine($"The eval run cannot start: there is no {file}.");
        return 2;
    }

var temp = Directory.CreateTempSubdirectory("handoff-lint-evals-").FullName;
try
{
    var build = Run("dotnet", ".", "build", Tool, "-o", Path.Combine(temp, "tool"));
    if (build.Exit != 0)
    {
        Console.Error.WriteLine($"The eval run cannot start: {Tool} does not build.\n{build.Text}");
        return 2;
    }
    var before = State();

    var source = File.ReadAllText(Tool);
    using var json = JsonDocument.Parse(File.ReadAllText(Cases));
    var cases = json.RootElement;
    var handoffs = cases.GetProperty("handoffs").EnumerateArray().Select(h => new Handoff(
        Text(h, "path"), Text(h, "base"), h.TryGetProperty("templateAt", out var at) ? at.GetString() : null)).ToList();
    var known = cases.GetProperty("knownFindings").EnumerateArray().ToList();
    var outputs = new List<string>();
    var results = new List<(string Id, string Says, List<string> Wrong)>();

    // One run of the tool on each handoff in scope, which H2, H6 and H8 read. Runs on many files go side by side.
    var texts = handoffs.ToDictionary(h => h, h => Encoding.UTF8.GetString(Blob(h.Base, h.Path)));
    var runs = handoffs.AsParallel().ToDictionary(h => h, h => Lint(h.Arguments));

    // H1. The awk line itself, taken from each handoff, against the tool's own reading.
    {
        var read = handoffs.AsParallel().AsOrdered().Select(h =>
        {
            var copy = Write(Path.Combine("awk", Path.GetFileName(h.Path)), texts[h]);
            var program = Regex.Match(texts[h], "^awk -v h=\"## Appendix X \" '(.+)' ", RegexOptions.Multiline).Groups[1].Value;
            var placed = new List<string>();
            foreach (var (letter, path) in RowsOf(texts[h]))
                placed.Add($"{Sha(Run("awk", ".", "-v", $"h=## Appendix {letter} ", program, copy).Bytes)}  {path}");
            var own = Lines(Run(ToolPath(), ".", [.. h.Arguments, "--hashes"]).Text);
            return (placed.Count, Wrong: placed.Except(own).Concat(own.Except(placed)).Select(l => $"{h.Path}: {l}").ToList());
        }).ToList();
        var count = read.Sum(r => r.Count);
        var wrong = read.SelectMany(r => r.Wrong).ToList();
        var expected = cases.GetProperty("appendices").GetInt32();
        if (count != expected) wrong.Add($"{count} appendices were placed, not {expected}");
        results.Add(("H1", $"{count} appendices in {handoffs.Count} handoffs are what the awk line places", wrong));
    }

    // H2. Every hash agrees with its appendix or is noted, with no path excused in the source.
    {
        var wrong = new List<string>();
        var (agree, noted) = (0, 0);
        foreach (var h in handoffs)
        {
            var paths = RowsOf(texts[h]).Select(r => r.Path).ToHashSet();
            var listed = Regex.Matches(texts[h], "^[0-9a-f]{64}  (.+)$", RegexOptions.Multiline).Select(m => m.Groups[1].Value).ToList();
            wrong.AddRange(Found(runs[h].Text).Where(f => f.Rule == "R5").Select(f => f.Text));
            foreach (var path in listed)
            {
                if (source.Contains(path)) wrong.Add($"{Tool} names {path}");
                if (paths.Contains(path)) agree++;
                else if (runs[h].Text.Contains($": note: {path}: no appendix: checked only with --against")) noted++;
                else wrong.Add($"{h.Path}: {path} has no appendix and no note");
            }
        }
        results.Add(("H2", $"{agree} hashes agree with their appendices, and {noted} are noted as having none", wrong));
    }

    // H3. The hash list against a commit.
    {
        var wrong = new List<string>();
        var against = cases.GetProperty("against").EnumerateArray().ToList();
        foreach (var c in against)
        {
            var (path, commit) = (Text(c, "path"), Text(c, "commit"));
            var output = Lint([path, "--base", Text(c, "base"), "--against", commit]).Text;
            foreach (var verdict in new[] { "same", "different", "absent" })
            {
                var says = Regex.Matches(output, $@"^\S+:\d+: (?:note|R5): {verdict} at \w+: (\S+)", RegexOptions.Multiline)
                    .Select(m => m.Groups[1].Value).Order(StringComparer.Ordinal);
                var expected = c.GetProperty(verdict).EnumerateArray().Select(p => p.GetString()!).Order(StringComparer.Ordinal);
                if (!says.SequenceEqual(expected)) wrong.Add($"{path} at {commit}: {verdict} is {string.Join(", ", says)}");
            }
        }
        results.Add(("H3", $"{against.Count} handoffs against a commit give the files the same, different and absent", wrong));
    }

    // H4. A pass that edits a placed file and its hash too, made in a clone.
    {
        var wrong = new List<string>();
        var c = cases.GetProperty("editedPass");
        var (path, file, clone) = (Text(c, "path"), Text(c, "file"), Path.Combine(temp, "clone"));
        Must(Run("git", ".", "clone", "--quiet", "--no-checkout", ".", clone));
        Must(Run("git", clone, "checkout", "--quiet", Text(c, "from")));
        var (handoff, placed) = (Path.Combine(clone, path), Path.Combine(clone, file));
        var was = Sha(File.ReadAllBytes(placed));
        File.AppendAllText(placed, "// A line the pass added.\n");
        File.WriteAllText(handoff, File.ReadAllText(handoff).Replace(was, Sha(File.ReadAllBytes(placed))));
        Must(Run("git", clone, "-c", "user.name=evals", "-c", "user.email=evals@localhost", "-c", "commit.gpgsign=false",
            "commit", "--quiet", "--all", "--message", "A placed file and its hash, both edited"));
        var run = Run(ToolPath(), clone, path, "--base", Text(c, "base"), "--against", "HEAD");
        outputs.Add(run.Text);
        var found = Found(run.Text);
        var line = c.GetProperty("line").GetInt32();
        if (found.Count != 2 || found.Any(f => f.Rule != "R5" || f.Line != line)
            || !found.Any(f => f.Text.Contains(file)) || !found.Any(f => f.Text.Contains("this handoff")))
            wrong.Add(run.Text);
        results.Add(("H4", "a pass that edits a placed file and its hash is found, in the file and in the handoff", wrong));
    }

    // H5. Each seeded fault, as a draft, against the template its handoff was written to.
    {
        var wrong = new List<string>();
        var faults = cases.GetProperty("seededFaults").EnumerateArray().ToList();
        wrong.AddRange(faults.AsParallel().AsOrdered().SelectMany(f =>
        {
            var (id, rule, line) = (Text(f, "id"), Text(f, "rule"), f.GetProperty("line").GetInt32());
            var h = handoffs.Single(x => x.Path == Text(f, "handoff"));
            var lines = texts[h].Split('\n').ToList();
            foreach (var e in f.GetProperty("edits").EnumerateArray().Reverse())
            {
                var at = e.GetProperty("at").GetInt32() - 1;
                if (lines[at] != Text(e, "was")) return [$"{id}: line {at + 1} of {h.Path} is not what the edit expects"];
                lines.RemoveAt(at);
                lines.InsertRange(at, e.GetProperty("now").EnumerateArray().Select(l => l.GetString()!));
            }
            var copy = Write(Path.Combine(id, Path.GetFileName(h.Path)), string.Join('\n', lines));
            var found = Found(Lint([copy, "--template-at", h.Base]).Text);
            return found.Count == 1 && found[0].Rule == rule && found[0].Line == line ? Array.Empty<string>()
                : [$"{id}: expected {rule} at line {line}, found {(found.Count == 0 ? "nothing" : string.Join("; ", found.Select(x => $"{x.Rule} at {x.Line}")))}"];
        }));
        var after = faults.Count(f => Text(f, "written") == "after");
        if (after * 2 < faults.Count) wrong.Add($"only {after} of {faults.Count} faults were written after the tool");
        results.Add(("H5", $"{faults.Count} seeded faults, {after} of them written after the tool, each give their one finding", wrong));
    }

    // H6. Nothing found on the real handoffs but the known findings, and each of those still found.
    {
        var expected = known.Select(k => $"{Text(k, "handoff")}:{k.GetProperty("line").GetInt32()}: {Text(k, "rule")}").ToList();
        var found = handoffs.SelectMany(h => Found(runs[h].Text)).Select(f => $"{f.Path}:{f.Line}: {f.Rule}").ToList();
        var wrong = found.Except(expected).Select(f => $"not a known finding: {f}")
            .Concat(expected.Except(found).Select(k => $"a known finding, not found: {k}")).ToList();
        results.Add(("H6", $"{handoffs.Count} handoffs give the {known.Count} known findings and no other", wrong));
    }

    // H7. Each known finding cites its ruling, by words that stand in the rulings.
    {
        var rulings = File.ReadAllText(Rulings);
        var wrong = known.Where(k => !rulings.Contains(Text(k, "ruling")))
            .Select(k => $"{Text(k, "handoff")}:{k.GetProperty("line").GetInt32()} cites no entry in {Rulings}").ToList();
        results.Add(("H7", $"{known.Count} known findings each cite an entry in {Rulings}", wrong));
    }

    // H8. The exit codes, the last one a finding and an unreadable commit together.
    {
        var clean = handoffs.First(h => known.All(k => Text(k, "handoff") != h.Path));
        var fault = handoffs.First(h => known.Any(k => Text(k, "handoff") == h.Path) && h.TemplateAt is null);
        var untemplated = handoffs.First(h => h.TemplateAt is not null);
        const string NoCommit = "0000000000000000000000000000000000000000";
        var tie = Lint([fault.Path, "--base", fault.Base, "--against", NoCommit]);
        (string Case, int Expected, int Exit)[] exits =
        [
            ("no findings", 0, runs[clean].Exit),
            ("findings", 1, runs[fault].Exit),
            ("no such handoff", 2, Lint(["docs/handoffs/box-0-pass-0.md"]).Exit),
            ("no template at the base commit", 2, Lint([untemplated.Path, "--base", untemplated.Base]).Exit),
            ("no such commit", 2, Lint([clean.Path, "--base", NoCommit]).Exit),
            ("a finding and no such commit", 2, tie.Exit),
        ];
        var wrong = exits.Where(e => e.Exit != e.Expected).Select(e => $"{e.Case}: exit {e.Exit}, not {e.Expected}").ToList();
        if (Found(tie.Text).Count == 0) wrong.Add("a finding and no such commit: the finding is not printed");
        results.Add(("H8", $"{exits.Length} exit codes are right, 2 winning over 1", wrong));
    }

    // H9. The repo is as it was, and the source has one way to start a program: git, with four commands that read.
    {
        var wrong = new List<string>();
        if (State() != before) wrong.Add("git status, the index or the refs changed during the run");
        var calls = Regex.Matches(source, "\\bRun\\(\"([a-z-]+)\"").Select(m => m.Groups[1].Value).Distinct().ToList();
        wrong.AddRange(calls.Except(["show", "cat-file", "rev-parse", "ls-tree"]).Select(c => $"{Tool} calls git {c}"));
        if (calls.Count == 0) wrong.Add($"no call to git was read from {Tool}");
        if (Regex.Count(source, @"\bRun\((?!"")") != 1) wrong.Add($"{Tool} has a call to git whose command is not written out");
        if (Regex.Count(source, @"\bProcess\.Start\(") != 1 || Regex.Count(source, @"new ProcessStartInfo\(""git""\)") != 1)
            wrong.Add($"{Tool} starts a program other than git, or in more than one place");
        wrong.AddRange(Regex.Matches(source, @"\b(File\.(?!Exists|Read)\w+|Directory\.\w+|FileStream|StreamWriter)").Select(m => $"{Tool} uses {m.Value}"));
        results.Add(("H9", $"nothing in the repo changed, and git is called only through {string.Join(", ", calls.Order(StringComparer.Ordinal))}", wrong));
    }

    // H10. Every line of every run is one the tool may print, and each finding quotes its rule from the EC's table.
    {
        var wrong = new List<string>();
        var rules = Regex.Matches(File.ReadAllText(Criteria), @"^\| (R\d) \| (.+?) \|", RegexOptions.Multiline)
            .ToDictionary(m => m.Groups[1].Value, m => m.Groups[2].Value);
        var total = 0;
        foreach (var output in outputs)
        {
            var findings = 0;
            foreach (var line in Lines(output))
            {
                if (Regex.Match(line, @"^\S.*:\d+: (R\d): .+ \(""([^""]+)""\)$") is { Success: true } m)
                {
                    findings++;
                    if (!rules.TryGetValue(m.Groups[1].Value, out var rule) || !rule.Contains(m.Groups[2].Value))
                        wrong.Add($"does not quote its rule: {line}");
                }
                else if (Regex.IsMatch(line, @"^(No findings\.|1 finding\.|\d+ findings\.)$"))
                {
                    if (line != (findings switch { 0 => "No findings.", 1 => "1 finding.", _ => $"{findings} findings." }))
                        wrong.Add($"{findings} findings, and the count says {line}");
                }
                else if (!Regex.IsMatch(line, @"^\S.*:\d+: note: |^\S.* (on disk|at \w{7}), against \S+ (on disk|at \w{7})$"))
                    wrong.Add($"not a line the tool may print: {line}");
            }
            total += findings;
        }
        results.Add(("H10", $"{total} findings in {outputs.Count} runs are each one line that quotes its rule", wrong));
    }

    results.Add(("H11", "the tool uses no NuGet package",
        Regex.IsMatch(source, @"^\s*#:package", RegexOptions.Multiline) ? [$"{Tool} has a #:package directive"] : []));
    results.Add(("H12", "the skill's front matter turns model invocation off",
        Regex.IsMatch(File.ReadAllText(Skill).Replace("\r\n", "\n"), @"\A---\n(?:(?!---\n).*\n)*disable-model-invocation: true\n")
            ? [] : [$"{Skill} does not have disable-model-invocation: true"]));

    foreach (var (id, says, wrong) in results)
    {
        Console.WriteLine($"{id,-4}{(wrong.Count == 0 ? "pass" : "FAIL")}  {says}");
        foreach (var w in wrong) Console.WriteLine($"          {w.TrimEnd().Replace("\n", "\n          ")}");
    }
    var passed = results.Count(r => r.Wrong.Count == 0);
    Console.WriteLine($"{passed} of {results.Count} hard EC pass.");
    return passed == results.Count ? 0 : 1;

    // Runs the tool on this repo and keeps what it printed for H10.
    Result Lint(string[] arguments)
    {
        var run = Run(ToolPath(), ".", arguments);
        lock (outputs) outputs.Add(run.Text);
        return run;
    }
}
catch (Exception e) when (e is CannotRun or JsonException or KeyNotFoundException or System.ComponentModel.Win32Exception)
{
    Console.Error.WriteLine($"The eval run cannot finish: {e.Message}");
    return 2;
}
finally
{
    // Git marks a clone's objects read-only, and Windows does not delete a read-only file.
    foreach (var file in Directory.EnumerateFiles(temp, "*", SearchOption.AllDirectories)) File.SetAttributes(file, FileAttributes.Normal);
    Directory.Delete(temp, recursive: true);
}

string ToolPath() => Path.Combine(temp, "tool", OperatingSystem.IsWindows() ? "handoff-lint.exe" : "handoff-lint");

string Write(string name, string text)
{
    var path = Path.Combine(temp, name);
    Directory.CreateDirectory(Path.GetDirectoryName(path)!);
    File.WriteAllText(path, text);
    return path.Replace('\\', '/');
}

static byte[] Blob(string commit, string path) => Must(Run("git", ".", "show", $"{commit}:{path}")).Bytes;

static string State() => string.Join('\n', Must(Run("git", ".", "status", "--porcelain")).Text,
    Must(Run("git", ".", "ls-files", "--stage")).Text, Must(Run("git", ".", "show-ref")).Text);

static Result Must(Result result) => result.Exit == 0 ? result : throw new CannotRun(result.Errors.Trim());

static string Text(JsonElement element, string name) => element.GetProperty(name).GetString()!;

static string Sha(byte[] bytes) => Convert.ToHexStringLower(SHA256.HashData(bytes));

static List<string> Lines(string text) => [.. text.Split('\n').Select(l => l.TrimEnd('\r')).Where(l => l.Length > 0)];

static List<(string Letter, string Path)> RowsOf(string text) =>
    [.. Regex.Matches(text, "^\\| ([A-Z]+) \\| `([^`]+)` \\|", RegexOptions.Multiline).Select(m => (m.Groups[1].Value, m.Groups[2].Value))];

static List<Finding> Found(string output) =>
    [.. Lines(output).Select(l => Regex.Match(l, @"^(.+):(\d+): (R\d): ")).Where(m => m.Success)
        .Select(m => new Finding(m.Groups[1].Value, int.Parse(m.Groups[2].Value), m.Groups[3].Value, m.Result("$_")))];

static Result Run(string program, string folder, params string[] arguments)
{
    var start = new ProcessStartInfo(program) { WorkingDirectory = folder, RedirectStandardOutput = true, RedirectStandardError = true };
    foreach (var a in arguments) start.ArgumentList.Add(a);
    using var process = Process.Start(start)!;
    var errors = process.StandardError.ReadToEndAsync();
    using var output = new MemoryStream();
    process.StandardOutput.BaseStream.CopyTo(output);
    process.WaitForExit();
    return new Result(process.ExitCode, output.ToArray(), errors.Result);
}

record Handoff(string Path, string Base, string? TemplateAt)
{
    public string[] Arguments => [Path, "--base", Base, .. TemplateAt is null ? [] : new[] { "--template-at", TemplateAt }];
}
record Finding(string Path, int Line, string Rule, string Text);
record Result(int Exit, byte[] Bytes, string Errors) { public string Text => Encoding.UTF8.GetString(Bytes); }
class CannotRun(string message) : Exception(message);
````

## Appendix D — `scripts/handoff-lint.cs`

````csharp
// handoff-lint: a handoff's structure and appendices against docs/handoffs/template.md, and the files a pass placed
// against the handoff's hash list. Its rules, R1 to R5, are in docs/skills/handoff-lint/ec.md.
// Run at the repo root:
//   dotnet run scripts/handoff-lint.cs -- <handoff>                                    a draft, as it stands on disk
//   dotnet run scripts/handoff-lint.cs -- <handoff> --base <commit>                    a frozen handoff, at its base commit
//   dotnet run scripts/handoff-lint.cs -- <handoff> --base <commit> --against <commit> and each file placed, at a commit
// The template is read where the handoff is: on disk for a draft, at the base commit for a frozen one.
// --template-at <commit> reads it at another commit. --hashes prints each appendix's hash and nothing else.
// Exit code: 0 with no findings, 1 with findings, 2 when the handoff, the template or a commit cannot be read; 2 wins.
// A finding is one line, "path:line: rule: message", and a note is one line that is not a finding.
// It changes nothing: it calls git only to read, through show, cat-file, rev-parse and ls-tree.

using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

const string TemplatePath = "docs/handoffs/template.md";

Console.OutputEncoding = new UTF8Encoding(false);
try
{
    var options = Options.Parse(args);
    var baseCommit = options.Base is null ? null : Git.Commit(options.Base);
    if (baseCommit is not null) Git.RequireAdds(baseCommit, options.Handoff);
    var templateCommit = options.TemplateAt is null ? baseCommit : Git.Commit(options.TemplateAt);

    var template = Document.Parse(Read(TemplatePath, templateCommit));
    var handoff = Document.Parse(Read(options.Handoff, baseCommit), template.HeadingsAfterAppendices());
    if (options.Hashes)
    {
        foreach (var a in handoff.Appendices.Where(a => a.Fault is null)) Console.WriteLine($"{a.Hash}  {a.Path}");
        return handoff.Appendices.All(a => a.Fault is null) ? 0 : 1;
    }

    Console.WriteLine($"{options.Handoff} {Where(baseCommit)}, against {TemplatePath} {Where(templateCommit)}");

    var lint = new Lint(options.Handoff, handoff, template);
    lint.Check(noteUnplaced: options.Against is null);
    var unread = options.Against is null ? null : Against(lint, options.Handoff, handoff, options.Against);
    foreach (var line in lint.Lines()) Console.WriteLine(line);
    Console.WriteLine(lint.Count switch { 0 => "No findings.", 1 => "1 finding.", var n => $"{n} findings." });
    if (unread is not null) throw new Unreadable(unread);
    return lint.Count == 0 ? 0 : 1;
}
catch (Unreadable e)
{
    Console.Error.WriteLine($"Could not finish the check: {e.Message}");
    return 2;
}

static string Where(string? commit) => commit is null ? "on disk" : $"at {commit[..7]}";

static string Read(string path, string? commit)
{
    if (commit is not null)
        return Decode(Git.Blob(commit, path) ?? throw new Unreadable($"{path} is not in {commit[..7]}."), path);
    try
    {
        // A draft saved with Windows line endings is read as git will keep it, since .gitattributes sets eol=lf.
        return Decode(File.ReadAllBytes(path), path).Replace("\r\n", "\n");
    }
    catch (Exception e) when (e is IOException or UnauthorizedAccessException)
    {
        throw new Unreadable(e.Message);
    }
}

static string Decode(byte[] bytes, string path)
{
    try { return new UTF8Encoding(false, throwOnInvalidBytes: true).GetString(bytes); }
    catch (DecoderFallbackException) { throw new Unreadable($"{path} is not UTF-8."); }
}

// Compares each path in the hash list, and the handoff itself, with a commit. Gives the reason when it cannot be read.
static string? Against(Lint lint, string path, Document handoff, string against)
{
    try
    {
        var commit = Git.Commit(against);
        foreach (var entry in handoff.HashList)
        {
            var bytes = Git.Blob(commit, entry.Path);
            if (bytes is null)
                lint.Find(entry.Line, "R5", $"absent at {commit[..7]}: {entry.Path}");
            else if (Hash.Of(bytes) is var hash && hash != entry.Hash)
                lint.Find(entry.Line, "R5", $"different at {commit[..7]}: {entry.Path} hashes to {hash}");
            else
                lint.Note(entry.Line, $"same at {commit[..7]}: {entry.Path}");
        }

        var copy = Git.Blob(commit, path);
        var lines = copy is null ? [] : Document.Split(Decode(copy, path));
        var same = lines.Zip(handoff.Text).TakeWhile(p => p.First == p.Second).Count();
        if (copy is null)
            lint.Find(1, "R5", $"absent at {commit[..7]}: this handoff");
        else if (same < Math.Max(lines.Length, handoff.Text.Length))
            lint.Find(Math.Min(same + 1, handoff.Text.Length), "R5",
                $"different at {commit[..7]}: this handoff, which is not edited after its freeze; read here at its base commit");
        return null;
    }
    catch (Unreadable e) { return e.Message; }
}

// What the tool finds, by rule.
class Lint(string path, Document handoff, Document template)
{
    // Each rule in the words of the EC's table, which every finding quotes.
    private static readonly Dictionary<string, string> Rules = new()
    {
        ["R1"] = "The template's level-2 headings stand in the template's order",
        ["R2"] = "Each appendix opens and closes with one four-backtick line",
        ["R3"] = "Each appendix has one row in the Task table, and each row has an appendix",
        ["R4"] = "The awk line stands word for word",
        ["R5"] = "Each hash in the hash list equals its appendix's hash",
    };

    private readonly List<(int Line, string Text)> _lines = [];

    public int Count { get; private set; }

    public void Find(int line, string rule, string message)
    {
        Count++;
        _lines.Add((line, $"{path}:{line}: {rule}: {message} (\"{Rules[rule]}\")"));
    }

    public void Note(int line, string message) => _lines.Add((line, $"{path}:{line}: note: {message}"));

    public IEnumerable<string> Lines() => _lines.OrderBy(l => l.Line).Select(l => l.Text);

    public void Check(bool noteUnplaced)
    {
        Headings();
        Fences();
        Table();
        AwkLine();
        Hashes(noteUnplaced);
    }

    // R1. The headings are lined up with the template's. One that is missing is found where it should stand.
    private void Headings()
    {
        var expected = template.Headings.Select(h => h.Text)
            .Where(t => t != Document.AppendixMark || handoff.Appendices.Count > 0).ToList();
        var actual = handoff.Headings;
        var common = new int[actual.Count + 1, expected.Count + 1];
        for (var i = actual.Count - 1; i >= 0; i--)
            for (var j = expected.Count - 1; j >= 0; j--)
                common[i, j] = actual[i].Text == expected[j]
                    ? common[i + 1, j + 1] + 1
                    : Math.Max(common[i + 1, j], common[i, j + 1]);

        var extra = new List<Heading>();
        var missing = new List<string>();
        for (int i = 0, j = 0; i < actual.Count || j < expected.Count;)
        {
            if (i < actual.Count && j < expected.Count && actual[i].Text == expected[j])
            {
                Settle(actual[i].Line);
                (i, j) = (i + 1, j + 1);
            }
            else if (j == expected.Count || (i < actual.Count && common[i + 1, j] >= common[i, j + 1])) extra.Add(actual[i++]);
            else missing.Add(expected[j++]);
        }
        Settle(handoff.Text.Length);

        var form = template.Appendices.FirstOrDefault()?.Heading ?? throw new Unreadable("The template has no appendix heading.");
        foreach (var a in handoff.Appendices.Where(a => !a.WellFormed))
            Find(a.Line, "R1", $"\"{a.Heading}\" is not in the template's form, \"{form}\"");

        void Settle(int next)
        {
            missing.RemoveAll(m => actual.Any(h => h.Text == m));
            foreach (var h in extra)
            {
                if (expected.Contains(h.Text)) Find(h.Line, "R1", $"\"{h.Text}\" is out of the template's order");
                else if (missing.Count == 0) Find(h.Line, "R1", $"\"{h.Text}\" is not a heading of the template");
                else
                {
                    Find(h.Line, "R1", $"\"{h.Text}\" stands where the template has \"{missing[0]}\"");
                    missing.RemoveAt(0);
                }
            }
            foreach (var m in missing) Find(next, "R1", $"\"{m}\" is missing before this line");
            extra.Clear();
            missing.Clear();
        }
    }

    // R2. The awk line takes the first line that starts "## Appendix X ", so no other line up to the end may.
    private void Fences()
    {
        foreach (var a in handoff.Appendices)
        {
            if (a.Fault is { } fault) { Find(fault.Line, "R2", fault.Message); continue; }
            if (!a.WellFormed) continue;
            foreach (var (index, line) in handoff.Text.Take(a.End).Index())
                if (line.StartsWith($"## Appendix {a.Letter} ") && handoff.Appendices.All(x => x.Line != index + 1))
                {
                    Find(index + 1, "R2", $"the awk line would take this line for Appendix {a.Letter}'s heading");
                    break;
                }
        }

        // A block with no heading is an appendix whose heading is gone when the hash list has it; R3 then finds its row.
        // After the last appendix it is the template's next part when that one's heading is gone; R1 then finds it.
        var last = handoff.Appendices.LastOrDefault()?.Line;
        var headless = template.HeadingsAfterAppendices().Any(t => handoff.Headings.All(h => h.Text != t));
        foreach (var block in handoff.Strays.Where(b => (!headless || b.Line < last) && handoff.HashList.All(e => e.Hash != b.Hash || HasAppendix(e.Path))))
            Find(block.Line, "R2", "this block stands under an appendix that already has its text");

        bool HasAppendix(string path) => handoff.Appendices.Any(a => a.Path == path);
    }

    // R3. One mistake can part a row from its appendix in several ways, so the two are paired by all they share first:
    // letter and path, then path, then letter. What is left has no pair.
    private void Table()
    {
        if (handoff.Appendices.Count == 0 && handoff.Rows.Count == 0) return;
        if (template.TableHeader is not { } columns) throw new Unreadable("The template has no Task table.");
        if (handoff.TableHeader?.Text != columns.Text)
            Find(handoff.TableHeader?.Line ?? handoff.Rows.FirstOrDefault()?.Line ?? 1, "R3",
                $"the Task table does not have the template's columns, \"{columns.Text}\"");
        foreach (var line in handoff.Broken) Find(line, "R3", "this line breaks the row above it in two");

        var rows = handoff.Rows.ToList();
        var appendices = handoff.Appendices.Where(a => !a.Repeated).ToList();
        Pair((row, a) => row.Letter == a.Letter && row.Path == a.Path, (_, _) => { });
        Pair((row, a) => row.Path is not null && row.Path == a.Path, (row, a) =>
        {
            // The one whose letter is out of turn is the one at fault. R1 has found a heading that is not in form.
            if (!a.WellFormed) return;
            var line = row.Letter == Document.Letter(handoff.Rows.IndexOf(row)) ? a.Line : row.Line;
            Find(line, "R3", $"{a.Path} is Appendix {a.Letter}, and its row says {row.Letter}");
        });
        Pair((row, a) => row.Letter == a.Letter, (row, a) =>
        {
            // The heading is at fault when another has its path, or when the hash list has the row's path and not its own.
            var heading = row.Path is not null && (a.Path is null || handoff.Appendices.Count(x => x.Path == a.Path && !x.Repeated) > 1
                || (handoff.Lists(row.Path) && !handoff.Lists(a.Path)));
            if (a.WellFormed || row.Path is null)
                Find(heading ? a.Line : row.Line, "R3",
                    $"Appendix {a.Letter} is {a.Path ?? "no path"}, and its row says {row.Path ?? "no path"}");
            if (heading) a.Path = row.Path;
        });
        Pair((_, a) => !a.WellFormed, (row, a) => a.Path = row.Path);

        foreach (var row in rows)
            Find(row.Line, "R3", handoff.Rows.Any(r => r != row && r.Letter == row.Letter)
                ? $"there is already a row for Appendix {row.Letter}" : $"there is no Appendix {row.Letter}");

        // A blank line ends a table, and every row after it is then outside: one mistake, so one finding.
        var outside = appendices.Where(a => handoff.RowsOutside.Any(r => r.Letter == a.Letter)).ToList();
        if (outside.Count > 0)
            Find(outside[0].Line, "R3", $"the row for Appendix {string.Join(", ", outside.Select(a => a.Letter))} is outside the table, "
                + $"at line {handoff.RowsOutside.First(r => r.Letter == outside[0].Letter).Line}");
        foreach (var a in appendices.Except(outside))
            Find(a.Line, "R3", handoff.Appendices.Any(x => x.Line < a.Line && x.Letter == a.Letter)
                ? $"there is already an Appendix {a.Letter}" : $"Appendix {a.Letter} has no row");

        void Pair(Func<Row, Appendix, bool> match, Action<Row, Appendix> report)
        {
            foreach (var row in rows.ToList())
                if (appendices.FirstOrDefault(a => match(row, a)) is { } a)
                {
                    rows.Remove(row);
                    appendices.Remove(a);
                    report(row, a);
                }
        }
    }

    // R4. The template's line, with this handoff's file name in place of the template's.
    private void AwkLine()
    {
        var line = template.AwkLines.FirstOrDefault()?.Text ?? throw new Unreadable("The template has no awk line.");
        var expected = Regex.Replace(line, @"[^\s/]+\.md(?= > FILE$)", Path.GetFileName(path));
        if (handoff.AwkLines.Count == 0)
            Find(handoff.Headings.FirstOrDefault()?.Line ?? 1, "R4", $"there is no awk line; it is: {expected}");
        foreach (var l in handoff.AwkLines.Where(l => l.Text != expected))
            Find(l.Line, "R4", $"this is not the template's line, which is: {expected}");
    }

    // R5. The list is read both ways: each hash against its appendix, and each appendix for its hash. An appendix whose
    // fences are at fault has no text to hash, so its hash is left alone.
    private void Hashes(bool noteUnplaced)
    {
        var placed = handoff.Appendices.Where(a => a.Path is not null && !a.Repeated).ToList();
        var unlisted = placed.Where(a => !handoff.Lists(a.Path!)).ToList();
        foreach (var entry in handoff.HashList)
        {
            if (!entry.WellFormed)
                Find(entry.Line, "R5", $"this is not a line sha256sum prints: 64 hex digits, two spaces and the path");
            else if (handoff.HashList.Any(e => e.Line < entry.Line && e.Hash == entry.Hash && e.Path == entry.Path))
                Find(entry.Line, "R5", $"{entry.Path} is listed twice");
            else if (unlisted.FirstOrDefault(u => u.Hash == entry.Hash) is { } u)
            {
                unlisted.Remove(u);
                Find(entry.Line, "R5", $"{entry.Path} is listed with the hash of Appendix {u.Letter}, {u.Path}");
            }
            else if (placed.FirstOrDefault(a => a.Path == entry.Path) is { } a)
            {
                if (a.Fault is null && a.Hash != entry.Hash)
                    Find(entry.Line, "R5", $"{entry.Path} is listed as {entry.Hash}, and Appendix {a.Letter} hashes to {a.Hash}");
            }
            else if (noteUnplaced) Note(entry.Line, $"{entry.Path}: no appendix: checked only with --against");
        }
        foreach (var a in unlisted) Find(a.Line, "R5", $"the hash list has no hash for Appendix {a.Letter}, {a.Path}");
    }
}

record Heading(int Line, string Text);
record Row(int Line, string Letter, string? Path);
record HashEntry(int Line, string Hash, string Path, bool WellFormed);
record Block(int Line, string Hash);
record Fault(int Line, string Message);

class Appendix
{
    public required int Line { get; init; }
    public required string Heading { get; init; }
    public required string Letter { get; init; }
    public required bool WellFormed { get; init; }
    public string? Path { get; set; }
    public Fault? Fault { get; set; }

    // The same heading stands again on the next line, where R2 finds it; that one is read as the appendix.
    public bool Repeated { get; set; }
    public int End { get; set; }
    public string Hash { get; set; } = "";
}

// A handoff, or the template, read into the parts the rules speak of. Lines are counted from 1.
class Document
{
    public const string AppendixMark = "## Appendix";
    private const string Four = "````";

    private string[]? _after;
    private bool _inTable;

    public required string[] Text { get; init; }
    public List<Heading> Headings { get; } = [];
    public List<Appendix> Appendices { get; } = [];
    public List<Block> Strays { get; } = [];
    public List<Row> Rows { get; } = [];
    public List<Row> RowsOutside { get; } = [];
    public List<int> Broken { get; } = [];
    public List<HashEntry> HashList { get; } = [];
    public List<Heading> AwkLines { get; } = [];
    public Heading? TableHeader { get; private set; }

    public bool Lists(string path) => HashList.Any(e => e.Path == path);

    public static string[] Split(string text) => (text.EndsWith('\n') ? text[..^1] : text).Split('\n');

    // A to Z, then AA, AB and on.
    public static string Letter(int index) =>
        index < 26 ? $"{(char)('A' + index)}" : Letter(index / 26 - 1) + (char)('A' + index % 26);

    public IEnumerable<string> HeadingsAfterAppendices() =>
        Headings.Select(h => h.Text).SkipWhile(t => t != AppendixMark).Skip(1);

    // A handoff is read with the headings the template has after its appendices, since they end the last appendix even
    // when its closing line is gone. The template is read with none: its one appendix is a form, with no file in it.
    public static Document Parse(string text, IEnumerable<string>? afterAppendices = null)
    {
        var document = new Document { Text = Split(text), _after = afterAppendices?.ToArray() };
        document.Parse();
        return document;
    }

    private void Parse()
    {
        string? fence = null;
        for (var i = 0; i < Text.Length; i++)
        {
            var line = Text[i];
            if (Appendices.Count == 0) ReadTask(line, i + 1);
            if (fence is not null)
            {
                if (Regex.IsMatch(line, $@"^ {{0,3}}{fence}{fence[0]}*\s*$")) fence = null;
            }
            else if (_after is not null && line.StartsWith(Four) && ReadStray(i) is { } close) i = close;
            else if (Regex.Match(line, @"^ {0,3}(`{3,}(?=[^`]*$)|~{3,})") is { Success: true } open) fence = open.Groups[1].Value;
            else if (IsAppendixHeading(line)) i = ReadAppendix(i);
            else if (line.StartsWith("## ")) Headings.Add(new Heading(i + 1, line.TrimEnd()));
        }
    }

    // The parts of the Task section, all of which come before the first appendix. Each is told by what it holds, not by its
    // exact form, so that a damaged one is found where it stands and not as missing. They are read inside a fenced block
    // or not, so that a fence left open does not hide them.
    private void ReadTask(string line, int number)
    {
        if (Regex.IsMatch(line, @"\bawk\b.*(\bindex\(|## Appendix X)")) AwkLines.Add(new Heading(number, line));
        if (Regex.Match(line, @"^\W*(?:sha256:)?([0-9A-Za-z]{40,}|(?=\S*\d)[0-9a-f]{6,}\S*)\s+[*`]?([^\s`]+)") is { Success: true } hash)
            HashList.Add(new HashEntry(number, hash.Groups[1].Value, hash.Groups[2].Value, Regex.IsMatch(line, @"^[0-9a-f]{64}  \S+$")));

        var cells = line.Split('|').Select(c => c.Trim()).ToArray();
        var isRow = cells.Length > 2 && Regex.IsMatch(cells[1], "^[A-Z]{1,2}$");
        if (TableHeader is null && (line.StartsWith("| Appendix ") || isRow))
        {
            // The header is the line above the rule above the first row, whatever it says.
            TableHeader = isRow && number > 2 ? new Heading(number - 2, Text[number - 3]) : new Heading(number, line);
            _inTable = true;
            if (!isRow) return;
        }
        if (line.Trim().Length == 0) _inTable = false;
        else if (_inTable && !line.TrimStart().StartsWith('|')) Broken.Add(number);
        else if (isRow || (_inTable && !Regex.IsMatch(line, @"^[|\s:-]+$")))
            (_inTable ? Rows : RowsOutside).Add(new Row(number, cells[1],
                Regex.Match(cells.ElementAtOrDefault(2) ?? "", "^`([^`]+)`$") is { Success: true } path ? path.Groups[1].Value : null));
    }

    // Reads a four-backtick block that no appendix's heading opens, and gives the index of its last line. It is an appendix
    // whose opening line has slipped above its heading, or a block under an appendix that already has its text.
    private int? ReadStray(int open)
    {
        var first = Next(open + 1, l => l.Trim().Length > 0);
        var close = Math.Min(Next(open + 1, l => l.StartsWith(Four)), Text.Length - 1);
        if (IsAppendixHeading(At(first)))
        {
            AddAppendix(first).Fault = new Fault(open + 1, "the line that opens the appendix stands above its heading");
            return close;
        }
        if (Headings.LastOrDefault()?.Text != AppendixMark) return null;
        Strays.Add(new Block(open + 1, HashOf(open, close)));
        return close;
    }

    private Appendix AddAppendix(int index)
    {
        var heading = Text[index].TrimEnd();
        var form = Regex.Match(heading, @"^#+\s*Appendix\s*([A-Z]*)[^`]*(?:`([^`]+)`)?", RegexOptions.IgnoreCase);
        var appendix = new Appendix
        {
            Line = index + 1,
            Heading = heading,
            Letter = form.Groups[1].Value,
            Path = form.Groups[2].Success ? form.Groups[2].Value : null,
            WellFormed = Regex.IsMatch(heading, "^## Appendix [A-Z]+ — `[^`]+`$"),
        };
        Appendices.Add(appendix);
        if (Headings.LastOrDefault()?.Text != AppendixMark) Headings.Add(new Heading(index + 1, AppendixMark));
        return appendix;
    }

    // Reads the appendix whose heading is at index start, and gives the index of its last line. What the awk line takes
    // is the text between the first two lines that start with four backticks, so that is what is read here.
    private int ReadAppendix(int start)
    {
        var appendix = AddAppendix(start);
        if (_after is null) return start;

        // Other text may stand before the opening line, since the awk line passes over it.
        var end = Next(start + 1, IsPartHeading);
        var open = Next(start + 1, l => l.StartsWith(Four));
        var first = Next(start + 1, l => l.Trim().Length > 0);
        appendix.Repeated = At(first).TrimEnd() == appendix.Heading;
        if (open >= end || !IsOpening(At(open)))
            return Stop(At(open).StartsWith(Four + "`") && open < end ? open : first,
                "the line that opens the appendix, four backticks and a language, does not stand here");

        var close = Next(open + 1, l => l.StartsWith(Four));
        if (close >= end && (close == Text.Length || !IsClosing(At(close))))
            return Stop(LastText(end), "the appendix is not closed by a line of four backticks after this line");
        if (!IsClosing(At(close)))
            return Stop(close, "this line starts with four backticks inside the appendix, or closes it with more than four");

        // A second closing line before the next opening one means that this was not the end of the text.
        end = Next(close + 1, IsPartHeading);
        var next = Next(close + 1, l => l.StartsWith(Four));
        if (next < end && IsClosing(At(next)))
            return Stop(LastText(next) == close ? next : close, "the appendix has more than one line of four backticks to close it");

        appendix.End = close + 1;
        appendix.Hash = HashOf(open, close);
        return close;

        int Stop(int index, string message)
        {
            appendix.Fault = new Fault(Math.Min(index + 1, Text.Length), message);
            return end - 1;
        }
    }

    private string HashOf(int open, int close) =>
        Hash.Of(Encoding.UTF8.GetBytes(string.Concat(Text[Math.Min(open + 1, close)..close].Select(l => l + "\n"))));

    private static bool IsOpening(string line) => Regex.IsMatch(line, "^````[^`]+$");

    private static bool IsClosing(string line) => line.TrimEnd() == Four;

    private string At(int index) => index < Text.Length ? Text[index] : "";

    private int Next(int from, Func<string, bool> match)
    {
        while (from < Text.Length && !match(Text[from])) from++;
        return Math.Min(from, Text.Length);
    }

    // The last line before an index that holds text, a rule between appendices left out.
    private int LastText(int before)
    {
        do before--; while (Text[before].Trim() is "" or "---");
        return before;
    }

    private static bool IsAppendixHeading(string line) => Regex.IsMatch(line, @"^#+\s*Appendix\b", RegexOptions.IgnoreCase);

    // The headings that can follow an appendix: another one, or one the template has after them.
    private bool IsPartHeading(string line) =>
        IsAppendixHeading(line) || _after!.Contains(line.TrimEnd());
}

static class Hash
{
    public static string Of(byte[] bytes) => Convert.ToHexStringLower(SHA256.HashData(bytes));
}

// Every call to git, each one a read.
static class Git
{
    public static string Commit(string name) =>
        Run("rev-parse", "--verify", "--quiet", name + "^{commit}") is { } id
            ? Encoding.ASCII.GetString(id).Trim()
            : throw new Unreadable($"There is no commit {name} here.");

    // The file's bytes at a commit, or null when the commit does not have it.
    public static byte[]? Blob(string commit, string path) =>
        Run("ls-tree", "--full-tree", commit, "--", path) is { Length: > 0 }
            ? Run("cat-file", "blob", $"{commit}:{path}") ?? throw new Unreadable($"{path} at {commit[..7]} cannot be read.")
            : null;

    // A base commit is the one that adds the handoff. A later one could hold a copy the pass has edited.
    public static void RequireAdds(string commit, string path)
    {
        if (Run("rev-parse", "--verify", "--quiet", commit + "^") is null)
        {
            if (Run("rev-parse", "--is-shallow-repository") is { } shallow && Encoding.ASCII.GetString(shallow).Trim() == "true")
                throw new Unreadable($"This clone is too shallow to show that {commit[..7]} is the handoff's base commit.");
        }
        else if (Blob(commit + "^", path) is not null)
            throw new Unreadable($"{commit[..7]} is not the base commit of {path}: the commit before it already has the file.");
    }

    private static byte[]? Run(string command, params string[] arguments)
    {
        try
        {
            var start = new ProcessStartInfo("git") { RedirectStandardOutput = true, RedirectStandardError = true };
            foreach (var a in arguments.Prepend(command)) start.ArgumentList.Add(a);
            using var git = Process.Start(start)!;
            var errors = git.StandardError.ReadToEndAsync();
            using var output = new MemoryStream();
            git.StandardOutput.BaseStream.CopyTo(output);
            git.WaitForExit();
            errors.Wait();
            return git.ExitCode == 0 ? output.ToArray() : null;
        }
        catch (System.ComponentModel.Win32Exception e) { throw new Unreadable($"git did not start: {e.Message}"); }
    }
}

record Options(string Handoff, string? Base, string? Against, string? TemplateAt, bool Hashes)
{
    public static Options Parse(string[] args)
    {
        string? handoff = null;
        var hashes = false;
        var commits = new Dictionary<string, string>();
        for (var i = 0; i < args.Length; i++)
        {
            if (args[i] == "--hashes") hashes = true;
            else if (args[i] is "--base" or "--against" or "--template-at")
            {
                var name = args[i];
                if (++i == args.Length || args[i].StartsWith('-') || !commits.TryAdd(name, args[i]))
                    throw new Unreadable($"{name} takes one commit.");
            }
            else if (args[i].StartsWith('-') || handoff is not null) throw new Unreadable($"\"{args[i]}\" is not an option.");
            else handoff = args[i].Replace('\\', '/');
        }
        if (handoff is null) throw new Unreadable("Name one handoff, such as docs/handoffs/box-6-pass-1.md.");
        if (commits.ContainsKey("--against") && !commits.ContainsKey("--base"))
            throw new Unreadable("--against needs --base: the hash list is read at the handoff's base commit.");
        return new Options(handoff, commits.GetValueOrDefault("--base"), commits.GetValueOrDefault("--against"),
            commits.GetValueOrDefault("--template-at"), hashes);
    }
}

class Unreadable(string message) : Exception(message);
````

## Appendix E — `.claude/skills/handoff-lint/SKILL.md`

````markdown
---
name: handoff-lint
description: Checks a handoff's structure, appendices and hash list against the handoff template, and the files a pass placed against the hash list. Use before a handoff freezes, once a pass has placed its files, and at a look-over.
argument-hint: <handoff> [base commit] [commit to check]
disable-model-invocation: true
---

# handoff-lint

Checks one handoff with `scripts/handoff-lint.cs`, and says what its findings mean. It reports. It never edits a handoff and never changes a hash.

## Run it

Run one of these at the repo root. Take the handoff's path from the request, or ask for it.

- **A draft**, before its freeze. It is read as it stands on disk:

  ```sh
  dotnet run scripts/handoff-lint.cs -- docs/handoffs/<handoff>.md
  ```

- **A frozen handoff.** `BASE` is its base commit, the commit on `main` that adds it:

  ```sh
  dotnet run scripts/handoff-lint.cs -- docs/handoffs/<handoff>.md --base BASE
  ```

- **A pass's work**, by the pass itself or at a look-over. `HEAD` is the last commit of the pass's branch, not a later `main`, where other work may have changed the same files:

  ```sh
  dotnet run scripts/handoff-lint.cs -- docs/handoffs/<handoff>.md --base BASE --against HEAD
  ```

A handoff written before the template came in has none at its base commit. `--template-at <commit>` names one to read.

## Read the result

- **Exit 0:** no findings. **Exit 1:** findings. **Exit 2:** something could not be read, so the check did not run to its end. Report exit 2 as a check that cannot run, with its message. It is never "no findings".
- A finding is one line: the handoff's path and line, a rule from R1 to R5, what is wrong, and the rule in quotes.
- A line that says `note:` is not a finding. "no appendix: checked only with --against" means that the hash list names a file that no appendix gives, such as one that a script writes. Say that it is unchecked until the pass has run.

## Report it

Give the command, its exit code, and every finding as printed. Then say what it means:

- **On a draft,** report each finding to the thread that is drafting the handoff, and change nothing yourself. When R5 says that an appendix and its hash disagree, one of the two is wrong, and the tool cannot say which. Find out which text was checked before the hash was taken. If the appendix changed by mistake, the appendix is what gets fixed. If it changed on purpose, its checks no longer cover it, so they run again before a new hash is taken. Never take a new hash only to make the finding go away, and never offer that as the fix. That covers `--hashes`, which prints each appendix's hash for a handoff whose text is settled.
- **On a frozen handoff or a pass's work,** a finding on R2 or R5 is a stop. Report it as a stop, in that word, never as a deviation or as a finding for the look-over to weigh. Do not fix the placed file, the handoff or the hash by hand. The handoff's stop clause says what the pass does next.
- **A finding on R1, R3 or R4 on a frozen handoff** goes to the coordinator. A frozen handoff is not edited; what to do about it is for Erik to rule.
- Two findings are known and ruled: `docs/handoffs/box-1-pass-3.md` and `docs/handoffs/box-1-pass-4.md` have no report skeleton, on R1. Say that they are known. No other finding is.

Log the run in the thread's skills log.
````

## Appendix F — `AGENTS.md`

````markdown
# CritterCards

A reference project for the JasperFx Critter Stack: a trading-card shop's in-store system, modelled with Event Modeling and built one slice at a time.

This file holds only what is always true. Everything else is under `docs/`. Read `docs/state.md` first. `CLAUDE.md` holds one line that imports this file.

## Who does what

- **Erik** rules on every decision, owns the EC of every skill, and says yes to merges and to anything that cannot be undone.
- **The coordinator** reads the repo, drafts cards, plans and handoffs, starts each pass as an implementing thread, runs `git` and `gh`, and looks finished work over. It writes code itself only when Erik asks.
- **An implementing thread** works one frozen handoff on its own branch, opens a pull request and writes the report. It never merges, never edits the handoff, and touches nothing the handoff does not name.

## Where things are

| File | Holds |
|---|---|
| `docs/state.md` | Where the project stands |
| `docs/charter.md` | Why, scope and exit |
| `docs/constraints.md` | The process rules |
| `docs/rulings.md` | Every ruling, one entry each |
| `docs/cut-list.md` | Parked items and their triggers |
| `docs/glossary.md` | Every term a rule, a handoff or a skill uses |
| `docs/tooling-triggers.md` | Tools not yet built or adopted, each with its trigger |
| `docs/handoffs/` | Frozen handoffs and their reports |
| `docs/retros/` | One file for each retrospective |
| `docs/skills/` | The triage of skills, and each skill's EC and eval set |
| `.claude/skills/` | The repo's own skills |

## Decisions

- Every decision goes to Erik as a card: one question, two to four options, the recommended one first, each defended against each alternative, plus "something else".
- Before any non-trivial step, name its cost and a cheaper alternative.
- Never attribute a verdict to Erik that he did not state.
- A term used in a rule, a handoff or a skill is defined in `docs/glossary.md`, or it is not used.

## Versions

- The SDK is pinned in `global.json`. Package versions are pinned in `Directory.Packages.props` and nowhere else.
- Moving a pin is a ruled step. Check versions on NuGet, not from memory.

## Git

- Commit on Erik's yes, staging by path. A frozen handoff is that yes for commits and pushes on its own pass's branch. Only the look-over thread merges a pull request, a handoff's included: after its merge verdict, on Erik's yes that names the pull request. Erik may merge any pull request himself.
- Squash merges only. No force-push. No history rewrite.
- Commit messages and pull request bodies carry no AI attribution.

## Scripts

- **C# by default.** A script is one `.cs` file run with `dotnet run`, on the SDK that `global.json` pins.
- **Python on a named reason.** Use Python only when the script is small and simple enough that a cold build is not worth it, or when the task plainly fits Python better. State the reason in the script's first comment line.
- **No packages unless needed.** A script uses only what ships with .NET or Python. If one truly needs a NuGet or pip package, ask first, then name the package and the reason in the script's first comment lines.
- If it is unclear which applies, ask before writing the script.

## Skills

- A skill brought into the repo sets `disable-model-invocation: true` and is triaged before any EC is written for it.
- Threads on Erik's PC that write a handoff or build Critter Stack code use his JasperFx AI skills. A thread that writes a handoff uses them to draft and check its code. A pass uses the skills its handoff names, only to review the frozen code once it is placed: it reports what they find and changes no file for them.
- Every thread that runs a skill keeps a skills log, in its handoff or its report: one row for each run, with the time in UTC, the skill, what it was run over, what it changed and what it found.
- The JasperFx AI skills stay on Erik's PC. They are never copied, uploaded or committed.
- The coordinator runs a skill only when Erik's message names it. For `handoff-lint`, a handoff that names it counts as that message.
- Claude cannot invoke a skill whose model invocation is disabled. A thread that is to run one reads its `SKILL.md` and follows it.

## Stops

- Stop and ask when a rule would be broken, when something required is missing, or when a result contradicts the task.
- A check that cannot run goes back to the coordinator. It is not worked around.
````

## Appendix G — `docs/tooling-triggers.md`

````markdown
# Tooling triggers

Candidate skills and scripts for work the coordinator repeats. Each comes to Erik as a card once its trigger fires. A row whose trigger has fired, and that stays by hand on a ruling, is marked due.

Built so far: the NuGet check, `scripts/nuget-check.cs`, and the state-page rewrite, `scripts/state-page.cs`, both in box 2, pass 1; and the first of the repo's own skills, `handoff-lint`, with its tool `scripts/handoff-lint.cs` and its harness `scripts/handoff-lint-evals.cs`, in box 7, pass 1.

| Tool | Trigger | Status |
|---|---|---|
| Merge on a yes: squash-merge a pull request after Erik's yes, keep the generated footer out of the commit message, and confirm the commit on `main` | Done by hand a third time | Due; by hand, by the look-over thread |
| Strip the footer the cloud GitHub tool adds to a pull request body | Done by hand a third time | Not fired |
| Start a pass: one implementing thread works a frozen handoff on its branch and opens a pull request | Done by hand a third time | Due; by hand |
| Look-over: rerun the commands a handoff names, compare them with the report, and say merge or hold | Done by hand a third time | Due; by hand |
````

---

## Report skeleton

The pass writes `docs/handoffs/box-7-pass-1-report.md` in this form. Plan and Projected spend are committed before the work starts; the rest is written after it.

````markdown
# Box 7 · pass 1 — report

## Plan

1. <Each step, in order.>

## Projected spend

- **Wall-clock:** <estimate, taken from the last like pass's actual, which it names>
- **Compute:** <estimate>
- **Erik's attention:** <estimate>
- **Context and tokens:** <estimate>
- **The record:** <files, commits, pull requests>
- **Scope:** <what the pass touches>
- **Account usage:** <estimate>

## Task

<What was done, with commits.>

## Role

<How the role was kept.>

## Context

<What the context held, and anything in it that turned out not to be true.>

## Constraints

<How each constraint was kept.>

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| <hh:mm:ss> | `<skill>` | <files> | Nothing | <finding> |

## Summary

### Verified

1. **<Check name>.** <One line on the result.>

```text
$ <command>
<full output>
$ echo $?
<its exit code, where the check names one>
```

### Deviations

1. <One departure, or one choice the handoff left open, and why.>

### Spent against projected

- **Wall-clock:** <actual, against projected>
- **Compute:** <actual, against projected>
- **Erik's attention:** <actual, against projected>
- **Context and tokens:** <actual, against projected>
- **The record:** <actual, against projected>
- **Scope:** <actual, against projected>
- **Account usage:** <actual, against projected>
````
