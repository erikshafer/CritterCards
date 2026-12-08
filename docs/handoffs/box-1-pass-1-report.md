# Box 1 · pass 1 — report

## Plan

1. Commit this file with only `## Plan` and `## Projected spend`.
2. Run `dotnet --list-sdks`. If `11.0.100` is not listed, stop and report.
3. Place `AGENTS.md`, `docs/rulings.md`, `docs/glossary.md`, `docs/state.md`, `global.json` and `Directory.Packages.props` from Appendices A to E, byte for byte, by extracting each appendix's fenced block from the handoff rather than retyping it.
4. Write `CLAUDE.md`, `docs/charter.md`, `docs/constraints.md`, `docs/cut-list.md`, `docs/tooling-triggers.md`, `README.md` and `.gitattributes` as the handoff's table describes.
5. Run `dotnet new gitignore` and `dotnet new sln -n CritterCards`, and keep their output unchanged.
6. Diff each appendix-given file against its appendix. Run `dotnet --version` and `dotnet build` at the repo root.
7. Query NuGet's flat-container index and each package's `.nuspec` to confirm the six pins and to read the three findings. Move no pin.
8. Finish this report, push the branch and open a pull request to `main` whose body is the Summary.

## Projected spend

- **Wall-clock:** about 15 minutes.
- **Compute:** one cloud container; one SDK build of an empty solution; about a dozen HTTPS requests to NuGet.
- **Erik's attention:** one look-over of the pull request; no cards expected.
- **Context and tokens:** small. The handoff is read once, appendix text is extracted by script, not retyped.
- **The record:** 16 new files on one branch (the 15 in the handoff's table, counting the solution, plus this report); a few commits; one pull request.
- **Scope:** exactly the handoff's table. No product code, no project, no package reference.
- **Account usage:** one cloud thread's run on the Claude plan.

## Task

- **Step 1.** Committed this file with only `## Plan` and `## Projected spend` (commit `1e09c98`). See deviation 1 on the order.
- **Step 2.** `dotnet --list-sdks` printed `11.0.100 [/usr/share/dotnet/sdk]`. The SDK is present, so the pass went on.
- **Files.** Created all 15 entries in the table, in commit `dd618c9`:
  - `AGENTS.md`, `docs/rulings.md`, `docs/glossary.md`, `docs/state.md`, `global.json` and `Directory.Packages.props` were extracted by script from the handoff's six fenced blocks and written byte for byte. A second script compared each file with its block: all six match.
  - `CLAUDE.md` holds the single line `@AGENTS.md`.
  - `docs/charter.md` holds `# Charter` and the five `##` headings Purpose, Scope, Exit, Stages and Oracle, each followed by the given line.
  - `docs/constraints.md`, `docs/cut-list.md` and `docs/tooling-triggers.md` hold the given titles, line and empty tables.
  - `README.md` holds `# CritterCards` and the paragraph that follows Appendix A's title. See deviation 2.
  - `.gitignore` is the unchanged output of `dotnet new gitignore`. `.gitattributes` holds `* text=auto eol=lf`.
  - `dotnet new sln -n CritterCards` made `CritterCards.slnx`, holding `<Solution>` and `</Solution>` only. No project was added.
- **Build.** `dotnet --version` at the repo root printed `11.0.100`. `dotnet build CritterCards.slnx` printed `Build succeeded.` with 0 errors and exited 0. It gave one warning: `NuGet.targets(200,5): warning : Unable to find a project to restore!`, which is expected for a solution with no projects.
- **Pins.** All six versions are present and listed on NuGet. Each was checked in NuGet's registration index (the `listed` flag on its catalog entry):

  | Package | Pinned | Listed | Published | Highest listed now |
  |---|---|---|---|---|
  | CritterWatch | 2.0.0-alpha.1 | yes | 2026-11-25 | 2.0.0-alpha.1 |
  | Wolverine.CritterWatch | 2.0.0-alpha.1 | yes | 2026-11-25 | 2.0.0-alpha.1 |
  | WolverineFx | 7.0.0-rc.1 | yes | 2026-11-24 | 7.0.0-rc.8 |
  | WolverineFx.Bobcat | 7.0.0-rc.1 | yes | 2026-11-24 | 7.0.0-rc.8 |
  | Bobcat | 1.3.5 | yes | 2026-12-07 | 1.3.5 |
  | Alba | 9.0.0 | yes | 2026-11-11 | 9.0.0 |

- **The three findings.**
  1. The highest CritterWatch version NuGet lists, prereleases included, is **2.0.0-alpha.1**.
  2. CritterWatch 2.0.0-alpha.1 declares **WolverineFx 7.0.0-rc.1** or later as its floor, for both `net10.0` and `net11.0` (its `.nuspec`: `<dependency id="WolverineFx" version="7.0.0-rc.1" ...>`).
  3. WolverineFx.Bobcat 7.0.0-rc.1 declares **Bobcat 1.1.0** or later as its floor, for both `net10.0` and `net11.0` (its `.nuspec`: `<dependency id="Bobcat" version="1.1.0" ...>`).
- **Moved no pin.** WolverineFx and WolverineFx.Bobcat now have releases up to 7.0.0-rc.8. The pins stay at 7.0.0-rc.1, the version CritterWatch 2.0.0-alpha.1 was cut from.

## Role

Placed what was given and checked what could be checked. No decision was taken on Erik's behalf. Every choice the handoff left open is a numbered deviation below.

## Context

- The handoff's context held. The cloud environment had SDK 11.0.100 installed, and NuGet was reachable.
- The NuGet facts checked before the freeze still hold: the pinned versions are listed, CritterWatch 2.0.0-alpha.1 is still the highest CritterWatch, and the two floors are as stated.
- Seen in passing, not acted on: CritterWatch 2.0.0-alpha.1 also declares `Marten` 10.0.0-rc.3 or later, and `JasperFx`, `JasperFx.Events` and `JasperFx.SourceGenerator` 3.16.0 or later. This bears on the store pin, which is not this pass's to decide.

## Constraints

- Touched only what the handoff names: the 15 files in its table and this report. No product code, no project, no package reference, no CI workflow, no licence file, no skill and no `.claude/` folder.
- Used no skill.
- Did not edit the handoff. Did not reword appendix text, and found no appendix line that looked wrong.
- Did not merge. Commit messages and the pull request body carry no AI attribution. See deviation 4 on the commit author.
- No stop clause fired.

## Summary

### Verified

1. Every file in the handoff's table exists. The six appendix-given files match their appendix blocks byte for byte, by script comparison.
2. `dotnet --version` at the repo root prints `11.0.100`.
3. `dotnet build CritterCards.slnx` exits 0 (`Build succeeded.`, 0 errors, 1 warning: `Unable to find a project to restore!`).
4. All six pins are present and listed on NuGet. The highest CritterWatch is 2.0.0-alpha.1. CritterWatch 2.0.0-alpha.1 floors WolverineFx at 7.0.0-rc.1. WolverineFx.Bobcat 7.0.0-rc.1 floors Bobcat at 1.1.0. No pin was moved. WolverineFx and WolverineFx.Bobcat have since reached 7.0.0-rc.8.
5. This report has the plan, projected spend, the handoff's four headings and this summary.
6. A pull request is open from `box-1/pass-1-footing` to `main` with this summary as its body.

### Deviations

1. **Step order.** `dotnet --list-sdks` was first run once, as part of a look at the fresh clone, before step 1's commit. It was run again after that commit. Nothing was created before step 1's commit, and the output was the same both times.
2. **README paragraph.** The handoff left open which text is "the first paragraph of Appendix A". The README takes the paragraph after Appendix A's title, which is the project's one-sentence description. It does not repeat the title, since the README has its own.
3. **Scratch scripts.** Two throwaway Python scripts extracted the appendix blocks and queried NuGet. They ran in the thread's scratch area and are not in the repo. `AGENTS.md`'s script rule prefers single-file C#. The named reason was that each was a small, one-off read where a cold build was not worth it.
4. **Commit author.** The cloud environment's git identity is `Claude <noreply@anthropic.com>`, so this pass's commits carry that author. Their messages carry no AI attribution. The handoff does not say which author to use. If the author counts as attribution, squash-merging under Erik's name replaces it.
5. **What "listed" means.** The handoff left open how to tell that a version is listed. This pass used the `listed` flag in NuGet's registration index and checked each `.nuspec` for the floors. NuGet's flat-container index is not used, because it also returns unlisted versions.
6. **Pull request footer.** The cloud environment's GitHub tool appends a "Generated by Claude Code" footer to every pull request body it writes. It was added on creation and again when the body was rewritten without it. The body is otherwise this summary exactly. Erik can remove it by editing the pull request in GitHub. It is not worked around from here.

### Spent against projected

- **Wall-clock:** projected about 15 minutes; spent about 5.
- **Compute:** as projected. One container, one build of an empty solution, and about 20 HTTPS requests to NuGet.
- **Erik's attention:** as projected. One look-over; no cards.
- **Context and tokens:** small, as projected.
- **The record:** as projected. 16 files on one branch, five commits and one pull request.
- **Scope:** as projected. Exactly the handoff's table, plus this report.
- **Account usage:** as projected. One cloud thread's run.
