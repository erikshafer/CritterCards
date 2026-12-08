# Box 1 · pass 4 — report

## Plan

1. Commit this file with only `## Plan` and `## Projected spend`.
2. Make the three folders with the handoff's `mkdir -p` command.
3. Place the twenty-two files, one per appendix (A to V), each with the handoff's `awk` command run at the repo root as a shell command at the prompt. No script file, no `dotnet new`, no `dotnet sln`.
4. Run `sha256sum` on the twenty-two files right after placing them. A mismatch is a stop.
5. Commit the twenty-two files, staging by path.
6. Run checks 1 to 5 as the handoff gives them, with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set for every `dotnet` command: `git diff --name-only main...HEAD`, `sha256sum`, `dotnet build CritterCards.slnx`, `dotnet test --solution CritterCards.slnx`, and the three `curl` checks against NuGet.
7. Push the branch and open a pull request to `main`, so the CI workflow runs on it (check 6).
8. Finish this report with the CI run named, and set the pull request's body to the Summary.

## Projected spend

- **Wall-clock:** about 30 to 45 minutes, most of it the first restore and the CI run.
- **Compute:** one cloud container; one restore, one build and one test run of two small projects; four HTTPS requests to NuGet; one GitHub Actions run on `ubuntu-latest`.
- **Erik's attention:** one look-over of the pull request; no cards expected.
- **Context and tokens:** moderate. The handoff is read once; the appendices are placed by command, not retyped.
- **The record:** twenty-three files on one branch (the twenty-two in the handoff's table and this report); three or four commits; one pull request.
- **Scope:** exactly the handoff's twenty-two files and this report.
- **Account usage:** one cloud thread's run on the Claude plan, and a few minutes of GitHub Actions time.

## Task

- **Report opening.** Committed this file with only `## Plan` and `## Projected spend` (commit `8e214e3`).
- **Folders.** Made with the handoff's `mkdir -p src/CritterCards/Singles tests/CritterCards.Specs .github/workflows`.
- **Files placed.** Each of the twenty-two files was placed with the handoff's `awk` command, run at the repo root at the shell prompt, one per appendix, A to V, in the table's order (see deviation 1 for how the command was typed). No script file was written, and no `dotnet new` or `dotnet sln` command was run. Every hash was checked straight after placing, and every one matched the handoff's. The twenty-two files were committed together in one commit, staged by path (commit `3b384a5`).
- **What changed,** read from `git diff --stat main` after placing: `global.json` gains the `test` section; `Directory.Packages.props` gains three pins; `CritterCards.slnx` gains both projects; `docs/rulings.md` gains ten entries; `docs/glossary.md` gains twelve terms; `docs/state.md` is rewritten (twelve lines in, three out); `docs/cut-list.md` gains three rows; the fifteen other files are new. Each matches the handoff's table.
- **Checks 1 to 5** were run after that commit, as the handoff gives them, with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set for both `dotnet` commands. All five passed. Their commands and output are under Verified.
- **Pull request.** The branch was pushed and [pull request 7](https://github.com/erikshafer/CritterCards/pull/7) opened to `main`, so the new CI workflow ran on it (check 6). This report was then finished and committed, and the pull request's body set to its Summary.

## Role

- Every word placed came from the appendices, by command. Nothing was reworded, reordered or added. No record gained a method, and every spec body still only throws.
- No line in the appendices looked wrong. The counts in the handoff's table (three pins, ten entries, twelve terms, three rows, 6 + 3 + 3 + 1 pending specs) match what was placed.

## Context

- The context held. On SDK 11.0.100 here, the files built with no warnings, and `dotnet test` ran the 13 specs and reported all of them skipped as acceptance specs not yet passing, as the freeze-time check found. Bobcat printed each spec's Given, When and Then from its comments, so Bobcat.Generators read them.
- The pins were confirmed again on NuGet by check 5. Bobcat.TUnit 1.3.5's nuspec has three dependency groups (net9.0, net10.0 and net11.0), each declaring the same floors, Bobcat 1.3.5 and TUnit.Core 1.74.0; see deviation 3.
- `actions/checkout@v6` and `actions/setup-dotnet@v5` resolved and ran on GitHub (check 6). `setup-dotnet` installed SDK 11.0.100 from `global.json`.
- `dotnet test` wrote an HTML report under `TestResults/`, and the build wrote `bin/` and `obj/`. The existing `.gitignore` keeps all three out of git; `git status` was clean after the runs.
- The cloud git identity, `Claude <noreply@anthropic.com>`, authored the commits, and the pull request body carries the footer the cloud GitHub tool adds. Neither is a deviation, as the handoff says.

## Constraints

- Touched only the twenty-three paths check 1 lists. No behaviour, no spec body beyond its appendix, no pin or package reference beyond the appendices, no skill, no `.claude/` folder, and no change to `README.md`, `AGENTS.md`, `docs/charter.md`, `docs/constraints.md` or `docs/tooling-triggers.md`.
- No skill was used. The handoff was not edited. Nothing was merged.
- Commit messages carry no AI attribution. The pull request body carries the cloud tool's footer, as above.
- The stop clause did not fire: every check ran, every hash matched, and the build and specs came out as checks 3 and 4 say.

## Summary

### Verified

1. **Paths.** Twenty-three paths, exactly the handoff's list.

```text
$ git diff --name-only main...HEAD
.github/workflows/ci.yml
CritterCards.slnx
Directory.Packages.props
docs/cut-list.md
docs/glossary.md
docs/handoffs/box-1-pass-4-report.md
docs/rulings.md
docs/state.md
global.json
src/CritterCards/CritterCards.csproj
src/CritterCards/Games.cs
src/CritterCards/Singles/Condition.cs
src/CritterCards/Singles/Finish.cs
src/CritterCards/Singles/SellSingle.cs
src/CritterCards/Singles/ShelfListing.cs
src/CritterCards/Singles/StockSingles.cs
src/CritterCards/Singles/TodaysSales.cs
tests/CritterCards.Specs/CritterCards.Specs.csproj
tests/CritterCards.Specs/EventModel.cs
tests/CritterCards.Specs/SellSingleSpecs.cs
tests/CritterCards.Specs/ShelfListingSpecs.cs
tests/CritterCards.Specs/StockSinglesSpecs.cs
tests/CritterCards.Specs/TodaysSalesSpecs.cs
```

2. **Hashes.** All twenty-two match the handoff's, line for line.

```text
$ sha256sum global.json Directory.Packages.props CritterCards.slnx src/CritterCards/CritterCards.csproj src/CritterCards/Games.cs src/CritterCards/Singles/Finish.cs src/CritterCards/Singles/Condition.cs src/CritterCards/Singles/StockSingles.cs src/CritterCards/Singles/ShelfListing.cs src/CritterCards/Singles/SellSingle.cs src/CritterCards/Singles/TodaysSales.cs tests/CritterCards.Specs/CritterCards.Specs.csproj tests/CritterCards.Specs/EventModel.cs tests/CritterCards.Specs/StockSinglesSpecs.cs tests/CritterCards.Specs/ShelfListingSpecs.cs tests/CritterCards.Specs/SellSingleSpecs.cs tests/CritterCards.Specs/TodaysSalesSpecs.cs .github/workflows/ci.yml docs/rulings.md docs/glossary.md docs/state.md docs/cut-list.md
3ac750e83fc5d4d1b89300f11f0d424f58731aad55f353aeddd3ca8b40d6c979  global.json
24c93b8371da1b2630ac65b1cf5bf1693e02f5a0594a43585d514ca13fad125a  Directory.Packages.props
5b96a23d859247338fefc36b7149241a856d45b08f17b1d9bbf0df4678479d03  CritterCards.slnx
e18704e59bccae9acd3260801af5b3fa260df2db16230b857ad65cba5cb12bf2  src/CritterCards/CritterCards.csproj
9f4b2adb2832ce6835b926f801f63be1fdf5f7106342f5fbda79ac910ef372bd  src/CritterCards/Games.cs
f0248c9244744256054a559ee4975628fcd5032ef755608e53ccebb42364734c  src/CritterCards/Singles/Finish.cs
06f016c89ede2a06d22063796581a9d045b209d00ba7d2d8b885835f03943af6  src/CritterCards/Singles/Condition.cs
8837dda0e03fc1778dcd0d06d3428ec80a1819895ff1d4fe6ce6ca628749bbac  src/CritterCards/Singles/StockSingles.cs
e1c0b5e4b6852ebda18608686b0c8ac367ee690df23ed37dbf43834268fc03cb  src/CritterCards/Singles/ShelfListing.cs
c72f480ff672b51204627afe51b517f80f1915e5d61c1151ff2377f7ad23c21c  src/CritterCards/Singles/SellSingle.cs
69dbd13a585370d759c2e46b2d8d1e37c2b40a626e65cffa22ae3ea4c8082097  src/CritterCards/Singles/TodaysSales.cs
c42a952cb69cfdfabad8a5740c8c471a7876d4c763fb6e52e4d24c888237368d  tests/CritterCards.Specs/CritterCards.Specs.csproj
ec70f0c75fa357235e7ec1566b327a64472851db3c67c870402958a5dc1b7bbc  tests/CritterCards.Specs/EventModel.cs
7e0092bcd048f03e08b9cedd4d8ff5b9920f40912930b9f713cd2ca4a7097a18  tests/CritterCards.Specs/StockSinglesSpecs.cs
f86c9f69f531d245549ed7174992e14295ae7c5fae444be82977dc4daab8018b  tests/CritterCards.Specs/ShelfListingSpecs.cs
936045c3edc75431f87d1ac27d968315f7753e0592ab2fd11cdd57f30192f665  tests/CritterCards.Specs/SellSingleSpecs.cs
3758b345857f7a6c43735b31cf09c45da51800a2d47933c7685d137cc5216c3d  tests/CritterCards.Specs/TodaysSalesSpecs.cs
a442763108431ad51aade07ad5743b76a64274f41e540062d81770bef7b8de8f  .github/workflows/ci.yml
d162b75ec7228537847e152ed9c20f222f9e4cb3d725dde6e87978752f841bec  docs/rulings.md
ede1ccdfb38a9c167de3a1d8b1bda143088b2c27867339d4ef3b5afa12d92c98  docs/glossary.md
edd26fb8914f940e61e22992fd7aeccddeeb4a1400e3626a2896fb2a7e94a329  docs/state.md
f48baf3cdbba2b40bb9f31a1e641b57ad5e53423058f19574e963ff35db010a7  docs/cut-list.md
```

3. **Build.** Exit 0, `0 Warning(s)`, `0 Error(s)`. The `exit:` line is `echo "exit: $?"`, appended to show the exit code.

```text
$ dotnet build CritterCards.slnx
  Determining projects to restore...
  Restored /home/user/CritterCards/src/CritterCards/CritterCards.csproj (in 92 ms).
  Restored /home/user/CritterCards/tests/CritterCards.Specs/CritterCards.Specs.csproj (in 3.06 sec).
  CritterCards -> /home/user/CritterCards/src/CritterCards/bin/Debug/net11.0/CritterCards.dll
  CritterCards.Specs -> /home/user/CritterCards/tests/CritterCards.Specs/bin/Debug/net11.0/CritterCards.Specs.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:08.62
exit: 0
```

4. **Specs.** Exit 0; `total: 13`, `failed: 0`, `succeeded: 0`, `skipped: 13`. Every one of the 13 is skipped as `acceptance spec, not yet passing`. The `exit:` line is appended as in check 3.

```text
$ dotnet test --solution CritterCards.slnx
Running tests from /home/user/CritterCards/tests/CritterCards.Specs/bin/Debug/net11.0/CritterCards.Specs.dll (net11.0|x64)
skipped Drops_a_listing_at_zero
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from /home/user/CritterCards/tests/CritterCards.Specs/bin/Debug/net11.0/CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: See the shelf
    ═══════════════════════
    
      Drops a listing at zero ACCEPTANCE: FAILING
      ─────────────────────────────────
        · Given SinglesStocked: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 1 — declared
        · And   SingleSold for that listing — declared
        · Then  the shelf does not show Mossback Badger — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
      Duration: 32ms (steps 0ms)
    
  Error output
skipped Counts_down_on_a_sale
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from /home/user/CritterCards/tests/CritterCards.Specs/bin/Debug/net11.0/CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: See the shelf
    ═══════════════════════
    
      Counts down on a sale ACCEPTANCE: FAILING
      ───────────────────────────────
        · Given SinglesStocked: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 3 — declared
        · And   SingleSold for that listing — declared
        · Then  the shelf shows Mossback Badger with 2 on hand — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
      Duration: 33ms (steps 0ms)
    
  Error output
skipped Adds_to_a_listing
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from /home/user/CritterCards/tests/CritterCards.Specs/bin/Debug/net11.0/CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Stock singles
    ═══════════════════════
    
      Adds to a listing ACCEPTANCE: FAILING
      ───────────────────────────
        · Given SinglesStocked: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 3 — declared
        · When  StockSingles: the same game, card, set, finish and condition, $2.50, count 2 — declared
        · Then  SinglesStocked for the same listing with count 2 — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
      Duration: 32ms (steps 0ms)
    
  Error output
skipped Sells_one_at_the_listings_price
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from /home/user/CritterCards/tests/CritterCards.Specs/bin/Debug/net11.0/CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Sell a single
    ═══════════════════════
    
      Sells one at the listings price ACCEPTANCE: FAILING
      ─────────────────────────────────────────
        · Given SinglesStocked: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 3 — declared
        · When  SellSingle for that listing — declared
        · Then  SingleSold for that listing, game Thicket, at $2.50 — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
      Duration: 35ms (steps 0ms)
    
  Error output
skipped Refuses_a_listing_never_stocked
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from /home/user/CritterCards/tests/CritterCards.Specs/bin/Debug/net11.0/CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Sell a single
    ═══════════════════════
    
      Refuses a listing never stocked ACCEPTANCE: FAILING
      ─────────────────────────────────────────
        · Given no listing was ever stocked — declared
        · When  SellSingle for a listing id nothing has used — declared
        · Then  the command is refused and no event is appended — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
      Duration: 28ms (steps 0ms)
    
  Error output
skipped Opens_a_listing
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from /home/user/CritterCards/tests/CritterCards.Specs/bin/Debug/net11.0/CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Stock singles
    ═══════════════════════
    
      Opens a listing ACCEPTANCE: FAILING
      ─────────────────────────
        · Given no listing for Thicket, Mossback Badger, set Wildwood, non-foil, near mint — declared
        · When  StockSingles: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 3 — declared
        · Then  SinglesStocked for a new listing with those fields and count 3 — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
      Duration: 32ms (steps 0ms)
    
  Error output
skipped Lists_each_listing_under_its_game
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from /home/user/CritterCards/tests/CritterCards.Specs/bin/Debug/net11.0/CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: See the shelf
    ═══════════════════════
    
      Lists each listing under its game ACCEPTANCE: FAILING
      ───────────────────────────────────────────
        · Given SinglesStocked: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 3 — declared
        · And   SinglesStocked: Emberhowl, Cinder Wolf, set Ashfall, foil, lightly played, $6.00, count 1 — declared
        · Then  the shelf shows Mossback Badger under Thicket with 3 on hand — declared
        · And   the shelf shows Cinder Wolf under Emberhowl with 1 on hand — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
      Duration: 32ms (steps 0ms)
    
  Error output
skipped Refuses_a_count_under_one
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from /home/user/CritterCards/tests/CritterCards.Specs/bin/Debug/net11.0/CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Stock singles
    ═══════════════════════
    
      Refuses a count under one ACCEPTANCE: FAILING
      ───────────────────────────────────
        · Given no listing for Thicket, Mossback Badger, set Wildwood, non-foil, near mint — declared
        · When  StockSingles: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 0 — declared
        · Then  the command is refused and no event is appended — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
    
  Error output
skipped Refuses_when_none_are_left
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from /home/user/CritterCards/tests/CritterCards.Specs/bin/Debug/net11.0/CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Sell a single
    ═══════════════════════
    
      Refuses when none are left ACCEPTANCE: FAILING
      ────────────────────────────────────
        · Given SinglesStocked: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 1 — declared
        · And   SingleSold for that listing — declared
        · When  SellSingle for that listing — declared
        · Then  the command is refused and no event is appended — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
      Duration: 33ms (steps 0ms)
    
  Error output
skipped Refuses_a_restock_at_another_price
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from /home/user/CritterCards/tests/CritterCards.Specs/bin/Debug/net11.0/CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Stock singles
    ═══════════════════════
    
      Refuses a restock at another price ACCEPTANCE: FAILING
      ────────────────────────────────────────────
        · Given SinglesStocked: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 3 — declared
        · When  StockSingles: the same game, card, set, finish and condition, $3.00, count 2 — declared
        · Then  the command is refused and no event is appended — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
    
  Error output
skipped Refuses_a_game_the_shop_does_not_sell
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from /home/user/CritterCards/tests/CritterCards.Specs/bin/Debug/net11.0/CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Stock singles
    ═══════════════════════
    
      Refuses a game the shop does not sell ACCEPTANCE: FAILING
      ───────────────────────────────────────────────
        · Given the shop sells Thicket and Emberhowl — declared
        · When  StockSingles: Driftmoor, Salt Heron, set Shoals, non-foil, near mint, $2.50, count 1 — declared
        · Then  the command is refused and no event is appended — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
    
  Error output
skipped Refuses_a_price_of_zero_or_less
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from /home/user/CritterCards/tests/CritterCards.Specs/bin/Debug/net11.0/CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Stock singles
    ═══════════════════════
    
      Refuses a price of zero or less ACCEPTANCE: FAILING
      ─────────────────────────────────────────
        · Given no listing for Thicket, Mossback Badger, set Wildwood, non-foil, near mint — declared
        · When  StockSingles: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $0.00, count 3 — declared
        · Then  the command is refused and no event is appended — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
    
  Error output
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
    
  Error output
/home/user/CritterCards/tests/CritterCards.Specs/bin/Debug/net11.0/CritterCards.Specs.dll (net11.0|x64) passed [+0/x0/?13] (703ms)

  In process file artifacts produced:
    - /home/user/CritterCards/TestResults/CritterCards.Specs-linux-net11.0-report.html

Test run summary: Passed!
  total: 13
  failed: 0
  succeeded: 0
  skipped: 13
  duration: 1s 197ms
exit: 0
```

5. **NuGet.** Both versions are listed, and Bobcat.TUnit 1.3.5 declares Bobcat at 1.3.5 and TUnit.Core at 1.74.0, a floor TUnit 1.90.6 is above. The third command prints its two lines three times, once per target framework; see deviation 3.

```text
$ curl -s https://api.nuget.org/v3-flatcontainer/tunit/index.json | grep -o '"1.90.6"'
"1.90.6"
$ curl -s https://api.nuget.org/v3-flatcontainer/bobcat.generators/index.json | grep -o '"1.3.5"'
"1.3.5"
$ curl -s https://api.nuget.org/v3-flatcontainer/bobcat.tunit/1.3.5/bobcat.tunit.nuspec | grep -E 'id="(Bobcat|TUnit.Core)"'
        <dependency id="Bobcat" version="1.3.5" exclude="Build,Analyzers" />
        <dependency id="TUnit.Core" version="1.74.0" exclude="Build,Analyzers" />
        <dependency id="Bobcat" version="1.3.5" exclude="Build,Analyzers" />
        <dependency id="TUnit.Core" version="1.74.0" exclude="Build,Analyzers" />
        <dependency id="Bobcat" version="1.3.5" exclude="Build,Analyzers" />
        <dependency id="TUnit.Core" version="1.74.0" exclude="Build,Analyzers" />
```

6. **CI.** The `CI` workflow's run [48142523712](https://github.com/erikshafer/CritterCards/actions/runs/48142523712) ran on the pull request at commit `3b384a5`, and its `build-and-specs` check passed: Build reported `0 Warning(s)` and `0 Error(s)`, and Specs reported `total: 13`, `failed: 0`, `succeeded: 0`, `skipped: 13`. The commit that finishes this report starts a second run; its result goes in the thread.

### Deviations

1. The handoff's `awk` command was typed once at the prompt inside a shell function, `p(){ awk -v h="## Appendix $1 " '…' docs/handoffs/box-1-pass-4.md > "$2"; }`, and then called as `p A global.json` through `p V docs/cut-list.md`. The `awk` text is the handoff's, unchanged; only `X` and `FILE` became `$1` and `$2`. No script file was written. Check 2 shows each file is its appendix.
2. Before running check 2 as written, the hashes were also checked straight after placing with `sha256sum -c`, against the handoff's list of hashes cut from the handoff with `sed` into a file under `/tmp`. Nothing from it is in the repo.
3. Check 5's third command prints six lines, not two: Bobcat.TUnit 1.3.5's nuspec has a dependency group for each of net9.0, net10.0 and net11.0, and each declares Bobcat 1.3.5 and TUnit.Core 1.74.0. The floors are the ones the check names, so it passes; the handoff's wording just did not expect the repeats.
4. The cloud environment named `claude/project-thread-0e210m` as its working branch. The pass used the branch the handoff names, `box-1/pass-4-chapter-1-declared`, as passes 1 to 3 did.

### Spent against projected

- **Wall-clock:** about 10 minutes, against 30 to 45 projected. The restore took 3 seconds and the CI run 35 seconds.
- **Compute:** one cloud container; one restore, one build and one test run; four HTTPS requests to NuGet and one more to read the nuspec's target frameworks; two GitHub Actions runs (one for the code, one for this report's commit), against one run projected.
- **Erik's attention:** one look-over of the pull request, as projected; no cards.
- **Context and tokens:** moderate, as projected. The handoff was read once; the appendices were placed by command.
- **The record:** twenty-three files on one branch; three commits; one pull request, as projected.
- **Scope:** exactly the handoff's twenty-two files and this report, as projected.
- **Account usage:** one cloud thread's run on the Claude plan, and about a minute of GitHub Actions time, as projected.
