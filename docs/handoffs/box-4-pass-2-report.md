# Box 4 · pass 2 — report

## Plan

1. Commit this file with only `## Plan` and `## Projected spend`, on the handoff's branch, `box-4/pass-2-chapter-2-on-wolverine`, cut at `2fcdf93b6725aa978d106a8a0eac83f057dc744c` (BASE), the commit on `main` that adds the handoff.
2. Check Docker with the handoff's `docker info` command. If it errors, ask Erik in the thread to start Docker Desktop, and go on once it runs.
3. Place the six files, one per appendix (A to F), each with the handoff's `awk` command run at the repo root at the Git Bash prompt, typed once inside a shell function as the handoff allows. Every appendix replaces a file already there. No script file, and no `dotnet new`, `dotnet add` or `dotnet sln`.
4. Remove `src/CritterCards/Refused.cs` with the handoff's one `git rm`.
5. Run the two state-page commands once each, as the handoff gives them.
6. Run `sha256sum -c` against the handoff's seven hashes. A mismatch is a stop.
7. Commit the six files, the state page and the removal of `Refused.cs`, staging by path.
8. Run checks 1 to 8 at the repo root as the handoff gives them, with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set for every `dotnet` command, BASE as the hash itself, and each exit code shown as `$ echo $?`, captured straight after its command.
9. Run the five JasperFx AI skills the Constraints name, over the files they name, as a review of the placed code, reading Wolverine's generated code with `codegen-preview` as the handoff allows. Log each run; change no file.
10. Push the branch and open a pull request to `main` with a placeholder body, so the CI workflow runs on it (check 9).
11. Finish this report with the CI run at the last pushed commit named, and set the pull request's body to the Summary. Do not merge.

## Projected spend

- **Wall-clock:** about 10 to 20 minutes: a build, two spec runs for checks 6 and 7, two state-page runs, the NuGet check, five skill reviews with code previews, and the CI run. Box 4, pass 1 built three slices the same way in about 7 minutes of work, with no package to restore.
- **Compute:** Erik's PC, in a Remote Control session; Docker Desktop running PostgreSQL and the Testcontainers reaper for each spec run; one build from the local package cache, two spec runs of about 10 seconds each, two runs of the state-page rewrite, one of the NuGet check and a few code previews; one GitHub Actions run on `ubuntu-latest` per push.
- **Erik's attention:** one look-over verdict and one yes naming the pull request. No question is expected; Docker is running at the start.
- **Context and tokens:** moderate. The handoff is read once; the appendices are placed by command, not retyped. Five skills are loaded for the review.
- **The record:** nine paths on one branch (the six in the handoff's table, `docs/state.md`, the removed `Refused.cs` and this report); three commits (this plan, the files with the state page and the removal, then the finished report); one pull request.
- **Scope:** exactly the handoff's nine paths.
- **Account usage:** one thread's run on the Claude plan, and a few minutes of GitHub Actions time.

## Task

- **Report opening.** Committed this file with only `## Plan` and `## Projected spend` (commit `75b56b8`), on the handoff's branch, `box-4/pass-2-chapter-2-on-wolverine`, cut at BASE, `2fcdf93b6725aa978d106a8a0eac83f057dc744c`, the commit on `main` that adds the handoff. `origin/main` was still at BASE when the branch was cut.
- **Docker.** At 04:03:14 UTC `docker info --format '{{.ServerVersion}}'` printed `29.10.1` and exited 0. Docker Desktop was already running; nothing was asked of Erik.
- **Files placed.** At 04:03:36 UTC placed the six files with the handoff's `awk` command, run at the repo root at the Git Bash prompt, one per appendix, A to F, in the table's order, typed once inside a shell function `place X FILE` as the handoff allows. Each replaced a file already there. No script file was written, and no `dotnet new`, `dotnet add` or `dotnet sln` command was run.
- **`Refused` removed.** Ran the handoff's `git rm src/CritterCards/Refused.cs` once, straight after placing.
- **State page.** Ran the two state-page commands once each, as the handoff gives them, in its order, at 04:03:36 to 04:03:37 UTC. Each exited 0 and printed the slice stages table with its row moved to Green.
- **Hashes.** Ran `sha256sum -c` against the handoff's seven hash lines straight after: all seven `OK`.
- **What changed,** read from `git diff --stat HEAD` before the commit: `docs/state.md` 4 lines, `SellForCredit.cs` 6, `Refused.cs` 4 (removed), `SealedListing.cs` 23, `SellSealed.cs` 36, `StockSealed.cs` 58, `SellSealedSpecs.cs` 88 and `StockSealedSpecs.cs` 118; 184 insertions and 153 deletions. Each matches the handoff's table. The six files and the state page were staged by path, with the removal already staged, and committed together (commit `dcce00f`).
- **Checks 1 to 8** were run after that commit, 04:03:49 to 04:04:15 UTC, at the repo root, with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` exported and BASE given as the hash itself. Each command's output went to a file, with its exit code captured straight after it, and both were shown afterwards. All eight came out as the handoff gives them: checks 1, 2, 3, 4, 7 and 8 were compared with `diff --strip-trailing-cr` against the handoff's lines and are identical. `git status --short` was empty after the runs.
- **Skills.** At 04:04:28 UTC I read the code Wolverine generates for the handlers `StockSealed`, `SellSealed` and `SellSealedForCredit` and the routes `POST /stock/sealed` and `POST /sales/sealed`, with `codegen-preview` and a placeholder connection string, as the handoff allows. The five skills the Constraints name were then run over the files they name, 04:04:49 to 04:05:24 UTC, as a review. They changed no file. The log is under Constraints, and what they found is under Context.
- **Pull request.** The branch was pushed and [pull request 35](https://github.com/erikshafer/CritterCards/pull/35) opened to `main` at 04:05:39 UTC with a placeholder body, as the handoff allows, so the CI workflow ran on it (check 9). Erik is assigned. This report was then finished and committed, and the pull request's body set to its Summary. Nothing was merged.

## Role

- Every word placed came from the appendices, by command, the state page from the handoff's two commands, and the removal from its one `git rm`. Nothing was reworded, reordered or added. `global.json`, `Directory.Packages.props`, both `.csproj` files, `CritterCards.slnx`, `Program.cs`, `EventStore.cs`, the CI workflow, `Shop.cs`, `Kind.cs`, `SealedShelfListing.cs`, `ShelfListing.cs`, `TodaysSales.cs`, everything under `src/CritterCards/Singles/` and `src/CritterCards/TradeIns/`, `Customer.cs`, `StoreCredit.cs`, `ShopHost.cs`, `ShopSpec.cs`, `SpecStore.cs`, `AnotherClerk.cs`, every other spec class and every doc the handoff names as untouched were not touched (check 1).
- No line in the appendices looked wrong.

## Context

- The context held for the build and the specs. The SDK here was 11.0.101, as `global.json` pins, and Docker 29.10.1, as at the freeze.
- `dotnet test` reported 76 specs, all passing: the 14 of the two slices (the 9 there were, rewritten, and 5 more) and the 62 that passed before.
- **The generated code is what the handoff says.** Stock sealed product fetches with `FetchForWriting` by the id `SealedListingIdOf` gives; sell sealed product fetches with `FetchForExclusiveWriting` by `SealedListingId`; the sale of sealed product for store credit still puts its two exclusive fetches in one batched query, listing first and credit second. Over HTTP a never-stocked sealed listing is written as a 400 with "That sealed listing was never stocked." before `Validate` runs. On the message path a never-stocked sealed listing stops at Wolverine's not-null guard, and a refusal from `Validate` is logged through `ProblemDetailsContinuationPolicy.WriteProblems` and the handler returns, so nothing is recorded and nothing is thrown, as the handoff says.
- **What the skills found.** None is a defect against the rulings, and none changed a file.
  - `marten-aggregate-handler-workflow`: `[WriteAggregate]` with a returned event, and a `Validate` that receives the loaded aggregate, is the skill's preferred shape on both new handlers; the credit sale's `void` with two `IEventStream<T>` is the shape it gives for several streams. `SealedListingId` on `SellSealed` matches the `{Aggregate}Id` convention, which the generated code uses; stock sealed product needs `FromMethod`, since its id is derived. The fetch styles are as intended (above). One thing to know, not a defect: the generated stock chain fetches the sealed listing before any check, so a stock refused for its game, price or count still costs one fetch, because the one `Validate` takes the aggregate. The skill's advice that `FetchManyForWriting` has no exclusive form, because locks taken in a caller-chosen order can deadlock, is met here: both credit sales lock in the same fixed order, and the counter sale takes one lock.
  - `critterstack-troubleshooting-concurrency`: the skill's table still says Marten's `StreamLockedException` derives from `MartenException` until Marten 10; on Marten 10.0.1 the generated chains catch `JasperFx.Events.StreamLockedException`, so the move has landed, as the handoff found. The generated `POST /sales/sealed` chain also catches an `AggregateException` that `ConcurrencyExceptionMiddleware.OnExceptionFilter` accepts, which is the skill's case of two failures in one commit; on WolverineFx 7.0.1 HTTP that is handled with no configuration. With the exclusive fetch, the race loser waits on the lock and is refused by `Validate` with "None are left on that sealed listing.", which the race spec proves. Two cases no spec covers, neither this pass's to change: a sale that cannot take the lock at all (a lock timeout) would throw `StreamLockedException`, which over HTTP goes through `ConcurrencyExceptionMiddleware` and is not the slice's 400 with its reason; and on the message path no error policy is set, so such a failure would get Wolverine's default retries, where a retry fetches again and decides on what it finds. Trade in for store credit still appends without a fetch, as the handoff says.
  - `wolverine-http-marten-integration`: concrete event returns with `[EmptyResponse]` give the 204 (the generated code sets it), and the guards are `Validate` methods returning problem details, as the skill recommends. `[WriteAggregate]` rather than the HTTP-only `[Aggregate]` fits handlers that are both a message handler and an endpoint. `OnMissing.ProblemDetailsWith400` with `MissingMessage` writes the slice's own reason. The skill's rule that a guard names the state the command requires is met: sell sealed product requires one on hand. As pass 1 found for listings, an all-zero `SealedListingId` on `POST /sales/sealed` gets Wolverine's own 400, "The identity of the SealedListing to write to is missing from the request" (GH-5947), which no spec covers. On `POST /stock/sealed` the same generated check can never fire, since `SealedListing.IdFor` always gives a name-based id. The skill's `using Marten.Events;` for `IEventStream<T>` is stale on Marten 10.0.1, as pass 1 found.
  - `marten-projections-single-stream`: one `Evolve`, with no `Create` or `Apply` beside it, is the skill's preferred form for new code. The `SealedStocked` case binds its payload and reads only from it; the `SealedSold` case binds nothing, against the skill's advice to bind in every case, but reads nothing from the envelope either, so the hazard the skill warns of does not arise, as the handoff found. `SealedListing` holds no time, so the skill's caution about the envelope's `Timestamp` has nothing to touch. `Evolve` never returns null, so no event deletes a sealed listing. `SealedListing` is not registered in `EventStore.cs`, so each fetch aggregates it live, the lifecycle the skill gives for a write-side aggregate.
  - `critterstack-sdd-bobcat-authoring`: the TUnit binding, `[BobcatFeature]` with `[BobcatScenario]` and `[BobcatSlice(SliceType = …)]`, is the skill's form. Each spec arranges with events (or none, for the game the shop does not sell), acts once, and pairs every refusal with `ThenNoEvents()`. `ThenAggregate` is awaited in both specs that use it (no BOBCAT043 in a build with no warnings), and `Specify<SealedListing>().With(x => x.OnHand, …)` judges only the count. Refusals are proved as messages, with one HTTP answer and one HTTP refusal per endpoint, matching "the lowest layer that can"; the race is an HTTP spec, where the 400 with its reason is the claim. Both HTTP acts pass their route, so no BOBCAT038. The skill describes Bobcat 1.0.0 and WolverineFx.Bobcat 6.56.0, older than the pins (1.3.7 and 7.0.1), and says the adapter fails a spec with gathered wrongs at its end; `ShopSpec`'s `[After(Test)]` hook is still the workaround on Bobcat.TUnit 1.3.7, as pass 1 found.
- As expected and not deviations: the environment's own working branch was `claude/project-thread-v2qd9f`, and the pass used the handoff's `box-4/pass-2-chapter-2-on-wolverine`; the pull request body carries the platform's attribution header; requesting Erik's review may not take, since he is the pull request's author on GitHub, and he is assigned. The NuGet check matched the freeze line for line, so no version has moved.

## Constraints

- **Touch nothing not named.** The branch changes exactly the nine paths of check 1. No package reference or pin, no CI workflow, no skill file and no `.claude/` folder. `Refused.cs` was removed with the one `git rm`. The two state-page commands ran once each, and the state page changed in no other way (check 4).
- **Skills.** The five named skills were run only after the files were placed and checks 1 to 8 came out as given, each over the files the Constraints name, as a review. They changed no file. What they found is under Context. The skills stay on Erik's PC: none was copied, uploaded or committed.
- **Handoff, merge and attribution.** The handoff was not edited. Nothing was merged. The commit messages carry no AI attribution; the pull request body carries only the platform's header, which the look-over keeps out of the squash commit.
- **Deviations.** None.
- **Stop clause.** No stop arose: the SDK and Docker were there, every hash matched, `Refused.cs` is gone and nothing names it, and the build and specs came out as checks 5 to 7 say.
- **Docker.** It was running at the start; nothing was asked of Erik.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 04:04:49 | `marten-aggregate-handler-workflow` | `StockSealed.cs`, `SellSealed.cs`, `SellForCredit.cs`, and the code Wolverine generates for the `StockSealed`, `SellSealed` and `SellSealedForCredit` handlers | Nothing | `[WriteAggregate]`, a returned event and `Validate` on the loaded aggregate are the skill's patterns. Stock fetches optimistically by `FromMethod`, the sale exclusively by the `{Aggregate}Id` convention, and the credit sale locks listing then credit in one batch. A stock refused for its game, price or count still costs one fetch. |
| 04:04:56 | `critterstack-troubleshooting-concurrency` | `SellSealed.cs`, `SellForCredit.cs`, `SellSealedSpecs.cs` | Nothing | The race loser waits on the lock and is refused with its reason. The generated chain catches `JasperFx.Events.StreamLockedException` and a filtered `AggregateException` on its own; the skill is behind on both. A lock timeout would not be the slice's 400, and the message path has no error policy; no spec covers either. |
| 04:05:04 | `wolverine-http-marten-integration` | `StockSealed.cs`, `SellSealed.cs`, and the generated code for `POST /stock/sealed` and `POST /sales/sealed` | Nothing | `[EmptyResponse]` gives the 204, `Validate` the 400 with its reason, `OnMissing.ProblemDetailsWith400` the never-stocked reason. An all-zero `SealedListingId` gets Wolverine's own 400 detail, which no spec covers; on the stock route that check can never fire. |
| 04:05:10 | `marten-projections-single-stream` | `SealedListing.cs` | Nothing | One `Evolve` is the preferred form; `SealedSold` binds nothing but reads nothing from the envelope. No case deletes. `SealedListing` is aggregated live, as the skill gives for a write-side aggregate. |
| 04:05:18 | `critterstack-sdd-bobcat-authoring` | `StockSealedSpecs.cs`, `SellSealedSpecs.cs` | Nothing | The TUnit binding, events as Givens, one act, refusals paired with `ThenNoEvents()`, awaited `ThenAggregate` judging only `OnHand`, and the race at the HTTP layer are the skill's patterns. The skill is older than the pins; `ShopSpec`'s hook still covers gathered wrongs on Bobcat.TUnit 1.3.7. |

## Summary

### Verified

1. **Changed paths.** Exactly the 9 paths the handoff lists, compared with `diff --strip-trailing-cr` against its list: identical.

```text
$ git diff --name-only 2fcdf93b6725aa978d106a8a0eac83f057dc744c...HEAD
docs/handoffs/box-4-pass-2-report.md
docs/state.md
src/CritterCards/Credit/SellForCredit.cs
src/CritterCards/Refused.cs
src/CritterCards/Sealed/SealedListing.cs
src/CritterCards/Sealed/SellSealed.cs
src/CritterCards/Sealed/StockSealed.cs
tests/CritterCards.Specs/SellSealedSpecs.cs
tests/CritterCards.Specs/StockSealedSpecs.cs
```

2. **Hashes.** All seven match the handoff; the output compared with `diff --strip-trailing-cr` against its seven lines is identical.

```text
$ sha256sum -t src/CritterCards/Sealed/SealedListing.cs src/CritterCards/Sealed/StockSealed.cs src/CritterCards/Sealed/SellSealed.cs src/CritterCards/Credit/SellForCredit.cs tests/CritterCards.Specs/StockSealedSpecs.cs tests/CritterCards.Specs/SellSealedSpecs.cs docs/state.md
0d98a9ad859827d0c1679a2a0af07bed0c330f7b20d5b9e16fb05def12e0fb9f  src/CritterCards/Sealed/SealedListing.cs
df868490db77e0286ff69b102d90ad0c339ff1e80a31b1b061ac60dafa550ec1  src/CritterCards/Sealed/StockSealed.cs
1ce36e743a9edbf190cf0c7b2ab96b797f3ec04701b33c0b3cf149823aba13be  src/CritterCards/Sealed/SellSealed.cs
8d8daf5a0bec769a108b7898ce92a59f7c5973d0a46f40bf4cc351e4eef6b05d  src/CritterCards/Credit/SellForCredit.cs
b51813be23087ea39cfe703b7dd81539b2e7b6f740d6a7c9796543f6f35ea00a  tests/CritterCards.Specs/StockSealedSpecs.cs
3e8b298f1bd05019ad2e973ece5e438334b255746e5cfab2f47a1526d81d5e86  tests/CritterCards.Specs/SellSealedSpecs.cs
252c5cbbbf8c4de87362109b554769e19de18d626f3dd7de434a825e302b9eed  docs/state.md
```

3. **`Refused` removed.** The file is deleted on the branch, and no tracked file under `src` or `tests` names the type: `git grep` prints nothing and exits 1.

```text
$ git diff --name-status 2fcdf93b6725aa978d106a8a0eac83f057dc744c...HEAD -- src/CritterCards/Refused.cs
D	src/CritterCards/Refused.cs
$ git grep -nw Refused -- src tests
$ echo $?
1
```

4. **State page.** Only the two rows changed, Handed off to Green, in the handoff's order; compared with `diff --strip-trailing-cr`: identical.

```text
$ git diff -U0 2fcdf93b6725aa978d106a8a0eac83f057dc744c...HEAD -- docs/state.md | grep '^[-+]|'
-| Stock sealed product | `StockSealedSpecs` | Handed off |
+| Stock sealed product | `StockSealedSpecs` | Green |
-| Sell sealed product | `SellSealedSpecs` | Handed off |
+| Sell sealed product | `SellSealedSpecs` | Green |
```

5. **Build.** Exits 0 with no warnings and no errors.

```text
$ dotnet build CritterCards.slnx
  Determining projects to restore...
  All projects are up-to-date for restore.
  CritterCards -> C:\Code\CritterCards\src\CritterCards\bin\Debug\net11.0\CritterCards.dll
  CritterCards.Specs -> C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:01.51
$ echo $?
0
```

6. **Specs.** 76 in all, 76 passing, none failed, none skipped; exits 0.

```text
$ dotnet test --solution CritterCards.slnx
Running tests from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64) passed [+76/x0/?0] (9s 472ms)

  In process file artifacts produced:
    - C:\Code\CritterCards\TestResults\CritterCards.Specs-windows-net11.0-report.html

Test run summary: Passed!
  total: 76
  failed: 0
  succeeded: 76
  skipped: 0
  duration: 9s 717ms
$ echo $?
0
```

7. **Spec names.** The 76 lines, all `passed`; compared with `diff --strip-trailing-cr` against the handoff's 76 lines: identical.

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
passed Refuses_over_http_with_its_reason
passed Refuses_over_http_with_its_reason
passed Refuses_sealed_product_over_http_with_its_reason
passed Refuses_sealed_product_when_none_are_left
passed Refuses_sealed_product_when_the_credit_is_short
passed Refuses_the_sale_that_loses_the_race_for_the_customers_credit
passed Refuses_the_sale_that_loses_the_race_for_the_last_copy
passed Refuses_the_sale_that_loses_the_race_for_the_last_copy
passed Refuses_the_sale_that_loses_the_race_for_the_last_pack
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

8. **NuGet check.** Exits 0; every pin is newest and every floor is met. Compared with `diff --strip-trailing-cr` against the handoff's lines: identical, so no version has moved since the freeze.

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

9. **CI.** The `build-and-specs` check ran on pull request 35 at `dcce00f`, the last commit pushed before this Summary was written, and passed: [run 48928780499](https://github.com/erikshafer/CritterCards/actions/runs/48928780499), 04:05:43 to 04:06:46 UTC. The run at the pull request's head is for the look-over to name.

### Deviations

None. Every step ran as the handoff gives it. Reading Wolverine's generated code with `codegen-preview` and a placeholder connection string, outside the repo, is a step the handoff allows, so it is not a deviation here.

### Spent against projected

- **Wall-clock:** about 7 minutes of work, 04:03:14 to about 04:10 UTC, under the projected 10 to 20. Placing, the removal, the state page and the hashes took under a minute; checks 1 to 8 under a minute; the code previews and five skills about a minute and a half; the CI run about a minute.
- **Compute:** as projected: Erik's PC, Docker Desktop running PostgreSQL and the reaper for two spec runs of about 10 seconds each, one build that needed no restore, two state-page runs, one NuGet check and five code previews of the app; GitHub Actions ran at `dcce00f`, with one more at this report's commit.
- **Erik's attention:** as projected: no question; one look-over verdict and one yes naming pull request 35 are still to come.
- **Context and tokens:** moderate, as projected. The handoff was read once and the appendices placed by command; the five skills were the largest part.
- **The record:** nine paths on one branch, as projected; three commits (`75b56b8` plan, `dcce00f` files, removal and state page, then this report), counted from `git log --oneline BASE..HEAD` once this report's commit is made; one pull request.
- **Scope:** as projected: exactly the handoff's nine paths.
- **Account usage:** as projected: one thread's run, and about a minute of GitHub Actions time per push.
