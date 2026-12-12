# Box 4 · pass 1 — report

## Plan

1. Commit this file with only `## Plan` and `## Projected spend`, on the handoff's branch, `box-4/pass-1-chapter-1-on-wolverine`, cut at `03aa3af670b6a4f2c55ddc971a25a3167a6310ff` (BASE), the commit on `main` that adds the handoff.
2. Check Docker with the handoff's `docker info` command. If it errors, ask Erik in the thread to start Docker Desktop, and go on once it runs.
3. Place the eleven files, one per appendix (A to K), each with the handoff's `awk` command run at the repo root at the Git Bash prompt, typed once inside a shell function as the handoff allows. Appendices G and H are new files; the rest replace files already there. No script file, and no `dotnet new`, `dotnet add` or `dotnet sln`.
4. Run the three state-page commands once each, as the handoff gives them.
5. Run `sha256sum -c` against the handoff's twelve hashes. A mismatch is a stop.
6. Commit the twelve files, staging by path.
7. Run checks 1 to 7 at the repo root as the handoff gives them, with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set for every `dotnet` command, BASE as the hash itself, and each exit code shown as `$ echo $?`, captured straight after its command.
8. Run the five JasperFx AI skills the Constraints name, over the files they name, as a review of the placed code. Log each run; change no file.
9. Push the branch and open a pull request to `main` with a placeholder body, so the CI workflow runs on it (check 8).
10. Finish this report with the CI run at the last pushed commit named, and set the pull request's body to the Summary. Do not merge.

## Projected spend

- **Wall-clock:** about 20 to 35 minutes: a restore and build with a new package, two spec runs for checks 5 and 6, three state-page runs, the NuGet check, five skill reviews and the CI run. Box 3, pass 2 built three slices the same way in about 25 minutes, with a wait on Docker.
- **Compute:** Erik's PC, in a Remote Control session; Docker Desktop running PostgreSQL and the Testcontainers reaper for each spec run; one restore (WolverineFx.Bobcat.Http and TUnit 1.91.2 are new to the cache or not) and build, two spec runs of about 15 seconds each, three runs of the state-page rewrite and one of the NuGet check; one GitHub Actions run on `ubuntu-latest` per push.
- **Erik's attention:** one look-over verdict and one yes naming the pull request. No question is expected; Docker is running at the start.
- **Context and tokens:** moderate. The handoff is read once; the appendices are placed by command, not retyped. Five skills are loaded for the review.
- **The record:** thirteen files on one branch (the eleven in the handoff's table, `docs/state.md` and this report); three commits; one pull request.
- **Scope:** exactly the handoff's thirteen paths.
- **Account usage:** one thread's run on the Claude plan, and a few minutes of GitHub Actions time.

## Task

- **Report opening.** Committed this file with only `## Plan` and `## Projected spend` (commit `77f2b53`), on the handoff's branch, `box-4/pass-1-chapter-1-on-wolverine`, cut at BASE, `03aa3af670b6a4f2c55ddc971a25a3167a6310ff`, the commit on `main` that adds the handoff.
- **Docker.** At 02:36:10 UTC `docker info --format '{{.ServerVersion}}'` printed `29.10.1` and exited 0. Docker Desktop was already running; nothing was asked of Erik.
- **Files placed.** Placed the eleven files with the handoff's `awk` command, run at the repo root at the Git Bash prompt, one per appendix, A to K, in the table's order, typed once inside a shell function `place X FILE` as the handoff allows. G and H were new; the rest replaced files already there. No script file was written, and no `dotnet new`, `dotnet add` or `dotnet sln` command was run.
- **State page.** Ran the three state-page commands once each, as the handoff gives them, in its order, 02:36:29 to 02:36:33 UTC. Each exited 0 and printed the slice stages table with its row moved to Green.
- **Hashes.** Ran `sha256sum -c` against the handoff's twelve hash lines straight after: all twelve `OK`. The twelve files were then committed together, staged by path (commit `2634b17`).
- **What changed,** read from `git diff --stat` before that commit: `Directory.Packages.props` 3 lines, `docs/state.md` 6, `SellForCredit.cs` 88, `Listing.cs` 29, `SellSingle.cs` 36, `StockSingles.cs` 62, `CritterCards.Specs.csproj` 1, `SellForCreditSpecs.cs` 244, `SellSingleSpecs.cs` 90, `StockSinglesSpecs.cs` 102, and the two new files `ShopSpec.cs` and `AnotherClerk.cs`. Each matches the handoff's table.
- **Checks 1 to 7** were run after that commit, 02:36:47 to 02:37:25 UTC, at the repo root, with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` exported and BASE given as the hash itself. Each command's output went to a file, with its exit code captured straight after it, and both were shown afterwards. All seven came out as the handoff gives them: checks 1, 2, 3, 6 and 7 were compared with `diff --strip-trailing-cr` against the handoff's lines and are identical. `git status --short` was empty after the runs.
- **Skills.** The five skills the Constraints name were run over the files they name, 02:37:34 to about 02:39 UTC, as a review. They changed no file. The log is under Constraints, and what they found is under Context.
- **Pull request.** The branch was pushed and [pull request 33](https://github.com/erikshafer/CritterCards/pull/33) opened to `main` with a placeholder body, as the handoff allows, so the CI workflow ran on it (check 8). Erik is assigned. This report was then finished and committed, and the pull request's body set to its Summary. Nothing was merged.

## Role

- Every word placed came from the appendices, by command, and the state page from the handoff's three commands. Nothing was reworded, reordered or added. `global.json`, `CritterCards.csproj`, `CritterCards.slnx`, `Program.cs`, `EventStore.cs`, the CI workflow, `Shop.cs`, `Refused.cs`, `ShelfListing.cs`, `TodaysSales.cs`, everything under `src/CritterCards/Sealed/` and `src/CritterCards/TradeIns/`, `Customer.cs`, `StoreCredit.cs`, `ShopHost.cs`, `SpecStore.cs`, every other spec class and every doc the handoff names as untouched were not touched.
- No line in the appendices looked wrong.

## Context

- The context held for the build and the specs. The SDK here was 11.0.101, as `global.json` pins, and Docker 29.10.1, as at the freeze.
- `dotnet test` reported 71 specs, all passing: the 27 of the three slices and the 44 that passed before.
- **`main` moved after the freeze.** Pull request 32 (`532feec`) changed only `docs/rulings.md` after the handoff merged. The branch is cut at BASE, as the handoff says, not at `532feec`, so check 1 lists exactly the handoff's thirteen paths; the pull request touches no file pull request 32 did, and GitHub reports no conflict.
- **What the skills found.** None is a defect against the rulings, and none changed a file. To read what Wolverine generates rather than reason about it, as `marten-aggregate-handler-workflow` asks, I ran its `codegen-preview` for three handlers and two routes (deviation 1).
  - `marten-aggregate-handler-workflow`: `[WriteAggregate]` is the skill's preferred form, on all four handlers. Stock singles fetches optimistically (`FetchForWriting`), and sell a single exclusively (`FetchForExclusiveWriting`), as the handoff says. Returning one event, and `void` with `IEventStream<T>` for the two credit sales, are both return shapes the skill allows; `Validate` receives the loaded aggregate, and on the message path a never-stocked listing stops at Wolverine's not-null guard, which logs and records nothing. **One thing in the handoff is not quite so:** it says the two streams of a sale for store credit are "fetched one by one, in a fixed order". The generated code puts both `FetchForExclusiveWriting` calls in one batched query, listing first and credit second, and runs it in one round trip. The order is still fixed, since the statements of a batch run in sequence, so the lock order the race fix relies on holds, and the race specs pass; only "one by one" is not what runs. The skill's note that `FetchManyForWriting` has no exclusive form still holds, since that is a different call.
  - `critterstack-troubleshooting-concurrency`: an exclusive fetch that cannot take its lock throws `StreamLockedException`, which is not a `ConcurrencyException`. The skill says Wolverine.HTTP maps nothing to a 409 unless `MapMartenConcurrencyFailuresToConflict()` is called; `Program.cs` calls no mapping, yet the generated HTTP chains on WolverineFx 7.0.1 catch `JasperFx.Events.StreamLockedException`, `JasperFx.ConcurrencyException`, `ExistingStreamIdCollisionException` and `DuplicateNaturalKeyException` and write problem details through `ConcurrencyExceptionMiddleware` on their own. That explains the handoff's finding that an optimistic loser is a 409 with no mapping configured: on 7.0.1 the mapping is built in, and the skill is behind it. On the message path no error policy is set; a loser there waits and then is refused by `Validate`, so it needs none. Two points for later, neither this pass's: sell sealed product (chapter 2, `SellSealed.cs`) still fetches its sealed listing optimistically, so a counter sale of the last pack that races a sale for store credit of it still meets the version check and is a 409, not a refusal with its reason; and trade in for store credit appends to the credit stream with `MartenOps.Append`, with no fetch, so it does not wait on a sale's lock and is guarded only by the stream's version. `AnotherClerk` holds the stream with the same exclusive fetch and waits on a condition (an ungranted lock in `pg_locks`), not a duration, with a 10-second bound; the count is over the whole database, which is sound only because the specs run one at a time (`NotInParallel`).
  - `wolverine-http-marten-integration`: concrete return types with `[EmptyResponse]` give the 204 (the generated code sets it), and guards are `Validate` methods returning problem details, as the skill recommends. `[WriteAggregate]` rather than the HTTP-only `[Aggregate]` fits handlers that are both a message handler and an endpoint, and `FromMethod` names the static method on the handler, as the skill shows. `OnMissing.ProblemDetailsWith400` with `MissingMessage` writes the 400 with the slice's own reason. One case no spec covers: the generated chains also refuse a write whose aggregate id is missing (an all-zero id, GH-5947 in Wolverine) with a 400 whose detail is Wolverine's own, "The identity of the Listing to write to is missing from the request", not "That listing was never stocked.". The skill's `using Marten.Events;` for `IEventStream<T>` is stale on Marten 10.0.1, as the handoff found.
  - `marten-projections-single-stream`: one `Evolve`, with no `Create` or `Apply` beside it, is the skill's preferred form for new code. Each case that reads fields binds its payload (`stocked`, `tradedIn`) and reads them, never the envelope's, which is the skill's caution. The `SingleSold` case binds nothing, against the skill's advice to bind in every case, but reads nothing from `e` either, so the hazard does not arise. `Evolve` never returns null, so no event deletes a listing. `Listing` is not registered as a snapshot in `EventStore.cs`, so it is aggregated live by each fetch, which the skill gives as the lifecycle for a write-side aggregate. The instance form stands where the skill shows a static one, as the handoff found.
  - `critterstack-sdd-bobcat-authoring`: the TUnit binding, `[BobcatFeature]` with `[BobcatScenario]` and `[BobcatSlice(SliceType = …)]`, is the skill's form for TUnit. Each spec arranges with events, acts once, and pairs every refusal with `ThenNoEvents()`; `WhenInvoked` re-declares the command and trigger attributes, which is the skill's fix for a wrapper act (BOBCAT045). No `Task` step is left unawaited (no BOBCAT043 in a build with no warnings). Refusals are proved as messages, with one HTTP answer and one HTTP refusal per endpoint, matching "the lowest layer that can"; the three races are HTTP specs, where the 400 the race ruling asks for is the claim. The skill says the adapter fails a spec with gathered wrongs at its end; the handoff found Bobcat.TUnit 1.3.7 does not, and `ShopSpec`'s `[After(Test)]` hook is the workaround. The skill describes Bobcat 1.0.0 and WolverineFx.Bobcat 6.56.0, older than the pins (1.3.7 and 7.0.1), and calls the status step `ThenTheResponseStatusIs`; the specs' `ThenResponseIs` builds on 7.0.1. Renamed and split specs have new identities, so the canvas is brought in line by the retrospective, as the handoff says.
- As expected and not deviations: the environment's own working branch was `claude/project-thread-wb0d9c`, and the pass used the handoff's `box-4/pass-1-chapter-1-on-wolverine`; the pull request body carries the platform's attribution header; requesting Erik's review may not take, since he is the pull request's author on GitHub, and he is assigned.

## Constraints

- **Touch nothing not named.** The branch changes exactly the thirteen paths of check 1. No package reference or pin beyond Appendices A and B, no CI workflow, no skill file and no `.claude/` folder. The three state-page commands ran once each, and the state page changed in no other way (check 3).
- **Skills.** The five named skills were run only after the files were placed and checks 1 to 7 came out as given, each over the files the Constraints name, as a review. They changed no file. What they found is under Context. The skills stay on Erik's PC: none was copied, uploaded or committed.
- **Handoff, merge and attribution.** The handoff was not edited. Nothing was merged. The commit messages carry no AI attribution; the pull request body carries only the platform's header, which the look-over keeps out of the squash commit.
- **Deviations.** One, under Summary.
- **Stop clause.** No stop arose: the SDK and Docker were there, every hash matched, and the build and specs came out as checks 4 to 6 say.
- **Docker.** It was running at the start; nothing was asked of Erik.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 02:37:34 | `marten-aggregate-handler-workflow` | `StockSingles.cs`, `SellSingle.cs`, `SellForCredit.cs`, and the code Wolverine generates for their three message handlers | Nothing | `[WriteAggregate]`, the return shapes and `Validate` on the loaded aggregate are the skill's patterns. Stock singles fetches optimistically and the sales exclusively. The two exclusive fetches of a sale for store credit go out in one batched query, listing then credit, not one by one; the order holds. |
| 02:38:12 | `critterstack-troubleshooting-concurrency` | `SellSingle.cs`, `SellForCredit.cs`, `AnotherClerk.cs` | Nothing | A lock that cannot be taken is `StreamLockedException`, not a `ConcurrencyException`. WolverineFx 7.0.1's HTTP chains map it and the `ConcurrencyException` family to problem details with no configuration, which the skill does not know. Sealed product's counter sale still fetches optimistically, and trade in for store credit appends without a fetch. `AnotherClerk` waits on a condition, sound while the specs run one at a time. |
| 02:38:26 | `wolverine-http-marten-integration` | `StockSingles.cs`, `SellSingle.cs`, `SellForCredit.cs`, and the generated code for `POST /sales/single` and `POST /sales/sealed-for-credit` | Nothing | Concrete returns with `[EmptyResponse]` give the 204; `Validate` gives the 400 with its reason; `[WriteAggregate]` with `FromMethod` fits a handler that is also an endpoint. A missing aggregate id gets Wolverine's own 400 detail, which no spec covers. The skill's `Marten.Events` namespace for `IEventStream<T>` is stale. |
| 02:38:42 | `marten-projections-single-stream` | `Listing.cs` | Nothing | One `Evolve` with payload-bound cases is the skill's preferred form; `SingleSold` binds nothing but reads nothing from the envelope. No case deletes. `Listing` is aggregated live, as the skill gives for a write-side aggregate. |
| 02:38:57 | `critterstack-sdd-bobcat-authoring` | `ShopSpec.cs`, `StockSinglesSpecs.cs`, `SellSingleSpecs.cs`, `SellForCreditSpecs.cs` | Nothing | The TUnit binding, events as Givens, one act, refusals paired with `ThenNoEvents()`, and `WhenInvoked`'s re-declared attributes are the skill's patterns. The skill's claim that the adapter fails a spec with gathered wrongs does not hold on Bobcat.TUnit 1.3.7; `ShopSpec`'s hook covers it. The skill is older than the pins. |

## Summary

### Verified

1. **Changed paths.** Exactly the 13 paths the handoff lists, compared with `diff --strip-trailing-cr` against its list: identical.

```text
$ git diff --name-only 03aa3af670b6a4f2c55ddc971a25a3167a6310ff...HEAD
Directory.Packages.props
docs/handoffs/box-4-pass-1-report.md
docs/state.md
src/CritterCards/Credit/SellForCredit.cs
src/CritterCards/Singles/Listing.cs
src/CritterCards/Singles/SellSingle.cs
src/CritterCards/Singles/StockSingles.cs
tests/CritterCards.Specs/AnotherClerk.cs
tests/CritterCards.Specs/CritterCards.Specs.csproj
tests/CritterCards.Specs/SellForCreditSpecs.cs
tests/CritterCards.Specs/SellSingleSpecs.cs
tests/CritterCards.Specs/ShopSpec.cs
tests/CritterCards.Specs/StockSinglesSpecs.cs
```

2. **Hashes.** All twelve match the handoff; the output compared with `diff --strip-trailing-cr` against its twelve lines is identical.

```text
$ sha256sum -t Directory.Packages.props tests/CritterCards.Specs/CritterCards.Specs.csproj src/CritterCards/Singles/Listing.cs src/CritterCards/Singles/StockSingles.cs src/CritterCards/Singles/SellSingle.cs src/CritterCards/Credit/SellForCredit.cs tests/CritterCards.Specs/ShopSpec.cs tests/CritterCards.Specs/AnotherClerk.cs tests/CritterCards.Specs/StockSinglesSpecs.cs tests/CritterCards.Specs/SellSingleSpecs.cs tests/CritterCards.Specs/SellForCreditSpecs.cs docs/state.md
c826fe92e6c4882b20965bdab178798f1505fd4da50e8d965fb111cc2e8ecdfa  Directory.Packages.props
d666669fc3ffe0e7daff550a267f7b7fbbd457f40ecfb49b3557556b1675307a  tests/CritterCards.Specs/CritterCards.Specs.csproj
1720da9bfbfac9a63c1f66764565cef245d03de9c0efc8049827be67690c5a10  src/CritterCards/Singles/Listing.cs
885641f50375121940b2a6918786acb55a74d66c5f60b92a6cc65dc869dc30be  src/CritterCards/Singles/StockSingles.cs
bab517fc42649cf2c3f518ee911504b1e6aef63bc30bd8c9451f9022b078c742  src/CritterCards/Singles/SellSingle.cs
68e21a1aae547ddff2831e0f657de03d481ff30b374ab095e599f5c1bb83483f  src/CritterCards/Credit/SellForCredit.cs
d088e9627ac185c010543e0f3397135361138147e5e3e50b668667f44f291dfa  tests/CritterCards.Specs/ShopSpec.cs
682d5d3e824ee7e119e765df47111f9b30cbc0197a2555864fdf2a39c2996d8f  tests/CritterCards.Specs/AnotherClerk.cs
5cf6a309b1a2242a489fe883e0285afe5cc927c8ab16c63715ecc6f29247c98d  tests/CritterCards.Specs/StockSinglesSpecs.cs
6ed30e8ee7c9a5cb94ce660cd27206647d54fb15ee29586d16f6b7bad1938eb3  tests/CritterCards.Specs/SellSingleSpecs.cs
6ed815a42fe74456f9db457da7857ab97b71c75224a5068a97e6fdf0dd2350b6  tests/CritterCards.Specs/SellForCreditSpecs.cs
252c5cbbbf8c4de87362109b554769e19de18d626f3dd7de434a825e302b9eed  docs/state.md
```

3. **State page.** Only the three rows changed, Handed off to Green, in the handoff's order; compared with `diff --strip-trailing-cr`: identical.

```text
$ git diff -U0 03aa3af670b6a4f2c55ddc971a25a3167a6310ff...HEAD -- docs/state.md | grep '^[-+]|'
-| Stock singles | `StockSinglesSpecs` | Handed off |
+| Stock singles | `StockSinglesSpecs` | Green |
-| Sell a single | `SellSingleSpecs` | Handed off |
+| Sell a single | `SellSingleSpecs` | Green |
-| Sell for store credit | `SellForCreditSpecs` | Handed off |
+| Sell for store credit | `SellForCreditSpecs` | Green |
```

4. **Build.** Exits 0 with no warnings and no errors.

```text
$ dotnet build CritterCards.slnx
  Determining projects to restore...
  Restored C:\Code\CritterCards\src\CritterCards\CritterCards.csproj (in 97 ms).
  Restored C:\Code\CritterCards\tests\CritterCards.Specs\CritterCards.Specs.csproj (in 106 ms).
  CritterCards -> C:\Code\CritterCards\src\CritterCards\bin\Debug\net11.0\CritterCards.dll
  CritterCards.Specs -> C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:03.21
$ echo $?
0
```

5. **Specs.** 71 in all, 71 passing, none failed, none skipped; exits 0.

```text
$ dotnet test --solution CritterCards.slnx
Running tests from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64) passed [+71/x0/?0] (9s 864ms)

  In process file artifacts produced:
    - C:\Code\CritterCards\TestResults\CritterCards.Specs-windows-net11.0-report.html

Test run summary: Passed!
  total: 71
  failed: 0
  succeeded: 71
  skipped: 0
  duration: 10s 121ms
$ echo $?
0
```

6. **Spec names.** The 71 lines, all `passed`; compared with `diff --strip-trailing-cr` against the handoff's 71 lines: identical.

```text
$ dotnet test --solution CritterCards.slnx --output Detailed | grep -E '^(passed|skipped|failed) ' | sed 's/ (.*//' | sort
passed Adds_to_a_listing
passed Adds_to_a_listing
passed Adds_to_a_sealed_listing
passed Answers_over_http
passed Answers_over_http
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
passed Refuses_a_single_over_http_with_its_reason
passed Refuses_a_trade_in_with_no_customers_phone
passed Refuses_an_empty_stack
passed Refuses_an_empty_stack
passed Refuses_over_http_with_its_reason
passed Refuses_over_http_with_its_reason
passed Refuses_sealed_product_over_http_with_its_reason
passed Refuses_sealed_product_when_none_are_left
passed Refuses_sealed_product_when_the_credit_is_short
passed Refuses_the_sale_that_loses_the_race_for_the_customers_credit
passed Refuses_the_sale_that_loses_the_race_for_the_last_copy
passed Refuses_the_sale_that_loses_the_race_for_the_last_copy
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

7. **NuGet check.** Exits 0; every pin is newest and every floor is met. Compared with `diff --strip-trailing-cr` against the handoff's lines: identical, so no version has moved since the freeze.

```text
$ dotnet run scripts/nuget-check.cs
Pins against NuGet (newest of every version NuGet holds, listed or not)
  CritterWatch 2.0.0: newest 2.0.0, newest stable 2.0.0; pin is newest
  Wolverine.CritterWatch 2.0.0: newest 2.0.0, newest stable 2.0.0; pin is newest
  WolverineFx 7.0.1: newest 7.0.1, newest stable 7.0.1; pin is newest
  WolverineFx.Bobcat 7.0.1: newest 7.0.1, newest stable 7.0.1; pin is newest
  WolverineFx.Bobcat.Http 7.0.1: newest 7.0.1, newest stable 7.0.1; pin is newest
  WolverineFx.Http.Marten 7.0.1: newest 7.0.1, newest stable 7.0.1; pin is newest
  WolverineFx.RuntimeCompilation 7.0.1: newest 7.0.1, newest stable 7.0.1; pin is newest
  Microsoft.Bcl.Cryptography 11.0.1: newest 11.0.1, newest stable 11.0.1; pin is newest
  Marten 10.0.1: newest 10.0.1, newest stable 10.0.1; pin is newest
  Bobcat 1.3.7: newest 1.3.7, newest stable 1.3.7; pin is newest
  Bobcat.Generators 1.3.7: newest 1.3.7, newest stable 1.3.7; pin is newest
  Bobcat.TUnit 1.3.7: newest 1.3.7, newest stable 1.3.7; pin is newest
  Alba 9.0.0: newest 9.0.0, newest stable 9.0.0; pin is newest
  TUnit 1.91.2: newest 1.91.2, newest stable 1.91.2; pin is newest
  Testcontainers.PostgreSql 4.17.0: newest 4.17.0, newest stable 4.17.0; pin is newest

Floors the pinned packages declare on each other
  CritterWatch 2.0.0 needs Marten >= 10.0.1: pinned 10.0.1, met
  CritterWatch 2.0.0 needs Wolverine.CritterWatch >= 2.0.0: pinned 2.0.0, met
  CritterWatch 2.0.0 needs WolverineFx >= 7.0.1: pinned 7.0.1, met
  CritterWatch 2.0.0 needs WolverineFx.Http.Marten >= 7.0.1: pinned 7.0.1, met
  Wolverine.CritterWatch 2.0.0 needs WolverineFx >= 7.0.1: pinned 7.0.1, met
  WolverineFx.Bobcat 7.0.1 needs Bobcat >= 1.3.5: pinned 1.3.7, met
  WolverineFx.Bobcat 7.0.1 needs WolverineFx >= 7.0.1: pinned 7.0.1, met
  WolverineFx.Bobcat.Http 7.0.1 needs Alba >= 9.0.0: pinned 9.0.0, met
  WolverineFx.Bobcat.Http 7.0.1 needs WolverineFx.Bobcat >= 7.0.1: pinned 7.0.1, met
  WolverineFx.RuntimeCompilation 7.0.1 needs WolverineFx >= 7.0.1: pinned 7.0.1, met
  Bobcat.TUnit 1.3.7 needs Bobcat >= 1.3.7: pinned 1.3.7, met

Every floor is met.
$ echo $?
0
```

8. **CI.** The `build-and-specs` check ran on pull request 33 at `2634b17`, the last commit pushed before this Summary was written, and passed: [run 48920488689](https://github.com/erikshafer/CritterCards/actions/runs/48920488689), 02:39:25 to 02:40:49 UTC. The run at the pull request's head is for the look-over to name.

### Deviations

1. **The skill reviews read Wolverine's generated code, with a placeholder connection string.** `marten-aggregate-handler-workflow` asks that generated code be read rather than reasoned about, so as part of the reviews I ran `dotnet run --no-build --project src/CritterCards -- wolverine-diagnostics codegen-preview` for the handlers `SellSingle`, `SellSingleForCredit` and `StockSingles` and the routes `POST /sales/sealed-for-credit` and `POST /sales/single`. The handoff names the skills but not this command. The app refuses to start without `ConnectionStrings:Marten`, so it ran with `ConnectionStrings__Marten` set in the shell to a placeholder for a server that does not exist; code generation needs no connection, and no database was reached. The previews went to the session's scratch folder, outside the repo. No file in the repo changed (`git status --short` was empty after), and the build and spec checks had already run.

### Spent against projected

- **Wall-clock:** about 9 minutes of work, 02:35:38 to about 02:44 UTC, under the projected 20 to 35. Placing, the state page and the hashes took under a minute; checks 1 to 7 under a minute; the five skills with the code previews about 2 minutes; the CI run about 1½.
- **Compute:** as projected, and lighter: Erik's PC, Docker Desktop running PostgreSQL and the reaper for two spec runs of about 10 seconds each, one build that restored from the local cache in under a second, three state-page runs, one NuGet check, and five code previews of the app; GitHub Actions ran at `2634b17`, with one more at this report's commit.
- **Erik's attention:** as projected: no question; one look-over verdict and one yes naming pull request 33 are still to come.
- **Context and tokens:** moderate, as projected. The handoff was read once and the appendices placed by command; the five skills were the largest part.
- **The record:** thirteen files on one branch, as projected; three commits (`77f2b53` plan, `2634b17` files and state page, then this report); one pull request.
- **Scope:** as projected: exactly the handoff's thirteen paths.
- **Account usage:** as projected: one thread's run, and about a minute and a half of GitHub Actions time per push.
