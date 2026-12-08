# Box 2 · pass 1 — report

## Plan

1. Commit this file with only `## Plan` and `## Projected spend`.
2. Make `scripts/` with `mkdir -p scripts`, then place the nine files, one per appendix (A to I), each with the handoff's `awk` command run at the repo root as a shell command at the prompt. No `dotnet new`, `dotnet add` or `dotnet sln`, and no project.
3. Run `sha256sum -c` against the handoff's hashes right after placing. A mismatch is a stop.
4. Commit the nine files, staging by path.
5. Run checks 1 to 7 at the repo root as the handoff gives them, with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set for every `dotnet` command, and each exit code shown as `$ echo $?` straight after its command. Checks 6 and 7 write only to `/tmp/state.md`.
6. Push the branch and open a pull request to `main`, so the CI workflow runs on it (check 8).
7. Finish this report with the CI run named, and set the pull request's body to the Summary.

## Projected spend

- **Wall-clock:** about 15 to 25 minutes, most of it the first build of each script and the CI run. Box 1's reports ran two to eighteen times over, so this is projected low.
- **Compute:** one cloud container; one build of each script and about eight script runs; a few dozen HTTPS requests to NuGet from the NuGet check (two runs); one GitHub Actions run on `ubuntu-latest`.
- **Erik's attention:** one look-over of the pull request; no cards expected.
- **Context and tokens:** moderate. The handoff is read once; the appendices are placed by command, not retyped.
- **The record:** ten files on one branch (the nine in the handoff's table and this report); three commits; one pull request.
- **Scope:** exactly the handoff's nine files and this report.
- **Account usage:** one cloud thread's run on the Claude plan, and a few minutes of GitHub Actions time.

## Task

- **Report opening.** Committed this file with only `## Plan` and `## Projected spend` (commit `571472f`).
- **Files placed.** Made `scripts/` with `mkdir -p scripts`, then placed each of the nine files with the handoff's `awk` command, run at the repo root at the shell prompt, one per appendix, A to I, in the table's order, typed once inside a shell function as the handoff allows. No `dotnet new`, `dotnet add` or `dotnet sln` command was run, and no project was added. Every hash was checked straight after placing with `sha256sum -c` against the handoff's list, and all nine matched. The nine files were committed together, staged by path (commit `e949e5f`).
- **What changed,** read from `git diff --stat` after placing: `LICENSE` changes its copyright line; `docs/charter.md` changes three lines (scope, parking, the cap); `docs/cut-list.md` gains two rows; `docs/glossary.md` gains ten terms and rewords three; `docs/rulings.md` gains fifteen entries; `docs/state.md` and `docs/tooling-triggers.md` are rewritten as their appendices give them; the two scripts are new. Each matches the handoff's table.
- **Checks 1 to 7** were run after that commit, at the repo root, with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` exported. All seven passed, every output identical to the handoff's. `git status --short` was empty after the runs. Their commands and output are under Verified.
- **Pull request.** The branch was pushed and [pull request 11](https://github.com/erikshafer/CritterCards/pull/11) opened to `main`, so the CI workflow ran on it (check 8). This report was then finished and committed, and the pull request's body set to its Summary.

## Role

- Every word placed came from the appendices, by command. Nothing was reworded, reordered or added, and neither script gained anything beyond its appendix.
- No line in the appendices looked wrong. The counts in the handoff's table (two cut-list rows, ten terms, three rewords, fifteen rulings) match what was placed.

## Context

- The context held. The SDK here was 11.0.100, as `global.json` pins, and `api.nuget.org` was reachable. Both scripts ran straight from their `.cs` files with `dotnet run`, with no project and no package, and left the working tree clean.
- NuGet had not moved since the freeze: WolverineFx was still newest at 7.0.0-rc.9, Marten at 10.0.0-rc.6 and CritterWatch at 2.0.0-alpha.1, so check 3's output matched the handoff's line for line.
- As expected and not deviations: the environment's own branch name was `claude/project-thread-r5sncs`, and the pass used the handoff's `box-2/pass-1-close-and-scripts`; commits are authored as `Claude <noreply@anthropic.com>`; the GitHub tool adds the platform's attribution header and a footer to the pull request body. Requesting Erik's review was refused (he is the pull request's author on GitHub); he is assigned.

## Constraints

- **Touch nothing not named.** `git diff --name-only main...HEAD` lists only the ten paths (check 1). No project, package reference, pin, CI workflow, skill or `.claude/` folder was touched, nor `README.md`, `AGENTS.md`, `docs/constraints.md` or `docs/handoffs/template.md`. Checks 6 and 7 wrote only to `/tmp/state.md`.
- **No skill.** None was used.
- **The handoff, the merge, attribution.** The handoff was not edited. Nothing was merged. Commit messages carry no AI attribution; the pull request body's header and footer are the environment's, as the Context expects.
- **Deviations.** Each is numbered under Deviations.
- **Stop clause.** Not reached: every check ran, every hash matched, and every output matched.

## Summary

### Verified

1. **Paths.** Exactly the handoff's ten paths, and nothing else.

```text
$ git diff --name-only main...HEAD
LICENSE
docs/charter.md
docs/cut-list.md
docs/glossary.md
docs/handoffs/box-2-pass-1-report.md
docs/rulings.md
docs/state.md
docs/tooling-triggers.md
scripts/nuget-check.cs
scripts/state-page.cs
```

2. **Hashes.** All nine match the handoff's, character for character (also checked with `sha256sum -c` straight after placing, before the commit).

```text
$ sha256sum LICENSE docs/charter.md docs/cut-list.md docs/glossary.md docs/rulings.md docs/state.md docs/tooling-triggers.md scripts/nuget-check.cs scripts/state-page.cs
0781119975187d9d4079a8c65a570b845bed39592febca8f3a3a4f271507dfc5  LICENSE
5cc21a1023eb97323d2b9f9cc362065e399378ce84a26d3a73c3c7d23144736e  docs/charter.md
2ebd03b2bb99e89b82dab6a26044e5e705cfc321c8592831ec3caffe27cb887f  docs/cut-list.md
93834b04cbc07d7cd77fb303f65b0fd02a53fbda06f3c4d3c43f091868e77570  docs/glossary.md
bf3411b029e774599284a23fea49a2ce60f87872aebf361ad67094d5b0047017  docs/rulings.md
2c2d07f63e596ed74afd25de9279327ee9354468ef6343d8f61118457628f532  docs/state.md
22e87147c271f841660f6d7b8ff37f4370063f09ae2c57bc8b3dcf2a2b54e1da  docs/tooling-triggers.md
fd901944f81492783f828d0414bfd45caf93231d1ab89a3bf6447aecdca10a2d  scripts/nuget-check.cs
287ba91fcf38e4f4b861cb0c8525f7ab13eedc46a057702e12d5a43e67100d8c  scripts/state-page.cs
```

3. **NuGet check.** Exits 0. Eleven pin lines in `Directory.Packages.props` order, and the last line is `Every floor is met.` The output is identical to the handoff's freeze-time output; nothing on NuGet had moved.

```text
$ dotnet run scripts/nuget-check.cs
Pins against NuGet (newest of every version NuGet holds, listed or not)
  CritterWatch 2.0.0-alpha.1: newest 2.0.0-alpha.1, newest stable 1.5.2; pin is newest
  Wolverine.CritterWatch 2.0.0-alpha.1: newest 2.0.0-alpha.1, newest stable 1.5.2; pin is newest
  WolverineFx 7.0.0-rc.1: newest 7.0.0-rc.9, newest stable 6.67.1; pin is behind
  WolverineFx.Bobcat 7.0.0-rc.1: newest 7.0.0-rc.9, newest stable 6.67.1; pin is behind
  Marten 10.0.0-rc.3: newest 10.0.0-rc.6, newest stable 9.64.0; pin is behind
  Bobcat 1.3.5: newest 1.3.5, newest stable 1.3.5; pin is newest
  Bobcat.Generators 1.3.5: newest 1.3.5, newest stable 1.3.5; pin is newest
  Bobcat.TUnit 1.3.5: newest 1.3.5, newest stable 1.3.5; pin is newest
  Alba 9.0.0: newest 9.0.0, newest stable 9.0.0; pin is newest
  TUnit 1.90.6: newest 1.90.6, newest stable 1.90.6; pin is newest
  Testcontainers.PostgreSql 4.17.0: newest 4.17.0, newest stable 4.17.0; pin is newest

Floors the pinned packages declare on each other
  CritterWatch 2.0.0-alpha.1 needs Marten >= 10.0.0-rc.3: pinned 10.0.0-rc.3, met
  CritterWatch 2.0.0-alpha.1 needs Wolverine.CritterWatch >= 2.0.0-alpha.1: pinned 2.0.0-alpha.1, met
  CritterWatch 2.0.0-alpha.1 needs WolverineFx >= 7.0.0-rc.1: pinned 7.0.0-rc.1, met
  Wolverine.CritterWatch 2.0.0-alpha.1 needs WolverineFx >= 7.0.0-rc.1: pinned 7.0.0-rc.1, met
  WolverineFx.Bobcat 7.0.0-rc.1 needs Bobcat >= 1.1.0: pinned 1.3.5, met
  WolverineFx.Bobcat 7.0.0-rc.1 needs WolverineFx >= 7.0.0-rc.1: pinned 7.0.0-rc.1, met
  Bobcat.TUnit 1.3.5 needs Bobcat >= 1.3.5: pinned 1.3.5, met

Every floor is met.
$ echo $?
0
```

4. **Floors.** Exactly the handoff's lines.

```text
$ dotnet run scripts/nuget-check.cs | sed -n '/^Floors/,$p'
Floors the pinned packages declare on each other
  CritterWatch 2.0.0-alpha.1 needs Marten >= 10.0.0-rc.3: pinned 10.0.0-rc.3, met
  CritterWatch 2.0.0-alpha.1 needs Wolverine.CritterWatch >= 2.0.0-alpha.1: pinned 2.0.0-alpha.1, met
  CritterWatch 2.0.0-alpha.1 needs WolverineFx >= 7.0.0-rc.1: pinned 7.0.0-rc.1, met
  Wolverine.CritterWatch 2.0.0-alpha.1 needs WolverineFx >= 7.0.0-rc.1: pinned 7.0.0-rc.1, met
  WolverineFx.Bobcat 7.0.0-rc.1 needs Bobcat >= 1.1.0: pinned 1.3.5, met
  WolverineFx.Bobcat 7.0.0-rc.1 needs WolverineFx >= 7.0.0-rc.1: pinned 7.0.0-rc.1, met
  Bobcat.TUnit 1.3.5 needs Bobcat >= 1.3.5: pinned 1.3.5, met

Every floor is met.
```

5. **The page as placed is what the script writes.** Exits 0, prints the handoff's table, and `git status --short docs/state.md` prints nothing.

```text
$ dotnet run scripts/state-page.cs -- stage "Stock singles" Green
## Slice stages
| Slice | Spec class | Stage |
|---|---|---|
| Stock singles | `StockSinglesSpecs` | Green |
| See the shelf | `ShelfListingSpecs` | Declared |
| Sell a single | `SellSingleSpecs` | Declared |
| See today's sales | `TodaysSalesSpecs` | Declared |
$ echo $?
0
$ git status --short docs/state.md
```

6. **One row changes.** Exits 0, and the diff is exactly the handoff's.

```text
$ cp docs/state.md /tmp/state.md && dotnet run scripts/state-page.cs -- --file /tmp/state.md stage "Sell a single" "Handed off" > /dev/null
$ echo $?
0
$ diff docs/state.md /tmp/state.md
48c48
< | Sell a single | `SellSingleSpecs` | Declared |
---
> | Sell a single | `SellSingleSpecs` | Handed off |
```

7. **One session added, and a refusal.** The ledger run exits 0 with exactly the handoff's diff. The `Built` run prints the handoff's refusal and exits 1, and `cmp` then prints nothing and exits 0.

```text
$ cp docs/state.md /tmp/state.md && dotnet run scripts/state-page.cs -- --file /tmp/state.md ledger 2 2026-12-08 "A check of the state-page rewrite" > /dev/null
$ echo $?
0
$ diff docs/state.md /tmp/state.md
28a29
> | 2 | 1 | 2026-12-08 | A check of the state-page rewrite |
$ cp docs/state.md /tmp/state.md && dotnet run scripts/state-page.cs -- --file /tmp/state.md stage "Sell a single" Built 2>&1
Refused: "Built" is not a stage. The stages are Modelled, Declared, Handed off, Green.
$ echo $?
1
$ cmp docs/state.md /tmp/state.md
$ echo $?
0
```

8. **CI.** The CI workflow ran on the pull request at `e949e5f`, and its `build-and-specs` check passed: [run 48172484554](https://github.com/erikshafer/CritterCards/actions/runs/48172484554/job/147853780204), started 22:05:28 UTC and done at 22:06:35 UTC. A second run starts with the commit that finishes this report.

### Deviations

1. Exit codes are shown as the handoff asks, as `$ echo $?` and its output, but the shell kept each code with `rc=$?` straight after the command and then printed the `$ echo $?` line and the code, so the line is printed by the shell rather than typed. The code shown is the command's own. A first run of checks 1 to 3 printed check 3's code after an `echo` of the label, so the 0 it showed was that `echo`'s; check 3 was rerun with the code kept as above, and Verified shows the rerun. Both runs printed the same output.
2. Checks 1 to 7 were run in two batches, in one shell each, and their output was copied into this report from a log the shell wrote with `tee`, unedited.

### Spent against projected

- **Wall-clock:** about 5 minutes from start to this report's last commit, against 15 to 25 projected. Each script's first build took a few seconds, and the CI run took about a minute.
- **Compute:** as projected: one cloud container, one build of each script, three runs of the NuGet check (one more than projected, for the rerun in deviation 1) and four of the state-page rewrite, and one GitHub Actions run on the work (a second starts with this report's last commit).
- **Erik's attention:** as projected: one look-over of the pull request; no cards.
- **Context and tokens:** as projected, moderate. The handoff was read once; the appendices were placed by command.
- **The record:** as projected: ten files on one branch, three commits, one pull request.
- **Scope:** as projected: exactly the handoff's nine files and this report.
- **Account usage:** as projected: one cloud thread's run, and a couple of minutes of GitHub Actions time per run.
