# Box 2 · pass 4 — report

## Plan

1. Commit this file with only `## Plan` and `## Projected spend`.
2. Start Docker with `mirror.gcr.io` in front of Docker Hub, with the handoff's three commands, and check that it prints a version and the mirror.
3. Place the five files, one per appendix (A to E), each with the handoff's `awk` command run at the repo root as a shell command at the prompt. Appendix A, `src/CritterCards/Shop.cs`, is new; the command creates it. No script file, no project or package reference, and no `dotnet new`, `dotnet add` or `dotnet sln`.
4. Run the state-page rewrite once, as the handoff gives it, to move See today's sales from Handed off to Green.
5. Run `sha256sum -c` against the handoff's six hashes. A mismatch is a stop.
6. Commit the six files, staging by path.
7. Run checks 1 to 7 at the repo root as the handoff gives them, with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set for every `dotnet` command, and each exit code shown as `$ echo $?` straight after its command, captured with `rc=$?` before anything else prints.
8. Push the branch and open a pull request to `main`, so the CI workflow runs on it (check 8).
9. Finish this report with the CI run at the last pushed commit named, and set the pull request's body to the Summary.

## Projected spend

- **Wall-clock:** about 10 to 20 minutes: Docker's start and the first image pulls, a restore and build, two spec runs, the NuGet check and the CI run. Box 2, pass 3 took about 10 minutes for the same kind of pass.
- **Compute:** one cloud container; Docker pulling `postgres:19.0` and the `testcontainers/ryuk` image once; one restore and build, two spec runs (checks 5 and 6), one run each of the state-page rewrite and the NuGet check; one GitHub Actions run on `ubuntu-latest` per push.
- **Erik's attention:** one look-over of the pull request and one yes naming it; no cards expected.
- **Context and tokens:** moderate. The handoff is read once; the appendices are placed by command, not retyped.
- **The record:** seven files on one branch (the five in the handoff's table, `docs/state.md` and this report); three commits; one pull request.
- **Scope:** exactly the handoff's seven paths.
- **Account usage:** one cloud thread's run on the Claude plan, and a few minutes of GitHub Actions time.

## Task

- **Report opening.** Committed this file with only `## Plan` and `## Projected spend` (commit `7d9a2f7`), on the handoff's branch, `box-2/pass-4-see-todays-sales`, from `main` at `cabf986`.
- **Docker.** Docker was not running. Started it with the handoff's three commands; the last printed `29.9.3 [https://mirror.gcr.io/]`. Both images the run needs, `testcontainers/ryuk:0.14.0` and `postgres:19.0`, were pulled on the first spec run with no refusal.
- **Files placed.** Placed the five files with the handoff's `awk` command, run at the repo root at the shell prompt, one per appendix, A to E, in the table's order, typed once inside a shell function as the handoff allows. Appendix A, `src/CritterCards/Shop.cs`, was created by the command. No script file was written, and no `dotnet new`, `dotnet add` or `dotnet sln` command was run.
- **State page.** Ran the state-page rewrite once, as the handoff gives it. It exited 0 and printed the slice stages table with all four slices at Green.
- **Hashes.** Ran `sha256sum -c` against the handoff's six hashes straight after; all six were `OK`. The six files were committed together, staged by path (commit `04608a7`).
- **What changed,** read from `git diff --stat` before that commit: `Shop.cs` new, `EventStore.cs` 6 lines, `TodaysSales.cs` 43 lines, `TodaysSalesSpecs.cs` 54 lines, `ShelfListingSpecs.cs` 12 lines added, `docs/state.md` one row changed. Each matches the handoff's table.
- **Checks 1 to 7** were run after that commit, at the repo root, with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` exported. Each command's output went to a file, with `rc=$?` captured straight after it, and both were shown afterwards. All seven passed as the handoff gives them; check 7's output is identical to the handoff's, line for line (compared with `diff`). Their commands and output are under Verified. `git status --short` was empty after the runs (`TestResults/` is ignored by `.gitignore`).
- **Pull request.** The branch was pushed and [pull request 17](https://github.com/erikshafer/CritterCards/pull/17) opened to `main` with a placeholder body, as the handoff allows, so the CI workflow ran on it (check 8). This report was then finished and committed, and the pull request's body set to its Summary.

## Role

- Every word placed came from the appendices, by command, and the state page from the handoff's one command. Nothing was reworded, reordered or added. `Games.cs`, `Refused.cs`, `Listing.cs`, `StockSingles.cs`, `SellSingle.cs`, `ShelfListing.cs`, `SpecStore.cs`, `StockSinglesSpecs.cs` and `SellSingleSpecs.cs` were not touched.
- No line in the appendices looked wrong.

## Context

- The context held. The SDK here was 11.0.100, as `global.json` pins. Docker 29.9.3 started with the mirror, as the handoff says, and Testcontainers connected to it and started `postgres:19.0` beside the Ryuk container.
- `dotnet test` reported 14 specs, all passing and none skipped: "Counts today's sales only" now runs as a regression spec, and "Keeps a listing with one left" passes beside the shelf's other specs. `America/Chicago` was found from the container's time zone data.
- Nothing has moved on NuGet since the freeze: check 7 printed exactly the handoff's lines.
- As expected and not deviations: the environment's own branch name was `claude/project-thread-2u1lee`, and the pass used the handoff's `box-2/pass-4-see-todays-sales`; commits are authored as `Claude <noreply@anthropic.com>`; the GitHub tool adds the platform's attribution header and a footer to the pull request body. Requesting Erik's review was refused (he is the pull request's author on GitHub); he is assigned.

## Constraints

- **Touch nothing not named.** `git diff --name-only main...HEAD` lists only the seven paths (check 1). No package reference, pin, project, CI workflow, skill or `.claude/` folder was touched, nor `README.md`, `AGENTS.md`, `docs/charter.md`, `docs/constraints.md`, `docs/cut-list.md`, `docs/glossary.md`, `docs/rulings.md`, `docs/tooling-triggers.md` or `docs/handoffs/template.md`. The state-page command ran once, and the state page changed only as check 3 shows; the ledger and the open items were not touched.
- **No skill.** None was used.
- **The handoff, the merge, attribution.** The handoff was not edited. Nothing was merged. Commit messages carry no AI attribution; the pull request body's header and footer are the environment's, as the Context expects.
- **Deviations.** Each is numbered under Deviations.
- **Stop clause.** Not reached: Docker ran, no image pull was refused, every hash matched, and the build and the specs came out as checks 4 to 6 say.

## Summary

### Verified

1. **Paths.** Exactly the handoff's seven paths, and nothing else.

```text
$ git diff --name-only main...HEAD
docs/handoffs/box-2-pass-4-report.md
docs/state.md
src/CritterCards/EventStore.cs
src/CritterCards/Shop.cs
src/CritterCards/Singles/TodaysSales.cs
tests/CritterCards.Specs/ShelfListingSpecs.cs
tests/CritterCards.Specs/TodaysSalesSpecs.cs
```

2. **Hashes.** All six match the handoff's, character for character (also checked with `sha256sum -c` straight after placing, before the commit).

```text
$ sha256sum src/CritterCards/Shop.cs src/CritterCards/EventStore.cs src/CritterCards/Singles/TodaysSales.cs tests/CritterCards.Specs/TodaysSalesSpecs.cs tests/CritterCards.Specs/ShelfListingSpecs.cs docs/state.md
290ee4d91338eed73d5d5d58e9a5b14bd8ac463fb2ac56ade0e9ed7454319ef8  src/CritterCards/Shop.cs
9f0f0acc7a38834ab5df6c8fbcaec06dde1e25bb970b44c9b8d7201537592d92  src/CritterCards/EventStore.cs
048c32c16db85846d51f56e81fb6a410c4c770da6fd1841184d7ba3530a6f962  src/CritterCards/Singles/TodaysSales.cs
b60e77b62baf58d5748e29cdf9828df445d2380d27886c57ece24ae939692af8  tests/CritterCards.Specs/TodaysSalesSpecs.cs
bb4eaea5371d6cb16344ae65a54a34372b774a410e9518b224b50b55867f08c3  tests/CritterCards.Specs/ShelfListingSpecs.cs
3e9184a7a856c57f965eb29c5fa341bab6ae8b11f5f44ca186458a213e8b5764  docs/state.md
```

3. **State page.** See today's sales is Green, and nothing else changed.

```text
$ git diff -U0 main...HEAD -- docs/state.md | grep '^[-+]|'
-| See today's sales | `TodaysSalesSpecs` | Handed off |
+| See today's sales | `TodaysSalesSpecs` | Green |
```

4. **Build.** Exit 0, no warnings, no errors.

```text
$ dotnet build CritterCards.slnx
  Determining projects to restore...
  Restored /home/user/CritterCards/tests/CritterCards.Specs/CritterCards.Specs.csproj (in 9.68 sec).
  Restored /home/user/CritterCards/src/CritterCards/CritterCards.csproj (in 9.68 sec).
  CritterCards -> /home/user/CritterCards/src/CritterCards/bin/Debug/net11.0/CritterCards.dll
  CritterCards.Specs -> /home/user/CritterCards/tests/CritterCards.Specs/bin/Debug/net11.0/CritterCards.Specs.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:12.59
$ echo $?
0
```

5. **Specs.** Exit 0; 14 in total, none failed, 14 succeeded, none skipped.

```text
$ dotnet test --solution CritterCards.slnx
Running tests from /home/user/CritterCards/tests/CritterCards.Specs/bin/Debug/net11.0/CritterCards.Specs.dll (net11.0|x64)
/home/user/CritterCards/tests/CritterCards.Specs/bin/Debug/net11.0/CritterCards.Specs.dll (net11.0|x64) passed [+14/x0/?0] (9s 407ms)

  In process file artifacts produced:
    - /home/user/CritterCards/TestResults/CritterCards.Specs-linux-net11.0-report.html

Test run summary: Passed!
  total: 14
  failed: 0
  succeeded: 14
  skipped: 0
  duration: 9s 741ms
$ echo $?
0
```

6. **The 14 specs by name.** The 14 lines the handoff gives, durations aside. All fourteen pass.

```text
$ dotnet test --solution CritterCards.slnx --output Detailed | grep -E '^(passed|skipped) ' | sort
passed Adds_to_a_listing (8ms)
passed Counts_down_on_a_sale (6ms)
passed Counts_todays_sales_only (209ms)
passed Drops_a_listing_at_zero (6ms)
passed Keeps_a_listing_with_one_left (5ms)
passed Lists_each_listing_under_its_game (26ms)
passed Opens_a_listing (8ms)
passed Refuses_a_count_under_one (3ms)
passed Refuses_a_game_the_shop_does_not_sell (5ms)
passed Refuses_a_listing_never_stocked (7ms)
passed Refuses_a_price_of_zero_or_less (3ms)
passed Refuses_a_restock_at_another_price (6ms)
passed Refuses_when_none_are_left (29ms)
passed Sells_one_at_the_listings_price (303ms)
```

7. **NuGet check.** Exit 0. Every line matches the handoff's.

```text
$ dotnet run scripts/nuget-check.cs
Pins against NuGet (newest of every version NuGet holds, listed or not)
  CritterWatch 2.0.0-alpha.1: newest 2.0.0-alpha.1, newest stable 1.5.2; pin is newest
  Wolverine.CritterWatch 2.0.0-alpha.1: newest 2.0.0-alpha.1, newest stable 1.5.2; pin is newest
  WolverineFx 7.0.0-rc.9: newest 7.0.0-rc.9, newest stable 6.68.1; pin is newest
  WolverineFx.Bobcat 7.0.0-rc.9: newest 7.0.0-rc.9, newest stable 6.68.1; pin is newest
  Marten 10.0.0-rc.6: newest 10.0.0-rc.6, newest stable 9.64.0; pin is newest
  Bobcat 1.3.5: newest 1.3.5, newest stable 1.3.5; pin is newest
  Bobcat.Generators 1.3.5: newest 1.3.5, newest stable 1.3.5; pin is newest
  Bobcat.TUnit 1.3.5: newest 1.3.5, newest stable 1.3.5; pin is newest
  Alba 9.0.0: newest 9.0.0, newest stable 9.0.0; pin is newest
  TUnit 1.90.6: newest 1.90.6, newest stable 1.90.6; pin is newest
  Testcontainers.PostgreSql 4.17.0: newest 4.17.0, newest stable 4.17.0; pin is newest

Floors the pinned packages declare on each other
  CritterWatch 2.0.0-alpha.1 needs Marten >= 10.0.0-rc.3: pinned 10.0.0-rc.6, met
  CritterWatch 2.0.0-alpha.1 needs Wolverine.CritterWatch >= 2.0.0-alpha.1: pinned 2.0.0-alpha.1, met
  CritterWatch 2.0.0-alpha.1 needs WolverineFx >= 7.0.0-rc.1: pinned 7.0.0-rc.9, met
  Wolverine.CritterWatch 2.0.0-alpha.1 needs WolverineFx >= 7.0.0-rc.1: pinned 7.0.0-rc.9, met
  WolverineFx.Bobcat 7.0.0-rc.9 needs Bobcat >= 1.3.5: pinned 1.3.5, met
  WolverineFx.Bobcat 7.0.0-rc.9 needs WolverineFx >= 7.0.0-rc.9: pinned 7.0.0-rc.9, met
  Bobcat.TUnit 1.3.5 needs Bobcat >= 1.3.5: pinned 1.3.5, met

Every floor is met.
$ echo $?
0
```

8. **CI.** The `build-and-specs` check ran on pull request 17 at `04608a7`, the last commit pushed before this Summary was written, and passed: [run 48410711272](https://github.com/erikshafer/CritterCards/actions/runs/48410711272), 21:34:48 to 21:35:37 UTC. The run at the pull request's head is for the look-over to name.

### Deviations

None. The pull request was opened with a placeholder body and its body then set to this Summary, which the handoff says is not a deviation.

### Spent against projected

- **Wall-clock:** about 6 minutes, 21:33 to about 21:39 UTC, under the projected 10 to 20. The local checks took about 2 minutes; the rest was the CI run and the report.
- **Compute:** as projected: one cloud container, one pull of `postgres:19.0` and `testcontainers/ryuk:0.14.0`, one restore and build, two spec runs (about 10 seconds each), one run each of the state-page rewrite and the NuGet check, and one GitHub Actions run (49 seconds) at `04608a7`, with one more at the report's commit.
- **Erik's attention:** as projected: none during the pass; one look-over and one yes naming the pull request are still to come.
- **Context and tokens:** moderate, as projected. The handoff was read once; the appendices were placed by command.
- **The record:** as projected: seven files on one branch; three commits (`7d9a2f7` plan, `04608a7` files and state page, then this report); one pull request.
- **Scope:** as projected: exactly the handoff's seven paths.
- **Account usage:** as projected: one cloud thread's run, and about two minutes of GitHub Actions time.
