# Box 6 · pass 1 — the four gaps box 5 left, closed

*Drafted 2026-12-15 (US Central and UTC) on Erik's PC, after the README's new order (pull request 55), with one question put to Erik in the thread. Frozen when it merges to `main` on Erik's yes. Not edited after that; a revised handoff is a new file. Branch: `box-6/pass-1-four-gaps`. Base: `main` at the commit that adds this file. What `AGENTS.md` and `docs/rulings.md` say stands; this handoff names only how its pass differs.*

## Task

Close the four gaps box 5 left open. Three are specs over code that is already right; the fourth is a retry policy the host lacks, with a spec for each command it covers.
- Finish a tournament gets a spec with exactly two players still in and a round left to pair, so a guard of `> 2` in place of `>= 2` fails.
- Report a match gets a spec with a negative game count for the match's first player.
- Finish a tournament gets a paying spec whose last-ranked player has match points, so leaving that player out of the prize maths fails.
- The shop's host tries a message again when it collides with another command starting the same customer's store credit. Finish a tournament and trade in for store credit, the two commands that start one, get a spec each.
- Marten moves to 10.3.0, the three Bobcat packages to 1.4.0 and TUnit to 1.94.1, the newest on NuGet.
- `README.md` and `docs/state.md` are brought in line.

When the pass is done, 200 specs pass, none skipped: the 195 that passed before and five new ones. Every slice stays Green.

This pass is mechanical. Every file it writes is given below, word for word, and every check below was run on these exact files before the freeze.

**First:** commit `docs/handoffs/box-6-pass-1-report.md` holding only `## Plan` and `## Projected spend` (the seven currencies that the glossary's "Spend" names). Box 5, pass 3 placed ten files in 3 minutes 17 seconds to its pull request, and about 6 minutes in all; this pass places ten too, with one skill review fewer, so project the wall-clock from that.

**Then check Docker.** This pass runs in a Remote Control session on Erik's PC, in `C:\Code\CritterCards`. Every command in this handoff runs there in Git Bash, at the repo root. The specs need a running Docker engine, because Testcontainers starts PostgreSQL in it. Run:

```sh
docker info --format '{{.ServerVersion}}'
```

It prints a version number. If it prints an error, ask Erik in the thread to start Docker Desktop, and go on once it runs. That is not a stop. Do not install or reconfigure Docker.

**Then check that the files have not moved.** Every appendix replaces a whole file, so a change made to one of them on `main` after this handoff was drafted would be lost. Run this, with `BASE` the hash of the base commit. It must print nothing. If it prints a path, stop.

```sh
git diff --name-only 7370e4b BASE -- Directory.Packages.props src/CritterCards/Program.cs src/CritterCards/TradeIns/TradeInForCredit.cs tests/CritterCards.Specs/AnotherClerk.cs tests/CritterCards.Specs/ShopSpec.cs tests/CritterCards.Specs/FinishTournamentSpecs.cs tests/CritterCards.Specs/ReportMatchSpecs.cs tests/CritterCards.Specs/TradeInForCreditSpecs.cs README.md docs/state.md
```

**Then place the files.** Each appendix holds one file's full text, between a line of four backticks with a language tag and the next line of four backticks. Run the command below at the repo root, as a shell command at the prompt, once for each appendix, with `X` the appendix letter and `FILE` the file's path. Every appendix replaces a file already there. Run no `dotnet new`, `dotnet add` or `dotnet sln` command, and write no script file.

```sh
awk -v h="## Appendix X " 'index($0,h)==1{f=1;next} f&&/^````/{if(o)exit;o=1;next} f&&o{print}' docs/handoffs/box-6-pass-1.md > FILE
```

| Appendix | File | Change |
|---|---|---|
| A | `Directory.Packages.props` | Marten at 10.3.0, the three Bobcat packages at 1.4.0, TUnit at 1.94.1 |
| B | `src/CritterCards/Program.cs` | The retry policy for a stream collision on store credit |
| C | `src/CritterCards/TradeIns/TradeInForCredit.cs` | Its summary says what a trade-in beaten to a first credit does |
| D | `tests/CritterCards.Specs/AnotherClerk.cs` | `Starts`, for a stream not yet there, beside `Records` |
| E | `tests/CritterCards.Specs/ShopSpec.cs` | Its summary names Bobcat.TUnit 1.4.0 |
| F | `tests/CritterCards.Specs/FinishTournamentSpecs.cs` | Three new specs |
| G | `tests/CritterCards.Specs/ReportMatchSpecs.cs` | One new spec |
| H | `tests/CritterCards.Specs/TradeInForCreditSpecs.cs` | One new spec |
| I | `README.md` | 200 specs, three slices' counts, the closed gaps and the second retry policy |
| J | `docs/state.md` | The four gaps off the open items, and good state 2 met |

Commit the ten files, in one or more commits, staging by path.

**Then run the skills.** Once the files are placed and checks 1 to 7 have come out as below, run each of the three JasperFx AI skills that Constraints names over the files it names there, as a review. Log each run in the report, and report what each finds under Context. A finding changes no file.

**Done when.** Checks that are commands go into the report's Verified, each as the command and its full output, as the charter's Oracle requires. The rest are for the look-over to judge.
- Run every `dotnet` command with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set, so its output holds no first-run banner.
- Where a check names an exit code, show it as `$ echo $?` and its output, run in the same shell straight after the command.
- `BASE` is the hash of the base commit: the commit on `main` that adds this handoff. Use the hash itself, never a local `main`, which may be behind, and name it in the report.
- Where a check gives the lines a command must print, compare them with `diff --strip-trailing-cr`, so Windows line endings are not a difference.
- Checks 1 to 7 are commands, run at the repo root after the files are committed. Checks 8 to 10 are for the look-over.

1. `git diff --name-only BASE...HEAD` prints exactly these 11 paths, and nothing else: `Directory.Packages.props`, `README.md`, `docs/handoffs/box-6-pass-1-report.md`, `docs/state.md`, `src/CritterCards/Program.cs`, `src/CritterCards/TradeIns/TradeInForCredit.cs`, `tests/CritterCards.Specs/AnotherClerk.cs`, `tests/CritterCards.Specs/FinishTournamentSpecs.cs`, `tests/CritterCards.Specs/ReportMatchSpecs.cs`, `tests/CritterCards.Specs/ShopSpec.cs`, `tests/CritterCards.Specs/TradeInForCreditSpecs.cs`.
2. The command below prints exactly the hashes below it. `-t` makes Git Bash print two spaces before each path, as Linux does. A mismatch means a file is not its appendix. It is a stop, not a fix by hand.

```sh
sha256sum -t Directory.Packages.props src/CritterCards/Program.cs src/CritterCards/TradeIns/TradeInForCredit.cs tests/CritterCards.Specs/AnotherClerk.cs tests/CritterCards.Specs/ShopSpec.cs tests/CritterCards.Specs/FinishTournamentSpecs.cs tests/CritterCards.Specs/ReportMatchSpecs.cs tests/CritterCards.Specs/TradeInForCreditSpecs.cs README.md docs/state.md
```

```text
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

3. The command below prints nothing: every slice's count of specs in `README.md` is the count of `[Test]` methods in its spec class.

```sh
grep -oE '\(tests/CritterCards\.Specs/[A-Za-z]+Specs\.cs\) \| [0-9]+ \|' README.md | tr -d '()|' | while read -r file count; do [ "$(grep -c '^    \[Test\]' "$file")" = "$count" ] || echo "$file: README says $count"; done
```

4. `dotnet build CritterCards.slnx` exits 0, and its last lines say `0 Warning(s)` and `0 Error(s)`.
5. `dotnet test --solution CritterCards.slnx` exits 0, and its summary says `total: 200`, `failed: 0`, `succeeded: 200` and `skipped: 0`.
6. `dotnet test --solution CritterCards.slnx --output Detailed | grep -E '^(passed|skipped|failed) ' | sed 's/ (.*//' | sort` prints the 200 lines below: all pass, and none is skipped or fails. A name shows more than once where specs of different slices share it. Against the list pull request 50 left, five are new, and no spec is renamed or removed: `Refuses_to_finish_with_two_players_still_in_and_a_round_to_pair`, `Pays_the_last_ranked_player_on_the_points_they_earned` and `Pays_a_prize_on_top_of_a_first_store_credit_issued_as_it_finishes` for finish a tournament; `Refuses_a_negative_game_count_for_the_first_player` for report a match; and `Issues_credit_on_top_of_a_first_prize_awarded_as_it_is_made` for trade in for store credit.

```text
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

7. `dotnet run scripts/nuget-check.cs` exits 0 and prints the lines below. A line that differs only in a version NuGet gained since the freeze, stable or prerelease, is a finding when the check exits 0 and every floor is met. Name it under Context in the report, not as a numbered deviation. It is not a stop.

```text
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
```

8. The CI workflow ran on the pull request, and its check passed. The report names the run at the last commit pushed before its Summary was written, since a report cannot name the run that its own commit starts. The look-over names the run at the pull request's head.
9. The report is complete. After `## Projected spend` come this handoff's four headings (Task, Role, Context, Constraints), with what was done under each, and the skills log under Constraints. Then comes `## Summary`, with exactly `### Verified`, `### Deviations` and `### Spent against projected`. Verified holds every check that is a command, each as its command and output. Formatting this handoff does not specify (blank lines, commit messages, the pull request's title) is not a deviation.
10. A pull request is open from the branch to `main`. Its body is the report's Summary.

## Role

You are placing code and records for an owner who ruled every choice in them, and whose yes on this handoff's pull request froze this code. Every word is given. Place it, check it, review it with the named skills, and report anything that did not go as written. Do not reword, reorder or improve anything in the appendices, and do not write behaviour beyond them. A skill's finding is reported, not acted on. If a line looks wrong, place it as written and say so in a numbered deviation.

## Context

**Why this pass.** It is box 6's good state 2: the four gaps box 5 left, closed in one pass on Erik's PC, with every spec green. Box 5's close put them in the next box's first handoff, which is this one.

**Decided before this pass.** All of these are in `docs/rulings.md` at the commit that adds this handoff.
- Box 5's close, which names the four gaps; v2's exit and box 6's plan, which put them in this pass.
- Box 5, pass 1's ruling on the retry for a lock timeout, set once in the shop's host; pass 3's on the finish, its lock order and its prizes; and box 4, pass 4's on trade in for store credit, which fetches the customer's credit without a lock and answers 409 over HTTP when it is beaten to it.
- The README ruling of pull request 55: a pull request that changes a slice's count of specs brings the README in line.
- The rulings this handoff proposes, which its freeze rules: the retry policy, the five specs, the pins and the README.

The pull request that adds this handoff also wrote those rulings, the glossary's entry for a stream collision, the changes to its entries for a race spec, a retry policy and a false green, and the cut list's row on a finish over HTTP.

**The retry policy, and what the gap got wrong.** Box 5's close names the exception as a `ConcurrencyException`. Measured while drafting, it is not. A player with no store credit has no stream, so there is nothing to lock; the finish and the trade-in each start the stream, and the second fails at its save with `JasperFx.Events.ExistingStreamIdCollisionException`, which derives from `Exception` alone. A policy on `ConcurrencyException` was tried, and both new race specs still failed. So the policy names the collision. It was the same on Marten 10.1.0, where the suite passes with these files too.
- The exception carries the type of the stream's aggregate, and the policy tries again only when that is `StoreCredit`. That covers both commands that start one, whichever loses: the finish and the trade-in for store credit. Every command decides afresh on a retry, since none carries a version.
- The waits are 50, 100 and 250 milliseconds. The loser's save already waits for the winner's commit, so the stream is there when it is tried again, and a long wait buys nothing. The waits are longer for a lock timeout because there the lock may still be held.
- Erik picked this scope in the thread, option 1 of three: "Okay, let's lock in 1." The other two were not taken. Trying every collision again would also repeat a trade-in for cash whose id is used twice, which collides every time. Trying the whole `ConcurrencyException` family again as well would change what a trade-in beaten to a listing does as a message, which no gap names.
- `WhenInvoked` runs the policy, since Wolverine applies a retry with a cooldown to a message invoked in process.
- Over HTTP no retry policy runs. Measured while drafting: a finish over HTTP that meets the collision answers 409, with the event store's message as its detail, and records nothing; posted again, it finishes and pays on top. The cut list holds it.

**How the race is made.** `AnotherClerk.Records` holds a stream with an exclusive fetch, which a stream not yet there does not allow. `AnotherClerk.Starts` opens a transaction, fetches the stream for writing as a trade-in does, writes its first events and leaves the transaction uncommitted. The spec's act sees no stream, decides, and waits at its save on the uncommitted row; only then is the other clerk's transaction committed. So the act is sure to lose, with no sleep. `Records` is used as before.

**The specs.** Each keeps to its class's form, and no spec is renamed or removed.
- "Refuses to finish with two players still in and a round to pair": four players, round 1 reported, Sam and Jordan dropped, round 2 not paired.
- "Pays the last-ranked player on the points they earned": four players over two rounds end on 6, 3, 1 and 1 match points, 11 in all, so the $40.00 pool pays $21.81, $10.90, $3.63 and $3.63, and whoever ranks last is paid.
- "Pays a prize on top of a first store credit issued as it finishes": Casey's first credit, $5.20, is started by a trade-in as the finish runs; the stored balance ends at $18.53.
- "Issues credit on top of a first prize awarded as it is made": the same race with the trade-in losing; $13.33 and $5.20, $18.53.
- "Refuses a negative game count for the first player": a slip of −1 and 2.

**How the pins move.** Marten moves from 10.1.0 to 10.3.0, Bobcat, Bobcat.Generators and Bobcat.TUnit from 1.3.8 to 1.4.0, and TUnit from 1.93.0 to 1.94.1, the newest on NuGet, checked on 2026-12-15 UTC. Every other pin is already the newest, as are the SDK in `global.json`, 11.0.101, and `postgres:19.0`.
- Marten 10.2.0 turns its async daemon's late event probe off by default and purges the daemon's records of skipped ranges after seven days. Neither changes a spec; the shop sets neither.
- Neither Bobcat fix ships in 1.4.0. Measured with the Bobcat repro repo: Bobcat.TUnit 1.4.0 still reports a spec with a wrong step as passing, and `ThenReadModel` on WolverineFx.Bobcat 7.1.1 still waits on every async shard. So `ShopSpec` keeps `FailOnAWrongStep`, and no spec reads an inline view with `ThenReadModel`.

**Not in this pass.**
- No slice changes stage, and the ledger on the state page is not touched; the coordinator adds the sessions as Erik counts them.
- No change to `FinishTournament.cs`, `ReportMatch.cs` or `Swiss.cs`: their code is right.
- The canvas and `docs/event-model/` are not touched. The retrospective's thread brings them in line with the five specs.
- Closing box 6, and tagging `v2.0.0`, come after this pass. The README goes on naming `v2.0.0-rc.1` as the latest release until then.

**Checked before the freeze**, on 2026-12-15 UTC on Erik's PC, on SDK 11.0.101 with Docker 29.10.1, in a scratch clone of `main` at `7370e4b`. These exact files gave every output above. The full suite then ran 20 more times in a row, 200 of 200 each time; no spec failed on a repeat run. Each of these changes, made one at a time and then undone, failed the specs named:
- the finish's guard at `> 2`: `Refuses_to_finish_with_two_players_still_in_and_a_round_to_pair`;
- the first player's game count not checked against 0: `Refuses_a_negative_game_count_for_the_first_player`;
- the last-ranked player left out of the prize maths, and counted in it but not paid: each, `Pays_the_last_ranked_player_on_the_points_they_earned`;
- no retry policy, and the policy on `ConcurrencyException` instead: each, `Pays_a_prize_on_top_of_a_first_store_credit_issued_as_it_finishes` and `Issues_credit_on_top_of_a_first_prize_awarded_as_it_is_made`.

One change stayed green: the policy without its `StoreCredit` filter. No spec claims that another stream's collision is not tried again, since the command fails either way, only later.

**Skills run while drafting.** The JasperFx AI skills on Erik's PC, run by the thread that wrote this handoff. None was copied or committed.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 2026-12-15 21:23:22 | `critterstack-troubleshooting-concurrency` | The fourth gap: which exception the second writer gets, and what policy fits | The policy's exception: the collision, not `ConcurrencyException` | It lists `ExistingStreamIdCollisionException` as outside the `ConcurrencyException` family, so a policy on the family does not match it. The race specs confirmed which of the two is thrown. It calls the collision an error a retry repeats, which holds for an id used twice and not here, where the stream is fetched for writing again and appended to. |
| 2026-12-15 21:23:22 | `wolverine-messaging-resiliency-policies` | The policy in `Program.cs`, beside the one for a lock timeout | The filter on the aggregate's type, and waits of a few hundred milliseconds at most | `OnException` takes a filter on the exception. A retry with a cooldown is one of the few actions that run for a message invoked in process, so `WhenInvoked` exercises it. |
| 2026-12-15 21:26:25 | `critterstack-sdd-bobcat-authoring` | The five new specs and `AnotherClerk.Starts` | Nothing | Each spec arranges with events, acts once, and claims a refusal sent as a message with `ThenCommandRefused` and `ThenNoEvents`. `ThenEventsInAnyOrder` claims the whole list, so an unpaid last player fails it. The skill describes versions older than the pins. |

**From earlier reports**, still true where they apply on Erik's PC. None of these is a deviation, and none is to be worked around:
- A GitHub tool may append a footer to a pull request body it writes, and the platform may put an attribution header on top of it. The look-over thread keeps any header and footer out of the squash commit, and the squash merge carries Erik's name.
- The session may name its own working branch, `claude/project-thread-…`; the pass uses the branch this handoff names.
- CI runs on a pull request and on `main`, not on a branch alone, so the pass may open its pull request with a placeholder body and then set the body to the report's Summary.
- The specs' host logs "The async daemon is disabled" at startup: Marten's own daemon is off because Wolverine runs it.
- Typing the placement command once inside a shell function, with `X` and `FILE` as its two arguments, is fine. So is running `sha256sum -c` against the hashes above before check 2.
- Saving a check's output to a file outside the repo, to read it, to compare it or to paste it into the report, is fine. To show an exit code, capture it straight after the command.
- GitHub does not let a pull request's author be asked to review it, and Erik is its author there; assigning him is enough.
- A skill review may read the code Wolverine generates, with `dotnet run --no-build --project src/CritterCards -- wolverine-diagnostics codegen-preview` or `codegen test`, and `ConnectionStrings__Marten` set in the shell to a placeholder, writing the previews outside the repo. `dotnet run -- describe` prints the shell's environment; do not run it.
- The report's "The record" counts every commit on the branch, its own last one included.
- After the pins move, the first build restores the new versions from NuGet.

## Constraints

- Touch nothing this handoff does not name.
  - No behaviour beyond the appendices, and no change to any spec or shared spec file beyond Appendices D to H.
  - No package reference beyond Appendix A, no change to `global.json`, the CI workflow or any project file, no skill file and no `.claude/` folder.
  - No change to `AGENTS.md`, `docs/charter.md`, `docs/constraints.md`, `docs/cut-list.md`, `docs/glossary.md`, `docs/rulings.md`, `docs/tooling-triggers.md`, `docs/event-model/` or `docs/handoffs/template.md`.
- Use the JasperFx AI skills this handoff names, only to review the frozen code once it is placed and checks 1 to 7 have come out as above:
  - `wolverine-messaging-resiliency-policies`, over `Program.cs`;
  - `critterstack-troubleshooting-concurrency`, over the retry policy, `AnotherClerk.Starts` and the two new race specs;
  - `critterstack-sdd-bobcat-authoring`, over the three spec classes.

  Log each run in the report's skills log, under Constraints. A skill's finding is reported under Context; it changes no file. Never copy, upload or commit the skills.
- End each reply in the thread that delivers the work with the skills log, as a list or a table.
- Do not edit this file. Do not merge. Commit messages and the pull request body carry no AI attribution.
- Every departure from this handoff, and every choice it left open, is one numbered deviation in the report.
- **Stop clause.** Stop if:
  - a file an appendix replaces changed on `main` between `7370e4b` and `BASE`;
  - a check cannot run at all (no SDK, or Docker still not running once Erik has been asked);
  - a hash does not match after placing a file with the command above;
  - check 3 prints a line;
  - the build or the specs do not come out as checks 4 to 6 say.

  To stop, finish the report's Summary with what you found, push the branch and open the pull request, so the stop arrives as a report. A failing CI check is reported, not fixed. A NuGet check that differs from check 7 is a finding, not a stop.
- If Docker Desktop is not running on Erik's PC, ask him in the thread to start it, and go on once it runs. That is not a stop.

---

## Appendix A — `Directory.Packages.props`

````xml
<Project>
  <PropertyGroup>
    <ManagePackageVersionsCentrally>true</ManagePackageVersionsCentrally>
  </PropertyGroup>
  <ItemGroup>
    <PackageVersion Include="CritterWatch" Version="2.0.2" />
    <PackageVersion Include="Wolverine.CritterWatch" Version="2.0.2" />
    <PackageVersion Include="WolverineFx" Version="7.1.1" />
    <PackageVersion Include="WolverineFx.Bobcat" Version="7.1.1" />
    <PackageVersion Include="WolverineFx.Bobcat.Http" Version="7.1.1" />
    <PackageVersion Include="WolverineFx.Http.Marten" Version="7.1.1" />
    <PackageVersion Include="WolverineFx.RuntimeCompilation" Version="7.1.1" />
    <PackageVersion Include="Microsoft.Bcl.Cryptography" Version="11.0.1" />
    <PackageVersion Include="Marten" Version="10.3.0" />
    <PackageVersion Include="Bobcat" Version="1.4.0" />
    <PackageVersion Include="Bobcat.Generators" Version="1.4.0" />
    <PackageVersion Include="Bobcat.TUnit" Version="1.4.0" />
    <PackageVersion Include="Alba" Version="9.0.0" />
    <PackageVersion Include="TUnit" Version="1.94.1" />
    <PackageVersion Include="Testcontainers.PostgreSql" Version="4.17.0" />
  </ItemGroup>
</Project>
````

## Appendix B — `src/CritterCards/Program.cs`

````csharp
using CritterCards;
using CritterCards.Credit;
using CritterCards.Tournaments;
using JasperFx;
using JasperFx.Core;
using JasperFx.Events;
using Marten;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Wolverine;
using Wolverine.ErrorHandling;
using Wolverine.Http;
using Wolverine.Marten;

// The shop's host: Marten on PostgreSQL, integrated with Wolverine, which handles commands as messages and as
// HTTP endpoints, and runs Marten's async daemon. The connection string is ConnectionStrings:Marten. A message
// scheduled for later, such as the close of a tournament's registration at its start, is kept in Wolverine's message
// store in PostgreSQL, so it survives a restart. A message whose handler cannot take a stream's lock in time is tried
// again after half a second, 2.5 seconds and 10 seconds, deciding afresh on what was saved, and then moved to the
// dead letter queue. Two commands that start one customer's store credit at once, such as a tournament's finish and a
// trade-in, have no stream to lock, so the second fails at its save with a collision: as a message, it is tried again
// after 50, 100 and 250 milliseconds, and records on top of the first. No other stream's collision is tried again, since
// a trade-in id used twice collides every time. Round 1 of a tournament seats its players by a draw at random.
var builder = WebApplication.CreateBuilder(args);

builder.Services.TryAddSingleton(TimeProvider.System);
builder.Services.TryAddSingleton(new Draw());

builder.Services
    .AddMarten(services =>
    {
        var connectionString = services.GetRequiredService<IConfiguration>().GetConnectionString("Marten")
            ?? throw new InvalidOperationException("The shop needs a connection string, ConnectionStrings:Marten.");
        var options = new StoreOptions();
        EventStore.Configure(options, connectionString);
        return options;
    })
    .UseLightweightSessions()
    .IntegrateWithWolverine(integration => integration.UseWolverineManagedEventSubscriptionDistribution = true);

builder.Host.UseWolverine(options =>
{
    options.Policies.AutoApplyTransactions();
    options.Policies.AlwaysMakeScheduledMessagesDurable();
    options.Policies.OnException<StreamLockedException>().RetryWithCooldown(500.Milliseconds(), 2500.Milliseconds(), 10.Seconds());
    options.Policies.OnException<ExistingStreamIdCollisionException>(collision => collision.AggregateType == typeof(StoreCredit))
        .RetryWithCooldown(50.Milliseconds(), 100.Milliseconds(), 250.Milliseconds());
});
builder.Services.AddWolverineHttp();

var app = builder.Build();

app.MapWolverineEndpoints();

return await app.RunJasperFxCommands(args);

/// <summary>The shop's entry point, public so the specs can start the host with Alba.</summary>
public partial class Program;
````

## Appendix C — `src/CritterCards/TradeIns/TradeInForCredit.cs`

````csharp
using CritterCards.Credit;
using JasperFx.Events;
using Marten;
using Microsoft.AspNetCore.Mvc;
using Wolverine.Http;
using Wolverine.Marten;

namespace CritterCards.TradeIns;

/// <summary>
/// Slice 9: the clerk buys a customer's stack of singles for store credit, issued to the customer whose phone is
/// given. As for cash, the stack is bought together or refused together, and the command carries its trade-in id.
/// </summary>
public sealed record TradeInForCredit(
    Guid TradeInId,
    string Phone,
    IReadOnlyList<TradeInLine> Lines);

/// <summary>
/// Handles TradeInForCredit as a Wolverine message and as an HTTP endpoint, POST /trade-ins/credit, in Wolverine's
/// aggregate handler workflow. Wolverine runs Load, which fetches the stack's listings, then Validate, then Handle, and
/// fetches the customer's store credit for writing, by the id their phone gives: before Load over HTTP, and after
/// Validate, just before Handle, as a message. It saves once after Handle, so the stack and the credit issued for it are
/// recorded together or not at all. Neither fetch takes a lock: a trade-in that another clerk's sale or trade-in beats
/// to the customer's credit or to a listing fails at the save and records nothing: a 409 over HTTP, and a
/// ConcurrencyException as a message. One beaten to starting the customer's first credit, by a tournament's finish or
/// another trade-in, is a 409 over HTTP too, but as a message it is tried again, and issues its credit on top.
/// </summary>
public static class TradeInForCreditHandler
{
    /// <summary>The customer whose phone a trade-in is for: the id of their store credit stream.</summary>
    public static Guid CustomerIdOf(TradeInForCredit command) => Customer.IdFor(command.Phone);

    public static Task<StackListings> LoadAsync(
        TradeInForCredit command, IDocumentSession session, CancellationToken cancellation) =>
        TradeIn.Fetch(command.Lines, session, cancellation);

    public static ProblemDetails Validate(TradeInForCredit command, StackListings listings) =>
        (Customer.DigitsOf(command.Phone).Length == 0
            ? "A trade-in for store credit needs the customer's phone."
            : TradeIn.RefusalOf(command.Lines, listings)) is { } reason
            ? new ProblemDetails { Detail = reason, Status = 400 }
            : WolverineContinue.NoProblems;

    /// <summary>
    /// Buys the stack and issues its credit. The customer's credit stream is started by their first trade-in for store
    /// credit and appended to by the rest.
    /// </summary>
    [WolverinePost("/trade-ins/credit"), EmptyResponse]
    public static void Handle(
        TradeInForCredit command,
        StackListings listings,
        [WriteAggregate(Required = false, FromMethod = nameof(CustomerIdOf))] IEventStream<StoreCredit> credit,
        TimeProvider clock)
    {
        TradeIn.Buy(command.TradeInId, command.Lines, listings);
        credit.AppendOne(new StoreCreditIssued(
            credit.Id, command.TradeInId, TradeIn.Pays(command.Lines, Shop.CreditTradeInRate), clock.GetUtcNow()));
    }
}
````

## Appendix D — `tests/CritterCards.Specs/AnotherClerk.cs`

````csharp
using Marten;
using Marten.Services;
using Npgsql;

namespace CritterCards.Specs;

/// <summary>
/// Another clerk's command, made at the same moment as a spec's own. It writes its events and is saved only once a
/// session of the spec's act is waiting on it. So the act is sure to start while the other command is still open, and
/// to lose the race to it. On a stream already there, Records holds the stream, as a sale does, and the act waits to
/// take it. On a stream not yet there, there is no stream to hold, so Starts writes its first events and keeps them
/// uncommitted, and the act, which saw no stream, waits at its save.
/// </summary>
public sealed class AnotherClerk : IAsyncDisposable
{
    private static readonly TimeSpan Patience = TimeSpan.FromSeconds(10);

    private readonly Func<Task> save;
    private readonly IAsyncDisposable[] held;
    private readonly Task saved;

    private AnotherClerk(Func<Task> save, params IAsyncDisposable[] held)
    {
        this.save = save;
        this.held = held;
        saved = SaveOnceTheActWaits();
    }

    /// <summary>Records on a stream already there, holding the stream until the events are saved.</summary>
    public static async Task<AnotherClerk> Records<TAggregate>(Guid streamId, params object[] events)
        where TAggregate : class
    {
        var session = SpecStore.Store.LightweightSession();
        var stream = await session.Events.FetchForExclusiveWriting<TAggregate>(streamId);
        stream.AppendMany(events);
        return new AnotherClerk(() => session.SaveChangesAsync(), session);
    }

    /// <summary>Starts a stream not yet there, its first events written but not committed until the act waits.</summary>
    public static async Task<AnotherClerk> Starts<TAggregate>(Guid streamId, params object[] events)
        where TAggregate : class
    {
        var connection = new NpgsqlConnection(SpecStore.ConnectionString);
        await connection.OpenAsync();
        var transaction = await connection.BeginTransactionAsync();
        var session = SpecStore.Store.LightweightSession(SessionOptions.ForTransaction(transaction));
        var stream = await session.Events.FetchForWriting<TAggregate>(streamId);
        stream.AppendMany(events);
        await session.SaveChangesAsync();
        return new AnotherClerk(() => transaction.CommitAsync(), session, transaction, connection);
    }

    /// <summary>Waits until the other clerk's events are saved.</summary>
    public async ValueTask DisposeAsync()
    {
        try
        {
            await saved;
        }
        finally
        {
            foreach (var resource in held)
                await resource.DisposeAsync();
        }
    }

    private async Task SaveOnceTheActWaits()
    {
        await using var connection = new NpgsqlConnection(SpecStore.ConnectionString);
        await connection.OpenAsync();
        await using var waiting = new NpgsqlCommand("select count(*) from pg_locks where not granted", connection);

        var deadline = DateTimeOffset.UtcNow + Patience;
        while ((long)(await waiting.ExecuteScalarAsync())! == 0)
        {
            if (DateTimeOffset.UtcNow > deadline)
                throw new TimeoutException($"No session waited on the other clerk within {Patience.TotalSeconds} seconds.");
            await Task.Delay(TimeSpan.FromMilliseconds(20));
        }

        await save();
    }
}
````

## Appendix E — `tests/CritterCards.Specs/ShopSpec.cs`

````csharp
using Bobcat;
using Bobcat.Engine;
using Wolverine.Bobcat.Http;

namespace CritterCards.Specs;

/// <summary>
/// A spec in Bobcat's step vocabulary, on the shop's host. It empties the store before each spec, and fails the spec
/// when a step found a wrong, which Bobcat.TUnit 1.4.0 still does not do on its own.
/// </summary>
public abstract class ShopSpec(ShopHost shop) : WolverineHttpSpec(shop.Host)
{
    /// <summary>The shop's host the spec runs on.</summary>
    public ShopHost Shop { get; } = shop;

    [Before(Test)]
    public Task EmptyTheStore() => ResetAsync();

    /// <summary>
    /// The act: Wolverine handles the command as a message, in this process, and at once. Bobcat's own WhenReceived
    /// sends it to a local queue instead, so a refusal would not come back to the act.
    /// </summary>
    [EventModelRole(SliceRole.Command, nameof(command))]
    [EventModelTrigger(ActTrigger.MessageHandler)]
    public Task WhenInvoked(object command) =>
        WhenTracked($"{command.GetType().Name} is received", bus => bus.InvokeAsync(command));

    /// <summary>Fails the spec with every wrong its steps found.</summary>
    [After(Test)]
    public void FailOnAWrongStep()
    {
        if (ScenarioRecorder.Current?.GatheredFailures() is { Length: > 0 } failures)
            throw new SpecAssertionException(failures);
    }
}
````

## Appendix F — `tests/CritterCards.Specs/FinishTournamentSpecs.cs`

````csharp
using Bobcat;
using Bobcat.TUnit;
using CritterCards.Credit;
using CritterCards.Tournaments;
using Marten;
using static CritterCards.Specs.FridayNight;

namespace CritterCards.Specs;

/// <summary>
/// Finish a tournament runs on the shop's host, in Bobcat's step vocabulary. Most specs send the command through
/// Wolverine, as a message. Those that post it to the HTTP endpoint are the last two, and the three refusals of a
/// tournament not under way, which claim their reasons, since each of them would be refused anyway by the others'
/// catch-all. A cash-fee tournament shares its whole prize pool in store credit, in proportion to match points, each
/// prize rounded down to the cent, as a PrizeAwarded on each paid player's credit stream. The night in most of these
/// specs is Friday Thicket, $10.00 a seat, 8 players registered, all three rounds reported, ending Robin 3-0; Casey,
/// Alex and Riley 2-1; Sam, Morgan and Jordan 1-2; and Quinn 0-3: 36 match points in all. A finish writes to the
/// tournament and to each paid player's credit, and the order of events across those streams says nothing, so the
/// specs name them in any order.
/// </summary>
[BobcatFeature("Finish a tournament"), BobcatScenario]
[BobcatSlice(SliceType = typeof(FinishTournament), Chapter = "In-store events")]
[NotInParallel(SpecStore.NotInParallelKey)]
[ClassDataSource<ShopHost>(Shared = SharedType.PerTestSession)]
public class FinishTournamentSpecs(ShopHost shop) : ShopSpec(shop)
{
    private static readonly Guid ATradeIn = new("8c3f1a6e-2b7d-4e9a-b5c0-7d1e4f2a9c35");

    private static FinishTournament Finish() => new(FridayThicketId);

    /// <summary>The store credit kept for the customer with this phone shows this balance.</summary>
    [Then("the store credit of {phone} shows {balance}")]
    internal async Task ThenTheStoreCreditShows(string phone, decimal balance)
    {
        await using var session = SpecStore.Store.QuerySession();
        var credit = await session.LoadAsync<StoreCredit>(Customer.IdFor(phone));
        SpecAssert.Check("the balance kept", credit?.Balance, balance);
    }

    /// <summary>The store credit kept for every customer adds up to this.</summary>
    [Then("the store credit kept adds up to {total}")]
    internal async Task ThenTheStoreCreditAddsUpTo(decimal total)
    {
        await using var session = SpecStore.Store.QuerySession();
        var credit = await session.Query<StoreCredit>().ToListAsync();
        SpecAssert.Check("the balances kept, added up", credit.Sum(customer => customer.Balance), total);
    }

    [Test]
    public async Task Shares_the_pool_by_match_points()
    {
        await GivenEvents<Tournament>(FridayThicketId, TheNight());

        await WhenInvoked(Finish());

        ThenEventsInAnyOrder(
            Finished(80.00m),
            Prize(Robin, 9, 20.00m),
            Prize(Casey, 6, 13.33m), Prize(Alex, 6, 13.33m), Prize(Riley, 6, 13.33m),
            Prize(Sam, 3, 6.66m), Prize(Morgan, 3, 6.66m), Prize(Jordan, 3, 6.66m));
    }

    [Test]
    public async Task Rounds_each_prize_down_to_the_cent()
    {
        await GivenEvents<Tournament>(FridayThicketId, TheNight());

        await WhenInvoked(Finish());

        // The $0.03 rounding leaves of the $80.00 pool stays with the shop.
        await ThenTheStoreCreditAddsUpTo(79.97m);
    }

    [Test]
    public async Task Pays_equal_records_equally()
    {
        // Casey, Alex and Riley are each 2-1, and their opponents won 66.67%, 55.56% and 44.33% of their matches.
        await GivenEvents<Tournament>(FridayThicketId, TheNight());

        await WhenInvoked(Finish());

        ThenEventsOn<StoreCredit>(Id(Casey), Prize(Casey, 6, 13.33m));
        ThenEventsOn<StoreCredit>(Id(Alex), Prize(Alex, 6, 13.33m));
        ThenEventsOn<StoreCredit>(Id(Riley), Prize(Riley, 6, 13.33m));
    }

    [Test]
    public async Task Pays_a_player_who_dropped()
    {
        // Morgan, 1-1, drops after round 2, and Quinn takes round 3's bye: Robin ends on 9 match points; Casey, Alex
        // and Riley on 6; Sam, Morgan and Quinn on 3; and Jordan on none, 36 in all.
        await GivenEvents<Tournament>(FridayThicketId,
        [
            .. TwoOfThreeRoundsPlayed(), Dropped(Morgan, afterRound: 2),
            PairedWithBye(3, Quinn, (Robin, Casey), (Alex, Sam), (Riley, Jordan)),
            Reported(3, 1, 2, 1), Reported(3, 2, 2, 0), Reported(3, 3, 2, 1),
        ]);

        await WhenInvoked(Finish());

        ThenEventsOn<StoreCredit>(Id(Morgan), Prize(Morgan, 3, 6.66m));
        ThenNoEventsOn<StoreCredit>(Id(Jordan));
    }

    [Test]
    public async Task Pays_the_last_ranked_player_on_the_points_they_earned()
    {
        // Round 1 is Robin beating Sam 2-0, and Alex and Jordan drawing; round 2 is Robin beating Alex 2-0 and Sam
        // beating Jordan 2-0. Robin ends on 6 match points, Sam on 3, and Alex and Jordan on 1 each, 11 in all, so
        // whoever ranks last is paid.
        await GivenEvents<Tournament>(FridayThicketId,
        [
            .. Underway(4),
            Paired(1, (Robin, Sam), (Alex, Jordan)), Reported(1, 1, 2, 0), Reported(1, 2, 1, 1),
            Paired(2, (Robin, Alex), (Sam, Jordan)), Reported(2, 1, 2, 0), Reported(2, 2, 2, 0),
        ]);

        await WhenInvoked(Finish());

        ThenEventsInAnyOrder(
            Finished(40.00m),
            Prize(Robin, 6, 21.81m), Prize(Sam, 3, 10.90m), Prize(Alex, 1, 3.63m), Prize(Jordan, 1, 3.63m));
    }

    [Test]
    public async Task Pays_on_points_earned_once_drops_leave_fewer_than_two_players()
    {
        // Round 1 is Robin beating Sam 2-0 and Alex beating Jordan 2-1; then Sam, Alex and Jordan drop, so round 2
        // cannot be paired, and the tournament finishes on the points earned.
        await GivenEvents<Tournament>(FridayThicketId,
        [
            .. Underway(4),
            Paired(1, (Robin, Sam), (Alex, Jordan)), Reported(1, 1, 2, 0), Reported(1, 2, 2, 1),
            Dropped(Sam, afterRound: 1), Dropped(Alex, afterRound: 1), Dropped(Jordan, afterRound: 1),
        ]);

        await WhenInvoked(Finish());

        ThenEventsInAnyOrder(Finished(40.00m), Prize(Robin, 3, 20.00m), Prize(Alex, 3, 20.00m));
    }

    [Test]
    public async Task Pays_a_prize_on_top_of_a_sale_for_credit_made_as_it_finishes()
    {
        await GivenEvents<Tournament>(FridayThicketId, TheNight());
        await GivenEventsOn<StoreCredit>(Id(Casey), new StoreCreditIssued(Id(Casey), ATradeIn, 5.20m, ShopHost.Now));

        await using (await AnotherClerk.Records<StoreCredit>(Id(Casey), new StoreCreditSpent(Id(Casey), 2.50m, ShopHost.Now)))
            await WhenInvoked(Finish());

        ThenEventsOn<StoreCredit>(Id(Casey), Prize(Casey, 6, 13.33m));
        await ThenTheStoreCreditShows(Players[Casey].Phone, 16.03m);
    }

    [Test]
    public async Task Pays_a_prize_on_top_of_a_first_store_credit_issued_as_it_finishes()
    {
        // Casey has no store credit yet, so there is no stream for the finish to hold: a trade-in starts it first, and
        // the finish collides with it at the save and is tried again.
        await GivenEvents<Tournament>(FridayThicketId, TheNight());

        await using (await AnotherClerk.Starts<StoreCredit>(Id(Casey), new StoreCreditIssued(Id(Casey), ATradeIn, 5.20m, ShopHost.Now)))
            await WhenInvoked(Finish());

        ThenEventsOn<StoreCredit>(Id(Casey), Prize(Casey, 6, 13.33m));
        await ThenTheStoreCreditShows(Players[Casey].Phone, 18.53m);
    }

    [Test]
    public async Task Pays_on_a_result_reported_as_it_finishes()
    {
        await GivenEvents<Tournament>(FridayThicketId,
        [
            .. TwoOfThreeRoundsPlayed(),
            Paired(3, (Robin, Casey), (Alex, Sam), (Riley, Morgan), (Jordan, Quinn)),
            Reported(3, 1, 2, 1), Reported(3, 2, 2, 0), Reported(3, 3, 2, 1),
        ]);

        await using (await AnotherClerk.Records<Tournament>(FridayThicketId, Reported(3, 4, 2, 0)))
            await WhenInvoked(Finish());

        ThenEventsInAnyOrder(
            Finished(80.00m),
            Prize(Robin, 9, 20.00m),
            Prize(Casey, 6, 13.33m), Prize(Alex, 6, 13.33m), Prize(Riley, 6, 13.33m),
            Prize(Sam, 3, 6.66m), Prize(Morgan, 3, 6.66m), Prize(Jordan, 3, 6.66m));
    }

    [Test]
    public async Task Awards_no_credit_for_a_free_tournament()
    {
        await GivenEvents<Tournament>(FridayThicketId, BothRoundsPlayed(Entry.CashFee(0.00m)));

        await WhenInvoked(Finish());

        ThenEvents(Finished(0.00m));
    }

    [Test]
    public async Task Awards_no_credit_for_a_buy_in_tournament()
    {
        // Friday Thicket here takes a buy-in of 3 Wildwood booster packs in place of its fee.
        await GivenEvents<Tournament>(FridayThicketId, BothRoundsPlayed(ThreePacks));

        await WhenInvoked(Finish());

        ThenEvents(Finished(0.00m));
    }

    [Test]
    public async Task Refuses_to_finish_with_a_round_still_to_pair()
    {
        await GivenEvents<Tournament>(FridayThicketId, TwoOfThreeRoundsPlayed());

        await WhenInvoked(Finish());

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_to_finish_with_two_players_still_in_and_a_round_to_pair()
    {
        // Robin and Alex win round 1, and Sam and Jordan drop: two players are still in, enough to pair round 2.
        await GivenEvents<Tournament>(FridayThicketId,
        [
            .. Underway(4),
            Paired(1, (Robin, Sam), (Alex, Jordan)), Reported(1, 1, 2, 0), Reported(1, 2, 2, 1),
            Dropped(Sam, afterRound: 1), Dropped(Jordan, afterRound: 1),
        ]);

        await WhenInvoked(Finish());

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_to_finish_with_a_match_unreported()
    {
        await GivenEvents<Tournament>(FridayThicketId,
        [
            .. TwoOfThreeRoundsPlayed(),
            Paired(3, (Robin, Casey), (Alex, Sam), (Riley, Morgan), (Jordan, Quinn)),
            Reported(3, 1, 2, 1), Reported(3, 2, 2, 0), Reported(3, 3, 2, 1),
        ]);

        await WhenInvoked(Finish());

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_tournament_already_finished()
    {
        await GivenEvents<Tournament>(FridayThicketId, [.. TheNight(), Finished(80.00m)]);

        await WhenPosted(Finish(), "/tournaments/finish");

        ThenResponseIs(400);
        ThenRefusedWith("That tournament is already finished.");
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_tournament_never_scheduled()
    {
        await GivenNoEventsFor<Tournament>(FridayThicketId);

        await WhenInvoked(Finish());

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_tournament_that_did_not_fire()
    {
        await GivenEvents<Tournament>(FridayThicketId,
            [Scheduled(), .. RegisteredFirst(3), new TournamentDidNotFire(FridayThicketId, 3, 30.00m, ShopHost.Now)]);

        await WhenPosted(Finish(), "/tournaments/finish");

        ThenResponseIs(400);
        ThenRefusedWith("That tournament did not fire.");
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_tournament_still_open_for_registration()
    {
        await GivenEvents<Tournament>(FridayThicketId, [Scheduled(minimum: 2), .. RegisteredFirst(4)]);

        await WhenPosted(Finish(), "/tournaments/finish");

        ThenResponseIs(400);
        ThenRefusedWith("That tournament's registration is still open.");
        ThenNoEvents();
    }

    [Test]
    public async Task Answers_over_http()
    {
        await GivenEvents<Tournament>(FridayThicketId, BothRoundsPlayed());

        await WhenPosted(Finish(), "/tournaments/finish");

        ThenResponseIs(204);
        ThenEventsInAnyOrder(Finished(40.00m), Prize(Robin, 6, 20.00m), Prize(Alex, 3, 10.00m), Prize(Jordan, 3, 10.00m));
    }

    [Test]
    public async Task Refuses_over_http_with_its_reason()
    {
        await GivenEvents<Tournament>(FridayThicketId, TwoOfThreeRoundsPlayed());

        await WhenPosted(Finish(), "/tournaments/finish");

        ThenResponseIs(400);
        ThenRefusedWith("Round 3 is still to pair.");
        ThenNoEvents();
    }
}
````

## Appendix G — `tests/CritterCards.Specs/ReportMatchSpecs.cs`

````csharp
using Bobcat;
using Bobcat.TUnit;
using CritterCards.Tournaments;
using static CritterCards.Specs.FridayNight;

namespace CritterCards.Specs;

/// <summary>
/// Report a match runs on the shop's host, in Bobcat's step vocabulary. Each spec sends its command through Wolverine,
/// as a message, and the last two post it to the HTTP endpoint. A match slip carries a best-of-three score, the table's
/// first player first: 2-0, 2-1 or 1-0 for a win, 1-1 or 0-0 for a draw. In these specs, round 1's table 1 is Robin,
/// first, and Sam.
/// </summary>
[BobcatFeature("Report a match"), BobcatScenario]
[BobcatSlice(SliceType = typeof(ReportMatch), Chapter = "In-store events")]
[NotInParallel(SpecStore.NotInParallelKey)]
[ClassDataSource<ShopHost>(Shared = SharedType.PerTestSession)]
public class ReportMatchSpecs(ShopHost shop) : ShopSpec(shop)
{
    private static ReportMatch Report(int round, int table, int firstPlayerGames, int secondPlayerGames) =>
        new(FridayThicketId, round, table, firstPlayerGames, secondPlayerGames);

    private static object[] RoundOnePaired() => [.. Underway(4), Paired(1, (Robin, Sam), (Alex, Jordan))];

    /// <summary>The tournament, as its events stand, has a result for these tables of a round, and no others.</summary>
    [Then("round {round} of {tournamentId} has results for tables {tables}")]
    internal async Task ThenTheRoundHasResultsFor(Guid tournamentId, int round, params int[] tables)
    {
        await using var session = SpecStore.Store.QuerySession();
        var tournament = await session.Events.AggregateStreamAsync<Tournament>(tournamentId);
        SpecAssert.Check(
            "the tables with a result",
            string.Join(", ", tournament?.Rounds[round - 1].Results.Keys.Order() ?? Enumerable.Empty<int>()),
            string.Join(", ", tables));
    }

    [Test]
    public async Task Reports_a_win()
    {
        await GivenEvents<Tournament>(FridayThicketId, RoundOnePaired());

        await WhenInvoked(Report(1, 1, 2, 1));

        ThenEvents(Reported(1, 1, 2, 1));
    }

    [Test]
    public async Task Reports_a_draw()
    {
        await GivenEvents<Tournament>(FridayThicketId, RoundOnePaired());

        await WhenInvoked(Report(1, 1, 1, 1));

        ThenEvents(Reported(1, 1, 1, 1));
    }

    [Test]
    public async Task Corrects_a_result_before_the_next_round()
    {
        await GivenEvents<Tournament>(FridayThicketId, [.. RoundOnePaired(), Reported(1, 1, 2, 1)]);

        await WhenInvoked(Report(1, 1, 1, 2));

        ThenEvents(Corrected(1, 1, 1, 2));
    }

    [Test]
    public async Task Records_two_tables_reported_at_once()
    {
        await GivenEvents<Tournament>(FridayThicketId, RoundOnePaired());

        await using (await AnotherClerk.Records<Tournament>(FridayThicketId, Reported(1, 2, 2, 1)))
            await WhenInvoked(Report(1, 1, 2, 0));

        ThenEvents(Reported(1, 1, 2, 0));
        await ThenTheRoundHasResultsFor(FridayThicketId, 1, 1, 2);
    }

    [Test]
    public async Task Refuses_a_round_not_paired()
    {
        await GivenEvents<Tournament>(FridayThicketId, Underway(4));

        await WhenInvoked(Report(1, 1, 2, 0));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_table_not_in_the_round()
    {
        await GivenEvents<Tournament>(FridayThicketId, RoundOnePaired());

        await WhenInvoked(Report(1, 3, 2, 0));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_table_whose_next_round_is_already_paired()
    {
        await GivenEvents<Tournament>(FridayThicketId,
        [
            .. RoundOnePaired(), Reported(1, 1, 2, 0), Reported(1, 2, 2, 1),
            Paired(2, (Robin, Alex), (Jordan, Sam)),
        ]);

        await WhenInvoked(Report(1, 1, 0, 2));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_score_no_best_of_three_match_ends_on()
    {
        await GivenEvents<Tournament>(FridayThicketId, RoundOnePaired());

        await WhenInvoked(Report(1, 1, 3, 0));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_slip_of_2_2()
    {
        await GivenEvents<Tournament>(FridayThicketId, RoundOnePaired());

        await WhenInvoked(Report(1, 1, 2, 2));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_negative_game_count()
    {
        await GivenEvents<Tournament>(FridayThicketId, RoundOnePaired());

        await WhenInvoked(Report(1, 1, 2, -1));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_negative_game_count_for_the_first_player()
    {
        await GivenEvents<Tournament>(FridayThicketId, RoundOnePaired());

        await WhenInvoked(Report(1, 1, -1, 2));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_tournament_already_finished()
    {
        await GivenEvents<Tournament>(FridayThicketId, [.. BothRoundsPlayed(), Finished()]);

        await WhenInvoked(Report(2, 1, 2, 0));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_tournament_never_scheduled()
    {
        await GivenNoEventsFor<Tournament>(FridayThicketId);

        await WhenInvoked(Report(1, 1, 2, 0));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Answers_over_http()
    {
        await GivenEvents<Tournament>(FridayThicketId, RoundOnePaired());

        await WhenPosted(Report(1, 1, 2, 1), "/tournaments/matches");

        ThenResponseIs(204);
        ThenEvents(Reported(1, 1, 2, 1));
    }

    [Test]
    public async Task Refuses_over_http_with_its_reason()
    {
        await GivenEvents<Tournament>(FridayThicketId, RoundOnePaired());

        await WhenPosted(Report(1, 1, 3, 0), "/tournaments/matches");

        ThenResponseIs(400);
        ThenRefusedWith("A match slip's score is 2-0, 2-1 or 1-0 either way for a win, or 1-1 or 0-0 for a draw.");
        ThenNoEvents();
    }
}
````

## Appendix H — `tests/CritterCards.Specs/TradeInForCreditSpecs.cs`

````csharp
using Bobcat;
using Bobcat.TUnit;
using CritterCards.Credit;
using CritterCards.Singles;
using CritterCards.TradeIns;

namespace CritterCards.Specs;

/// <summary>
/// Trade in for store credit runs on the shop's host, in Bobcat's step vocabulary. Each spec sends its command through
/// Wolverine, as a message, and the last three post it to the HTTP endpoint. Over the bus a refused trade-in records
/// nothing; over HTTP it is a 400 with its reason. A trade-in that another clerk beats to the customer's credit is a
/// 409 over HTTP and records nothing. One sent as a message that another clerk beats to the customer's first credit is
/// tried again. A trade-in writes to its listings and to the customer's credit, and the order of
/// events across those streams says nothing, so the specs name the events a trade-in records in any order.
/// </summary>
[BobcatFeature("Trade in for store credit"), BobcatScenario]
[BobcatSlice(SliceType = typeof(TradeInForCredit), Chapter = "Trade-ins")]
[NotInParallel(SpecStore.NotInParallelKey)]
[ClassDataSource<ShopHost>(Shared = SharedType.PerTestSession)]
public class TradeInForCreditSpecs(ShopHost shop) : ShopSpec(shop)
{
    private const string Phone = "555-0142";

    private static readonly Guid TheCustomer = Customer.IdFor(Phone);

    private static readonly Guid MossbackBadger = Listing.IdFor(
        Games.Thicket, "Mossback Badger", "Wildwood", Finish.NonFoil, Condition.NearMint);

    private static readonly Guid CinderWolf = Listing.IdFor(
        Games.Emberhowl, "Cinder Wolf", "Ashfall", Finish.Foil, Condition.LightlyPlayed);

    private static readonly Guid TheTradeIn = new("8c3f1a6e-2b7d-4e9a-b5c0-7d1e4f2a9c35");

    private static readonly Guid AnotherTradeIn = new("3e9b7c21-5a4f-4d08-9c6e-1f2a8b7d4e60");

    private static TradeInLine MossbackBadgerLine(decimal price, int count) =>
        new(Games.Thicket, "Mossback Badger", "Wildwood", Finish.NonFoil, Condition.NearMint, price, count);

    private static TradeInLine CinderWolfLine(decimal price, int count) =>
        new(Games.Emberhowl, "Cinder Wolf", "Ashfall", Finish.Foil, Condition.LightlyPlayed, price, count);

    private static TradeInLine DriftmoorLine() =>
        new("Driftmoor", "Gullwing Heron", "Saltmarsh", Finish.Foil, Condition.LightlyPlayed, 4.00m, 1);

    private static SinglesStocked MossbackBadgerStocked(decimal price, int count) =>
        new(MossbackBadger, Games.Thicket, "Mossback Badger", "Wildwood", Finish.NonFoil, Condition.NearMint, price, count);

    private static SinglesTradedIn MossbackBadgerTradedIn(decimal price, int count) =>
        new(MossbackBadger, Games.Thicket, "Mossback Badger", "Wildwood", Finish.NonFoil, Condition.NearMint, price, count, TheTradeIn);

    private static SinglesTradedIn CinderWolfTradedIn(decimal price, int count) =>
        new(CinderWolf, Games.Emberhowl, "Cinder Wolf", "Ashfall", Finish.Foil, Condition.LightlyPlayed, price, count, TheTradeIn);

    private static StoreCreditIssued Issued(decimal credit) => new(TheCustomer, TheTradeIn, credit, ShopHost.Now);

    private static TradeInForCredit TradeIn(string phone, params TradeInLine[] lines) => new(TheTradeIn, phone, lines);

    [Test]
    public async Task Buys_a_stack_for_store_credit()
    {
        await GivenNoEventsFor<Listing>(CinderWolf);
        await GivenNoEventsFor<StoreCredit>(TheCustomer);

        await WhenInvoked(TradeIn(Phone, CinderWolfLine(4.00m, 2)));

        ThenEventsInAnyOrder(CinderWolfTradedIn(4.00m, 2), Issued(5.20m));
    }

    [Test]
    public async Task Rounds_each_card_down_to_the_cent()
    {
        await GivenNoEventsFor<Listing>(MossbackBadger);
        await GivenNoEventsFor<StoreCredit>(TheCustomer);

        await WhenInvoked(TradeIn(Phone, MossbackBadgerLine(2.50m, 1)));

        ThenEventsInAnyOrder(MossbackBadgerTradedIn(2.50m, 1), Issued(1.62m));
    }

    [Test]
    public async Task Issues_credit_on_top_of_a_first_prize_awarded_as_it_is_made()
    {
        // The customer has no store credit yet, and a tournament's finish starts it as the trade-in is made.
        var prize = new PrizeAwarded(TheCustomer, FridayNight.FridayThicketId, 6, 13.33m, ShopHost.Now);
        await GivenNoEventsFor<Listing>(CinderWolf);
        await GivenNoEventsFor<StoreCredit>(TheCustomer);

        await using (await AnotherClerk.Starts<StoreCredit>(TheCustomer, prize))
            await WhenInvoked(TradeIn(Phone, CinderWolfLine(4.00m, 2)));

        ThenEventsInAnyOrder(CinderWolfTradedIn(4.00m, 2), Issued(5.20m));
        await ThenAggregate<StoreCredit>(TheCustomer, Specify<StoreCredit>().With(credit => credit.Balance, 18.53m));
    }

    [Test]
    public async Task Refuses_a_trade_in_with_no_customers_phone()
    {
        await GivenNoEventsFor<Listing>(CinderWolf);

        await WhenInvoked(TradeIn("", CinderWolfLine(4.00m, 2)));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_an_empty_stack()
    {
        await WhenInvoked(TradeIn(Phone));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_price_of_zero_or_less()
    {
        await GivenNoEventsFor<Listing>(MossbackBadger);
        await GivenNoEventsFor<Listing>(CinderWolf);

        await WhenInvoked(TradeIn(Phone, MossbackBadgerLine(2.50m, 2), CinderWolfLine(0.00m, 1)));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_count_under_one()
    {
        await GivenNoEventsFor<Listing>(MossbackBadger);
        await GivenNoEventsFor<Listing>(CinderWolf);

        await WhenInvoked(TradeIn(Phone, MossbackBadgerLine(2.50m, 2), CinderWolfLine(4.00m, 0)));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_game_the_shop_does_not_sell()
    {
        await GivenNoEventsFor<Listing>(MossbackBadger);

        await WhenInvoked(TradeIn(Phone, MossbackBadgerLine(2.50m, 2), DriftmoorLine()));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_price_that_is_not_its_listings()
    {
        await GivenEvents<Listing>(MossbackBadger, MossbackBadgerStocked(2.50m, 3));
        await GivenNoEventsFor<Listing>(CinderWolf);

        await WhenInvoked(TradeIn(Phone, MossbackBadgerLine(3.00m, 2), CinderWolfLine(4.00m, 1)));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Answers_over_http()
    {
        await GivenNoEventsFor<Listing>(CinderWolf);
        await GivenNoEventsFor<StoreCredit>(TheCustomer);

        await WhenPosted(TradeIn(Phone, CinderWolfLine(4.00m, 2)), "/trade-ins/credit");

        ThenResponseIs(204);
        ThenEventsInAnyOrder(CinderWolfTradedIn(4.00m, 2), Issued(5.20m));
    }

    [Test]
    public async Task Refuses_over_http_with_its_reason()
    {
        await GivenNoEventsFor<Listing>(CinderWolf);

        await WhenPosted(TradeIn("", CinderWolfLine(4.00m, 2)), "/trade-ins/credit");

        ThenResponseIs(400);
        ThenRefusedWith("A trade-in for store credit needs the customer's phone.");
        ThenNoEvents();
    }

    [Test]
    public async Task Loses_the_race_for_the_customers_credit_with_a_409()
    {
        await GivenNoEventsFor<Listing>(CinderWolf);
        await GivenEvents<StoreCredit>(TheCustomer, new StoreCreditIssued(TheCustomer, AnotherTradeIn, 5.20m, ShopHost.Now));

        await using (await AnotherClerk.Records<StoreCredit>(TheCustomer, new StoreCreditSpent(TheCustomer, 2.50m, ShopHost.Now)))
            await WhenPosted(TradeIn(Phone, CinderWolfLine(4.00m, 2)), "/trade-ins/credit");

        ThenResponseIs(409);
        ThenNoEvents();
        await ThenAggregate<StoreCredit>(TheCustomer, Specify<StoreCredit>().With(credit => credit.Balance, 2.70m));
    }
}
````

## Appendix I — `README.md`

````markdown
# CritterCards

[![CI](https://github.com/erikshafer/CritterCards/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/erikshafer/CritterCards/actions/workflows/ci.yml)
[![License: MIT](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)
[![.NET 11](https://img.shields.io/badge/.NET-11.0-512BD4.svg)](global.json)

An event-sourced reference app for the JasperFx Critter Stack, [Marten](https://martendb.io) and [Wolverine](https://wolverinefx.net) on .NET and PostgreSQL: a trading-card shop's in-store system, modelled with [Event Modeling](https://eventmodeling.org) and built one vertical slice at a time.

- **Where it stands:** twenty slices in four chapters, with 200 specs green. The latest release is [v2.0.0-rc.1](https://github.com/erikshafer/CritterCards/releases/tag/v2.0.0-rc.1), a release candidate, and the four gaps it was released with are closed on `main`.
- **What to expect:** it is backend only. The shop is reached through its HTTP endpoints, there is no till or other UI, and for now it [runs through its specs](#build-it-and-run-the-specs): nothing here is deployed, and there is no `dotnet run` step.
- **Built on:** .NET 11, Marten 10, Wolverine 7, [Alba](https://jasperfx.github.io/alba/) 9, [Bobcat](https://github.com/JasperFx/bobcat) and [TUnit](https://github.com/thomhurst/TUnit), against PostgreSQL 19. Every version is pinned in [`Directory.Packages.props`](Directory.Packages.props).

CritterCards is one shop that sells cards from fictional games such as Thicket and Emberhowl. It covers what happens in the store: stocking and selling singles and sealed product, buying cards back from customers for cash or store credit, and running tournaments from the calendar to their prizes. It uses event sourcing throughout: every fact the shop records is an event in Marten, on PostgreSQL, and its shelves, sales and standings are views built from those events, CQRS style. Every command a clerk sends is a Wolverine handler that is also an HTTP endpoint. Each slice was specified before it was built, and its specs are the measure of whether it works.

## Start here

One slice, read in this order, shows how the whole shop is put together:

1. **The model.** [Chapter 1's Event Model](docs/event-model/chapter-1.md) has four slices, each with its screen, its command or view, its events and its specs as given, when, then.
2. **A slice.** [`SellSingle.cs`](src/CritterCards/Singles/SellSingle.cs) holds Sell a single's command, its event and its handler in one file of about forty lines.
3. **What it decides on.** [`Listing.cs`](src/CritterCards/Singles/Listing.cs) is the aggregate, folded from its stream's events by one `Evolve`.
4. **Its specs.** [`SellSingleSpecs.cs`](tests/CritterCards.Specs/SellSingleSpecs.cs) has six, the race for the last copy included.
5. **The setup.** [`EventStore.cs`](src/CritterCards/EventStore.cs) sets up Marten and its projections, and [`Program.cs`](src/CritterCards/Program.cs) sets up Wolverine.

Every other slice has the same shape. [The slices](#the-slices) below links each one to its file and its specs.

## A slice in code

This is Sell a single, from [`SellSingle.cs`](src/CritterCards/Singles/SellSingle.cs), with its comments left out:

```csharp
public sealed record SellSingle(Guid ListingId);

public sealed record SingleSold(
    Guid ListingId,
    string Game,
    decimal Price,
    DateTimeOffset SoldAt);

public static class SellSingleHandler
{
    public const string NeverStocked = "That listing was never stocked.";

    public const string NoneLeft = "None are left on that listing.";

    public static ProblemDetails Validate(Listing listing) =>
        listing.OnHand < 1
            ? new ProblemDetails { Detail = NoneLeft, Status = 400 }
            : WolverineContinue.NoProblems;

    [WolverinePost("/sales/single"), EmptyResponse]
    public static SingleSold Handle(
        SellSingle command,
        [WriteAggregate(
            LoadStyle = ConcurrencyStyle.Exclusive,
            OnMissing = OnMissing.ProblemDetailsWith400,
            MissingMessage = NeverStocked)] Listing listing,
        TimeProvider clock) =>
        new(listing.Id, listing.Game, listing.Price, clock.GetUtcNow());
}
```

That is the whole slice. Wolverine fetches the listing's stream for exclusive writing and holds it until the sale is saved, refuses a listing that was never stocked, runs `Validate`, then `Handle`, appends the event `Handle` returns, and saves. The handler opens no session, saves nothing itself and has no controller: the one class is a message handler and `POST /sales/single`.

Two of its specs, from [`SellSingleSpecs.cs`](tests/CritterCards.Specs/SellSingleSpecs.cs):

```csharp
[Test]
public async Task Sells_one_at_the_listings_price()
{
    await GivenEvents<Listing>(MossbackBadger, Stocked(3));

    await WhenInvoked(new SellSingle(MossbackBadger));

    ThenEvents(Sold());
}

[Test]
public async Task Refuses_the_sale_that_loses_the_race_for_the_last_copy()
{
    await GivenEvents<Listing>(MossbackBadger, Stocked(1));

    await using (await AnotherClerk.Records<Listing>(MossbackBadger, Sold()))
        await WhenPosted(new SellSingle(MossbackBadger), "/sales/single");

    ThenResponseIs(400);
    ThenRefusedWith("None are left on that listing.");
    ThenNoEvents();
}
```

The first sends the command through Wolverine as a message. The second posts it over HTTP while another clerk's sale of the last copy holds the listing, with [`AnotherClerk`](tests/CritterCards.Specs/AnotherClerk.cs): the sale waits, then is refused with its reason, a 400 and not a 500. Both run against the shop's real host and a real PostgreSQL.

## Build it and run the specs

The specs are how the shop runs for now. They start its real host, [`src/CritterCards/Program.cs`](src/CritterCards/Program.cs), with Alba, and send it commands as messages and over HTTP. Running the host on its own, in a Release build, is parked on the [cut list](docs/cut-list.md) with the trigger that would bring it back.

You need:

- **The .NET SDK 11.0.101, exactly.** [`global.json`](global.json) pins it with roll-forward disabled, so no other version builds the repo.
- **Docker, running.** The specs start PostgreSQL in a container with Testcontainers, from the image `postgres:19.0`, once per run, and remove it when the run ends. Nothing else needs installing.

Then:

```sh
git clone https://github.com/erikshafer/CritterCards.git
cd CritterCards
dotnet build CritterCards.slnx
dotnet test --solution CritterCards.slnx
```

A green run ends with `total: 200` and `succeeded: 200`. The specs take under a minute once the PostgreSQL image is on your machine. CI runs the same build and specs on every pull request and on every push to `main`.

To run one slice's specs, name its spec class:

```sh
dotnet test --solution CritterCards.slnx --treenode-filter "/*/*/SellSingleSpecs/*"
```

The host reads its connection string from `ConnectionStrings:Marten`, which the specs give it.

## What it shows

- **Wolverine's [aggregate handler workflow](https://wolverinefx.net/guide/durability/marten/event-sourcing.html)**, also called the decider pattern, on every command that changes one stream: Wolverine loads the stream's aggregate with `[WriteAggregate]`, the handler's `Validate` refuses with a reason as problem details, and `Handle` returns the events to append. The ids come from the command through `FromMethod` where a slice needs one built from its fields. See [`SellSingle.cs`](src/CritterCards/Singles/SellSingle.cs), and [`StockSingles.cs`](src/CritterCards/Singles/StockSingles.cs) for `FromMethod`.
- **Races decided, not crashed.** Two clerks selling the last copy, taking a tournament's last seat or paying from the same store credit each fetch the stream for exclusive writing. The second waits, then decides on what the first saved, and is refused with its reason as a 400 rather than shown a 500. Handlers that take two streams take them in one lock order across the shop. See [`SellForCredit.cs`](src/CritterCards/Credit/SellForCredit.cs) and [`FinishTournament.cs`](src/CritterCards/Tournaments/FinishTournament.cs).
- **Marten [projections](https://martendb.io/events/projections/), inline and async.** The shelves, store credit and upcoming tournaments are inline single-stream projections, so they are never behind the till: the shelves with `Create` and `Apply` methods in [`ShelfListing.cs`](src/CritterCards/Singles/ShelfListing.cs), and store credit folded by one `Evolve` in [`StoreCredit.cs`](src/CritterCards/Credit/StoreCredit.cs). Today's sales, in [`TodaysSales.cs`](src/CritterCards/Singles/TodaysSales.cs), is an async multi-stream projection that gathers the sales of every listing and sealed listing, and the entry fees of every tournament, into one document a day. The standings, in [`Standings.cs`](src/CritterCards/Tournaments/Standings.cs), are read from the tournament's events when asked for, with `[ReadAggregate]`, and stored nowhere.
- **Views streamed straight from the store** with `StreamMany`, so a GET endpoint sends Marten's stored JSON without deserializing it. See the endpoint at the foot of [`ShelfListing.cs`](src/CritterCards/Singles/ShelfListing.cs).
- **Scheduled messages.** Scheduling a tournament schedules the close of its registration for its start time, kept in Wolverine's durable message store so it survives a restart. See [`ScheduleTournament.cs`](src/CritterCards/Tournaments/ScheduleTournament.cs) and [`CloseRegistration.cs`](src/CritterCards/Tournaments/CloseRegistration.cs).
- **Resiliency.** A message whose handler can't take a stream's lock in time is retried with cooldowns, then moved to the dead letter queue. So is one that loses the race to start a customer's first store credit, such as a tournament's finish beaten by a trade-in, and it then records on top of the winner. See [`Program.cs`](src/CritterCards/Program.cs).
- **Specs in Bobcat's step vocabulary**, on TUnit, against the shop's real host started with Alba, on PostgreSQL in a container started by [Testcontainers](https://dotnet.testcontainers.org/). Bobcat is JasperFx's spec-driven integration testing framework, and each spec class is bound to its slice with `[BobcatSlice]`. See [`ShopSpec.cs`](tests/CritterCards.Specs/ShopSpec.cs), [`ShopHost.cs`](tests/CritterCards.Specs/ShopHost.cs) and [`SpecStore.cs`](tests/CritterCards.Specs/SpecStore.cs).

## The Event Model

Every slice was laid out on an Event Model before it was built. Here is the whole model, with time running down the page: each row is a slice, with the clerk's screen, the command it sends or the view it reads, and the events it records. White is a clerk's screen, blue a command, green a view and orange an event, and the gray block with six sides is an automation, a step the shop takes by itself. The Green beside each slice is its stage: its specs pass. Each chapter's own drawing, left to right as on the canvas, and its specs are in [`docs/event-model`](docs/event-model).

[![CritterCards' Event Model: twenty slices in four chapters, each with its screen, command or view, and events](docs/event-model/event-model.svg)](docs/event-model)

## The slices

Twenty slices in four chapters. Each slice links to its one file in [`src/CritterCards`](src/CritterCards), and each spec class to its one file in [`tests/CritterCards.Specs`](tests/CritterCards.Specs). A refused command records nothing and gives its reason, as a 400 with problem details. A command that succeeds answers 204 with no body.

**Chapter 1, shelf to counter sale:** a single's story, from the shelf to a sale at the counter.

| Slice | Spec class | Specs | Endpoint |
|---|---|---|---|
| [Stock singles](src/CritterCards/Singles/StockSingles.cs) | [`StockSinglesSpecs`](tests/CritterCards.Specs/StockSinglesSpecs.cs) | 8 | `POST /stock/singles` |
| [See the shelf](src/CritterCards/Singles/ShelfListing.cs) | [`ShelfListingSpecs`](tests/CritterCards.Specs/ShelfListingSpecs.cs) | 6 | `GET /shelf` |
| [Sell a single](src/CritterCards/Singles/SellSingle.cs) | [`SellSingleSpecs`](tests/CritterCards.Specs/SellSingleSpecs.cs) | 6 | `POST /sales/single` |
| [See today's sales](src/CritterCards/Singles/TodaysSales.cs) | [`TodaysSalesSpecs`](tests/CritterCards.Specs/TodaysSalesSpecs.cs) | 6 | `GET /sales/today` |

**Chapter 2, sealed product:** unopened packs, boxes, starter decks and prerelease kits, from the shelf to a sale. Today's sales counts them too.

| Slice | Spec class | Specs | Endpoint |
|---|---|---|---|
| [Stock sealed product](src/CritterCards/Sealed/StockSealed.cs) | [`StockSealedSpecs`](tests/CritterCards.Specs/StockSealedSpecs.cs) | 8 | `POST /stock/sealed` |
| [See sealed on the shelf](src/CritterCards/Sealed/SealedShelfListing.cs) | [`SealedShelfSpecs`](tests/CritterCards.Specs/SealedShelfSpecs.cs) | 4 | `GET /shelf/sealed` |
| [Sell sealed product](src/CritterCards/Sealed/SellSealed.cs) | [`SellSealedSpecs`](tests/CritterCards.Specs/SellSealedSpecs.cs) | 6 | `POST /sales/sealed` |

**Chapter 3, trade-ins:** the shop buys a stack of singles from a customer, for cash at 50% of each card's price or for store credit at 65%, and the customer spends that credit at the counter. Copies bought go onto the shelf.

| Slice | Spec class | Specs | Endpoint |
|---|---|---|---|
| [Trade in for cash](src/CritterCards/TradeIns/TradeInForCash.cs) | [`TradeInForCashSpecs`](tests/CritterCards.Specs/TradeInForCashSpecs.cs) | 10 | `POST /trade-ins/cash` |
| [Trade in for store credit](src/CritterCards/TradeIns/TradeInForCredit.cs) | [`TradeInForCreditSpecs`](tests/CritterCards.Specs/TradeInForCreditSpecs.cs) | 12 | `POST /trade-ins/credit` |
| [See store credit](src/CritterCards/Credit/StoreCredit.cs) | [`StoreCreditSpecs`](tests/CritterCards.Specs/StoreCreditSpecs.cs) | 6 | `GET /store-credit/{phone}` |
| [Sell for store credit](src/CritterCards/Credit/SellForCredit.cs) | [`SellForCreditSpecs`](tests/CritterCards.Specs/SellForCreditSpecs.cs) | 13 | `POST /sales/single-for-credit`, `POST /sales/sealed-for-credit` |

**Chapter 4, in-store events:** a Swiss tournament from the calendar to its prizes. Players register for a cash fee or a buy-in of sealed product; registration closes by itself at the start, or the tournament does not fire and the fees are refunded; the shop pairs each round, takes each match's result and keeps the standings; and a cash-fee tournament pays its pool in store credit, shared by match points. Today's sales counts the entry fees, and store credit counts the prizes.

| Slice | Spec class | Specs | Endpoint |
|---|---|---|---|
| [Schedule a tournament](src/CritterCards/Tournaments/ScheduleTournament.cs) | [`ScheduleTournamentSpecs`](tests/CritterCards.Specs/ScheduleTournamentSpecs.cs) | 17 | `POST /tournaments` |
| [See upcoming tournaments](src/CritterCards/Tournaments/UpcomingTournament.cs) | [`UpcomingTournamentsSpecs`](tests/CritterCards.Specs/UpcomingTournamentsSpecs.cs) | 5 | `GET /tournaments` |
| [Register for a tournament](src/CritterCards/Tournaments/RegisterForTournament.cs) | [`RegisterForTournamentSpecs`](tests/CritterCards.Specs/RegisterForTournamentSpecs.cs) | 12 | `POST /tournaments/registrations` |
| [Close registration](src/CritterCards/Tournaments/CloseRegistration.cs) | [`CloseRegistrationSpecs`](tests/CritterCards.Specs/CloseRegistrationSpecs.cs) | 7 | None: a scheduled message, sent when the tournament is scheduled |
| [Pair a round](src/CritterCards/Tournaments/PairRound.cs) | [`PairRoundSpecs`](tests/CritterCards.Specs/PairRoundSpecs.cs) | 17 | `POST /tournaments/rounds` |
| [Report a match](src/CritterCards/Tournaments/ReportMatch.cs) | [`ReportMatchSpecs`](tests/CritterCards.Specs/ReportMatchSpecs.cs) | 15 | `POST /tournaments/matches` |
| [Drop a player](src/CritterCards/Tournaments/DropPlayer.cs) | [`DropPlayerSpecs`](tests/CritterCards.Specs/DropPlayerSpecs.cs) | 13 | `POST /tournaments/drops` |
| [See the pairings and standings](src/CritterCards/Tournaments/Standings.cs) | [`StandingsSpecs`](tests/CritterCards.Specs/StandingsSpecs.cs) | 9 | `GET /tournaments/{id}/standings` |
| [Finish a tournament](src/CritterCards/Tournaments/FinishTournament.cs) | [`FinishTournamentSpecs`](tests/CritterCards.Specs/FinishTournamentSpecs.cs) | 20 | `POST /tournaments/finish` |

Two hundred specs in all.

## What it leaves out

CritterCards is a reference to read and to run through its specs, not a shop's system ready to deploy. It has:

- **No UI.** It is backend only: a clerk's screens are on the Event Model and nowhere else.
- **No host run on its own.** The specs start the host. Running it in a Release build, with production settings, is parked.
- **No sign-in.** Whoever calls an endpoint is the clerk.
- **No payments.** A sale records its price and today's sales adds it up, but nothing is charged and no cash drawer is counted.
- **One shop, in the store.** There is no selling online and no second shop.

Everything parked, such as preorders, a sale of several items and changing a listing's price, is on the [cut list](docs/cut-list.md), each with the trigger that would bring it back. So are the gaps known in what is built, such as two clerks stocking one listing at once.

## How it was built

CritterCards was modelled with Event Modeling: each chapter's screens, commands, events and views were laid out in slices along a timeline before any code was written. Each slice then moved through four stages, Modelled, Declared (in code, with its specs pending), Handed off and Green (its specs pass), and the [state page](docs/state.md) records where each one stands. The Event Model was drawn on a canvas, and each chapter of it is in [`docs/event-model`](docs/event-model), drawn from a snapshot of the canvas.

The work ran in short timeboxes, each planned with points where it could stop and still be worth having. The first version, chapters 1 to 3, was finished on 2026-12-10 and is tagged [v1.0.0](https://github.com/erikshafer/CritterCards/releases/tag/v1.0.0). There, chapters 1 and 2 run on Marten alone, so [comparing it with `main`](https://github.com/erikshafer/CritterCards/compare/v1.0.0...main) shows what moving a slice onto Wolverine changed. The second version, which moved every slice onto Wolverine and added chapter 4, was finished on 2026-12-15, and v2.0.0-rc.1 is its release candidate.

CritterCards was built by Erik Shafer with AI assistance. Specifically, Erik brought the ideas, the high-level design and code examples, then worked with Claude, which drafted the outputs for each step, such as plans, handoffs and decision cards, while Erik made or approved every decision and each one was recorded as a ruling. Each build pass works from a frozen handoff (finished, and never edited again) on its own branch and opens a pull request, and a separate look-over reruns its checks before Erik says yes to the merge. It's worth calling out that the coding passes ran locally on Erik's machine, which has the [Critter Stack AI Skills](https://ai-skills.jasperfx.net/) installed, a commercial product from JasperFX Software LLC. The skills themselves are not in this repo, since they are JasperFX's product. Every handoff, report, retrospective and ruling is kept under [`docs/`](docs), so the reasoning behind each choice can be read alongside the code. [`AGENTS.md`](AGENTS.md) holds the rules the Claude sessions work by.

## Where things are

| Path | Holds |
|---|---|
| [`src/CritterCards`](src/CritterCards) | The shop: one folder for each part of its story and one file for each slice, the event store's setup in `EventStore.cs`, the host in `Program.cs`, and the shop's settings, its time zone and trade-in rates, in `Shop.cs` |
| [`tests/CritterCards.Specs`](tests/CritterCards.Specs) | The specs: one file for each slice, with `SpecStore` for the PostgreSQL container, `ShopHost` for the host and `ShopSpec` for the specs' shared steps |
| [`docs/state.md`](docs/state.md) | Where the project stands: the boxes, the sessions spent, and each slice's stage |
| [`docs/charter.md`](docs/charter.md) | Why the project exists, its scope and its exits |
| [`docs/rulings.md`](docs/rulings.md) | Every decision, one entry each, with when it was made |
| [`docs/glossary.md`](docs/glossary.md) | Every term the docs use |
| [`docs/cut-list.md`](docs/cut-list.md) | What was parked, each with the trigger that would bring it back |
| [`docs/tooling-triggers.md`](docs/tooling-triggers.md) | Tools not built, each with its trigger |
| [`docs/event-model`](docs/event-model) | The Event Model: each chapter drawn as on the canvas, with its slices, specs and open questions, and a snapshot of the canvas it is drawn from |
| [`docs/handoffs`](docs/handoffs) | The frozen instructions each build pass worked from, and its report |
| [`docs/retros`](docs/retros) | One file for each retrospective: what went well, what it taught and what to watch |
| [`docs/brief`](docs/brief) | One page for each of the closed Critter Stack projects CritterCards drew on: domain facts, then past design choices |
| [`scripts`](scripts) | Three single-file C# scripts, run with `dotnet run`: the NuGet check, the state-page rewrite and the Event Model render |
| [`Directory.Packages.props`](Directory.Packages.props) | Every package version, pinned in one place |
| [`AGENTS.md`](AGENTS.md) | The rules the project's Claude sessions work by |

## Further reading

- [Aggregate Handlers and Event Sourcing](https://wolverinefx.net/guide/durability/marten/event-sourcing.html), Wolverine's guide to the workflow every command here uses.
- [Event Modeling with the Critter Stack](https://wolverinefx.net/tutorials/event-modeling.html), Wolverine's tutorial.
- [Projections](https://martendb.io/events/projections/) in Marten's docs.
- [eventmodeling.org](https://eventmodeling.org), where Event Modeling is described.

## Contributing

Questions, ideas and bug reports are welcome as issues. Read [CONTRIBUTING.md](CONTRIBUTING.md) before opening a pull request, and the [Code of Conduct](CODE_OF_CONDUCT.md). Report a security problem privately, as [SECURITY.md](SECURITY.md) says.

## License

MIT. See [`LICENSE`](LICENSE).
````

## Appendix J — `docs/state.md`

````markdown
# State

*Rewritten in place. Kept to one page. `scripts/state-page.cs` rewrites the slice stages and the ledger; the rest is rewritten by hand.*

## Box

Box 6 is open, the last of v2's three, in three sessions, ruled on 2026-12-15. V2 reached its exit that day, with every slice on Wolverine, each command with an HTTP endpoint, chapter 4 run end to end and all 195 specs green at `bde181f`, and box 6 readies CritterCards to be made public. Its deliverable is the repo ready to go public, and its good states, cut from the bottom, are:

1. The public-release files on `main`: the README rewritten for v2, CI on every push to `main`, `SECURITY.md`, `CONTRIBUTING.md`, the Code of Conduct and two issue forms. Met by box 6's first pull request.
2. The four gaps box 5 left, closed in one pass on Erik's PC, with every spec green. Met by box 6, pass 1.
3. Each chapter's Event Model in `docs/`. Met by pull request 54: each chapter drawn in `docs/event-model/` from a snapshot of the canvas, and the whole model on the README.

V2 closes when box 6 does. Making the repo public is Erik's step, after it.

Box 5 is closed, ruled on 2026-12-14, with its one good state met at `fb80b65`, in three sessions: chapter 4, in-store events, built end to end in three passes, every slice Green. With pull requests 43 and 44, the calendar and registration: schedule a tournament, see upcoming tournaments, register for a tournament and close registration, with see today's sales counting entry fees. With pull requests 46 and 47, the night itself: pair a round, report a match, drop a player and see the pairings and standings. With pull requests 49 and 50, finish a tournament, with see store credit counting prizes. Four gaps it left open went into the next box's first handoff, and box 6, pass 1 closed them.

Box 4 is closed, ruled on 2026-12-14, with its deliverable and all six of its good states met, in four of its seven sessions: chapters 1 and 2 on Wolverine, each command with an HTTP endpoint and its specs green, in-store events modelled as chapter 4 and declared, the views on GET endpoints, and chapter 3's trade-ins on the newer idioms.

CritterCards' v1 reached exit when box 3 closed, on 2026-12-10: counter sales and trade-ins run end to end, with every slice's specs green. V2's goal, exit and cap are in `docs/charter.md`. Its backlog is `docs/cut-list.md`, `docs/tooling-triggers.md` and the open items below, each row with its trigger.

## Ledger

| Box | Session | Date | Outcome |
|---|---|---|---|
| 1 | 1 | 2026-12-08 | The PR 1 merge, the pass 2 handoff and pass 2: good state 2 |
| 1 | 2 | 2026-12-08 | The charter cards and pass 3: good state 3 |
| 1 | 3 | 2026-12-08 | The modelling session and the pass 4 handoff |
| 1 | 4 | 2026-12-08 | Pass 4, the pass 5 handoff and pass 5: good states 4 and 5 |
| 1 | 5 | 2026-12-08 | The retrospective, as box 1's close |
| 2 | 1 | 2026-12-08 | The box 2 plan, the pass 1 handoff and pass 1: good state 1 |
| 2 | 2 | 2026-12-08 | The Sell a single handoff and pass 2 |
| 2 | 3 | 2026-12-08 | The PR 13 merge and Sell a single's retrospective: good state 2 |
| 2 | 4 | 2026-12-09 | The See the shelf handoff, pass 3, their merges and See the shelf's retrospective: good state 3 |
| 2 | 5 | 2026-12-09 | The See today's sales handoff, pass 4, their merges and See today's sales' retrospective: good state 4 |
| 2 | 6 | 2026-12-09 | The sealed product modelling session, with sealed product declared: good state 5 |
| 2 | 7 | 2026-12-10 | The sealed product handoff, pass 5, their merges and sealed product's retrospective: good state 6 |
| 3 | 1 | 2026-12-10 | The box 3 plan and box 3's first pull request: good state 1 |
| 3 | 2 | 2026-12-10 | The trade-ins modelling session, with trade-ins declared: good states 2 and 3 |
| 3 | 3 | 2026-12-10 | The trade in for cash handoff, pass 1, their merges and trade in for cash's retrospective: good state 4 |
| 3 | 4 | 2026-12-10 | The store credit handoff, pass 2, their merges and the store credit retrospective: good state 5 |
| 3 | 5 | 2026-12-10 | The box 3 retrospective and the closing pull request, as CritterCards' close |
| 4 | 1 | 2026-12-11 | The v2 plan and box 4's first pull request: good state 1 |
| 4 | 2 | 2026-12-11 | The three Wolverine passes, for chapter 1, chapter 2 and the views, their handoffs and merges: good states 2, 3 and 5 |
| 4 | 3 | 2026-12-12 | The Wolverine move retrospective and the in-store events modelling session, with in-store events declared: good state 4 |
| 4 | 4 | 2026-12-13 | The pass 4 handoff, pass 4, their merges, its retrospective and retrospectives in the repo: good state 6, and box 4's close |
| 5 | 1 | 2026-12-13 | Box 5's plan, the pass 1 handoff, pass 1, their merges and its retrospective |
| 5 | 2 | 2026-12-14 | The pass 2 handoff, pass 2, their merges and its retrospective |
| 5 | 3 | 2026-12-14 | The pass 3 handoff, pass 3, their merges and its retrospective: good state 1, and box 5's close |
| 6 | 1 | 2026-12-15 | The ruling on v2's exit, box 6's plan, box 6's first pull request and the Event Model in `docs/`: good states 1 and 3 |

## Open items

| Item | Trigger |
|---|---|
| WolverineFx.Postgresql, not yet pinned | A project first needs it; it is pinned at the newest on NuGet |
| The PostgreSQL image, `postgres:19.0` | Its next patch or major release; moving it is a ruled step |
| `docs/constraints.md`, carried from Erik's guide | Erik shares the guide |

## Slice stages

Chapter 1 tells a single's story, from shelf to counter sale, in four slices. Chapter 2 tells sealed product's, in three new slices, and changes See today's sales so that it counts sealed product sold too. Chapter 3 tells trade-ins', in four new slices, and changes See the shelf so that it counts copies traded in. Chapter 4 tells in-store events', a tournament from the calendar to its prizes, in nine new slices, and changes See store credit so that it counts prizes and See today's sales so that it counts cash entry fees. Each row gives the stage of the slice's latest change.

| Slice | Spec class | Stage |
|---|---|---|
| Stock singles | `StockSinglesSpecs` | Green |
| See the shelf | `ShelfListingSpecs` | Green |
| Sell a single | `SellSingleSpecs` | Green |
| See today's sales | `TodaysSalesSpecs` | Green |
| Stock sealed product | `StockSealedSpecs` | Green |
| See sealed on the shelf | `SealedShelfSpecs` | Green |
| Sell sealed product | `SellSealedSpecs` | Green |
| Trade in for cash | `TradeInForCashSpecs` | Green |
| Trade in for store credit | `TradeInForCreditSpecs` | Green |
| See store credit | `StoreCreditSpecs` | Green |
| Sell for store credit | `SellForCreditSpecs` | Green |
| Schedule a tournament | `ScheduleTournamentSpecs` | Green |
| See upcoming tournaments | `UpcomingTournamentsSpecs` | Green |
| Register for a tournament | `RegisterForTournamentSpecs` | Green |
| Close registration | `CloseRegistrationSpecs` | Green |
| Pair a round | `PairRoundSpecs` | Green |
| Report a match | `ReportMatchSpecs` | Green |
| Drop a player | `DropPlayerSpecs` | Green |
| See the pairings and standings | `StandingsSpecs` | Green |
| Finish a tournament | `FinishTournamentSpecs` | Green |

## Pinned list

Empty.
````

---

## Report skeleton

The pass writes `docs/handoffs/box-6-pass-1-report.md` in this form. Plan and Projected spend are committed before the work starts; the rest is written after it.

````markdown
# Box 6 · pass 1 — report

## Plan

1. <Each step, in order.>

## Projected spend

- **Wall-clock:** <estimate, taken from the last like pass's actual, which it names>
- **Compute:** <estimate>
- **Erik's attention:** <estimate>
- **Context and tokens:** <estimate>
- **The record:** <files, commits, pull requests>
- **Scope:** <what the pass touches>
- **Account usage:** <estimate>

## Task

<What was done, with commits.>

## Role

<How the role was kept.>

## Context

<What the context held, and anything in it that turned out not to be true.>

## Constraints

<How each constraint was kept.>

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| <hh:mm:ss> | `<skill>` | <files> | Nothing | <finding> |

## Summary

### Verified

1. **<Check name>.** <One line on the result.>

```text
$ <command>
<full output>
$ echo $?
<its exit code, where the check names one>
```

### Deviations

1. <One departure, or one choice the handoff left open, and why.>

### Spent against projected

- **Wall-clock:** <actual, against projected>
- **Compute:** <actual, against projected>
- **Erik's attention:** <actual, against projected>
- **Context and tokens:** <actual, against projected>
- **The record:** <actual, against projected>
- **Scope:** <actual, against projected>
- **Account usage:** <actual, against projected>
````
