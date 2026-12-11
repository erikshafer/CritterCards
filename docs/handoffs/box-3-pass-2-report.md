# Box 3 · pass 2 — report

## Plan

1. Commit this file with only `## Plan` and `## Projected spend`, on the handoff's branch, `box-3/pass-2-store-credit`, cut from `origin/main` at `ced149c642879c27a4d990ea1e3fd6ef385d3cb4` (BASE), the commit that adds the handoff.
2. Check Docker with the handoff's `docker info` command. An error is a stop.
3. Place the nine files, one per appendix (A to I), each with the handoff's `awk` command run at the repo root at the Git Bash prompt, typed once inside a shell function as the handoff allows. Every appendix replaces a file already there. No script file, and no `dotnet new`, `dotnet add` or `dotnet sln`.
4. Run the three state-page commands once each, as the handoff gives them.
5. Run `sha256sum -c` against the handoff's ten hashes. A mismatch is a stop.
6. Commit the ten files, staging by path.
7. Run checks 1 to 7 at the repo root as the handoff gives them, with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set for every `dotnet` command, BASE as the hash itself, and each exit code shown as `$ echo $?`, captured with `rc=$?` straight after its command.
8. Run the full spec suite several more times, since the handoff fixes a flake in today's sales' specs, and report every run.
9. Run the five JasperFx AI skills the Constraints name, over the files they name, as a review of the placed code. Log each run; change no file.
10. Push the branch and open a pull request to `main` with a placeholder body, so the CI workflow runs on it (check 8).
11. Finish this report with the CI run at the last pushed commit named, and set the pull request's body to the Summary. Do not merge.

## Projected spend

- **Wall-clock:** about 15 to 25 minutes: a build, two spec runs for checks 5 and 6, several more spec runs for the flake, three state-page runs, the NuGet check, five skill reviews and the CI run. Box 3, pass 1 took about 8 minutes with four skills and two spec runs.
- **Compute:** Erik's PC, in a Remote Control session; Docker Desktop running `postgres:19.0` and the Testcontainers reaper for each spec run; one restore and build, about eight spec runs of about 10 seconds each, three runs of the state-page rewrite and one of the NuGet check; one GitHub Actions run on `ubuntu-latest` per push.
- **Erik's attention:** one look-over verdict and one yes naming the pull request. No question is expected.
- **Context and tokens:** moderate. The handoff is read once; the appendices are placed by command, not retyped. Five skills are loaded for the review.
- **The record:** eleven files on one branch (the nine in the handoff's table, `docs/state.md` and this report); three or four commits; one pull request.
- **Scope:** exactly the handoff's eleven paths.
- **Account usage:** one thread's run on the Claude plan, and a few minutes of GitHub Actions time.

## Task

- **Report opening.** Committed this file with only `## Plan` and `## Projected spend` (commit `435c075`), on the handoff's branch, `box-3/pass-2-store-credit`, cut from `origin/main` at BASE, `ced149c642879c27a4d990ea1e3fd6ef385d3cb4`, the commit that adds the handoff.
- **Docker.** At 04:18 UTC `docker info --format '{{.ServerVersion}}'` failed: Docker Desktop was not running on this PC. Nothing was started, installed or reconfigured. I asked Erik in the thread rather than stopping (deviation 1); he started Docker Desktop, and at 04:24:27 UTC the same command printed `29.10.1` and exited 0.
- **Files placed.** Placed the nine files with the handoff's `awk` command, run at the repo root at the Git Bash prompt, one per appendix, A to I, in the table's order, typed once inside a shell function `place X FILE` as the handoff allows. Every appendix replaced a file already there. No script file was written, and no `dotnet new`, `dotnet add` or `dotnet sln` command was run.
- **State page.** Ran the three state-page commands once each, as the handoff gives them, in its order. Each exited 0 and printed the slice stages table with its row moved to Green.
- **Hashes.** Ran `sha256sum -c` against the handoff's ten hashes (its lines that start with a 64-character hash) straight after. The first try added `-t`, which `sha256sum` refuses with `-c` ("the --binary and --text options are meaningless when verifying checksums"), so it checked nothing; it was run again without `-t`, and all ten were `OK`. The ten files were committed together, staged by path (commit `2b4251b`).
- **What changed,** read from `git diff --stat` before that commit: `Customer.cs` 14 lines, `SellForCredit.cs` 86, `StoreCredit.cs` 31, `EventStore.cs` 7, `TradeInForCredit.cs` 37, `SellForCreditSpecs.cs` 196, `ShopHost.cs` 6, `StoreCreditSpecs.cs` 70, `TradeInForCreditSpecs.cs` 175, and `docs/state.md` three rows changed. Each matches the handoff's table.
- **Checks 1 to 7** were run after that commit, at the repo root, with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` exported and BASE given as the hash itself. Each command's output went to a file, with its exit code captured straight after it, and both were shown afterwards. All seven came out as the handoff gives them: checks 2, 3, 6 and 7 were compared with `diff --strip-trailing-cr` against the handoff's lines and are identical. `git status --short` was empty after the runs.
- **Repeated spec runs.** As the coordinator asked, since this handoff fixes a flake in today's sales' specs, the full suite was run ten more times after checks 5 and 6, with `--no-build` on the build check 4 made. Twelve runs in all, 04:24 to 04:27 UTC: 62 passing every time, none failing, none skipped (Verified 9).
- **Skills.** The five skills the Constraints name were run over the files they name, 04:26:57 to about 04:28 UTC, as a review. They changed no file. The log is under Constraints, and what they found is under Context.
- **Pull request.** The branch was pushed and [pull request 27](https://github.com/erikshafer/CritterCards/pull/27) opened to `main` with a placeholder body, as the handoff allows, so the CI workflow ran on it (check 8). Erik is assigned. This report was then finished and committed, and the pull request's body set to its Summary. Nothing was merged.

## Role

- Every word placed came from the appendices, by command, and the state page from the handoff's three commands. Nothing was reworded, reordered or added. `Shop.cs`, `Refused.cs`, everything under `src/CritterCards/Singles/` and `src/CritterCards/Sealed/`, `TradeIn.cs`, `TradeInForCash.cs`, `TradeInLine.cs`, `SinglesTradedIn.cs`, `SpecStore.cs`, `Program.cs` and every spec class but the three of this pass and `ShopHost.cs` were not touched.
- No line in the appendices looked wrong.

## Context

- The context held for the build and the specs. The SDK here was 11.0.101, as `global.json` pins, and Docker 29.10.1, as at the freeze, once Docker Desktop was running.
- `dotnet test` reported 62 specs, all passing. The 22 credit specs pass through the host `ShopHost` starts, as messages and over HTTP; the 40 that passed before stay green.
- **Today's sales.** In twelve full runs on this PC, `TodaysSalesSpecs` never failed, with the specs' host as a mediator only. This adds to the freeze's 70 runs; it does not prove the race gone, since on `main` it showed in 1 run of 20 here.
- The build restored nothing (`All projects are up-to-date for restore`): no package changed in this pass.
- **Not for this pass to rule, as the coordinator noted:** whether the cut list's "None are left" row covers the 500 a sale for credit gets when it loses the race for the last copy. The handoff says the loser sees the event store's own exception over HTTP. `marten-aggregate-handler-workflow` agrees: a stream fetched with `FetchForWriting` whose version moved before the save fails with Marten's `ConcurrencyException`. No spec covers it, as the handoff says. The ruling stays with Erik.
- **What the skills found.** None is a defect against the rulings, and none changed a file.
  - `wolverine-http-hybrid-handlers`: the three credit handlers are the shape the skill recommends. Each class has the `Handler` suffix, so both message and HTTP discovery see it; guards are in `Validate`, returning problem details; `Handle` returns a concrete type (`void`, or `IMartenOp`) with `[EmptyResponse]`; no HTTP-only type such as `HttpContext` is in shared logic. `StoreCreditEndpoint` (in `StoreCredit.cs`, outside this skill's files) keeps the `Endpoint` suffix, so it is HTTP-only on purpose, as the handoff says.
  - `wolverine-http-marten-integration`: Validate-for-guards, concrete returns, `[EmptyResponse]` for a 204, and `MartenOps.Append` for the credit stream are the skill's patterns. The skill would load an aggregate with `[Aggregate]` or `[WriteAggregate]` rather than `FetchForWriting` by hand; the customer id is derived from the phone rather than carried on the command, and a missing listing must be a 400 with its reason, so the ruled `LoadAsync` stands. The GET returns the `StoreCredit` document as a concrete type; the skill's `StreamOne<T>` (with an automatic ETag) could not give the $0.00 default for a customer with none.
  - `marten-aggregate-handler-workflow`: the two sale handlers take `IEventStream<T>` and return `void`, which the skill allows for direct stream use. Two `FetchForWriting` calls cost two round trips; `FetchManyForWriting` does not apply, since the two streams have different aggregate types. On an inline view `FetchForWriting` loads the stored document and its stream version, so the save rejects a concurrent write, as the handoff relies on. One point for the retrospective: the skill warns against deciding from a read model another slice owns, and a sale for credit decides from `StoreCredit`, See store credit's view. The skill's concern is lag in an async view; this one is inline and fetched for writing, so the balance checked is current and version-guarded.
  - `marten-projections-single-stream`: `StoreCreditProjection`, a `SingleStreamProjection<StoreCredit, Guid>` registered inline with static `Create` and `Apply` on an immutable record, is a pattern the skill gives, and inline is its lifecycle for a read model that must be consistent in the same save. The skill prefers one `Evolve` for new code; `Create` and `Apply` match every other view in the shop and are not mixed with `Evolve`. `opts.Events.UseIdentityMapForAggregates` would save a round trip on `FetchForWriting`; it is not set anywhere in the shop, and is not this pass's to set. In `EventStore.cs`, `SalesByDayProjection` stays the one async projection, which the specs' host no longer runs a daemon for.
  - `critterstack-sdd-bobcat-authoring`: the TUnit binding, `[BobcatFeature]` with `[BobcatScenario]` and `[BobcatSlice(SliceType = …)]`, is right, and dropping `Lifecycle.Acceptance` makes the 22 specs regression specs. Refusals proved as messages with one HTTP spec per endpoint matches the skill's "lowest layer that can" guidance. The steps are comments and the checks are TUnit's `Assert.That`, not Bobcat's step vocabulary, so a failing spec stops at its first failed assert and the rendered specification cannot mark which step failed; the rulings keep TUnit's asserts. Splitting "Refuses a bad line as a trade in for cash does" into five specs changes those identities, so the canvas is brought in line by the retrospective, as the handoff says.
- As expected and not deviations: the environment's own working branch was `claude/project-thread-9g9loe`, and the pass used the handoff's `box-3/pass-2-store-credit`; the pull request body carries the platform's attribution header; requesting Erik's review did not take (he is the pull request's author on GitHub), and he is assigned.

## Constraints

- **Touch nothing not named.** `git diff --name-only BASE...HEAD` lists only the eleven paths (check 1). No package reference or pin, no CI workflow, no skill and no `.claude/` folder was touched, nor `README.md`, `AGENTS.md`, `docs/charter.md`, `docs/constraints.md`, `docs/cut-list.md`, `docs/glossary.md`, `docs/rulings.md`, `docs/tooling-triggers.md` or `docs/handoffs/template.md`. The three state-page commands ran once each, and the state page changed only as check 3 shows; the ledger and the open items were not touched.
- **Skills.** The five skills the handoff names were run once the files were placed and checks 1 to 7 had come out as the handoff says, each over the files it names, as a review. They changed no file. Each was loaded from Erik's PC; none was quoted at length, copied, uploaded or committed. The log:

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 04:26:57 | `wolverine-http-hybrid-handlers` | `TradeInForCredit.cs`, `SellForCredit.cs` | Nothing | The three handlers match the skill: `Handler` suffix, `Validate` guards returning problem details, concrete returns with `[EmptyResponse]`, no HTTP-only type in shared logic. |
| 04:27:03 | `wolverine-http-marten-integration` | `TradeInForCredit.cs`, `SellForCredit.cs`, `StoreCredit.cs` | Nothing | Guards, returns, the 204 and `MartenOps.Append` are the skill's patterns. It would use `[WriteAggregate]` over a hand `FetchForWriting`; the derived customer id and the 400 for a missing listing keep the ruled `LoadAsync`. `StreamOne<T>` could not give the GET's $0.00 default. |
| 04:27:12 | `marten-aggregate-handler-workflow` | `SellForCredit.cs` | Nothing | `IEventStream<T>` with a `void` Handle is allowed. `FetchForWriting` on an inline view checks the version at save, so a lost race is a `ConcurrencyException`. The sale decides from See store credit's view, which the skill cautions against for a lagging view; this one is inline and version-guarded. |
| 04:27:20 | `marten-projections-single-stream` | `StoreCredit.cs`, `EventStore.cs` | Nothing | An inline `SingleStreamProjection` with static `Create` and `Apply` on a record is a pattern the skill gives, at the right lifecycle. It prefers `Evolve` for new code; `UseIdentityMapForAggregates` would save a round trip. |
| 04:27:26 | `critterstack-sdd-bobcat-authoring` | `TradeInForCreditSpecs.cs`, `StoreCreditSpecs.cs`, `SellForCreditSpecs.cs` | Nothing | TUnit binding right; regression specs; refusals on the bus with one HTTP spec per endpoint fits its layering. Steps as comments with TUnit asserts render without per-step verdicts. The split refusal specs have new identities for the canvas. |

- **The handoff, the merge, attribution.** The handoff was not edited. Nothing was merged. Commit messages carry no AI attribution; the pull request body's header is the platform's, as the Context expects.
- **Deviations.** Each is numbered under Deviations.
- **Stop clause.** Not reached in the end: Docker could not run at first, which was put to Erik rather than reported as a stop (deviation 1); once it ran, every hash matched, and the build and the specs came out as checks 4 to 6 say.

## Summary

### Verified

1. **Paths.** Exactly the handoff's eleven paths, and nothing else, against BASE, `ced149c642879c27a4d990ea1e3fd6ef385d3cb4`.

```text
$ git diff --name-only ced149c642879c27a4d990ea1e3fd6ef385d3cb4...HEAD
docs/handoffs/box-3-pass-2-report.md
docs/state.md
src/CritterCards/Credit/Customer.cs
src/CritterCards/Credit/SellForCredit.cs
src/CritterCards/Credit/StoreCredit.cs
src/CritterCards/EventStore.cs
src/CritterCards/TradeIns/TradeInForCredit.cs
tests/CritterCards.Specs/SellForCreditSpecs.cs
tests/CritterCards.Specs/ShopHost.cs
tests/CritterCards.Specs/StoreCreditSpecs.cs
tests/CritterCards.Specs/TradeInForCreditSpecs.cs
```

2. **Hashes.** All ten match the handoff's, compared with `diff` (also checked with `sha256sum -c` straight after placing, before the commit).

```text
$ sha256sum -t src/CritterCards/EventStore.cs src/CritterCards/Credit/Customer.cs src/CritterCards/Credit/StoreCredit.cs src/CritterCards/Credit/SellForCredit.cs src/CritterCards/TradeIns/TradeInForCredit.cs tests/CritterCards.Specs/TradeInForCreditSpecs.cs tests/CritterCards.Specs/StoreCreditSpecs.cs tests/CritterCards.Specs/SellForCreditSpecs.cs tests/CritterCards.Specs/ShopHost.cs docs/state.md
99537d7dd4aca438ee2d168a5713ceb72ed6472def6ad357a4aff2ac639c25a5  src/CritterCards/EventStore.cs
1c1955df19f9331bb7cabbe8d58f1fdbbcd8fb6cd8aeb23809b9e5748c350dcb  src/CritterCards/Credit/Customer.cs
dc4abbda3c17167763ef22e4e3149257c82a0735d28f4b34f905c69029af1846  src/CritterCards/Credit/StoreCredit.cs
0cf3eea2cd742a09e003b30a7f7a3668351b46baba1f244db513a7a2fd50547b  src/CritterCards/Credit/SellForCredit.cs
7f95ec431918fd798b33f9f69680d45d204982f49bb8fa7a8a52b1ca856b6dc0  src/CritterCards/TradeIns/TradeInForCredit.cs
b6b45bd7128d3a5b6dc7a063db0e8963913787f429eba5d6f4ff90fe334cc6ff  tests/CritterCards.Specs/TradeInForCreditSpecs.cs
83512942135c7b924b1cebad07e35e5b3c0bf91fe50e728b341ae00ee22bcc7b  tests/CritterCards.Specs/StoreCreditSpecs.cs
21d6ac52cb8c4056d768665b8bc54b6b98d8bf44c411eca2127714d8bfbc30cd  tests/CritterCards.Specs/SellForCreditSpecs.cs
adb56d9b9bf3d76ff83c46e1e8931ac894455fb01f6faa08cff227a7ee197984  tests/CritterCards.Specs/ShopHost.cs
3175ef25dcad5cff292b0f84a9e29f33699a1d71c61e4284ae0c54c775de3592  docs/state.md
```

3. **State page.** The three credit slices are Green, and nothing else changed. The six lines are the handoff's, in its order, identical by `diff --strip-trailing-cr`.

```text
$ git diff -U0 ced149c642879c27a4d990ea1e3fd6ef385d3cb4...HEAD -- docs/state.md | grep '^[-+]|'
-| Trade in for store credit | `TradeInForCreditSpecs` | Handed off |
-| See store credit | `StoreCreditSpecs` | Handed off |
-| Sell for store credit | `SellForCreditSpecs` | Handed off |
+| Trade in for store credit | `TradeInForCreditSpecs` | Green |
+| See store credit | `StoreCreditSpecs` | Green |
+| Sell for store credit | `SellForCreditSpecs` | Green |
```

4. **Build.** Exit 0, no warnings, no errors.

```text
$ dotnet build CritterCards.slnx
  Determining projects to restore...
  All projects are up-to-date for restore.
  CritterCards -> C:\Code\CritterCards\src\CritterCards\bin\Debug\net11.0\CritterCards.dll
  CritterCards.Specs -> C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:02.86
$ echo $?
0
```

5. **Specs.** Exit 0; 62 in total, none failed, 62 succeeded, none skipped.

```text
$ dotnet test --solution CritterCards.slnx
Running tests from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64) passed [+62/x0/?0] (8s 967ms)

  In process file artifacts produced:
    - C:\Code\CritterCards\TestResults\CritterCards.Specs-windows-net11.0-report.html

Test run summary: Passed!
  total: 62
  failed: 0
  succeeded: 62
  skipped: 0
  duration: 9s 161ms
$ echo $?
0
```

6. **The 62 specs by name.** The 62 lines the handoff gives, identical by `diff --strip-trailing-cr`: all pass.

```text
$ dotnet test --solution CritterCards.slnx --output Detailed | grep -E '^(passed|skipped|failed) ' | sed 's/ (.*//' | sort
passed Adds_to_a_listing
passed Adds_to_a_listing
passed Adds_to_a_sealed_listing
passed Answers_over_http
passed Answers_over_http
passed Answers_over_http
passed Answers_over_http_for_a_single
passed Answers_over_http_for_sealed_product
passed Buys_a_stack_for_cash
passed Buys_a_stack_for_store_credit
passed Counts_down_on_a_sale
passed Counts_down_on_a_sale
passed Counts_sealed_product_too
passed Counts_todays_sales_only
passed Counts_traded_in_copies
passed Drops_a_listing_at_zero
passed Drops_a_sealed_listing_at_zero
passed Finds_a_customer_however_their_phone_is_written
passed Keeps_a_listing_with_one_left
passed Keeps_a_sealed_listing_with_one_left
passed Lists_each_listing_under_its_game
passed Lists_each_sealed_listing_under_its_game
passed Opens_a_listing
passed Opens_a_sealed_listing
passed Refuses_a_count_under_one
passed Refuses_a_count_under_one
passed Refuses_a_count_under_one
passed Refuses_a_count_under_one
passed Refuses_a_game_the_shop_does_not_sell
passed Refuses_a_game_the_shop_does_not_sell
passed Refuses_a_game_the_shop_does_not_sell
passed Refuses_a_game_the_shop_does_not_sell
passed Refuses_a_listing_never_stocked
passed Refuses_a_listing_never_stocked
passed Refuses_a_price_of_zero_or_less
passed Refuses_a_price_of_zero_or_less
passed Refuses_a_price_of_zero_or_less
passed Refuses_a_price_of_zero_or_less
passed Refuses_a_price_that_is_not_its_listings
passed Refuses_a_price_that_is_not_its_listings
passed Refuses_a_restock_at_another_price
passed Refuses_a_restock_at_another_price
passed Refuses_a_sealed_listing_never_stocked
passed Refuses_a_trade_in_with_no_customers_phone
passed Refuses_an_empty_stack
passed Refuses_an_empty_stack
passed Refuses_sealed_product_when_none_are_left
passed Refuses_sealed_product_when_the_credit_is_short
passed Refuses_when_none_are_left
passed Refuses_when_none_are_left
passed Refuses_when_none_are_left
passed Refuses_when_the_credit_is_short
passed Rounds_each_card_down_to_the_cent
passed Rounds_each_card_down_to_the_cent
passed Sells_a_single_for_store_credit
passed Sells_one_at_the_listings_price
passed Sells_one_at_the_listings_price
passed Sells_sealed_product_for_store_credit
passed Shows_a_customers_balance
passed Shows_a_listing_a_trade_in_opened
passed Shows_none_for_a_customer_with_none
passed Shows_none_sold_on_a_quiet_day
```

7. **NuGet check.** Exit 0. Every line matches the handoff's, identical by `diff --strip-trailing-cr`; every pin is the newest on NuGet, and every floor is met.

```text
$ dotnet run scripts/nuget-check.cs
Pins against NuGet (newest of every version NuGet holds, listed or not)
  CritterWatch 2.0.0-alpha.1: newest 2.0.0-alpha.1, newest stable 1.5.3; pin is newest
  Wolverine.CritterWatch 2.0.0-alpha.1: newest 2.0.0-alpha.1, newest stable 1.5.3; pin is newest
  WolverineFx 7.0.0-rc.10: newest 7.0.0-rc.10, newest stable 6.68.2; pin is newest
  WolverineFx.Bobcat 7.0.0-rc.10: newest 7.0.0-rc.10, newest stable 6.68.2; pin is newest
  WolverineFx.Http.Marten 7.0.0-rc.10: newest 7.0.0-rc.10, newest stable 6.68.2; pin is newest
  WolverineFx.RuntimeCompilation 7.0.0-rc.10: newest 7.0.0-rc.10, newest stable 6.68.2; pin is newest
  Microsoft.Bcl.Cryptography 11.0.1: newest 11.0.1, newest stable 11.0.1; pin is newest
  Marten 10.0.0: newest 10.0.0, newest stable 10.0.0; pin is newest
  Bobcat 1.3.5: newest 1.3.5, newest stable 1.3.5; pin is newest
  Bobcat.Generators 1.3.5: newest 1.3.5, newest stable 1.3.5; pin is newest
  Bobcat.TUnit 1.3.5: newest 1.3.5, newest stable 1.3.5; pin is newest
  Alba 9.0.0: newest 9.0.0, newest stable 9.0.0; pin is newest
  TUnit 1.91.0: newest 1.91.0, newest stable 1.91.0; pin is newest
  Testcontainers.PostgreSql 4.17.0: newest 4.17.0, newest stable 4.17.0; pin is newest

Floors the pinned packages declare on each other
  CritterWatch 2.0.0-alpha.1 needs Marten >= 10.0.0-rc.3: pinned 10.0.0, met
  CritterWatch 2.0.0-alpha.1 needs Wolverine.CritterWatch >= 2.0.0-alpha.1: pinned 2.0.0-alpha.1, met
  CritterWatch 2.0.0-alpha.1 needs WolverineFx >= 7.0.0-rc.1: pinned 7.0.0-rc.10, met
  CritterWatch 2.0.0-alpha.1 needs WolverineFx.Http.Marten >= 7.0.0-rc.1: pinned 7.0.0-rc.10, met
  Wolverine.CritterWatch 2.0.0-alpha.1 needs WolverineFx >= 7.0.0-rc.1: pinned 7.0.0-rc.10, met
  WolverineFx.Bobcat 7.0.0-rc.10 needs Bobcat >= 1.3.5: pinned 1.3.5, met
  WolverineFx.Bobcat 7.0.0-rc.10 needs WolverineFx >= 7.0.0-rc.10: pinned 7.0.0-rc.10, met
  WolverineFx.RuntimeCompilation 7.0.0-rc.10 needs WolverineFx >= 7.0.0-rc.10: pinned 7.0.0-rc.10, met
  Bobcat.TUnit 1.3.5 needs Bobcat >= 1.3.5: pinned 1.3.5, met

Every floor is met.
$ echo $?
0
```

8. **CI.** The `build-and-specs` check ran on pull request 27 at `2b4251b`, the last commit pushed before this Summary was written, and passed: [run 48713437150](https://github.com/erikshafer/CritterCards/actions/runs/48713437150), 04:28:05 to 04:29:25 UTC. The run at the pull request's head is for the look-over to name.

9. **Repeated spec runs.** Ten more full runs of the suite after checks 5 and 6, on the same build, for the today's sales race this handoff fixes. With checks 5 and 6, twelve runs in all: 62 passing every time, none failing.

```text
$ for i in $(seq 1 10); do dotnet test --solution CritterCards.slnx --no-build > rep$i.txt 2>&1; echo "run $i rc=$? $(grep -E '^\s+(total|failed|succeeded|skipped):' rep$i.txt | tr -s ' ' | tr '\n' ' ')"; done
run 1 rc=0  total: 62  failed: 0  succeeded: 62  skipped: 0 
run 2 rc=0  total: 62  failed: 0  succeeded: 62  skipped: 0 
run 3 rc=0  total: 62  failed: 0  succeeded: 62  skipped: 0 
run 4 rc=0  total: 62  failed: 0  succeeded: 62  skipped: 0 
run 5 rc=0  total: 62  failed: 0  succeeded: 62  skipped: 0 
run 6 rc=0  total: 62  failed: 0  succeeded: 62  skipped: 0 
run 7 rc=0  total: 62  failed: 0  succeeded: 62  skipped: 0 
run 8 rc=0  total: 62  failed: 0  succeeded: 62  skipped: 0 
run 9 rc=0  total: 62  failed: 0  succeeded: 62  skipped: 0 
run 10 rc=0  total: 62  failed: 0  succeeded: 62  skipped: 0 
```

### Deviations

1. **Docker could not run at first, and I asked Erik instead of stopping.** At 04:18 UTC the handoff's `docker info` check failed: Docker Desktop was not running. The handoff calls that "no Docker", a stop that reaches Erik as a report. Since starting Docker Desktop was Erik's to do and likely all that was missing, I asked him in the thread first, and said I would file the stop as a report if he preferred. He started it, and at 04:24:27 UTC the check printed `29.10.1`. Nothing about Docker was started, installed or reconfigured by me, and no file was placed before the check passed.
2. **Ten more spec runs than the checks name.** The coordinator asked for the full suite to be run several times, because this handoff fixes a flake in today's sales' specs. After checks 5 and 6, the suite ran ten more times with `--no-build`, on the build check 4 made. All passed (Verified 9). No file changed.

### Spent against projected

- **Wall-clock:** about 12 minutes of work, 04:18 to about 04:31 UTC, under the projected 15 to 25, plus about 5 minutes waiting for Docker Desktop. The local checks and twelve spec runs took about 3 minutes; the five skills about 1 minute; the CI run about 1.
- **Compute:** as projected: Erik's PC, Docker Desktop running `postgres:19.0` and the reaper for twelve spec runs of about 9 seconds each, one build from the local cache, three state-page runs and one NuGet check; GitHub Actions runs at `2b4251b`, with one more at this report's commit.
- **Erik's attention:** one question more than projected, to start Docker Desktop, which Erik answered. One look-over verdict and one yes naming pull request 27 are still to come.
- **Context and tokens:** moderate, as projected. The handoff was read once and the appendices placed by command; the five skills were the largest part.
- **The record:** eleven files on one branch, as projected; three commits (`435c075` plan, `2b4251b` files and state page, then this report); one pull request.
- **Scope:** as projected: exactly the handoff's eleven paths.
- **Account usage:** as projected: one thread's run, and about a minute of GitHub Actions time per push.
