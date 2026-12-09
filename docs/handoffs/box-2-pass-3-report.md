# Box 2 · pass 3 — report

## Plan

1. Commit this file with only `## Plan` and `## Projected spend`.
2. Start Docker with `mirror.gcr.io` in front of Docker Hub, with the handoff's three commands, and check that it prints a version and the mirror.
3. Place the five files, one per appendix (A to E), each with the handoff's `awk` command run at the repo root as a shell command at the prompt. No script file, no project or package reference, and no `dotnet new`, `dotnet add` or `dotnet sln`.
4. Run the two state-page commands once each, as the handoff gives them: the `sed` that deletes the open item for the moved pins, then the state-page rewrite that moves See the shelf from Handed off to Green.
5. Run `sha256sum -c` against the handoff's six hashes. A mismatch is a stop.
6. Commit the six files, staging by path.
7. Run checks 1 to 7 at the repo root as the handoff gives them, with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set for every `dotnet` command, and each exit code shown as `$ echo $?` straight after its command, captured before anything else prints.
8. Push the branch and open a pull request to `main`, so the CI workflow runs on it (check 8).
9. Finish this report with the CI run at the last pushed commit named, and set the pull request's body to the Summary.

## Projected spend

- **Wall-clock:** about 15 to 25 minutes: Docker's start and the first image pulls, a restore of the moved pins, two spec runs, the NuGet check and the CI run. Box 2, pass 2 took about 5 minutes of machine time for the same kind of pass.
- **Compute:** one cloud container; Docker pulling `postgres:19.0` and the `testcontainers/ryuk` image once; one restore and build, two spec runs (checks 5 and 6), one run each of the state-page rewrite and the NuGet check; one GitHub Actions run on `ubuntu-latest` per push.
- **Erik's attention:** one look-over of the pull request and one yes naming it; no cards expected.
- **Context and tokens:** moderate. The handoff is read once; the appendices are placed by command, not retyped.
- **The record:** seven files on one branch (the five in the handoff's table, `docs/state.md` and this report); three commits; one pull request.
- **Scope:** exactly the handoff's seven paths.
- **Account usage:** one cloud thread's run on the Claude plan, and a few minutes of GitHub Actions time.

## Task

- **Report opening.** Committed this file with only `## Plan` and `## Projected spend` (commit `3b1d04b`), on the handoff's branch, `box-2/pass-3-see-the-shelf`, from `main` at `9f28371`.
- **Docker.** Docker was not running. Started it with the handoff's three commands; the last printed `29.9.3 [https://mirror.gcr.io/]`. Both images the run needs, `testcontainers/ryuk:0.14.0` and `postgres:19.0`, were pulled on the first spec run with no refusal.
- **Files placed.** Placed the five files with the handoff's `awk` command, run at the repo root at the shell prompt, one per appendix, A to E, in the table's order, typed once inside a shell function as the handoff allows. No script file was written, and no `dotnet new`, `dotnet add` or `dotnet sln` command was run.
- **State page.** Ran the `sed` that deletes the open item for the moved pins once, then the state-page rewrite once, both as the handoff gives them. The rewrite exited 0 and printed the slice stages table with See the shelf at Green.
- **Hashes.** Ran `sha256sum -c` against the handoff's six hashes straight after; all six were `OK`. The six files were committed together, staged by path (commit `945e724`).
- **What changed,** read from `git diff --stat` before that commit: `Directory.Packages.props` 3 pins, `EventStore.cs` 10 lines, `ShelfListing.cs` 38 lines added, `SpecStore.cs` 8 lines, `ShelfListingSpecs.cs` 57 lines, `docs/state.md` one row deleted and one row changed. Each matches the handoff's table.
- **Checks 1 to 7** were run after that commit, at the repo root, with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` exported. Each command's output went to a file, with `rc=$?` captured on the same line straight after it, and both were shown afterwards. All seven passed; check 7 printed one line that differs from the handoff's, a finding (Deviation 1). Their commands and output are under Verified. `git status --short` was empty after the runs (`TestResults/` is ignored by `.gitignore`).
- **Pull request.** The branch was pushed and [pull request 15](https://github.com/erikshafer/CritterCards/pull/15) opened to `main`, so the CI workflow ran on it (check 8). This report was then finished and committed, and the pull request's body set to its Summary.

## Role

- Every word placed came from the appendices, by command, and the state page from the handoff's two commands. Nothing was reworded, reordered or added. `Listing.cs`, `StockSingles.cs`, `SellSingle.cs`, `TodaysSales.cs` and the specs of the other three slices were not touched.
- No line in the appendices looked wrong.

## Context

- The context held. The SDK here was 11.0.100, as `global.json` pins. Docker 29.9.3 started with the mirror, as the handoff says, and Testcontainers connected to it and started `postgres:19.0` beside the Ryuk container.
- `dotnet test` reported 13 specs: the twelve of stock singles, see the shelf and sell a single passing, and the one of see today's sales skipped as `acceptance spec, not yet passing`, as the handoff expects.
- The moved pins restored and built with no warnings. CritterWatch is still 2.0.0-alpha.1, its newest, and its floors are met; no project references it, so whether it runs against the moved pins is not tested here, as the handoff says.
- One thing has moved since the freeze: NuGet now holds WolverineFx 6.68.1 as the newest stable, where the freeze saw 6.68.0 (Deviation 1). The newest overall is still 7.0.0-rc.9, the pin.
- As expected and not deviations: the environment's own branch name was `claude/project-thread-48mtfp`, and the pass used the handoff's `box-2/pass-3-see-the-shelf`; commits are authored as `Claude <noreply@anthropic.com>`; the GitHub tool adds the platform's attribution header and a footer to the pull request body. Requesting Erik's review was refused (he is the pull request's author on GitHub); he is assigned.

## Constraints

- **Touch nothing not named.** `git diff --name-only main...HEAD` lists only the seven paths (check 1). No package reference, pin beyond Appendix A, project, CI workflow, skill or `.claude/` folder was touched, nor `README.md`, `AGENTS.md`, `docs/charter.md`, `docs/constraints.md`, `docs/cut-list.md`, `docs/glossary.md`, `docs/rulings.md`, `docs/tooling-triggers.md` or `docs/handoffs/template.md`. The two state-page commands ran once each, and the state page changed only as check 3 shows.
- **No skill.** None was used.
- **The handoff, the merge, attribution.** The handoff was not edited. Nothing was merged. Commit messages carry no AI attribution; the pull request body's header and footer are the environment's, as the Context expects.
- **Deviations.** Each is numbered under Deviations.
- **Stop clause.** Not reached: Docker ran, no image pull was refused, every hash matched, and the build and the specs came out as checks 4 to 6 say. Check 7's difference is a finding, not a stop.

## Summary

### Verified

1. **Paths.** Exactly the handoff's seven paths, and nothing else.

```text
$ git diff --name-only main...HEAD
Directory.Packages.props
docs/handoffs/box-2-pass-3-report.md
docs/state.md
src/CritterCards/EventStore.cs
src/CritterCards/Singles/ShelfListing.cs
tests/CritterCards.Specs/ShelfListingSpecs.cs
tests/CritterCards.Specs/SpecStore.cs
```

2. **Hashes.** All six match the handoff's, character for character (also checked with `sha256sum -c` straight after placing, before the commit).

```text
$ sha256sum Directory.Packages.props src/CritterCards/EventStore.cs src/CritterCards/Singles/ShelfListing.cs tests/CritterCards.Specs/SpecStore.cs tests/CritterCards.Specs/ShelfListingSpecs.cs docs/state.md
1d5bf9752d81f65eb55a828b0ff81aaef89f192e27bdfe8f0b096382781a95cb  Directory.Packages.props
8504a8053d57decc76b13136afc89bb8a6b39669408e7e40fba8e0ddc375a220  src/CritterCards/EventStore.cs
14c1ab3e023ebfebb5d18690f14a684e101c774cc1f9a66bde50a57a8b1790fd  src/CritterCards/Singles/ShelfListing.cs
05aa098df1022929b1dd247d6281422686d8e001d45e104893b402b5280bba04  tests/CritterCards.Specs/SpecStore.cs
f0f7fc55c2c2a178e721469a3cf3ca024e018d0b9e6c15a29e4f52aaa7272252  tests/CritterCards.Specs/ShelfListingSpecs.cs
1c88a7e317e0b460698ea4221c4740b6ce821e0a923d88e29098303ac68ade05  docs/state.md
```

3. **State page.** The open item for the moved pins is gone, See the shelf is Green, and nothing else changed.

```text
$ git diff -U0 main...HEAD -- docs/state.md | grep '^[-+]|'
-| WolverineFx 7.0.0-rc.1 and Marten 10.0.0-rc.3, behind the newest on NuGet | Box 2, pass 3 moves them to 7.0.0-rc.9 and 10.0.0-rc.6 |
-| See the shelf | `ShelfListingSpecs` | Handed off |
+| See the shelf | `ShelfListingSpecs` | Green |
```

4. **Build.** Exit 0, no warnings, no errors.

```text
$ dotnet build CritterCards.slnx
  Determining projects to restore...
  Restored /home/user/CritterCards/src/CritterCards/CritterCards.csproj (in 7.3 sec).
  Restored /home/user/CritterCards/tests/CritterCards.Specs/CritterCards.Specs.csproj (in 9.48 sec).
  CritterCards -> /home/user/CritterCards/src/CritterCards/bin/Debug/net11.0/CritterCards.dll
  CritterCards.Specs -> /home/user/CritterCards/tests/CritterCards.Specs/bin/Debug/net11.0/CritterCards.Specs.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:13.73
$ echo $?
0
```

5. **Specs.** Exit 0; 13 in total, none failed, 12 succeeded, 1 skipped as `acceptance spec, not yet passing`.

```text
$ dotnet test --solution CritterCards.slnx
Running tests from /home/user/CritterCards/tests/CritterCards.Specs/bin/Debug/net11.0/CritterCards.Specs.dll (net11.0|x64)
skipped Counts_todays_sales_only
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from /home/user/CritterCards/tests/CritterCards.Specs/bin/Debug/net11.0/CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: See today's sales
    ═══════════════════════════
    
      Counts todays sales only ACCEPTANCE: FAILING
      ──────────────────────────────────
        · Given SingleSold at $3.00 yesterday — declared
        · And   SingleSold at $2.50 today — declared
        · And   SingleSold at $4.00 today — declared
        · Then  today's sales show 2 singles and a total of $6.50 — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
      Duration: 11ms (steps 0ms)
    
  Error output
/home/user/CritterCards/tests/CritterCards.Specs/bin/Debug/net11.0/CritterCards.Specs.dll (net11.0|x64) passed [+12/x0/?1] (11s 818ms)

  In process file artifacts produced:
    - /home/user/CritterCards/TestResults/CritterCards.Specs-linux-net11.0-report.html

Test run summary: Passed!
  total: 13
  failed: 0
  succeeded: 12
  skipped: 1
  duration: 12s 307ms
$ echo $?
0
```

6. **The 13 specs by name.** The 13 lines the handoff gives, durations aside.

```text
$ dotnet test --solution CritterCards.slnx --output Detailed | grep -E '^(passed|skipped) ' | sort
passed Adds_to_a_listing (9ms)
passed Counts_down_on_a_sale (6ms)
passed Drops_a_listing_at_zero (6ms)
passed Lists_each_listing_under_its_game (38ms)
passed Opens_a_listing (11ms)
passed Refuses_a_count_under_one (3ms)
passed Refuses_a_game_the_shop_does_not_sell (8ms)
passed Refuses_a_listing_never_stocked (7ms)
passed Refuses_a_price_of_zero_or_less (3ms)
passed Refuses_a_restock_at_another_price (6ms)
passed Refuses_when_none_are_left (42ms)
passed Sells_one_at_the_listings_price (385ms)
skipped Counts_todays_sales_only
```

7. **NuGet check.** Exit 0. Every line matches the handoff's but two: WolverineFx and WolverineFx.Bobcat now show a newest stable of 6.68.1, not 6.68.0 (Deviation 1). Every pin is still the newest, and every floor is met.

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

8. **CI.** The `build-and-specs` check ran on pull request 15 at `945e724`, the last commit pushed before this Summary was written, and passed: [run 48353761741](https://github.com/erikshafer/CritterCards/actions/runs/48353761741), 16:48:48 to 16:49:44 UTC. The run at the pull request's head is for the look-over to name.

### Deviations

1. **NuGet gained a version since the freeze.** Check 7 printed `newest stable 6.68.1` for WolverineFx and WolverineFx.Bobcat, where the handoff gives `6.68.0`. NuGet has published WolverineFx 6.68.1 since the freeze. It is a finding, as the handoff says, not a stop: the pins are 7.0.0-rc.9, still the newest of every version NuGet holds, and no pin moved.
2. **The pull request opened before its Summary.** The CI workflow runs only on `pull_request`, so the pull request had to exist for check 8's run to start. It was opened with a one-line placeholder body after the code commit was pushed, and its body was set to this Summary once this report was committed. Pass 2 did the same.

### Spent against projected

- **Wall-clock:** about 10 minutes, 16:47 to about 16:57 UTC, under the projected 15 to 25. The local checks took under 2 minutes; the rest was the CI run and the report.
- **Compute:** as projected: one cloud container, one pull of `postgres:19.0` and `testcontainers/ryuk:0.14.0`, one restore and build, two spec runs (about 12 seconds each), one run each of the state-page rewrite and the NuGet check, and one GitHub Actions run (56 seconds) at `945e724`, with one more at the report's commit.
- **Erik's attention:** as projected: none during the pass; one look-over and one yes naming the pull request are still to come.
- **Context and tokens:** moderate, as projected. The handoff was read once; the appendices were placed by command.
- **The record:** as projected: seven files on one branch; three commits (`3b1d04b` plan, `945e724` files and state page, then this report); one pull request.
- **Scope:** as projected: exactly the handoff's seven paths.
- **Account usage:** as projected: one cloud thread's run, and about two minutes of GitHub Actions time.
