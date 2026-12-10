# Box 2 · pass 5 — report

## Plan

1. Commit this file with only `## Plan` and `## Projected spend`.
2. Start Docker with `mirror.gcr.io` in front of Docker Hub, with the handoff's three commands, and check that it prints a version and the mirror.
3. Place the twelve files, one per appendix (A to L), each with the handoff's `awk` command run at the repo root as a shell command at the prompt. Appendices A, `src/CritterCards/NameBasedId.cs`, and C, `src/CritterCards/Sealed/SealedListing.cs`, are new; the command creates them. No script file, no project or package reference, and no `dotnet new`, `dotnet add` or `dotnet sln`.
4. Run the four state-page commands once each, as the handoff gives them, to move See today's sales and chapter 2's three slices from Handed off to Green.
5. Run `sha256sum -c` against the handoff's thirteen hashes. A mismatch is a stop.
6. Commit the thirteen files, staging by path.
7. Run checks 1 to 7 at the repo root as the handoff gives them, with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set for every `dotnet` command, and each exit code shown as `$ echo $?` straight after its command, captured with `rc=$?` before anything else prints.
8. Push the branch and open a pull request to `main`, so the CI workflow runs on it (check 8).
9. Finish this report with the CI run at the last pushed commit named, and set the pull request's body to the Summary.

## Projected spend

- **Wall-clock:** about 10 to 20 minutes: Docker's start and the first image pulls, a restore and build, two spec runs, four state-page runs, the NuGet check and the CI run. Box 2, pass 4 took about 6 minutes for a smaller pass; this one places twelve files, not five.
- **Compute:** one cloud container; Docker pulling `postgres:19.0` and the `testcontainers/ryuk` image once; one restore and build, two spec runs (checks 5 and 6), four runs of the state-page rewrite and one of the NuGet check; one GitHub Actions run on `ubuntu-latest` per push.
- **Erik's attention:** one look-over of the pull request and one yes naming it; no cards expected.
- **Context and tokens:** moderate. The handoff is read once; the appendices are placed by command, not retyped.
- **The record:** fourteen files on one branch (the twelve in the handoff's table, `docs/state.md` and this report); three commits; one pull request.
- **Scope:** exactly the handoff's fourteen paths.
- **Account usage:** one cloud thread's run on the Claude plan, and a few minutes of GitHub Actions time.

## Task

- **Report opening.** Committed this file with only `## Plan` and `## Projected spend` (commit `e8f5aef`), on the handoff's branch, `box-2/pass-5-sealed-product`, from `main` at `5434446`.
- **Docker.** Docker was not running. Started it with the handoff's three commands; the last printed `29.9.3 [https://mirror.gcr.io/]`. Both images the run needs, `testcontainers/ryuk:0.14.0` and `postgres:19.0`, were pulled on the first spec run with no refusal.
- **Files placed.** Placed the twelve files with the handoff's `awk` command, run at the repo root at the shell prompt, one per appendix, A to L, in the table's order, typed once inside a shell function as the handoff allows. Appendices A, `src/CritterCards/NameBasedId.cs`, and C, `src/CritterCards/Sealed/SealedListing.cs`, were created by the command. No script file was written, and no `dotnet new`, `dotnet add` or `dotnet sln` command was run.
- **State page.** Ran the four state-page commands once each, as the handoff gives them, in its order. Each exited 0 and printed the slice stages table with its row moved to Green.
- **Hashes.** Ran `sha256sum -c` against the handoff's thirteen hashes straight after; all thirteen were `OK`. (A first try read the wrong block of the handoff into the hash list and found no checksum lines; the list was then taken from the handoff's lines that start with a 64-character hash, and checked.) The thirteen files were committed together, staged by path (commit `a099e42`).
- **What changed,** read from `git diff --stat` before that commit: `NameBasedId.cs` and `SealedListing.cs` new; `Listing.cs` 17 lines, `StockSealed.cs` 33, `SellSealed.cs` 19, `SealedShelfListing.cs` 39, `TodaysSales.cs` 27, `EventStore.cs` 9, `StockSealedSpecs.cs` 84, `SealedShelfSpecs.cs` 71, `SellSealedSpecs.cs` 52, `TodaysSalesSpecs.cs` 27, and `docs/state.md` four rows changed. Each matches the handoff's table.
- **Checks 1 to 7** were run after that commit, at the repo root, with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` exported. Each command's output went to a file, with `rc=$?` captured straight after it, and both were shown afterwards. Checks 1 to 6 came out exactly as the handoff gives them; check 6's lines, durations aside, are identical to the handoff's (compared with `diff`). Check 7 exited 0, and three of its lines differ from the handoff's because NuGet gained versions after the freeze: deviation 1. Their commands and output are under Verified. `git status --short` was empty after the runs (`TestResults/` is ignored by `.gitignore`).
- **Pull request.** The branch was pushed and [pull request 20](https://github.com/erikshafer/CritterCards/pull/20) opened to `main` with a placeholder body, as the handoff allows, so the CI workflow ran on it (check 8). This report was then finished and committed, and the pull request's body set to its Summary.

## Role

- Every word placed came from the appendices, by command, and the state page from the handoff's four commands. Nothing was reworded, reordered or added. `Games.cs`, `Refused.cs`, `Shop.cs`, `Kind.cs`, `Condition.cs`, `Finish.cs`, `StockSingles.cs`, `SellSingle.cs`, `ShelfListing.cs`, `SpecStore.cs`, `EventModel.cs`, `StockSinglesSpecs.cs`, `ShelfListingSpecs.cs` and `SellSingleSpecs.cs` were not touched.
- No line in the appendices looked wrong.

## Context

- The context held for the build and the specs. The SDK here was 11.0.100, as `global.json` pins. Docker 29.9.3 started with the mirror, as the handoff says, and Testcontainers connected to it and started `postgres:19.0` beside the Ryuk container.
- `dotnet test` reported 29 specs, all passing and none skipped: chapter 1's fifteen, and chapter 2's fourteen, now regression specs, with "Keeps a sealed listing with one left" and "Counts sealed product too" among them.
- **Finding: NuGet moved after the freeze.** Marten 10.0.0, its first stable 10.x release, was published at 02:55 UTC on 10 December, and WolverineFx and WolverineFx.Bobcat 7.0.0-rc.10 at 03:45 UTC (NuGet's registration timestamps), both after the handoff's NuGet check. So the Marten line now reads `newest 10.0.0, newest stable 10.0.0; pin is behind`, and the two WolverineFx lines `newest 7.0.0-rc.10 … pin is behind`. The floors section is unchanged, and the check exited 0. Each line differs in more than its newest stable version, so it is deviation 1, not a Context-only finding. No pin was moved: moving a pin is a ruled step.
- As expected and not deviations: the environment's own branch name was `claude/project-thread-4rry98`, and the pass used the handoff's `box-2/pass-5-sealed-product`; commits are authored as `Claude <noreply@anthropic.com>`; the GitHub tool adds the platform's attribution header and a footer to the pull request body. Requesting Erik's review was refused (he is the pull request's author on GitHub); he is assigned.

## Constraints

- **Touch nothing not named.** `git diff --name-only main...HEAD` lists only the fourteen paths (check 1). No package reference, pin, project, CI workflow, skill or `.claude/` folder was touched, nor `README.md`, `AGENTS.md`, `docs/charter.md`, `docs/constraints.md`, `docs/cut-list.md`, `docs/glossary.md`, `docs/rulings.md`, `docs/tooling-triggers.md` or `docs/handoffs/template.md`. The four state-page commands ran once each, and the state page changed only as check 3 shows; the ledger and the open items were not touched.
- **No skill.** None was used.
- **The handoff, the merge, attribution.** The handoff was not edited. Nothing was merged. Commit messages carry no AI attribution; the pull request body's header and footer are the environment's, as the Context expects.
- **Deviations.** Each is numbered under Deviations.
- **Stop clause.** Not reached: Docker ran, no image pull was refused, every hash matched, and the build and the specs came out as checks 4 to 6 say. A NuGet check that differs from check 7 is a finding, not a stop.

## Summary

### Verified

1. **Paths.** Exactly the handoff's fourteen paths, and nothing else.

```text
$ git diff --name-only main...HEAD
docs/handoffs/box-2-pass-5-report.md
docs/state.md
src/CritterCards/EventStore.cs
src/CritterCards/NameBasedId.cs
src/CritterCards/Sealed/SealedListing.cs
src/CritterCards/Sealed/SealedShelfListing.cs
src/CritterCards/Sealed/SellSealed.cs
src/CritterCards/Sealed/StockSealed.cs
src/CritterCards/Singles/Listing.cs
src/CritterCards/Singles/TodaysSales.cs
tests/CritterCards.Specs/SealedShelfSpecs.cs
tests/CritterCards.Specs/SellSealedSpecs.cs
tests/CritterCards.Specs/StockSealedSpecs.cs
tests/CritterCards.Specs/TodaysSalesSpecs.cs
```

2. **Hashes.** All thirteen match the handoff's, character for character (also checked with `sha256sum -c` straight after placing, before the commit).

```text
$ sha256sum src/CritterCards/NameBasedId.cs src/CritterCards/Singles/Listing.cs src/CritterCards/Sealed/SealedListing.cs src/CritterCards/Sealed/StockSealed.cs src/CritterCards/Sealed/SellSealed.cs src/CritterCards/Sealed/SealedShelfListing.cs src/CritterCards/Singles/TodaysSales.cs src/CritterCards/EventStore.cs tests/CritterCards.Specs/StockSealedSpecs.cs tests/CritterCards.Specs/SealedShelfSpecs.cs tests/CritterCards.Specs/SellSealedSpecs.cs tests/CritterCards.Specs/TodaysSalesSpecs.cs docs/state.md
9e3a578a4a5302c39636fad61fb03e06a8947188a98710e45508fba6c6fef38d  src/CritterCards/NameBasedId.cs
977d56b8f37408046389098291335d5060f146a3e7d727144ebd81aacaddb6b5  src/CritterCards/Singles/Listing.cs
d59a8ffd155602af34012a255cf44ddea3d13fd235c7abd6280f98ed492be094  src/CritterCards/Sealed/SealedListing.cs
0fa11b8b2515633697f90968548b217b016affd0c5fd33437cd0da661fbefaa1  src/CritterCards/Sealed/StockSealed.cs
9a76ed291d76ed43491055951abbbc65a8afc3424ce7eeb0793240e3c4c52ff2  src/CritterCards/Sealed/SellSealed.cs
e6bfaef725c36a9f605ae61fc0b55d0b96855171d79d75ab4469ff4aa0af70bf  src/CritterCards/Sealed/SealedShelfListing.cs
0edb31212da3eedb08096327fc7094d6592ee4ea28b2de8846d4051e213b07be  src/CritterCards/Singles/TodaysSales.cs
9057f49f471a5ac034af0d0a9b240167ed2b440faa885ff52962c7031a1ce45a  src/CritterCards/EventStore.cs
b70437307b538007b6b550ec50b691c9294b0242b7dac8d8aa05e114499a48dc  tests/CritterCards.Specs/StockSealedSpecs.cs
82786742f87250dd09b3bf8a9b360092668fd4e8e5856309a9ad21972d7b2aa3  tests/CritterCards.Specs/SealedShelfSpecs.cs
08060271623ab191eff18d1967c03f265fa46a307c64adb04cb01fbe25813d20  tests/CritterCards.Specs/SellSealedSpecs.cs
6245bcb716975d52e0ec8d39400b66c2198cce342261758a5e9759d28b40c299  tests/CritterCards.Specs/TodaysSalesSpecs.cs
a3ccb26a4011ebc38532571b2b1140286be527de1fc4f89621314f175f0d3d27  docs/state.md
```

3. **State page.** See today's sales and chapter 2's three slices are Green, and nothing else changed.

```text
$ git diff -U0 main...HEAD -- docs/state.md | grep '^[-+]|'
-| See today's sales | `TodaysSalesSpecs` | Handed off |
-| Stock sealed product | `StockSealedSpecs` | Handed off |
-| See sealed on the shelf | `SealedShelfSpecs` | Handed off |
-| Sell sealed product | `SellSealedSpecs` | Handed off |
+| See today's sales | `TodaysSalesSpecs` | Green |
+| Stock sealed product | `StockSealedSpecs` | Green |
+| See sealed on the shelf | `SealedShelfSpecs` | Green |
+| Sell sealed product | `SellSealedSpecs` | Green |
```

4. **Build.** Exit 0, no warnings, no errors.

```text
$ dotnet build CritterCards.slnx
  Determining projects to restore...
  Restored /home/user/CritterCards/src/CritterCards/CritterCards.csproj (in 8.72 sec).
  Restored /home/user/CritterCards/tests/CritterCards.Specs/CritterCards.Specs.csproj (in 10.69 sec).
  CritterCards -> /home/user/CritterCards/src/CritterCards/bin/Debug/net11.0/CritterCards.dll
  CritterCards.Specs -> /home/user/CritterCards/tests/CritterCards.Specs/bin/Debug/net11.0/CritterCards.Specs.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:15.81
$ echo $?
0
```

5. **Specs.** Exit 0; 29 in total, none failed, 29 succeeded, none skipped.

```text
$ dotnet test --solution CritterCards.slnx
Running tests from /home/user/CritterCards/tests/CritterCards.Specs/bin/Debug/net11.0/CritterCards.Specs.dll (net11.0|x64)
/home/user/CritterCards/tests/CritterCards.Specs/bin/Debug/net11.0/CritterCards.Specs.dll (net11.0|x64) passed [+29/x0/?0] (13s 465ms)

  In process file artifacts produced:
    - /home/user/CritterCards/TestResults/CritterCards.Specs-linux-net11.0-report.html

Test run summary: Passed!
  total: 29
  failed: 0
  succeeded: 29
  skipped: 0
  duration: 14s 018ms
$ echo $?
0
```

6. **The 29 specs by name.** The 29 lines the handoff gives, durations aside. All twenty-nine pass.

```text
$ dotnet test --solution CritterCards.slnx --output Detailed | grep -E '^(passed|skipped) ' | sort
passed Adds_to_a_listing (15ms)
passed Adds_to_a_sealed_listing (20ms)
passed Counts_down_on_a_sale (7ms)
passed Counts_down_on_a_sale (8ms)
passed Counts_sealed_product_too (30ms)
passed Counts_todays_sales_only (280ms)
passed Drops_a_listing_at_zero (12ms)
passed Drops_a_sealed_listing_at_zero (316ms)
passed Keeps_a_listing_with_one_left (9ms)
passed Keeps_a_sealed_listing_with_one_left (52ms)
passed Lists_each_listing_under_its_game (12ms)
passed Lists_each_sealed_listing_under_its_game (12ms)
passed Opens_a_listing (10ms)
passed Opens_a_sealed_listing (22ms)
passed Refuses_a_count_under_one (12ms)
passed Refuses_a_count_under_one (6ms)
passed Refuses_a_game_the_shop_does_not_sell (7ms)
passed Refuses_a_game_the_shop_does_not_sell (9ms)
passed Refuses_a_listing_never_stocked (15ms)
passed Refuses_a_price_of_zero_or_less (10ms)
passed Refuses_a_price_of_zero_or_less (4ms)
passed Refuses_a_restock_at_another_price (10ms)
passed Refuses_a_restock_at_another_price (12ms)
passed Refuses_a_sealed_listing_never_stocked (12ms)
passed Refuses_when_none_are_left (24ms)
passed Refuses_when_none_are_left (51ms)
passed Sells_one_at_the_listings_price (22ms)
passed Sells_one_at_the_listings_price (94ms)
passed Shows_none_sold_on_a_quiet_day (28ms)
```

7. **NuGet check.** Exit 0. Every line matches the handoff's except the WolverineFx, WolverineFx.Bobcat and Marten lines, where NuGet gained versions after the freeze (deviation 1). The floors are unchanged and all met.

```text
$ dotnet run scripts/nuget-check.cs
Pins against NuGet (newest of every version NuGet holds, listed or not)
  CritterWatch 2.0.0-alpha.1: newest 2.0.0-alpha.1, newest stable 1.5.2; pin is newest
  Wolverine.CritterWatch 2.0.0-alpha.1: newest 2.0.0-alpha.1, newest stable 1.5.2; pin is newest
  WolverineFx 7.0.0-rc.9: newest 7.0.0-rc.10, newest stable 6.68.1; pin is behind
  WolverineFx.Bobcat 7.0.0-rc.9: newest 7.0.0-rc.10, newest stable 6.68.1; pin is behind
  Marten 10.0.0-rc.6: newest 10.0.0, newest stable 10.0.0; pin is behind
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

8. **CI.** The `build-and-specs` check ran on pull request 20 at `a099e42`, the last commit pushed before this Summary was written, and passed: [run 48471043699](https://github.com/erikshafer/CritterCards/actions/runs/48471043699), 04:19:10 to 04:20:02 UTC. The run at the pull request's head is for the look-over to name.

### Deviations

1. **Check 7 differs from the handoff in three lines, because NuGet gained versions after the freeze.** Marten 10.0.0 (stable) was published at 02:55 UTC and WolverineFx and WolverineFx.Bobcat 7.0.0-rc.10 at 03:45 UTC on 10 December, after the handoff's check. The Marten line now reads `newest 10.0.0, newest stable 10.0.0; pin is behind`, and the WolverineFx and WolverineFx.Bobcat lines `newest 7.0.0-rc.10, newest stable 6.68.1; pin is behind`. The handoff counts this as a finding, not a stop. No pin was moved; whether to move Marten to 10.0.0 and WolverineFx to 7.0.0-rc.10 is a ruled step for Erik.

The pull request was opened with a placeholder body and its body then set to this Summary, which the handoff says is not a deviation.

### Spent against projected

- **Wall-clock:** about 4 minutes, 04:17 to about 04:21 UTC, under the projected 10 to 20. The local checks took about a minute and a half; the rest was the CI run (52 seconds) and the report.
- **Compute:** as projected: one cloud container, one pull of `postgres:19.0` and `testcontainers/ryuk:0.14.0`, one restore and build, two spec runs (about 14 seconds each), four runs of the state-page rewrite and one of the NuGet check, and one GitHub Actions run at `a099e42`, with one more at the report's commit.
- **Erik's attention:** as projected: none during the pass; one look-over and one yes naming the pull request are still to come. Deviation 1 adds one question for him, whether to move the Marten and WolverineFx pins, which this pass does not ask.
- **Context and tokens:** moderate, as projected. The handoff was read once; the appendices were placed by command.
- **The record:** as projected: fourteen files on one branch; three commits (`e8f5aef` plan, `a099e42` files and state page, then this report); one pull request.
- **Scope:** as projected: exactly the handoff's fourteen paths.
- **Account usage:** as projected: one cloud thread's run, and a few minutes of GitHub Actions time.
