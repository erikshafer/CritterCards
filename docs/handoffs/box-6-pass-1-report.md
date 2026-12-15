# Box 6 · pass 1 — report

## Plan

1. Commit this file with only `## Plan` and `## Projected spend`, on the handoff's branch, `box-6/pass-1-four-gaps`, cut at `ab113d37579e8f8216a334e852f4e07a0d23ac55` (BASE), the commit on `main` that adds the handoff.
2. Check Docker, and check that none of the ten files moved on `main` between `7370e4b` and BASE. A moved file is a stop.
3. Place the ten files, one per appendix (A to J), each with the handoff's `awk` command, and compare their hashes. A mismatch is a stop.
4. Commit the ten files, staging by path.
5. Run checks 1 to 7 as the handoff gives them.
6. Run the three JasperFx AI skills the Constraints name, over the files they name, as a review. Log each run; change no file.
7. Push the branch and open a pull request to `main` with a placeholder body, so CI runs on it (check 8).
8. Finish this report, and set the pull request's body to its Summary. Do not merge.

## Projected spend

- **Wall-clock:** about 4 to 6 minutes of work to the pull request, and about 8 to 10 in all. Box 5, pass 3 placed ten files in 3 minutes 17 seconds to its pull request, and took about 6 minutes in all; this pass places ten too, with one skill review fewer.
- **Compute:** Erik's PC, with Docker Desktop running PostgreSQL for two spec runs; one build and one NuGet check; one GitHub Actions run for each push to the pull request.
- **Erik's attention:** one look-over verdict and one yes naming the pull request. No question is expected.
- **Context and tokens:** moderate. This thread wrote the handoff, so it is already in context; the appendices are placed by command, and the three skills are loaded again for the review.
- **The record:** eleven paths on one branch, three commits and one pull request.
- **Scope:** exactly the handoff's eleven paths.
- **Account usage:** one thread's run on the Claude plan, and a few minutes of GitHub Actions time.

## Task

- **Report opening.** Committed this file with only `## Plan` and `## Projected spend` (commit `4a5aa39`), on the handoff's branch, `box-6/pass-1-four-gaps`, cut at BASE, `ab113d37579e8f8216a334e852f4e07a0d23ac55`, the commit on `main` that adds the handoff. The work began at 21:48:51 UTC.
- **Docker.** `docker info --format '{{.ServerVersion}}'` printed `29.10.1` and exited 0. Docker Desktop was already running; nothing was asked of Erik.
- **Files unmoved.** The handoff's `git diff --name-only 7370e4b BASE -- …` over its ten files printed nothing.
- **Files placed.** At 21:49:11 UTC placed the ten files with the handoff's `awk` command, one per appendix, A to J, typed once inside a shell function as the handoff allows. No script file was written, and no `dotnet new`, `dotnet add` or `dotnet sln` command was run. `sha256sum -c` against the handoff's ten hashes then said `OK` for each. They were staged by path and committed together (commit `d4c4411`): 136 insertions and 32 deletions.
- **Checks 1 to 7** were run after that commit, done by 21:49:52 UTC, with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` exported. All seven came out as the handoff gives them. `git status --short` was empty afterwards.
- **Skills.** From 21:50:00 UTC read the code Wolverine generates for `FinishTournament` as a message and for `POST /tournaments/finish`, and ran `codegen test`, with a placeholder connection string and the previews outside the repo, as the handoff allows. Then ran the three skills the Constraints name. They changed no file. The log is under Constraints; what they found is under Context.
- **Pull request.** The branch was pushed at 21:50:53 UTC and [pull request 57](https://github.com/erikshafer/CritterCards/pull/57) opened to `main` at 21:50:55 UTC with a placeholder body, so CI ran on it (check 8). Erik is assigned. This report was then finished and committed, and the pull request's body set to its Summary. Nothing was merged.

- **One more pin, at Erik's word.** After the report was first finished, Erik asked in the thread for "the latest minor versions of the JasperFX packages we use" in this pull request. Every pin was already the newest. One package the shop's code uses was not pinned and lagged: `Marten.AspNetCore`, which came in through WolverineFx.Http.Marten at 10.1.0. It is now pinned and referenced at 10.3.0 (commit `74babbf`, deviation 3).

## Role

- Every word placed came from the appendices, by command. Nothing was reworded, reordered or added, and, up to `d4c4411`, nothing outside the handoff's eleven paths was touched (check 1). What came after is deviation 3.
- No placed line looked wrong against the rulings and the handoff's Context.

## Context

- The context held. The SDK was 11.0.101 and Docker 29.10.1, as at the freeze. None of the ten files had moved on `main`. 200 specs pass, none skipped, in both runs. The NuGet check matches the freeze line for line, so no version has moved since.
- **What the skills found.** Nothing that calls for a change.
  - *Retry policies.* The two policies match exceptions that do not derive from each other, so neither hides the other, and the handlers set no policy of their own that would come first. The new one's waits are within the skill's rule of thumb of a few hundred milliseconds. The lock timeout's, up to 10 seconds, are longer than it, as ruled in box 5, pass 1.
  - *Concurrency.* The skill says two failures in one save can arrive as an `AggregateException`, which this policy would not match. That could matter to a finish beaten to two players' first credits at once, which no spec and no check before the freeze covered. I measured it in a scratch clone outside the repo, on these exact files, with one throwaway spec (deviation 2): two clerks each started a first credit as the finish ran, the finish succeeded, and Casey's balance ended at $18.53. Such a finish meets one collision at a time and is tried again, up to the policy's three retries. No spec in the repo claims this.
  - *Concurrency.* The skill calls this collision one that a retry repeats. That holds for an id used twice and not here, as the handoff says. Its text describes Marten 9, where the exception was Marten's own type; on the pins it is JasperFx's, as the policy names it.
  - *Over HTTP.* The generated endpoint catches the collision itself and answers 409, so no policy runs there, as the handoff and the cut list say.
  - *Specs.* Each of the five arranges with events, acts once and awaits every step that returns a task. The refusals, sent as messages, use `ThenCommandRefused` and `ThenNoEvents`. The skill describes Bobcat 1.0, older than the pins.

## Constraints

- **Touched** only what the handoff names, but for the package reference Erik asked for (deviation 3), in `Directory.Packages.props` and `src/CritterCards/CritterCards.csproj`. No change to `global.json`, the CI workflow, any other project file, a skill file, a `.claude/` folder or any doc the handoff lists as untouched.
- **The JasperFx AI skills** stayed on Erik's PC: none was copied, uploaded or committed.
- **This handoff** was not edited, nothing was merged, and the commit messages and the pull request body carry no AI attribution.
- **Deviations.** Three, numbered under Summary.
- **Stop clause.** No stop arose.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 2026-12-15 21:50:06 (about) | `wolverine-messaging-resiliency-policies` | `Program.cs` | Nothing | Two policies on unrelated exceptions; the filter and the waits as the skill advises; a retry with a cooldown runs for a message invoked in process. |
| 2026-12-15 21:50:06 (about) | `critterstack-troubleshooting-concurrency` | The retry policy, `AnotherClerk.Starts` and the two new race specs | Nothing | Two failures in one save can arrive as an `AggregateException`. Measured for a finish beaten to two first credits: it does not happen, and the finish is tried again and succeeds. |
| 2026-12-15 21:50:06 (about) | `critterstack-sdd-bobcat-authoring` | `FinishTournamentSpecs.cs`, `ReportMatchSpecs.cs` and `TradeInForCreditSpecs.cs` | Nothing | Arranged with events, one act each, every task awaited, refusals claimed as the message form needs. |

## Summary

### Verified

BASE is `ab113d37579e8f8216a334e852f4e07a0d23ac55`. Checks 1 to 7 are shown as run on the handoff's own files, at `d4c4411`. Deviation 3 says what one later commit changes in them.

1. **Changed paths.** Exactly the 11 paths the handoff lists.

```text
$ git diff --name-only ab113d37579e8f8216a334e852f4e07a0d23ac55...HEAD
Directory.Packages.props
README.md
docs/handoffs/box-6-pass-1-report.md
docs/state.md
src/CritterCards/Program.cs
src/CritterCards/TradeIns/TradeInForCredit.cs
tests/CritterCards.Specs/AnotherClerk.cs
tests/CritterCards.Specs/FinishTournamentSpecs.cs
tests/CritterCards.Specs/ReportMatchSpecs.cs
tests/CritterCards.Specs/ShopSpec.cs
tests/CritterCards.Specs/TradeInForCreditSpecs.cs
```

2. **Hashes.** All ten match the handoff; the output compared with `diff --strip-trailing-cr` against its ten lines is identical.

```text
$ sha256sum -t Directory.Packages.props src/CritterCards/Program.cs src/CritterCards/TradeIns/TradeInForCredit.cs tests/CritterCards.Specs/AnotherClerk.cs tests/CritterCards.Specs/ShopSpec.cs tests/CritterCards.Specs/FinishTournamentSpecs.cs tests/CritterCards.Specs/ReportMatchSpecs.cs tests/CritterCards.Specs/TradeInForCreditSpecs.cs README.md docs/state.md
614b72e241fb8cc10f3aee49d1dcf9d0d333b2e36527671db9a815434d15f9f1  Directory.Packages.props
e8f5ae4cb167bdf982a71a76f3d9f5971ee5b66e0bdd67246c3f74563b72556a  src/CritterCards/Program.cs
db32a2dfa682eee7d8df0b66398b5a9bf8a54caff0fcc54381c440d8d8b6c020  src/CritterCards/TradeIns/TradeInForCredit.cs
13e3d8cb2716d93552f04ed2596a56ca38e69e4030f79171476f1df0302567b4  tests/CritterCards.Specs/AnotherClerk.cs
77f18efef835f347eb301a77f48bf5315d7e84d03cf93ae1bcfae990d52a307e  tests/CritterCards.Specs/ShopSpec.cs
7252c28c992dea93001eb17afdab69776754b6f3d80f206cca1d8bee3390cba6  tests/CritterCards.Specs/FinishTournamentSpecs.cs
725514dbf02da73f6691363cbcd7dcb95ee1279b602cc8b014e296cceb5b4047  tests/CritterCards.Specs/ReportMatchSpecs.cs
e8eaaad8dc15d98276ffd333424ee973b24864fe62a7ae84849b346eab06b28c  tests/CritterCards.Specs/TradeInForCreditSpecs.cs
40b87b9d2e9e31977ea64b2899a95ee8847375613d9d29a835d1ff072a177a9d  README.md
93fbd4c0859f732ee634456218991976392a0296152e5d02b20d2a48edaeff0c  docs/state.md
```

3. **README counts.** The command printed nothing: every slice's count is its spec class's.

```text
$ grep -oE '\(tests/CritterCards\.Specs/[A-Za-z]+Specs\.cs\) \| [0-9]+ \|' README.md | tr -d '()|' | while read -r file count; do [ "$(grep -c '^    \[Test\]' "$file")" = "$count" ] || echo "$file: README says $count"; done
```

4. **Build.** Exit 0, with `0 Warning(s)` and `0 Error(s)`.

```text
$ dotnet build CritterCards.slnx
  Determining projects to restore...
  Restored C:\Code\CritterCards\src\CritterCards\CritterCards.csproj (in 160 ms).
  Restored C:\Code\CritterCards\tests\CritterCards.Specs\CritterCards.Specs.csproj (in 161 ms).
  CritterCards -> C:\Code\CritterCards\src\CritterCards\bin\Debug\net11.0\CritterCards.dll
  CritterCards.Specs -> C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:03.23
$ echo $?
0
```

5. **Specs.** Exit 0: `total: 200`, `failed: 0`, `succeeded: 200`, `skipped: 0`.

```text
$ dotnet test --solution CritterCards.slnx
Running tests from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64) passed [+200/x0/?0] (19s 405ms)

  In process file artifacts produced:
    - C:\Code\CritterCards\TestResults\CritterCards.Specs-windows-net11.0-report.html

Test run summary: Passed!
  total: 200
  failed: 0
  succeeded: 200
  skipped: 0
  duration: 19s 602ms
$ echo $?
0
```

6. **Every spec by name.** The 200 lines the handoff gives, compared with `diff --strip-trailing-cr`: identical. The `dotnet test` run behind it exited 0 (deviation 1).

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
passed Issues_credit_on_top_of_a_first_prize_awarded_as_it_is_made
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
passed Pays_a_prize_on_top_of_a_first_store_credit_issued_as_it_finishes
passed Pays_a_prize_on_top_of_a_sale_for_credit_made_as_it_finishes
passed Pays_equal_records_equally
passed Pays_on_a_result_reported_as_it_finishes
passed Pays_on_points_earned_once_drops_leave_fewer_than_two_players
passed Pays_the_last_ranked_player_on_the_points_they_earned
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
passed Refuses_a_negative_game_count_for_the_first_player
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
passed Refuses_to_finish_with_two_players_still_in_and_a_round_to_pair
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

7. **NuGet check.** Exit 0, and the lines match the handoff's, compared with `diff --strip-trailing-cr`: identical.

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
  Marten 10.3.0: newest 10.3.0, newest stable 10.3.0; pin is newest
  Bobcat 1.4.0: newest 1.4.0, newest stable 1.4.0; pin is newest
  Bobcat.Generators 1.4.0: newest 1.4.0, newest stable 1.4.0; pin is newest
  Bobcat.TUnit 1.4.0: newest 1.4.0, newest stable 1.4.0; pin is newest
  Alba 9.0.0: newest 9.0.0, newest stable 9.0.0; pin is newest
  TUnit 1.94.1: newest 1.94.1, newest stable 1.94.1; pin is newest
  Testcontainers.PostgreSql 4.17.0: newest 4.17.0, newest stable 4.17.0; pin is newest

Floors the pinned packages declare on each other
  CritterWatch 2.0.2 needs Marten >= 10.1.0: pinned 10.3.0, met
  CritterWatch 2.0.2 needs Wolverine.CritterWatch >= 2.0.2: pinned 2.0.2, met
  CritterWatch 2.0.2 needs WolverineFx >= 7.1.1: pinned 7.1.1, met
  CritterWatch 2.0.2 needs WolverineFx.Http.Marten >= 7.1.1: pinned 7.1.1, met
  Wolverine.CritterWatch 2.0.2 needs WolverineFx >= 7.1.1: pinned 7.1.1, met
  WolverineFx.Bobcat 7.1.1 needs Bobcat >= 1.3.5: pinned 1.4.0, met
  WolverineFx.Bobcat 7.1.1 needs WolverineFx >= 7.1.1: pinned 7.1.1, met
  WolverineFx.Bobcat.Http 7.1.1 needs Alba >= 9.0.0: pinned 9.0.0, met
  WolverineFx.Bobcat.Http 7.1.1 needs WolverineFx.Bobcat >= 7.1.1: pinned 7.1.1, met
  WolverineFx.RuntimeCompilation 7.1.1 needs WolverineFx >= 7.1.1: pinned 7.1.1, met
  Bobcat.TUnit 1.4.0 needs Bobcat >= 1.4.0: pinned 1.4.0, met

Every floor is met.
$ echo $?
0
```

8. **CI.** The CI workflow ran on the pull request at `d4c4411`, the last commit pushed before this Summary was first written: [run 49656244542](https://github.com/erikshafer/CritterCards/actions/runs/49656244542), check `build-and-specs`, success, 21:51:02 to 21:51:50 UTC. It ran again at `74babbf`, the pin Erik asked for: [run 49657539758](https://github.com/erikshafer/CritterCards/actions/runs/49657539758), success, 21:57:45 to 21:58:45 UTC. The run at the pull request's head, this report's last commit, is the look-over's to name.

### Deviations

1. **Check 6's pipeline ran in two steps.** `dotnet test --solution CritterCards.slnx --output Detailed` went to a file outside the repo (exit 0, captured straight after it), then the rest of the pipeline ran over that file. The passes of box 5 ran it the same way.
2. **One throwaway spec ran outside the repo.** It went into the scratch clone left from drafting, whose `Program.cs`, `AnotherClerk.cs` and `FinishTournamentSpecs.cs` were first compared with the placed files and are identical, to measure what the concurrency skill raised (Context). It passed and was removed. Nothing of it is on this branch.

3. **Marten.AspNetCore is pinned, which the handoff does not name.** Erik asked for it in the thread, after the report was first finished: "I want to use the latest minor versions of the JasperFX packages we use." Commit `74babbf` adds one line to `Directory.Packages.props` and one to `src/CritterCards/CritterCards.csproj`. Three views already use the package's types, so it was in use before, at the 10.1.0 that WolverineFx.Http.Marten asks for. At `74babbf`:
   - check 1 prints a twelfth path, `src/CritterCards/CritterCards.csproj`;
   - check 2's hash for `Directory.Packages.props` is no longer the handoff's; the other nine are;
   - checks 3, 4 and 6 come out as before, and a Release build also has no warnings;
   - check 5 exits 0 with the summary below;
   - check 7 exits 0 and prints the handoff's lines and the three below.

```text
Test run summary: Passed!
  total: 200
  failed: 0
  succeeded: 200
  skipped: 0
  duration: 18s 790ms
```

```text
  Marten.AspNetCore 10.3.0: newest 10.3.0, newest stable 10.3.0; pin is newest
  WolverineFx.Http.Marten 7.1.1 needs Marten.AspNetCore >= 10.1.0: pinned 10.3.0, met
  Marten.AspNetCore 10.3.0 needs Marten >= 10.3.0: pinned 10.3.0, met
```

   One more JasperFx package resolves below its newest and is left unpinned: `JasperFx.SourceGenerator`, 3.24.2 against 3.27.0, a build-time generator that WolverineFx brings in and the shop's code never names. Built in the scratch clone with 3.27.0, the shop's generated code was identical.

### Spent against projected

- **Wall-clock:** 2 minutes 4 seconds of work to the pull request, 21:48:51 to 21:50:55 UTC, under the projected 4 to 6, and about 4 minutes in all with CI and this report, under the projected 8 to 10. Placing and checks 1 to 7 took 41 seconds; the code previews, `codegen test`, the three skills and the throwaway spec took most of the rest. The pin Erik asked for came after, from 21:55:38 UTC, and took a few minutes more.
- **Compute:** Erik's PC, with Docker Desktop running PostgreSQL for two full spec runs, as projected, and for one throwaway spec, which was not projected; one build, one NuGet check, two code previews and `codegen test`. GitHub Actions ran at `d4c4411`, with one more run at this report's commit.
- **Erik's attention:** as projected, no question in this pass, and one message, asking for the pin; one look-over verdict and one yes naming pull request 57 are still to come.
- **Context and tokens:** moderate, as projected. The three skills were the largest part.
- **The record:** twelve paths on one branch, against eleven projected, and five commits, against three: `4a5aa39` plan, `d4c4411` files, `edb6c48` report, `74babbf` the pin Erik asked for, then this report's update. One pull request.
- **Scope:** the handoff's eleven paths, as projected, and one project file for the pin Erik asked for.
- **Account usage:** as projected: one thread's run, and a few minutes of GitHub Actions time.
