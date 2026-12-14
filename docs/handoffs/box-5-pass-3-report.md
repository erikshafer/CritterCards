# Box 5 · pass 3 — report

## Plan

1. Commit this file with only `## Plan` and `## Projected spend`, on the handoff's branch, `box-5/pass-3-finish-and-prizes`, cut at `1af6ec2e5b79afe726581a8ea23359b388e71095` (BASE), the commit on `main` that adds the handoff.
2. Check Docker with the handoff's `docker info` command. If it errors, ask Erik in the thread to start Docker Desktop, and go on once it runs.
3. Place the ten files, one per appendix (A to J), each with the handoff's `awk` command run at the repo root at the Git Bash prompt, typed once inside a shell function as the handoff allows. Every appendix replaces a file already there. No script file, and no `dotnet new`, `dotnet add` or `dotnet sln`.
4. Run the two state-page commands once each, as the handoff gives them.
5. Run `sha256sum -c` against the handoff's eleven hashes. A mismatch is a stop.
6. Commit the ten files and the state page, staging by path.
7. Run checks 1 to 8 at the repo root as the handoff gives them, with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set for every `dotnet` command, BASE as the hash itself, and each exit code shown as `$ echo $?`, captured straight after its command.
8. Run the four JasperFx AI skills the Constraints name, over the files they name, as a review of the placed code, reading Wolverine's generated code with `codegen-preview` as the handoff allows. Log each run; change no file.
9. Push the branch and open a pull request to `main` with a placeholder body, so the CI workflow runs on it (check 9).
10. Finish this report with the CI run at the last pushed commit named, and set the pull request's body to the Summary. Do not merge.

## Projected spend

- **Wall-clock:** about 4 to 6 minutes of work to the pull request, and about 10 to 13 in all. Box 5, pass 2 placed fourteen files and ran four state-page commands in 3 minutes 17 seconds to its pull request (17:04:19 to 17:07:36 UTC), and about 9 minutes in all with CI and its report; its report's "about 7 minutes" miscounted those times. This pass places ten and runs two, with the same four skill reviews over a little more code (the finish's `LoadAsync` and its lock order), and a suite of 195 specs against 185.
- **Compute:** Erik's PC, in a Remote Control session; Docker Desktop running PostgreSQL and the Testcontainers reaper for each spec run; one build after a restore of TUnit 1.93.0, two spec runs for checks 6 and 7, two runs of the state-page rewrite, one of the NuGet check and the code previews; one GitHub Actions run on `ubuntu-latest` per push.
- **Erik's attention:** one look-over verdict and one yes naming the pull request. No question is expected unless Docker Desktop is not running.
- **Context and tokens:** moderate to high. The handoff (about 2,000 lines) is read once in its prose; the appendices are placed by command, not retyped. Four skills are loaded for the review.
- **The record:** twelve paths on one branch (the ten in the handoff's table, `docs/state.md` and this report); three commits (this plan, the files with the state page, then the finished report); one pull request.
- **Scope:** exactly the handoff's twelve paths.
- **Account usage:** one thread's run on the Claude plan, and a few minutes of GitHub Actions time.

## Task

- **Report opening.** Committed this file with only `## Plan` and `## Projected spend` (commit `d74558c`), on the handoff's branch, `box-5/pass-3-finish-and-prizes`, cut at BASE, `1af6ec2e5b79afe726581a8ea23359b388e71095`, the commit on `main` that adds the handoff. `origin/main` was fetched first and the branch cut from it at 21:26:32 UTC; the session's own working branch was renamed to the handoff's.
- **Docker.** At 21:27:01 UTC `docker info --format '{{.ServerVersion}}'` printed `29.10.1` and exited 0. Docker Desktop was already running; nothing was asked of Erik.
- **Files placed.** At 21:27:07 UTC placed the ten files with the handoff's `awk` command, run at the repo root at the Git Bash prompt, one per appendix, A to J, in the table's order, typed once inside a shell function `place X FILE` as the handoff allows. Each replaced a file already there. No script file was written, and no `dotnet new`, `dotnet add` or `dotnet sln` command was run.
- **State page.** Ran the two state-page commands once each, as the handoff gives them, in its order, 21:27:07 to 21:27:09 UTC. Each exited 0.
- **Hashes.** Ran `sha256sum -c` against the handoff's eleven hash lines, from a list kept outside the repo, straight after: all eleven `OK`.
- **What changed,** read from `git show --stat` of the commit: eleven files, 495 insertions and 121 deletions. The ten files and the state page were staged by path and committed together (commit `3a36934`).
- **Checks 1 to 8** were run after that commit, 21:27:23 to 21:28:04 UTC, at the repo root, with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` exported and BASE given as the hash itself. Each command's output went to a file outside the repo, with its exit code captured straight after it, as the handoff allows, and both are shown below. All eight came out as the handoff gives them: checks 1, 2, 4, 7 and 8 were compared with `diff --strip-trailing-cr` against the handoff's lines and are identical. `git status --short` was empty after the runs.
- **Skills.** At 21:28:26 to 21:28:28 UTC I read the code Wolverine generates for `FinishTournament` as a message and for `POST /tournaments/finish` with `codegen-preview` and a placeholder connection string, writing the previews outside the repo, and at 21:28:35 ran `codegen test`, both as the handoff allows. The four skills the Constraints name were then run over the files they name, 21:28:40 to about 21:29:21 UTC, as a review. They changed no file. The log is under Constraints, and what they found is under Context.
- **Pull request.** The branch was pushed at 21:29:27 UTC and [pull request 50](https://github.com/erikshafer/CritterCards/pull/50) opened to `main` at 21:29:32 UTC with a placeholder body, as the handoff allows, so the CI workflow ran on it (check 9). Erik is assigned, and his review was requested. This report was then finished and committed, and the pull request's body set to its Summary. Nothing was merged.

## Role

- Every word placed came from the appendices, by command, and the state page from the handoff's two commands. Nothing was reworded, reordered or added. `global.json`, both `.csproj` files, `CritterCards.slnx`, the CI workflow, `Program.cs`, `EventStore.cs`, `Tournament.cs`, `Swiss.cs`, `Standings.cs`, the handlers of passes 1 and 2 but `PairRound.cs`'s summary, everything under `Sealed/`, `Singles/` and `TradeIns/`, the files under `Credit/` but `StoreCredit.cs`, `ShopSpec.cs`, `ShopHost.cs`, `SpecStore.cs`, `AnotherClerk.cs`, every other spec class and every doc the handoff names as untouched were not touched (check 1).
- No placed line looked wrong against the rulings and the handoff's Context. `git diff BASE...HEAD -- src/CritterCards/Tournaments/PairRound.cs` changes only the summary's "no rematches" to "no rematch while any other pairing is left".

## Context

- The context held for the build and the specs. The SDK here was 11.0.101, as `global.json` pins, and Docker 29.10.1, as at the freeze. The build restored TUnit 1.93.0 in about 130 ms, from the local NuGet cache the drafting filled, with no change to any project. `dotnet test` reported 195 specs, all passing, none skipped: the 15 that were skipped as acceptance specs at pull request 47 now pass, and no spec class carries an acceptance or pending marker any more. The NuGet check matched the freeze line for line, so no version has moved since.
- **One thing in the Context that was not true.** The handoff's First paragraph says box 5, pass 2 took about 7 minutes of work to its pull request and about 13 in all. Those are pass 2's report's figures, and they miscount its own times: 17:04:19 to 17:07:36 UTC is 3 minutes 17 seconds to the pull request, and about 9 minutes in all. This pass was projected from the actual times, not the miscount.
- **The generated code is what the handoff says.** Over HTTP the chain refuses a `Guid.Empty` id with a 400 (GH-5947), fetches the tournament with `FetchForExclusiveWriting`, answers a tournament never scheduled with a 400 and "That tournament was never scheduled.", runs `LoadAsync`, then `Validate`, then `Handle`, appends the returned `TournamentFinished` to the tournament's stream with `AppendOne`, saves once, and sets 204 for the empty response. As a message it does the same, stopping on a never-scheduled tournament with `EntityIsNotNullGuard` and on a refusal with `ProblemDetailsContinuationPolicy.WriteProblems`, each of which logs and returns. `codegen test` reported `Success!`: every chain generates and compiles. One thing beyond it: the returned `TournamentFinished` is appended, not cascaded as a message, although the handler also writes to other streams. Box 5, pass 1's drafting found a returned event cascaded when `Handle` takes a second `IEventStream` as a parameter; here the credit streams arrive inside `PrizeCredit`, from `LoadAsync`, so Wolverine sees one aggregate parameter and appends the return value to it.
- **What the skills found.** None is a defect against the rulings, and none changed a file.
  - `marten-aggregate-handler-workflow`: `[WriteAggregate]` on the aggregate parameter is the skill's preferred form, and `FinishTournament` names the tournament by `TournamentId`, the skill's convention. `Handle` returns one event for the tournament and appends each prize to its credit stream through `IEventStream<StoreCredit>`, the skill's two return shapes, in one save. The skill's own words back the lock order: there is no `FetchManyForExclusiveWriting`, because several row locks in a caller-chosen order is a deadlock waiting to happen, so exclusive fetches stay one at a time; `LoadAsync` takes them in order of customer id, and takes none when `RefusalOf` refuses. No command carries a version, so no `VersionSource` applies. `Handle` is a pure function of the command, the tournament, the credit streams and the clock, so it is testable with `StubEventStream<StoreCredit>` without a store. `Prizes.Of` runs twice, in `LoadAsync` and in `Handle`, over the same aggregate, so the dictionary always holds every key `Handle` asks for. `StoreCreditProjection` folds with one `Evolve` and has no `Create` or `Apply` (check 3), and names all three of its events with `IncludeType`.
  - `wolverine-http-marten-integration`: `[EmptyResponse]` keeps `TournamentFinished` out of the response body, the anti-pattern the skill names, and the endpoint answers 204. Refusals are a `Validate` returning `ProblemDetails`, not inline branching, as the skill asks, and the stage guard names the stage the finish requires, `RegistrationClosed`, so a stage nobody listed is refused, not let through. `OnMissing.ProblemDetailsWith400` with pass 1's message gives a 400 for a tournament never scheduled, as the preview shows. The tournament's id comes from the body, as the other tournament endpoints' do; the skill's route or `[AsParameters]` form is an option, not a rule. `UseIdentityMapForAggregates` has nothing to save here, since no endpoint returns `UpdatedAggregate`.
  - `critterstack-troubleshooting-concurrency`: the lock order holds across the code as placed. Register for a tournament takes the tournament before a sealed listing; the sales take a listing or sealed listing before the customer's credit (`SellForCredit.cs`, two exclusive `[WriteAggregate]` parameters, listing first); the finish takes the tournament, then each player's credit by customer id; and trade in for store credit takes the credit with a plain `[WriteAggregate]`, no lock, as ruled. So no cycle. The finish carries no expected version, so a retry after a lock timeout decides afresh and can succeed, unlike the version-carrying case the skill says never to retry; `Program.cs` retries `StreamLockedException` on the bus, and over HTTP the generated chain answers it through `ConcurrencyExceptionMiddleware`. The two race specs claim decisions, not exceptions: with the tournament held by another clerk's last result, the finish waits and pays on all three rounds; with Casey's credit held by a sale, the finish waits and pays on top, and the stored balance is $5.20 less $2.50 plus $13.33, $16.03. Two things to know, both already in the handoff or earlier reports: a player with no credit stream yet has no row to lock, so a finish and a trade-in starting that stream at once meet at the save, where one gets an `EventStreamUnexpectedMaxEventIdException`, a `ConcurrencyException`, for which `Program.cs` names no policy on the bus (the finish has no version, so a retry would succeed); and the retry's cooldowns (500 ms, 2.5 s, 10 s) are longer than the skill's few hundred milliseconds for `RetryWithCooldown`, as ruled in box 5, pass 1.
  - `critterstack-sdd-bobcat-authoring`: the TUnit binding, `[BobcatFeature]` with `[BobcatScenario]` and `[BobcatSlice(SliceType = …)]`, is the skill's form, and the own steps (`ThenTheStoreCreditShows`, `ThenTheStoreCreditAddsUpTo`, `ThenTheRoundHasResultsFor`, `ThenTheStandingsRank`) are `internal`, which BOBCAT039 allows; the build has no warning, so no BOBCAT043. Refusals after a message are claimed with `ThenCommandRefused` and `ThenNoEvents`, and the three finish refusals that claim a reason post over HTTP, since `ThenRefusedWith` reads only an HTTP act's refusal. Each spec arranges with events (`GivenEvents`, `GivenEventsOn`) and acts once; the finish's specs claim several streams with `ThenEventsInAnyOrder`, or one stream with `ThenEventsOn`, and `Awards_no_credit_…` claims the exact list with `ThenEvents`, so a stray prize would fail it. The stored balance is read through a query session in an own step, not `ThenReadModel`, as pull request 39 ruled. `ThenMatches` over an array compares as a set, as the skill says: `Shows_the_latest_rounds_tables`, `Shows_each_share_to_four_places` and `Breaks_ties_by_opponents_game_win` claim members that way, and the last claims the order separately with `ThenTheStandingsRank`. One thing to know: the skill describes Bobcat 1.0.0 and WolverineFx.Bobcat 6.56.0, older than the pins (1.3.8 and 7.1.1), so `ShopSpec`'s `FailOnAWrongStep` is still the ruled workaround.
- As expected and not deviations: the environment's own working branch was `claude/project-thread-hztqcn`, and the pass used the handoff's branch; the pull request body carries the platform's attribution header; the specs' host logs "The async daemon is disabled" at startup.

## Constraints

- **Touch nothing not named.** The branch changes exactly the twelve paths of check 1. No package reference beyond Appendix A, no CI workflow, no skill file and no `.claude/` folder. The two state-page commands ran once each, and the state page changed in no other way (check 4).
- **Skills.** The four named skills were run only after the files were placed and checks 1 to 8 came out as given, each over the files the Constraints name, as a review. They changed no file. What they found is under Context. The skills stay on Erik's PC: none was copied, uploaded or committed.
- **Handoff, merge and attribution.** The handoff was not edited. Nothing was merged. The commit messages carry no AI attribution; the pull request body carries only the platform's header, which the look-over keeps out of the squash commit.
- **Deviations.** One, numbered under Summary.
- **Stop clause.** No stop arose: the SDK and Docker were there, every hash matched, check 3 printed nothing and exited 1, and the build and specs came out as checks 5 to 7 say.
- **Docker.** It was running at the start; nothing was asked of Erik.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 2026-12-14 21:28:40 (about) | `marten-aggregate-handler-workflow` | `FinishTournament.cs`, `StoreCredit.cs`, and the generated code | Nothing | `[WriteAggregate]`, the `TournamentId` convention, one event returned and appended with `AppendOne`, the prizes appended to the credit streams, one save; exclusive fetches one at a time in a fixed order, as the skill says they must be; no version, so no `VersionSource`; `Evolve` only. `codegen test`: `Success!`. |
| 2026-12-14 21:28:46 (about) | `wolverine-http-marten-integration` | `POST /tournaments/finish` | Nothing | `[EmptyResponse]` and 204; refusals through `Validate`; the guard names the stage it requires; a 400 with pass 1's message for a tournament never scheduled; the id from the body, as the other endpoints. |
| 2026-12-14 21:28:50 (about) | `critterstack-troubleshooting-concurrency` | The finish's exclusive fetches, the lock order across the handlers, `Program.cs`'s retry policy, and the two race specs | Nothing | One order everywhere, so no cycle; no version, so a retry decides afresh; the race specs claim decisions. A new credit stream has no row to lock (the handoff's finding), and no bus policy names `ConcurrencyException`. Cooldowns longer than the skill's rule of thumb, as ruled. |
| 2026-12-14 21:29:05 (about) | `critterstack-sdd-bobcat-authoring` | The five spec classes and `FridayNight.cs` | Nothing | TUnit binding, `internal` own steps, no BOBCAT043; `ThenRefusedWith` only after HTTP acts; arrange with events, act once; set comparison in `ThenMatches` with the order claimed separately; no acceptance or pending marker left. |

## Summary

### Verified

1. **Changed paths.** Exactly the 12 paths the handoff lists, compared with `diff --strip-trailing-cr` against its list: identical.

```text
$ git diff --name-only 1af6ec2e5b79afe726581a8ea23359b388e71095...HEAD
Directory.Packages.props
docs/handoffs/box-5-pass-3-report.md
docs/state.md
src/CritterCards/Credit/StoreCredit.cs
src/CritterCards/Tournaments/FinishTournament.cs
src/CritterCards/Tournaments/PairRound.cs
tests/CritterCards.Specs/FinishTournamentSpecs.cs
tests/CritterCards.Specs/FridayNight.cs
tests/CritterCards.Specs/PairRoundSpecs.cs
tests/CritterCards.Specs/ReportMatchSpecs.cs
tests/CritterCards.Specs/StandingsSpecs.cs
tests/CritterCards.Specs/StoreCreditSpecs.cs
```

2. **Hashes.** All eleven match the handoff; the output compared with `diff --strip-trailing-cr` against its eleven lines is identical.

```text
$ sha256sum -t Directory.Packages.props src/CritterCards/Credit/StoreCredit.cs src/CritterCards/Tournaments/FinishTournament.cs src/CritterCards/Tournaments/PairRound.cs tests/CritterCards.Specs/FridayNight.cs tests/CritterCards.Specs/FinishTournamentSpecs.cs tests/CritterCards.Specs/StoreCreditSpecs.cs tests/CritterCards.Specs/PairRoundSpecs.cs tests/CritterCards.Specs/ReportMatchSpecs.cs tests/CritterCards.Specs/StandingsSpecs.cs docs/state.md
a0305f730924855b8b7a1f2efcd7dc578d79065326650021f7a59488f89ff7ac  Directory.Packages.props
d121635daccf702ff40edd6ea809a27e24bd8cc20d7e7240db5863ea268e3bd7  src/CritterCards/Credit/StoreCredit.cs
b632afc8ca0806b8d854fd34e4a8ac23f97202a031b0bd3e2dfced248779a04f  src/CritterCards/Tournaments/FinishTournament.cs
8c9f5d48323927e8d01142a0e63b3832753e16368720cccc26680f73d4d87bb8  src/CritterCards/Tournaments/PairRound.cs
0fc176d0dfbf71f996ef72af1144b08b7cf921455f7cdb6eef64d47d76d606dd  tests/CritterCards.Specs/FridayNight.cs
a296651168696fda1fff78c4df070da3ffe0c8ee02908dcae2af820d25a797ca  tests/CritterCards.Specs/FinishTournamentSpecs.cs
ddd6782550458977b66fd417234d8b3a5de61f264acda8086bc28ece9f9d2f56  tests/CritterCards.Specs/StoreCreditSpecs.cs
ba70a27a15725769e603ef4c34ee9b4592da47836a8cec4fa9dfc59a9d1e7e16  tests/CritterCards.Specs/PairRoundSpecs.cs
85a4bccf6ee6a027bd246030d2506749df632e3a718a82f0db35e4f70e44efd3  tests/CritterCards.Specs/ReportMatchSpecs.cs
f0aa6fb732ca8266f68279ff02559547e4bbb207438ab7df9e9d2771e648adf4  tests/CritterCards.Specs/StandingsSpecs.cs
610880da461b655c59b7c41300abdd617ffd6507a228856cad6c75e566f4668a  docs/state.md
```

3. **No forbidden form.** The command printed nothing and exited 1.

```text
$ git grep -nE 'Assert\.That|SpecStore\.(Given|EventsOf|EventCount)|NotImplementedException|MartenOps|MediatorOnly|\b(Create|Apply)\(' -- tests/CritterCards.Specs/FinishTournamentSpecs.cs tests/CritterCards.Specs/StoreCreditSpecs.cs tests/CritterCards.Specs/PairRoundSpecs.cs tests/CritterCards.Specs/ReportMatchSpecs.cs tests/CritterCards.Specs/StandingsSpecs.cs tests/CritterCards.Specs/FridayNight.cs src/CritterCards/Tournaments/FinishTournament.cs src/CritterCards/Credit/StoreCredit.cs
$ echo $?
1
```

4. **State page.** The four lines the handoff gives, in its order; compared with `diff --strip-trailing-cr`: identical.

```text
$ git diff -U0 1af6ec2e5b79afe726581a8ea23359b388e71095...HEAD -- docs/state.md | grep '^[-+]|'
-| See store credit | `StoreCreditSpecs` | Handed off |
+| See store credit | `StoreCreditSpecs` | Green |
-| Finish a tournament | `FinishTournamentSpecs` | Handed off |
+| Finish a tournament | `FinishTournamentSpecs` | Green |
```

5. **Build.** Exit 0; the last lines say `0 Warning(s)` and `0 Error(s)`.

```text
$ dotnet build CritterCards.slnx
  Determining projects to restore...
  Restored C:\Code\CritterCards\src\CritterCards\CritterCards.csproj (in 121 ms).
  Restored C:\Code\CritterCards\tests\CritterCards.Specs\CritterCards.Specs.csproj (in 129 ms).
  CritterCards -> C:\Code\CritterCards\src\CritterCards\bin\Debug\net11.0\CritterCards.dll
  CritterCards.Specs -> C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:03.46
$ echo $?
0
```

6. **Specs.** Exit 0: `total: 195`, `failed: 0`, `succeeded: 195`, `skipped: 0`.

```text
$ dotnet test --solution CritterCards.slnx
Running tests from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64) passed [+195/x0/?0] (19s 362ms)

  In process file artifacts produced:
    - C:\Code\CritterCards\TestResults\CritterCards.Specs-windows-net11.0-report.html

Test run summary: Passed!
  total: 195
  failed: 0
  succeeded: 195
  skipped: 0
  duration: 19s 612ms
$ echo $?
0
```

7. **Every spec by name.** The 195 lines the handoff gives, compared with `diff --strip-trailing-cr`: identical. All pass; none is skipped or fails. The `dotnet test` run behind it exited 0 (deviation 1).

```text
$ dotnet test --solution CritterCards.slnx --output Detailed | grep -E '^(passed|skipped|failed) ' | sed 's/ (.*//' | sort
passed Adds_to_a_listing
passed Adds_to_a_listing
passed Adds_to_a_sealed_listing
passed Allows_a_free_tournament
passed Answers_404_for_a_tournament_never_scheduled
passed Answers_over_http
passed Answers_over_http
passed Answers_over_http
passed Answers_over_http
passed Answers_over_http
passed Answers_over_http
passed Answers_over_http
passed Answers_over_http
passed Answers_over_http
passed Answers_over_http
passed Answers_over_http
passed Answers_over_http
passed Answers_over_http
passed Answers_over_http_for_a_single
passed Answers_over_http_for_sealed_product
passed Awards_no_credit_for_a_buy_in_tournament
passed Awards_no_credit_for_a_free_tournament
passed Breaks_ties_by_opponents_game_win
passed Breaks_ties_by_opponents_match_win_then_game_win
passed Buys_a_stack_for_cash
passed Buys_a_stack_for_store_credit
passed Calls_off_a_tournament_short_of_its_minimum
passed Closes_registration_at_the_start
passed Closes_when_the_scheduled_close_arrives
passed Corrects_a_result_before_the_next_round
passed Counts_a_buy_in_once
passed Counts_a_bye_as_a_match_won_2_0
passed Counts_a_registration_saved_as_registration_closes
passed Counts_down_on_a_sale
passed Counts_down_on_a_sale
passed Counts_entry_fees
passed Counts_prizes
passed Counts_sealed_product_too
passed Counts_todays_sales_only
passed Counts_traded_in_copies
passed Does_nothing_after_a_tournament_did_not_fire
passed Does_nothing_the_second_time
passed Drops_a_listing_at_zero
passed Drops_a_player_between_rounds
passed Drops_a_sealed_listing_at_zero
passed Finds_a_customer_however_their_phone_is_written
passed Gives_the_bye_when_the_count_is_odd
passed Gives_the_last_seat_to_one_of_two_clerks
passed Keeps_a_dropped_player_in_the_standings
passed Keeps_a_listing_with_one_left
passed Keeps_a_sealed_listing_with_one_left
passed Leaves_a_dropped_player_out_of_later_rounds
passed Leaves_out_a_player_dropped_as_the_round_is_paired
passed Leaves_out_a_tournament_called_off
passed Leaves_out_a_tournament_once_registration_closes
passed Lists_each_listing_under_its_game
passed Lists_each_sealed_listing_under_its_game
passed Lists_each_tournament_open_for_registration
passed Lists_none_when_none_are_scheduled
passed Lists_them_by_start
passed Loses_the_race_for_the_customers_credit_with_a_409
passed Never_gives_one_player_a_second_bye
passed Never_pairs_two_players_a_second_time
passed Opens_a_listing
passed Opens_a_sealed_listing
passed Pairs_a_rematch_only_when_no_other_pairing_is_left
passed Pairs_later_rounds_by_match_points
passed Pairs_round_1_at_random
passed Pays_a_player_who_dropped
passed Pays_a_prize_on_top_of_a_sale_for_credit_made_as_it_finishes
passed Pays_equal_records_equally
passed Pays_on_a_result_reported_as_it_finishes
passed Pays_on_points_earned_once_drops_leave_fewer_than_two_players
passed Ranks_on_a_corrected_result
passed Ranks_players_by_match_points
passed Records_two_tables_reported_at_once
passed Refunds_nothing_for_a_buy_in
passed Refuses_a_buy_in_count_under_one
passed Refuses_a_buy_in_of_a_sealed_listing_never_stocked
passed Refuses_a_buy_in_of_another_game
passed Refuses_a_count_under_one
passed Refuses_a_count_under_one
passed Refuses_a_count_under_one
passed Refuses_a_count_under_one
passed Refuses_a_drop_before_round_1_is_paired
passed Refuses_a_drop_made_as_the_next_round_is_paired
passed Refuses_a_drop_while_a_round_is_paired_but_not_all_reported
passed Refuses_a_drop_with_no_phone
passed Refuses_a_game_the_shop_does_not_sell
passed Refuses_a_game_the_shop_does_not_sell
passed Refuses_a_game_the_shop_does_not_sell
passed Refuses_a_game_the_shop_does_not_sell
passed Refuses_a_game_the_shop_does_not_sell
passed Refuses_a_listing_never_stocked
passed Refuses_a_listing_never_stocked
passed Refuses_a_minimum_above_the_seats
passed Refuses_a_minimum_under_two
passed Refuses_a_negative_game_count
passed Refuses_a_player_already_dropped
passed Refuses_a_player_already_registered_however_their_phone_is_written
passed Refuses_a_player_not_registered
passed Refuses_a_price_of_zero_or_less
passed Refuses_a_price_of_zero_or_less
passed Refuses_a_price_of_zero_or_less
passed Refuses_a_price_of_zero_or_less
passed Refuses_a_price_that_is_not_its_listings
passed Refuses_a_price_that_is_not_its_listings
passed Refuses_a_registration_with_no_name
passed Refuses_a_registration_with_no_phone
passed Refuses_a_restock_at_another_price
passed Refuses_a_restock_at_another_price
passed Refuses_a_round_ahead_of_the_next
passed Refuses_a_round_already_paired
passed Refuses_a_round_not_paired
passed Refuses_a_round_past_the_last
passed Refuses_a_round_while_a_match_of_the_round_before_is_unreported
passed Refuses_a_round_while_registration_is_still_open
passed Refuses_a_round_with_fewer_than_two_players
passed Refuses_a_score_no_best_of_three_match_ends_on
passed Refuses_a_sealed_listing_never_stocked
passed Refuses_a_single_over_http_with_its_reason
passed Refuses_a_slip_of_2_2
passed Refuses_a_start_that_has_passed
passed Refuses_a_table_not_in_the_round
passed Refuses_a_table_whose_next_round_is_already_paired
passed Refuses_a_tournament_already_finished
passed Refuses_a_tournament_already_finished
passed Refuses_a_tournament_already_finished
passed Refuses_a_tournament_already_finished
passed Refuses_a_tournament_id_already_used
passed Refuses_a_tournament_never_scheduled
passed Refuses_a_tournament_never_scheduled
passed Refuses_a_tournament_never_scheduled
passed Refuses_a_tournament_never_scheduled
passed Refuses_a_tournament_never_scheduled
passed Refuses_a_tournament_still_open_for_registration
passed Refuses_a_tournament_that_did_not_fire
passed Refuses_a_tournament_with_no_name
passed Refuses_a_trade_in_with_no_customers_phone
passed Refuses_an_empty_stack
passed Refuses_an_empty_stack
passed Refuses_an_entry_fee_under_zero
passed Refuses_an_entry_that_is_neither_a_fee_nor_a_buy_in
passed Refuses_fewer_than_two_seats
passed Refuses_once_registration_has_closed
passed Refuses_over_http_with_its_reason
passed Refuses_over_http_with_its_reason
passed Refuses_over_http_with_its_reason
passed Refuses_over_http_with_its_reason
passed Refuses_over_http_with_its_reason
passed Refuses_over_http_with_its_reason
passed Refuses_over_http_with_its_reason
passed Refuses_over_http_with_its_reason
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
passed Refuses_to_finish_with_a_match_unreported
passed Refuses_to_finish_with_a_round_still_to_pair
passed Refuses_when_no_seats_are_left
passed Refuses_when_none_are_left
passed Refuses_when_none_are_left
passed Refuses_when_none_are_left
passed Refuses_when_the_credit_is_short
passed Refuses_when_too_few_of_the_buy_in_are_left
passed Registers_a_player
passed Reports_a_draw
passed Reports_a_win
passed Rounds_each_card_down_to_the_cent
passed Rounds_each_card_down_to_the_cent
passed Rounds_each_prize_down_to_the_cent
passed Schedules_a_tournament
passed Schedules_one_with_a_buy_in
passed Sells_a_single_for_store_credit
passed Sells_one_at_the_listings_price
passed Sells_one_at_the_listings_price
passed Sells_sealed_product_for_store_credit
passed Sells_the_buy_in
passed Shares_the_pool_by_match_points
passed Shows_a_customers_balance
passed Shows_a_listing_a_trade_in_opened
passed Shows_each_share_to_four_places
passed Shows_none_for_a_customer_with_none
passed Shows_none_sold_on_a_quiet_day
passed Shows_the_latest_rounds_tables
passed Shows_this_rounds_tables
passed Spends_prize_credit_like_any_other
passed Takes_off_fees_refunded
```

8. **NuGet check.** Exit 0, and the lines match the handoff's, compared with `diff --strip-trailing-cr`: identical. No version has moved since the freeze.

```text
$ dotnet run scripts/nuget-check.cs
Pins against NuGet (newest of every version NuGet holds, listed or not)
  CritterWatch 2.0.2: newest 2.0.2, newest stable 2.0.2; pin is newest
  Wolverine.CritterWatch 2.0.2: newest 2.0.2, newest stable 2.0.2; pin is newest
  WolverineFx 7.1.1: newest 7.1.1, newest stable 7.1.1; pin is newest
  WolverineFx.Bobcat 7.1.1: newest 7.1.1, newest stable 7.1.1; pin is newest
  WolverineFx.Bobcat.Http 7.1.1: newest 7.1.1, newest stable 7.1.1; pin is newest
  WolverineFx.Http.Marten 7.1.1: newest 7.1.1, newest stable 7.1.1; pin is newest
  WolverineFx.RuntimeCompilation 7.1.1: newest 7.1.1, newest stable 7.1.1; pin is newest
  Microsoft.Bcl.Cryptography 11.0.1: newest 11.0.1, newest stable 11.0.1; pin is newest
  Marten 10.1.0: newest 10.1.0, newest stable 10.1.0; pin is newest
  Bobcat 1.3.8: newest 1.3.8, newest stable 1.3.8; pin is newest
  Bobcat.Generators 1.3.8: newest 1.3.8, newest stable 1.3.8; pin is newest
  Bobcat.TUnit 1.3.8: newest 1.3.8, newest stable 1.3.8; pin is newest
  Alba 9.0.0: newest 9.0.0, newest stable 9.0.0; pin is newest
  TUnit 1.93.0: newest 1.93.0, newest stable 1.93.0; pin is newest
  Testcontainers.PostgreSql 4.17.0: newest 4.17.0, newest stable 4.17.0; pin is newest

Floors the pinned packages declare on each other
  CritterWatch 2.0.2 needs Marten >= 10.1.0: pinned 10.1.0, met
  CritterWatch 2.0.2 needs Wolverine.CritterWatch >= 2.0.2: pinned 2.0.2, met
  CritterWatch 2.0.2 needs WolverineFx >= 7.1.1: pinned 7.1.1, met
  CritterWatch 2.0.2 needs WolverineFx.Http.Marten >= 7.1.1: pinned 7.1.1, met
  Wolverine.CritterWatch 2.0.2 needs WolverineFx >= 7.1.1: pinned 7.1.1, met
  WolverineFx.Bobcat 7.1.1 needs Bobcat >= 1.3.5: pinned 1.3.8, met
  WolverineFx.Bobcat 7.1.1 needs WolverineFx >= 7.1.1: pinned 7.1.1, met
  WolverineFx.Bobcat.Http 7.1.1 needs Alba >= 9.0.0: pinned 9.0.0, met
  WolverineFx.Bobcat.Http 7.1.1 needs WolverineFx.Bobcat >= 7.1.1: pinned 7.1.1, met
  WolverineFx.RuntimeCompilation 7.1.1 needs WolverineFx >= 7.1.1: pinned 7.1.1, met
  Bobcat.TUnit 1.3.8 needs Bobcat >= 1.3.8: pinned 1.3.8, met

Every floor is met.
$ echo $?
0
```

9. **CI.** The CI workflow ran on the pull request at `3a36934`, the last commit pushed before this Summary was written: [run 49397504573](https://github.com/erikshafer/CritterCards/actions/runs/49397504573), check `build-and-specs`, success, 21:29:39 to 21:30:56 UTC. The run at the pull request's head, this report's commit, is the look-over's to name.

### Deviations

1. **Check 7's pipeline ran in two steps.** The handoff allows saving a check's output to a file outside the repo; check 7 is a pipeline, so it ran as `dotnet test --solution CritterCards.slnx --output Detailed` to a file (exit 0, captured straight after it), then `grep -E '^(passed|skipped|failed) ' | sed 's/ (.*//' | sort` over that file. The lines it printed are the 195 the handoff gives. Box 5, passes 1 and 2 ran it the same way.

### Spent against projected

- **Wall-clock:** 3 minutes 17 seconds of work to the pull request, 21:26:15 to 21:29:32 UTC, under the projected 4 to 6, and about 6 minutes in all with CI and this report, 21:26:15 to about 21:32 UTC, under the projected 10 to 13. Placing, the state page and the hashes took about 2 seconds; checks 1 to 8 about 41 seconds (two spec runs of about 20 seconds each); the code previews, `codegen test` and four skills about a minute; the CI run about a minute and a half, during which this report was written.
- **Compute:** as projected: Erik's PC, Docker Desktop running PostgreSQL and the reaper for two spec runs, one build with TUnit 1.93.0 restored from the local cache, two state-page runs, one NuGet check, two code previews and `codegen test`; GitHub Actions ran at `3a36934`, with one more at this report's commit.
- **Erik's attention:** as projected: no question; one look-over verdict and one yes naming pull request 50 are still to come.
- **Context and tokens:** moderate to high, as projected. The handoff's prose was read once and the appendices placed by command; the four skills were the largest part.
- **The record:** twelve paths on one branch, as projected; four commits (`d74558c` plan, `3a36934` files and state page, `c61266f` this report, then one that corrected its wall-clock and record lines, which first said about 7 minutes and three commits), counted from `git log --oneline BASE..HEAD` once this report's commit is made; one pull request.
- **Scope:** as projected: exactly the handoff's twelve paths.
- **Account usage:** as projected: one thread's run, and about a minute and a half of GitHub Actions time per push.
