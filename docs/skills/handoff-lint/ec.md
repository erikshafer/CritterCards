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
