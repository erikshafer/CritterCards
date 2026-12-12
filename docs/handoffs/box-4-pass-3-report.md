# Box 4 · pass 3 — report

## Plan

1. Commit this file with only `## Plan` and `## Projected spend`, on the handoff's branch, `box-4/pass-3-views-on-wolverine`, cut at `6ce6803909694b9fef606a3abeedfd3d1fe82d39` (BASE), the commit on `main` that adds the handoff.
2. Check Docker with the handoff's `docker info` command. If it errors, ask Erik in the thread to start Docker Desktop, and go on once it runs.
3. Place the seven files, one per appendix (A to G), each with the handoff's `awk` command run at the repo root at the Git Bash prompt, typed once inside a shell function as the handoff allows. Every appendix replaces a file already there. No script file, and no `dotnet new`, `dotnet add` or `dotnet sln`.
4. Run the three state-page commands once each, as the handoff gives them.
5. Run `sha256sum -c` against the handoff's eight hashes. A mismatch is a stop.
6. Commit the seven files and the state page, staging by path.
7. Run checks 1 to 8 at the repo root as the handoff gives them, with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set for every `dotnet` command, BASE as the hash itself, and each exit code shown as `$ echo $?`, captured straight after its command.
8. Run the five JasperFx AI skills the Constraints name, over the files they name, as a review of the placed code, reading Wolverine's generated code with `codegen-preview` as the handoff allows. Log each run; change no file.
9. Push the branch and open a pull request to `main` with a placeholder body, so the CI workflow runs on it (check 9).
10. Finish this report with the CI run at the last pushed commit named, and set the pull request's body to the Summary. Do not merge.

## Projected spend

- **Wall-clock:** about 10 to 20 minutes: a build, two spec runs for checks 6 and 7, three state-page runs, the NuGet check, five skill reviews with code previews, and the CI run. Box 4, pass 2 placed six files and ran two state-page commands the same way in about 7 minutes of work.
- **Compute:** Erik's PC, in a Remote Control session; Docker Desktop running PostgreSQL and the Testcontainers reaper for each spec run; one build from the local package cache, two spec runs of about 10 to 20 seconds each, three runs of the state-page rewrite, one of the NuGet check and a few code previews; one GitHub Actions run on `ubuntu-latest` per push.
- **Erik's attention:** one look-over verdict and one yes naming the pull request. No question is expected; Docker is running at the start.
- **Context and tokens:** moderate. The handoff is read once; the appendices are placed by command, not retyped. Five skills are loaded for the review.
- **The record:** nine paths on one branch (the seven in the handoff's table, `docs/state.md` and this report); three commits (this plan, the files with the state page, then the finished report); one pull request.
- **Scope:** exactly the handoff's nine paths.
- **Account usage:** one thread's run on the Claude plan, and a few minutes of GitHub Actions time.

## Task

- **Report opening.** Committed this file with only `## Plan` and `## Projected spend` (commit `af50b5a`), on the handoff's branch, `box-4/pass-3-views-on-wolverine`, cut at BASE, `6ce6803909694b9fef606a3abeedfd3d1fe82d39`, the commit on `main` that adds the handoff. `origin/main` was still at BASE when the branch was cut.
- **Docker.** At 05:09:30 UTC `docker info --format '{{.ServerVersion}}'` printed `29.10.1` and exited 0. Docker Desktop was already running; nothing was asked of Erik.
- **Files placed.** At 05:09:45 UTC placed the seven files with the handoff's `awk` command, run at the repo root at the Git Bash prompt, one per appendix, A to G, in the table's order, typed once inside a shell function `place X FILE` as the handoff allows. Each replaced a file already there. No script file was written, and no `dotnet new`, `dotnet add` or `dotnet sln` command was run.
- **State page.** Ran the three state-page commands once each, as the handoff gives them, in its order, at 05:09:45 to 05:09:46 UTC. Each exited 0 and printed the slice stages table with its row moved to Green.
- **Hashes.** Ran `sha256sum -c` against the handoff's eight hash lines straight after: all eight `OK`.
- **What changed,** read from `git diff --stat HEAD` before the commit: `docs/state.md` 6 lines, `EventStore.cs` 4, `SealedShelfListing.cs` 24, `ShelfListing.cs` 24, `TodaysSales.cs` 9, `SealedShelfSpecs.cs` 81, `ShelfListingSpecs.cs` 112 and `TodaysSalesSpecs.cs` 118; 195 insertions and 183 deletions. Each matches the handoff's table. The seven files and the state page were staged by path and committed together (commit `0fbf1fd`).
- **Checks 1 to 8** were run after that commit, 05:10:03 to 05:10:32 UTC, at the repo root, with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` exported and BASE given as the hash itself. Each command's output went to a file, with its exit code captured straight after it, and both were shown afterwards. All eight came out as the handoff gives them: checks 1, 2, 4, 7 and 8 were compared with `diff --strip-trailing-cr` against the handoff's lines and are identical. `git status --short` was empty after the runs.
- **Skills.** At 05:10:46 UTC I read the code Wolverine generates for `GET /shelf`, `GET /shelf/sealed` and `GET /sales/today` with `codegen-preview` and a placeholder connection string, writing the previews outside the repo, as the handoff allows. The five skills the Constraints name were then run over the files they name, 05:11:00 to 05:11:35 UTC, as a review. They changed no file. The log is under Constraints, and what they found is under Context.
- **Pull request.** The branch was pushed and [pull request 37](https://github.com/erikshafer/CritterCards/pull/37) opened to `main` at 05:11:58 UTC with a placeholder body, as the handoff allows, so the CI workflow ran on it (check 9). Erik is assigned, and his review was requested. This report was then finished and committed, and the pull request's body set to its Summary. Nothing was merged.

## Role

- Every word placed came from the appendices, by command, and the state page from the handoff's three commands. Nothing was reworded, reordered or added. `global.json`, `Directory.Packages.props`, both `.csproj` files, `CritterCards.slnx`, `Program.cs`, the CI workflow, `Shop.cs`, `Kind.cs`, `Listing.cs`, `SealedListing.cs`, every command slice, everything under `src/CritterCards/Credit/` and `src/CritterCards/TradeIns/`, `ShopHost.cs`, `ShopSpec.cs`, `SpecStore.cs`, `AnotherClerk.cs`, every other spec class and every doc the handoff names as untouched were not touched (check 1).
- No line in the appendices looked wrong.

## Context

- The context held for the build and the specs. The SDK here was 11.0.101, as `global.json` pins, and Docker 29.10.1, as at the freeze.
- `dotnet test` reported 76 specs, all passing: the 13 of the three views, rewritten under the names they had, and the 63 that passed before. All three view spec classes derive from `ShopSpec`, so its `[After(Test)]` hook fails a spec whose own steps (the order and camel case steps) gather a wrong.
- **The generated code is what the handoff says.** `GET /shelf` and `GET /shelf/sealed` each open a Marten session through `OutboxedSessionFactory`, hand it to the endpoint as an `IQuerySession`, and call `StreamMany<T>.ExecuteAsync(httpContext)`; nothing saves, so no transaction wraps a read. `GET /sales/today` takes `TimeProvider` from the container and `httpContext.RequestAborted` as its token, and writes its answer with `WriteJsonAsync(httpContext, todaysSales_response, 404)`, a 404 for a null that `TodaysSalesEndpoint.Get` never returns.
- **What the skills found.** None is a defect against the rulings, and none changed a file.
  - `wolverine-http-marten-integration`: concrete return types, with no `IResult`, as the skill prefers. `StreamMany<T>` over plain `OrderBy`/`ThenBy`, with no `Select`, is the shape that streams the stored JSON straight to the response. `StreamOne<T>` answers 404 when nothing matches, so the skill agrees it does not fit today's sales, which answers none sold. The skill's other streaming options were weighed and none applies yet: a compiled query would need `UseMartenCompiledQueryResultPolicy()` in `Program.cs`, which this pass does not touch, and `StreamPaged<T>` or `StreamPagedByCursor<T>` are for a list too long to answer whole. One thing to know, not a defect: the skill says a cursor page needs a unique tiebreak last in its order. The shelf orders by game, then card, which is not unique, since a listing is one card in one set, finish and condition; two listings of the same card come back in an order PostgreSQL does not promise. No spec stocks two listings of one card, and the ruling claims only that each game's listings come together, which holds. The sealed shelf's game, set and kind is unique, since a sealed listing's id is made from those three.
  - `wolverine-http-fundamentals`: a GET that takes an `IQuerySession` gets no transactional middleware under `AutoApplyTransactions()`, and the generated code calls no `SaveChangesAsync`. `[Entity]` does not fit today's sales, since its id comes from the clock, not the request, so the endpoint's own `LoadAsync` is the skill's case for an `async` method that awaits its own I/O. Wolverine.HTTP writes `GET /sales/today` through ASP.NET Core's JSON options, which are camel case, as the handoff says. None of the three endpoints binds a query string value, so WolverineFx 7's stricter query parsing has nothing to refuse. The skill's file layout, one request type per file, has nothing to say about a GET with no request type; each endpoint sits with its view and projection, as the slices are laid out.
  - `marten-advanced-async-daemon-deep-dive`: a daemon built with `BuildProjectionDaemonAsync` and run with `CatchUpAsync`, then disposed, is the skill's programmatic daemon, and it fits specs whose host runs none (`ShopHost` sets `DurabilityMode.MediatorOnly`). The skill's own test advice, `WaitForNonStaleProjectionDataAsync`, cannot advance a daemon that is not running, which is why the spec counts the sales itself. The shop's host keeps Wolverine-managed distribution, the skill's choice for production, with no `AddAsyncDaemon` beside it. Not this pass's to change: under the default `SkipApplyErrors = true`, a sale the projection could not apply would be dead-lettered and today's sales would undercount without a sign to the clerk; no spec covers it. The skill's hopper sizing advice is for many tenants and projections, and the shop has one async shard.
  - `marten-projections-single-stream`: both shelves are inline, the skill's lifecycle for a read model that must be current as soon as a save returns. Their `Create`, `Apply` and `ShouldDelete` methods, unchanged in this pass, take concrete event types, so Marten infers each projection's events with no `IncludeType`. The skill prefers one `Evolve` for new code, and says not to convert working projections. Marten's camel case is the change this pass makes to how documents are stored: a store that already held data would need its documents rebuilt and its LINQ queries checked, since the JSON keys change; the shop has never been deployed and each spec starts empty, as the handoff says. The skill's note that portability does not cover collation applies to the shelf's order too: Marten orders by the JSON text, so the order is PostgreSQL's collation of the database, not .NET's string order. The specs' game and card names sort the same either way.
  - `critterstack-sdd-bobcat-authoring`: the TUnit binding, `[BobcatFeature]` with `[BobcatScenario]` and `[BobcatSlice(SliceType = …)]`, is the skill's form, and a `WhenReading` GET makes each spec a Query slice. Each spec arranges with events, acts once and reads its view; the step helpers are `internal` (no BOBCAT039) and named after the business fact, and the build has no BOBCAT043. The skill confirms the handoff's finding that a collection is matched as a set, which is why each shelf claims its order with a step of its own. The skill's table puts a read model's claims on the store-only layer and the HTTP contract on `WolverineHttpSpec`; these specs read over HTTP, a layer up, because Erik ruled the view specs read over their endpoints, and because `ThenReadModel` waits for every async shard. The skill describes Bobcat 1.0.0 and WolverineFx.Bobcat 6.56.0, older than the pins (1.3.7 and 7.0.1), and still says the adapter fails a spec with gathered wrongs at its end; `ShopSpec`'s hook is still the workaround on Bobcat.TUnit 1.3.7.
- As expected and not deviations: the environment's own working branch was `claude/project-thread-yx7h8d`, and the pass used the handoff's `box-4/pass-3-views-on-wolverine`; the pull request body may carry the platform's attribution header. The NuGet check matched the freeze line for line, so no version has moved.

## Constraints

- **Touch nothing not named.** The branch changes exactly the nine paths of check 1. No package reference or pin, no CI workflow, no skill file and no `.claude/` folder. The three state-page commands ran once each, and the state page changed in no other way (check 4).
- **Skills.** The five named skills were run only after the files were placed and checks 1 to 8 came out as given, each over the files the Constraints name, as a review. They changed no file. What they found is under Context. The skills stay on Erik's PC: none was copied, uploaded or committed.
- **Handoff, merge and attribution.** The handoff was not edited. Nothing was merged. The commit messages carry no AI attribution; the pull request body carries only the platform's header, if any, which the look-over keeps out of the squash commit.
- **Deviations.** None.
- **Stop clause.** No stop arose: the SDK and Docker were there, every hash matched, no query helper the endpoints replace is named, and the build and specs came out as checks 5 to 7 say.
- **Docker.** It was running at the start; nothing was asked of Erik.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 05:11:00 | `wolverine-http-marten-integration` | `ShelfListing.cs`, `SealedShelfListing.cs`, `TodaysSales.cs`, and the generated code for the three routes | Nothing | Concrete returns, no `IResult`; `StreamMany` over plain ordering streams stored JSON; `StreamOne` would 404 on a quiet day. The shelf's order, game then card, has no unique tiebreak, so two listings of one card come back in no promised order; no spec or ruling depends on it. |
| 05:11:08 | `wolverine-http-fundamentals` | `ShelfListing.cs`, `SealedShelfListing.cs`, `TodaysSales.cs`, and the generated code for the three routes | Nothing | `IQuerySession` keeps the three GETs out of the transactional middleware; no `SaveChangesAsync` is generated. `[Entity]` does not fit an id taken from the clock, so today's sales stays `async`. Wolverine answers in ASP.NET Core's camel case. |
| 05:11:16 | `marten-advanced-async-daemon-deep-dive` | `TodaysSales.cs`, `TodaysSalesSpecs.cs` | Nothing | The spec's own `BuildProjectionDaemonAsync` and `CatchUpAsync` is the skill's pattern for a host with no daemon; `WaitForNonStaleProjectionDataAsync` could not advance one. A sale the projection fails to apply would be dead-lettered and undercounted silently; no spec covers it. |
| 05:11:25 | `marten-projections-single-stream` | `EventStore.cs`, `ShelfListing.cs`, `SealedShelfListing.cs` | Nothing | Inline shelves with concrete-typed `Create`/`Apply`/`ShouldDelete` are the skill's patterns. Camel case changes the stored JSON keys, which is free only because nothing is deployed. The shelf's order follows PostgreSQL's collation, not .NET's. |
| 05:11:35 | `critterstack-sdd-bobcat-authoring` | `ShelfListingSpecs.cs`, `SealedShelfSpecs.cs`, `TodaysSalesSpecs.cs` | Nothing | The TUnit binding, events as Givens, one `WhenReading` act, `internal` business-named steps are the skill's patterns; it confirms a list is matched as a set, hence the order steps. The specs sit a layer above the skill's choice for read models, as Erik ruled. `ShopSpec`'s hook still covers gathered wrongs. |

## Summary

### Verified

1. **Changed paths.** Exactly the 9 paths the handoff lists, compared with `diff --strip-trailing-cr` against its list: identical.

```text
$ git diff --name-only 6ce6803909694b9fef606a3abeedfd3d1fe82d39...HEAD
docs/handoffs/box-4-pass-3-report.md
docs/state.md
src/CritterCards/EventStore.cs
src/CritterCards/Sealed/SealedShelfListing.cs
src/CritterCards/Singles/ShelfListing.cs
src/CritterCards/Singles/TodaysSales.cs
tests/CritterCards.Specs/SealedShelfSpecs.cs
tests/CritterCards.Specs/ShelfListingSpecs.cs
tests/CritterCards.Specs/TodaysSalesSpecs.cs
```

2. **Hashes.** All eight match the handoff; the output compared with `diff --strip-trailing-cr` against its eight lines is identical.

```text
$ sha256sum -t src/CritterCards/EventStore.cs src/CritterCards/Singles/ShelfListing.cs src/CritterCards/Sealed/SealedShelfListing.cs src/CritterCards/Singles/TodaysSales.cs tests/CritterCards.Specs/ShelfListingSpecs.cs tests/CritterCards.Specs/SealedShelfSpecs.cs tests/CritterCards.Specs/TodaysSalesSpecs.cs docs/state.md
0c8ea6669e7b2ebb05fde2fe8c7600bf30303954950a3c7d1de02df86cd8d1fa  src/CritterCards/EventStore.cs
62430244c85a290be941b793ca6d072b172a4eb1007b0ef1551a55b167c99e83  src/CritterCards/Singles/ShelfListing.cs
c794810d77571faafc1dc0422e82ad1647bb35325b42cbe9cadc3eb7d3c0365c  src/CritterCards/Sealed/SealedShelfListing.cs
3db07700b22ffca229e3f121c3036ff044d21602e0601ef85633c05dcbbe8884  src/CritterCards/Singles/TodaysSales.cs
d2f409d662e2012931befd550e98871ee000ff4b9f74c899695e8db17b70ca4b  tests/CritterCards.Specs/ShelfListingSpecs.cs
a4c4d94ae7a6e374907247c983eb85ccf6103b2052230ea61b1ad46e5b16733a  tests/CritterCards.Specs/SealedShelfSpecs.cs
d386923f95dad7a4c41cf61b5c628518b1c2e9b6310d595dbdd832b36c5c9a39  tests/CritterCards.Specs/TodaysSalesSpecs.cs
1074f36545c36a58d8234b1630776afeab1f4f1aa937bb989e78f83b0a258d1f  docs/state.md
```

3. **Query helpers gone.** No tracked file under `src` or `tests` names `Shelf.ByGame`, `SealedShelf.ByGame` or `Sales.Today`: `git grep` prints nothing and exits 1.

```text
$ git grep -nE '\b(Shelf|SealedShelf)\.ByGame\b|\bSales\.Today\b' -- src tests
$ echo $?
1
```

4. **State page.** Only the three rows changed, Handed off to Green, in the handoff's order; compared with `diff --strip-trailing-cr`: identical.

```text
$ git diff -U0 6ce6803909694b9fef606a3abeedfd3d1fe82d39...HEAD -- docs/state.md | grep '^[-+]|'
-| See the shelf | `ShelfListingSpecs` | Handed off |
+| See the shelf | `ShelfListingSpecs` | Green |
-| See today's sales | `TodaysSalesSpecs` | Handed off |
+| See today's sales | `TodaysSalesSpecs` | Green |
-| See sealed on the shelf | `SealedShelfSpecs` | Handed off |
+| See sealed on the shelf | `SealedShelfSpecs` | Green |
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

Time Elapsed 00:00:03.61
$ echo $?
0
```

6. **Specs.** 76 in all, 76 passing, none failed, none skipped; exits 0.

```text
$ dotnet test --solution CritterCards.slnx
Running tests from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64) passed [+76/x0/?0] (11s 024ms)

  In process file artifacts produced:
    - C:\Code\CritterCards\TestResults\CritterCards.Specs-windows-net11.0-report.html

Test run summary: Passed!
  total: 76
  failed: 0
  succeeded: 76
  skipped: 0
  duration: 11s 286ms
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

8. **NuGet check.** Exits 0, and matches the handoff's lines exactly (compared with `diff --strip-trailing-cr`): every pin is the newest on NuGet and every floor is met.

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

9. **CI.** The `build-and-specs` check ran on pull request 37 at `0fbf1fd`, the last commit pushed before this Summary was written, and passed: [run 48934899189](https://github.com/erikshafer/CritterCards/actions/runs/48934899189), 05:12:01 to 05:13:10 UTC. The run at the pull request's head is for the look-over to name.

### Deviations

None. Every step ran as the handoff gives it. Reading Wolverine's generated code with `codegen-preview` and a placeholder connection string, outside the repo, is a step the handoff allows, so it is not a deviation here.

### Spent against projected

- **Wall-clock:** about 6 minutes of work, 05:09:30 to about 05:15 UTC, under the projected 10 to 20. Placing, the state page and the hashes took under a minute; checks 1 to 8 about half a minute; the code previews and five skills under a minute; the CI run about a minute.
- **Compute:** as projected: Erik's PC, Docker Desktop running PostgreSQL and the reaper for two spec runs of about 11 seconds each, one build that needed no restore, three state-page runs, one NuGet check and three code previews of the app; GitHub Actions ran at `0fbf1fd`, with one more at this report's commit.
- **Erik's attention:** as projected: no question; one look-over verdict and one yes naming pull request 37 are still to come.
- **Context and tokens:** moderate, as projected. The handoff was read once and the appendices placed by command; the five skills were the largest part.
- **The record:** nine paths on one branch, as projected; three commits (`af50b5a` plan, `0fbf1fd` files and state page, then this report), counted from `git log --oneline BASE..HEAD` once this report's commit is made; one pull request.
- **Scope:** as projected: exactly the handoff's nine paths.
- **Account usage:** as projected: one thread's run, and about a minute of GitHub Actions time per push.
