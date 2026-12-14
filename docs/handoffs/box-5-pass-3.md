# Box 5 · pass 3 — finish a tournament, green

*Drafted 2026-12-14 (US Central and UTC) on Erik's PC, after box 5, pass 2 went Green (pull request 47) and its retrospective (pull request 48), with two questions put to Erik on cards while it was drafted. Frozen when it merges to `main` on Erik's yes. Not edited after that; a revised handoff is a new file. Branch: `box-5/pass-3-finish-and-prizes`. Base: `main` at the commit that adds this file. What `AGENTS.md` and `docs/rulings.md` say stands; this handoff names only how its pass differs.*

## Task

Build the end of a tournament: the clerk finishes it, and a cash-fee tournament pays its prize pool in store credit.
- Finish a tournament gets a handler in Wolverine's aggregate handler workflow that answers `POST /tournaments/finish`. It takes the tournament with an exclusive fetch, then the credit stream of each player it pays, with an exclusive fetch, one at a time, in order of customer id, and records `TournamentFinished` on the tournament and a `PrizeAwarded` on each paid player's credit, in one save.
- A tournament whose drops leave fewer than two players still in finishes once every round paired is reported, and pays on the match points earned.
- Store credit folds `PrizeAwarded`, and its projection names it with `IncludeType`.
- The six gaps the pass 2 look-overs found in the specs of pair a round, report a match and the standings get a spec each, and the third tiebreaker gets one. `PairRound.cs`'s summary stops saying "no rematches".
- TUnit moves to 1.93.0, the newest on NuGet.

When the pass is done:
- The 23 specs of the two slices pass: 17 for finish a tournament and 6 for see store credit. Nineteen of them did not pass before: the 15 that were pending and four new ones.
- Six new specs pass for pair a round, report a match and the standings, and the other 166 specs that passed before stay green: 195 passing in all, none skipped.
- Finish a tournament and See store credit move to Green with the state-page rewrite.

This pass is mechanical. Every file it writes is given below, word for word, and every check below was run on these exact files before the freeze.

**First:** commit `docs/handoffs/box-5-pass-3-report.md` holding only `## Plan` and `## Projected spend` (the seven currencies that the glossary's "Spend" names). Box 5, pass 2 placed fourteen files and ran four state-page commands in about 7 minutes of work to its pull request, and about 13 in all; this pass places ten and runs two, so project the wall-clock from its report's actual.

**Then check Docker.** This pass runs in a Remote Control session on Erik's PC, in `C:\Code\CritterCards`. Every command in this handoff runs there in Git Bash, at the repo root. The specs need a running Docker engine, because Testcontainers starts PostgreSQL in it; Docker Desktop provides it on Erik's PC. Run:

```sh
docker info --format '{{.ServerVersion}}'
```

It prints a version number. If it prints an error, ask Erik in the thread to start Docker Desktop, and go on once it runs. That is not a stop. Do not install or reconfigure Docker.

**Then place the files.** Each appendix holds one file's full text, between a line of four backticks with a language tag and the next line of four backticks. Run the command below at the repo root, as a shell command at the prompt, once for each appendix, with `X` the appendix letter and `FILE` the file's path. Every appendix replaces a file already there. Run no `dotnet new`, `dotnet add` or `dotnet sln` command, and write no script file.

```sh
awk -v h="## Appendix X " 'index($0,h)==1{f=1;next} f&&/^````/{if(o)exit;o=1;next} f&&o{print}' docs/handoffs/box-5-pass-3.md > FILE
```

| Appendix | File | Change |
|---|---|---|
| A | `Directory.Packages.props` | TUnit moved to 1.93.0 |
| B | `src/CritterCards/Credit/StoreCredit.cs` | `PrizeAwarded` folded and named with `IncludeType` |
| C | `src/CritterCards/Tournaments/FinishTournament.cs` | Its handler, the prizes, and `POST /tournaments/finish` |
| D | `src/CritterCards/Tournaments/PairRound.cs` | The summary says "no rematch while any other pairing is left" |
| E | `tests/CritterCards.Specs/FridayNight.cs` | Riley and Quinn by name, an entry for a tournament under way, the night of eight players, and prizes |
| F | `tests/CritterCards.Specs/FinishTournamentSpecs.cs` | Seventeen specs in Bobcat's step vocabulary, on `ShopSpec` |
| G | `tests/CritterCards.Specs/StoreCreditSpecs.cs` | Its two pending specs written, reading prizes |
| H | `tests/CritterCards.Specs/PairRoundSpecs.cs` | A round ahead of the next refused, and a round already paired refused with its matches reported |
| I | `tests/CritterCards.Specs/ReportMatchSpecs.cs` | A slip of 2-2 and a negative game count refused |
| J | `tests/CritterCards.Specs/StandingsSpecs.cs` | The latest round's tables, each share to four places, and the third tiebreaker |

**Then update the state page.** Run these two commands at the repo root. They are the state-page rewrite: each changes one row of the slice stages from Handed off to Green. The state page has no appendix; check 2's hash says whether the commands wrote what the freeze expects.

```sh
DOTNET_NOLOGO=1 DOTNET_CLI_TELEMETRY_OPTOUT=1 dotnet run scripts/state-page.cs -- stage "Finish a tournament" Green
DOTNET_NOLOGO=1 DOTNET_CLI_TELEMETRY_OPTOUT=1 dotnet run scripts/state-page.cs -- stage "See store credit" Green
```

Commit the ten files and the state page, in one or more commits, staging by path.

**Then run the skills.** Once the files are placed and checks 1 to 8 have come out as below, run each of the four JasperFx AI skills that Constraints names over the files it names there, as a review. Log each run in the report, and report what each finds under Context. A finding changes no file.

**Done when.** Checks that are commands go into the report's Verified, each as the command and its full output, as the charter's Oracle requires. The rest are for the look-over to judge.
- Run every `dotnet` command with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set, so its output holds no first-run banner.
- Where a check names an exit code, show it as `$ echo $?` and its output, run in the same shell straight after the command.
- `BASE` is the hash of the base commit: the commit on `main` that adds this handoff. Use the hash itself, never a local `main`, which may be behind, and name it in the report.
- Where a check gives the lines a command must print, compare them with `diff --strip-trailing-cr`, so Windows line endings are not a difference.
- Checks 1 to 8 are commands, run at the repo root after the files are committed. Checks 9 to 11 are for the look-over.

1. `git diff --name-only BASE...HEAD` prints exactly these 12 paths, and nothing else: `Directory.Packages.props`, `docs/handoffs/box-5-pass-3-report.md`, `docs/state.md`, `src/CritterCards/Credit/StoreCredit.cs`, `src/CritterCards/Tournaments/FinishTournament.cs`, `src/CritterCards/Tournaments/PairRound.cs`, `tests/CritterCards.Specs/FinishTournamentSpecs.cs`, `tests/CritterCards.Specs/FridayNight.cs`, `tests/CritterCards.Specs/PairRoundSpecs.cs`, `tests/CritterCards.Specs/ReportMatchSpecs.cs`, `tests/CritterCards.Specs/StandingsSpecs.cs`, `tests/CritterCards.Specs/StoreCreditSpecs.cs`.
2. The command below prints exactly the hashes below it. `-t` makes Git Bash print two spaces before each path, as Linux does. A mismatch means a file is not its appendix, or the state page is not what the commands write. It is a stop, not a fix by hand.

```sh
sha256sum -t Directory.Packages.props src/CritterCards/Credit/StoreCredit.cs src/CritterCards/Tournaments/FinishTournament.cs src/CritterCards/Tournaments/PairRound.cs tests/CritterCards.Specs/FridayNight.cs tests/CritterCards.Specs/FinishTournamentSpecs.cs tests/CritterCards.Specs/StoreCreditSpecs.cs tests/CritterCards.Specs/PairRoundSpecs.cs tests/CritterCards.Specs/ReportMatchSpecs.cs tests/CritterCards.Specs/StandingsSpecs.cs docs/state.md
```

```text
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

3. The command below prints nothing and exits 1: the five spec classes use no TUnit assert, no `SpecStore` helper but its key and its store, and no pending `throw`; and the finish's handler and the store credit's projection return no `MartenOps` side effect and have no `Create` or `Apply`.

```sh
git grep -nE 'Assert\.That|SpecStore\.(Given|EventsOf|EventCount)|NotImplementedException|MartenOps|MediatorOnly|\b(Create|Apply)\(' -- tests/CritterCards.Specs/FinishTournamentSpecs.cs tests/CritterCards.Specs/StoreCreditSpecs.cs tests/CritterCards.Specs/PairRoundSpecs.cs tests/CritterCards.Specs/ReportMatchSpecs.cs tests/CritterCards.Specs/StandingsSpecs.cs tests/CritterCards.Specs/FridayNight.cs src/CritterCards/Tournaments/FinishTournament.cs src/CritterCards/Credit/StoreCredit.cs
```

4. `git diff -U0 BASE...HEAD -- docs/state.md | grep '^[-+]|'` prints exactly these four lines, in this order: the state page changed in the rows of the two slices, and nowhere else.

```text
-| See store credit | `StoreCreditSpecs` | Handed off |
+| See store credit | `StoreCreditSpecs` | Green |
-| Finish a tournament | `FinishTournamentSpecs` | Handed off |
+| Finish a tournament | `FinishTournamentSpecs` | Green |
```

5. `dotnet build CritterCards.slnx` exits 0, and its last lines say `0 Warning(s)` and `0 Error(s)`.
6. `dotnet test --solution CritterCards.slnx` exits 0, and its summary says `total: 195`, `failed: 0`, `succeeded: 195` and `skipped: 0`.
7. `dotnet test --solution CritterCards.slnx --output Detailed | grep -E '^(passed|skipped|failed) ' | sed 's/ (.*//' | sort` prints the 195 lines below: all pass, and none is skipped or fails. A name shows more than once where specs of different slices share it. Against the list pull request 47 left, the 15 specs that were skipped pass, and ten specs are new: `Pays_on_points_earned_once_drops_leave_fewer_than_two_players`, `Pays_a_prize_on_top_of_a_sale_for_credit_made_as_it_finishes`, `Pays_on_a_result_reported_as_it_finishes` and `Refuses_a_tournament_still_open_for_registration` for finish a tournament; `Refuses_a_round_ahead_of_the_next` for pair a round; `Refuses_a_slip_of_2_2` and `Refuses_a_negative_game_count` for report a match; and `Shows_the_latest_rounds_tables`, `Shows_each_share_to_four_places` and `Breaks_ties_by_opponents_game_win` for the standings. No spec is renamed or removed.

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

8. `dotnet run scripts/nuget-check.cs` exits 0 and prints the lines below. A line that differs only in a version NuGet gained since the freeze, stable or prerelease, is a finding when the check exits 0 and every floor is met. Name it under Context in the report, not as a numbered deviation. It is not a stop.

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
```

9. The CI workflow ran on the pull request, and its check passed. The report names the run at the last commit pushed before its Summary was written, since a report cannot name the run that its own commit starts. The look-over names the run at the pull request's head.
10. The report is complete. After `## Projected spend` come this handoff's four headings (Task, Role, Context, Constraints), with what was done under each, and the skills log under Constraints. Then comes `## Summary`, with exactly `### Verified`, `### Deviations` and `### Spent against projected`. Verified holds every check that is a command, each as its command and output. Formatting this handoff does not specify (blank lines, commit messages, the pull request's title) is not a deviation.
11. A pull request is open from the branch to `main`. Its body is the report's Summary.

## Role

You are placing code and records for an owner who ruled every choice in them, on cards or in the thread, and whose yes on this handoff's pull request froze this code. Every word is given. Place it, check it, review it with the named skills, and report anything that did not go as written. Do not reword, reorder or improve anything in the appendices, and do not write behaviour beyond them: no other record, handler, endpoint, projection, setting or spec changes. A skill's finding is reported, not acted on. If a line looks wrong, place it as written and say so in a numbered deviation.

## Context

**Why this pass.** It is the last of box 5's three passes, as Erik ruled on a card while box 5, pass 1's handoff was drafted: "Three passes, your lean." Pass 3 is finish a tournament, with store credit counting prizes. When it is Green, every slice of chapter 4 is Green.

**Decided before this pass.** All of these are in `docs/rulings.md` at the commit that adds this handoff.
- The in-store events modelling session's rulings on chapter 4: a cash-fee tournament pays its whole pool of entry fees in store credit, shared in proportion to match points, each prize rounded down to the cent; a buy-in tournament pays no prize; a player who dropped is paid on the match points they earned; and a prize is `PrizeAwarded` on the player's credit stream, naming the tournament and the match points it pays for.
- Box 4, pass 1's rulings on the exclusive fetch, `ShopSpec`, `WhenInvoked` and `AnotherClerk`; box 4, pass 4's on store credit's one `Evolve`, its `IncludeType` list, and why a credit stream is appended to through a fetch for writing, never `MartenOps.Append`; box 5, pass 1's on the tournament's stream, its handlers' exclusive fetches and the retry on a lock timeout; and box 5, pass 2's on `Tournament`, `Swiss` and the standings.
- The ruling of pull request 39 that `ShopSpec` keeps `FailOnAWrongStep` and that no spec reads an inline view with `ThenReadModel`, until Bobcat ships the fixes. Neither fix has shipped: Bobcat.TUnit and WolverineFx.Bobcat are still at 1.3.8 and 7.1.1 on NuGet.
- Two questions put to Erik on cards while this handoff was drafted, each with the option Claude recommended first: how a tournament ends when drops leave fewer than two players, and how a finish takes the players' store credit. Each is named below where it applies.
- The rulings this handoff proposes, which its freeze rules: the pin, the finish, store credit's prizes, the specs, the gaps' specs and the stages, as below.

The pull request that adds this handoff also set finish a tournament and see store credit to Handed off, wrote the glossary's entries for a lock order, a prize and a race spec, and brought its entries for finish and the store credit balance in line. The two rows read Handed off when this pass starts.

**How the pin moves.** TUnit moves from 1.92.1 to 1.93.0, the newest on NuGet, checked on 2026-12-14 UTC with `scripts/nuget-check.cs`. Bobcat.TUnit 1.3.8 needs TUnit.Core 1.74.0 or later, met. Every other pin is already the newest on NuGet.

**How a tournament finishes.** `FinishTournamentHandler` takes the tournament as `[WriteAggregate(LoadStyle = ConcurrencyStyle.Exclusive, OnMissing = OnMissing.ProblemDetailsWith400)]`, with pass 1's message for a tournament never scheduled. `RefusalOf` gives the reason it cannot finish, used by `LoadAsync` and by `Validate`. Its refusals, in order:
- a tournament already finished, "That tournament is already finished.";
- one that did not fire, "That tournament did not fire.";
- any other stage but `RegistrationClosed`, "That tournament's registration is still open."; the guard checks for the stage it requires and refuses every other, as box 5, pass 2's guards do;
- a match of the last round paired unreported, "Every match of round N must be reported first.";
- a round still to pair while two or more players are still in, "Round N is still to pair."

The last line is the first card's answer: option 1, the option Claude recommended. When drops leave fewer than two players still in, pair a round refuses the next round, so before this pass such a tournament could neither pair nor finish. It now finishes once every round paired is reported, and pays on the match points earned, the dropped players' included. The others were giving a lone player a bye for each round left, which pays 3 match points a round for matches never played, out of the dropped players' prizes, and changes pair a round's ruled refusal; and letting the clerk finish whenever the last round paired is reported, which drops a declared refusal and lets a slip of the finger end a tournament with rounds to play, and pay it out.

**How the prizes are paid.** `Prizes.Of` ranks the players with `Swiss.Rank`, dropped or not, and pays each player with match points the pool times their match points over all the match points, rounded down to the cent, in order of customer id. The pool is `Tournament.CashFeesPaid`, every cash fee paid, which is $0.00 for a free tournament and for a buy-in, so neither pays a prize. `TournamentFinished` records the pool. What rounding leaves stays with the shop: $0.03 of the night's $80.00.

**How a finish takes the players' credit.** `LoadAsync` fetches the credit stream of each player `Prizes.Of` pays, with `FetchForExclusiveWriting<StoreCredit>`, one at a time, in order of customer id, into `PrizeCredit`, and none if `RefusalOf` refuses. `Handle` appends each `PrizeAwarded` to its stream and returns `TournamentFinished`, which Wolverine appends to the tournament; Wolverine saves once. This is the second card's answer: option 1, the option Claude recommended.
- The lock order: every handler takes a tournament before a sealed listing (register for a tournament) or a player's credit (finish); a listing or sealed listing before a customer's credit (the sales for store credit); and credit streams among themselves by customer id (finish). No handler takes them in another order, so no two can each wait on the other. Trade in for store credit fetches the customer's credit without a lock, as ruled, so it takes no part in the order: a trade-in that meets a finish holding the customer's credit waits at its save and is refused with a 409, as it is by a sale.
- Marten has no `FetchManyForExclusiveWriting`: `marten-aggregate-handler-workflow` says exclusive fetches stay one at a time because several locks taken in an order the caller chooses is a deadlock waiting to happen. The order of customer ids is the same in every finish, so two finishes paying one player cannot deadlock.
- A sale for store credit that holds a player's credit as the finish reaches it makes the finish wait, then pay the prize on top: "Pays a prize on top of a sale for credit made as it finishes" claims it, and that the stored balance is right after.
- The others were fetching the credit without a lock, which turns a sale saving at the same moment into a 409 for the whole finish, to be pressed again; and one `AwardPrize` message for each player, each in a save of its own, which leaves a moment when a tournament is finished and not paid, and adds a message, a handler and its specs.
- A player who has never had store credit has no credit stream yet, so there is no row to lock: a finish and a trade-in for store credit that start that player's stream at the same moment meet at the save, and one of them fails there. `critterstack-troubleshooting-concurrency` found it; it is rare, and no spec covers it.
- A lock wait that runs out raises `StreamLockedException`. As a message, the finish is tried again by box 5, pass 1's retry policy, which pass 1 measured on the tournament's lock; over HTTP, it gets the answer of Wolverine's concurrency middleware, which the cut list parks.

**How store credit counts prizes.** `StoreCreditProjection` folds `PrizeAwarded` in its one `Evolve`, adding the prize to the balance, and names it with `IncludeType`, beside `StoreCreditIssued` and `StoreCreditSpent`. Measured while drafting: with `PrizeAwarded` left off the list, the specs that arrange it with `GivenEvents` still pass, and the two finish specs that read the stored balance after a save through a fetch for writing fail. With `StoreCreditIssued` or `StoreCreditSpent` left off, eight and three specs fail. Each of the three has specs that fail without it, as the retrospectives ask.

**How the specs run.** The five spec classes each derive from `ShopSpec`, take `ShopHost` through `[ClassDataSource<ShopHost>(Shared = SharedType.PerTestSession)]`, and carry `[NotInParallel(SpecStore.NotInParallelKey)]`. `ShopSpec`, `ShopHost`, `SpecStore` and `AnotherClerk` do not change. `FridayNight` gains Riley and Quinn by name; `Underway` and `BothRoundsPlayed` take an entry, $10.00 unless another is given; and it gains Friday Thicket's eight players with two of three rounds played, the night with all three, `Finished` with its prize pool, and `Prize`.
- The night: Robin ends 3-0; Casey, Alex and Riley 2-1; Sam, Morgan and Jordan 1-2; and Quinn 0-3: 36 match points and $80.00, so Robin is paid $20.00, each 2-1 $13.33 and each 1-2 $6.66. Casey's, Alex's and Riley's opponents won 66.67%, 55.56% and 44.33% of their matches, so "Pays equal records equally" fails a finish that pays by place.
- The specs keep the names they were declared with, and no spec is removed. Four are new for finish a tournament: "Pays on points earned once drops leave fewer than two players", for the first card; "Pays a prize on top of a sale for credit made as it finishes" and "Pays on a result reported as it finishes", a race spec on a player's credit and one on the tournament, as the retrospectives ask of each stream a command writes; and "Refuses a tournament still open for registration", so each refusal reason has a spec.
- "Refuses a tournament already finished", "Refuses a tournament that did not fire" and "Refuses a tournament still open for registration" post over HTTP and claim their reason, since any one of their guards left out is refused anyway by the stage catch-all, which a spec of a message cannot tell apart. The rest send a message and claim `ThenCommandRefused`.
- "Awards no credit for a buy-in tournament" runs Friday Thicket with a buy-in of 3 Wildwood booster packs, in place of Wildwood Draft, so it can use the night's helpers, which are Friday Thicket's.
- "Rounds each prize down to the cent" adds up the store credit kept for every customer, $79.97, with an own step, as does the race spec for one player's.
- See store credit's two pending specs are written as declared, reading `GET /store-credit/{phone}`.

**The gaps the pass 2 look-overs found.** Each was a change made by hand that left every spec green, though the code was right. Each now has a spec, on a slice that stays Green:
- shares not rounded: "Shows each share to four places", where a 2-1 match gives shares of two thirds;
- a 2-2 slip accepted: "Refuses a slip of 2-2";
- the standings showing round 1's tables: "Shows the latest round's tables";
- a round paired ahead of the next: "Refuses a round ahead of the next";
- negative game counts: "Refuses a negative game count";
- the check for the next round, which "Refuses a round already paired" passed only because the check for an unreported match refused first: that spec now has round 1's matches reported, so nothing else refuses it.
- The third tiebreaker, opponents' game-win share, which pass 2's handoff found unguarded, is reachable: "Breaks ties by opponents' game-win" was found by a search over random results while drafting. Sam and Robin are level on match points, opponents' match-win share and game-win share; Sam's opponents won more of their games, so Sam ranks first though Robin registered earlier.
- `PairRound.cs`'s summary says "no rematch while any other pairing is left", the ruled wording, as `Swiss.cs` already does. Searched while drafting: no appendix keeps "no rematches".

**Not in this pass.**
- No change to `global.json`, either `.csproj`, `CritterCards.slnx` or the CI workflow.
- None of these is touched: `Program.cs`, `EventStore.cs`, `Tournament.cs`, `Swiss.cs`, `Standings.cs`, the handlers of passes 1 and 2 but the summary of `PairRound.cs`, everything under `src/CritterCards/Sealed/`, `src/CritterCards/Singles/` and `src/CritterCards/TradeIns/`, the files under `src/CritterCards/Credit/` but `StoreCredit.cs`, `ShopSpec.cs`, `ShopHost.cs`, `SpecStore.cs`, `AnotherClerk.cs`, and every spec class but the five of this pass.
- No spec of the retry on a lock timeout, and no spec of two finishes paying one player at once, which is guarded by the lock order, not a spec. Over HTTP, a lock that times out stays parked on the cut list.
- The ledger on the state page is not touched; the coordinator adds the sessions as Erik counts them.
- No change to `README.md`, `AGENTS.md`, `docs/charter.md`, `docs/constraints.md`, `docs/cut-list.md`, `docs/glossary.md`, `docs/rulings.md`, `docs/tooling-triggers.md` or `docs/handoffs/template.md`. The pull request that adds this handoff wrote this pass's rulings and glossary entries.
- The canvas is not touched here. When the two slices go Green, the retrospective's thread brings them in line, with the four new specs, the declared spec whose tournament changed, and the first card's answer.
- The open items on `docs/state.md` stay open.

**Checked before the freeze**, on 2026-12-14 UTC on Erik's PC, on SDK 11.0.101 with Docker 29.10.1. In a scratch clone of `main` at `765bfdc`, with this handoff's companion changes to the docs made, these exact files were placed and the state-page commands run as above. They gave every output above: the build had no warnings, `codegen test` compiled every chain, and `dotnet test` reported 195 specs, all passing. The full suite then ran 20 more times in a row, the same each time; no spec failed on a repeat run. Each of these changes, made one at a time to the placed files and then undone, failed the specs named:
- the credit fetched without a lock, `Pays_a_prize_on_top_of_a_sale_for_credit_made_as_it_finishes`; the tournament fetched without a lock, `Pays_on_a_result_reported_as_it_finishes`;
- `PrizeAwarded` off the `IncludeType` list, `Pays_a_prize_on_top_of_a_sale_for_credit_made_as_it_finishes` and `Rounds_each_prize_down_to_the_cent`; `PrizeAwarded` not folded, those two, `Counts_prizes` and `Spends_prize_credit_like_any_other`; `StoreCreditIssued` off the list, eight specs; `StoreCreditSpent` off it, three;
- prizes rounded to the nearest cent, four specs, among them `Shares_the_pool_by_match_points`; players with no match points paid $0.00, five; prizes paid by place, 50%, 25%, 12.5% and 12.5% to the top four, eight, among them `Pays_equal_records_equally`; the pool recorded as what was paid, `Shares_the_pool_by_match_points` and `Pays_on_a_result_reported_as_it_finishes`;
- no early finish when drops leave fewer than two players, `Pays_on_points_earned_once_drops_leave_fewer_than_two_players`; no check for a round still to pair, `Refuses_to_finish_with_a_round_still_to_pair` and `Refuses_over_http_with_its_reason`; none for a match unreported, `Refuses_to_finish_with_a_match_unreported`; each of the three stage guards left out, its own refusal spec;
- shares not rounded, `Shows_each_share_to_four_places` and `Breaks_ties_by_opponents_game_win`; a 2-2 slip accepted, `Refuses_a_slip_of_2_2`; negative game counts accepted, `Refuses_a_negative_game_count`; the standings showing round 1's tables, `Shows_the_latest_rounds_tables`; no check for the next round, `Refuses_a_round_already_paired` and `Refuses_a_round_ahead_of_the_next`; no third tiebreaker, `Breaks_ties_by_opponents_game_win`.

Two changes stayed green, and neither can be seen by a spec of one finish: the credit fetched in order of place, not of customer id, which only two finishes paying the same players in opposite orders could catch, with a deadlock; and the credit fetched for a finish that is then refused, which only holds the locks a moment longer.

The code Wolverine generates for the finish was read with `codegen-preview`: it fetches the tournament for exclusive writing, stops on a tournament never scheduled, runs `LoadAsync`, then `Validate`, then `Handle`, appends the `TournamentFinished` it returns to the tournament, and saves once.

**Skills run while drafting.** The JasperFx AI skills on Erik's PC, run by the thread that wrote this handoff. None was copied or committed.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 2026-12-14 20:33:17 | `critterstack-sdd-bobcat-authoring` | The plan for the specs of finish a tournament and the refusal specs | Nothing | `ThenRefusedWith` reads only an HTTP act's refusal: after a message, a refusal is claimed with `ThenCommandRefused`, so a spec that claims a reason posts over HTTP. `ThenEventsOn` and `ThenNoEventsOn` claim one stream's events, or none; `ThenEventsInAnyOrder` claims every stream's together. |
| 2026-12-14 20:39:28 | `critterstack-troubleshooting-concurrency` | The finish's exclusive fetches and the lock order, against the sales for store credit and the registration | Nothing | The order is sound: one order everywhere, so no cycle. A lock wait that runs out raises `StreamLockedException`, which the host's retry policy for messages catches, as box 5, pass 1 measured. A player with no credit stream yet has no row to lock, so a finish and a trade-in starting that stream at once meet at the save: rare, a finding. |
| 2026-12-14 20:39:40 | `marten-aggregate-handler-workflow` | `FinishTournament.cs`: the tournament by `[WriteAggregate]`, the players' credit fetched in `LoadAsync`, one save | Nothing | Sound with one save. Marten has no `FetchManyForExclusiveWriting` on purpose: exclusive fetches stay one at a time, in an order the caller chooses. Read the generated code with `codegen-preview` and compiled every chain with `codegen test`, both as the handoff describes. |

**From earlier reports**, still true where they apply on Erik's PC. None of these is a deviation, and none is to be worked around:
- A GitHub tool may append a footer to a pull request body it writes, and the platform may put an attribution header on top of it. The look-over thread keeps any header and footer out of the squash commit, and the squash merge carries Erik's name.
- The session may name its own working branch, `claude/project-thread-…`; the pass uses the branch this handoff names.
- CI runs only on a pull request, so the pass may open its pull request with a placeholder body and then set the body to the report's Summary.
- Any version NuGet gained since the freeze is a finding, not a deviation, when the NuGet check exits 0 and every floor is met.
- A `dotnet` command may log that it could not reach Microsoft's telemetry hosts. The environment variables above turn that off; if it shows anyway, it is not a deviation.
- The specs' host logs "The async daemon is disabled" at startup: Marten's own daemon is off because Wolverine runs it. It is not a deviation.
- Typing the placement command once inside a shell function, with `X` and `FILE` as its two arguments, is fine.
- Running `sha256sum -c` against the hashes above before check 2 is fine.
- Saving a check's output to a file outside the repo, to read it or to paste it into the report, is fine. Passes 1 and 2 each named it as a deviation.
- To show an exit code, capture it straight after the command, before anything else prints.
- Requesting Erik's review on the pull request may not take, since he is its author on GitHub; assigning him is enough.
- A skill review may read the code Wolverine generates, with `dotnet run --no-build --project src/CritterCards -- wolverine-diagnostics codegen-preview` or `codegen test`, and `ConnectionStrings__Marten` set in the shell to a placeholder for a server that does not exist, writing the previews outside the repo. It changes no file. `dotnet run -- describe` prints the shell's environment; do not run it.
- The report's "The record" counts every commit on the branch, its own last one included, from `git log --oneline BASE..HEAD` once that commit is made.
- After a file is restored over a changed one, a build may skip it, since the restored file can be older than the last build; touch it first.
- After the pin moves, the first build restores TUnit 1.93.0 from NuGet.

## Constraints

- Touch nothing this handoff does not name.
  - No behaviour beyond the appendices: no other handler, endpoint, projection, event record or setting changes.
  - No change to any spec, `ShopSpec`, `ShopHost`, `SpecStore` or `AnotherClerk` beyond Appendices E to J.
  - No package reference beyond Appendix A, no change to the CI workflow, no skill file and no `.claude/` folder.
  - No change to `README.md`, `AGENTS.md`, `docs/charter.md`, `docs/constraints.md`, `docs/cut-list.md`, `docs/glossary.md`, `docs/rulings.md`, `docs/tooling-triggers.md` or `docs/handoffs/template.md`.
  - The two state-page commands are run once each, as above, and the state page is changed in no other way.
- Use the JasperFx AI skills this handoff names, only to review the frozen code once it is placed and checks 1 to 8 have come out as above:
  - `marten-aggregate-handler-workflow`, over `FinishTournament.cs` and `StoreCredit.cs`;
  - `wolverine-http-marten-integration`, over the endpoint `POST /tournaments/finish`;
  - `critterstack-troubleshooting-concurrency`, over the finish's exclusive fetches, the lock order and the two race specs;
  - `critterstack-sdd-bobcat-authoring`, over the five spec classes and `FridayNight.cs`.

  Log each run in the report's skills log, under Constraints. A skill's finding is reported under Context; it changes no file. Never copy, upload or commit the skills.
- Do not edit this file. Do not merge. Commit messages and the pull request body carry no AI attribution.
- Every departure from this handoff, and every choice it left open, is one numbered deviation in the report.
- **Stop clause.** Stop if:
  - a check cannot run at all (no SDK, or Docker still not running once Erik has been asked);
  - a hash does not match after placing a file with the command above, or after running the state-page commands;
  - check 3 prints a line;
  - the build or the specs do not come out as checks 5 to 7 say.

  To stop, finish the report's Summary with what you found, push the branch and open the pull request, so the stop arrives as a report. A failing CI check is reported, not fixed. A NuGet check that differs from check 8 is a finding, not a stop.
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
    <PackageVersion Include="Marten" Version="10.1.0" />
    <PackageVersion Include="Bobcat" Version="1.3.8" />
    <PackageVersion Include="Bobcat.Generators" Version="1.3.8" />
    <PackageVersion Include="Bobcat.TUnit" Version="1.3.8" />
    <PackageVersion Include="Alba" Version="9.0.0" />
    <PackageVersion Include="TUnit" Version="1.93.0" />
    <PackageVersion Include="Testcontainers.PostgreSql" Version="4.17.0" />
  </ItemGroup>
</Project>
````

## Appendix B — `src/CritterCards/Credit/StoreCredit.cs`

````csharp
using JasperFx.Events;
using Marten;
using Marten.Events.Aggregation;
using Wolverine.Http;

namespace CritterCards.Credit;

/// <summary>
/// Store credit issued to a customer for a trade-in, appended to the customer's credit stream, under their customer id.
/// </summary>
public sealed record StoreCreditIssued(
    Guid CustomerId,
    Guid TradeInId,
    decimal Credit,
    DateTimeOffset IssuedAt);

/// <summary>Store credit a customer spent at the counter, appended to the customer's credit stream.</summary>
public sealed record StoreCreditSpent(
    Guid CustomerId,
    decimal Amount,
    DateTimeOffset SpentAt);

/// <summary>
/// A tournament's prize, paid in store credit and appended to the player's credit stream, under their customer id: the
/// match points it pays for, and the credit, their share of the prize pool rounded down to the cent.
/// </summary>
public sealed record PrizeAwarded(
    Guid CustomerId,
    Guid TournamentId,
    int MatchPoints,
    decimal Credit,
    DateTimeOffset AwardedAt);

/// <summary>
/// Slice 10: one customer's store credit balance, built from StoreCreditIssued, PrizeAwarded and StoreCreditSpent:
/// credit issued and prizes awarded, less credit spent. A clerk looks it up by the customer's phone.
/// </summary>
public sealed record StoreCredit(
    Guid CustomerId,
    decimal Balance);

/// <summary>
/// Keeps each customer's StoreCredit, updated inline, in the same save as the event that changes it. A sale for store
/// credit, a trade-in for store credit and a tournament's finish each fetch it for writing, so a sale checks the
/// balance a clerk sees, and each save checks the credit stream's version.
/// </summary>
public sealed class StoreCreditProjection : SingleStreamProjection<StoreCredit, Guid>
{
    /// <summary>
    /// The events it folds, named for Marten, which cannot see them inside Evolve. A customer's credit stream holds
    /// no others. An event left off this list is left out of the stored balance when a handler saves through a fetch
    /// for writing, so each of the three has specs that fail without it.
    /// </summary>
    public StoreCreditProjection()
    {
        IncludeType<StoreCreditIssued>();
        IncludeType<PrizeAwarded>();
        IncludeType<StoreCreditSpent>();
    }

    /// <summary>
    /// The customer's credit after one more of their events, starting from none: credit issued and a prize awarded
    /// add to the balance, and credit spent takes from it.
    /// </summary>
    public override StoreCredit? Evolve(StoreCredit? snapshot, Guid id, IEvent e)
    {
        var credit = snapshot ?? new StoreCredit(id, 0m);
        return e.Data switch
        {
            StoreCreditIssued issued => credit with { Balance = credit.Balance + issued.Credit },
            PrizeAwarded prize => credit with { Balance = credit.Balance + prize.Credit },
            StoreCreditSpent spent => credit with { Balance = credit.Balance - spent.Amount },
            _ => snapshot,
        };
    }
}

/// <summary>Slice 10's view as a clerk asks for it, and as the endpoint GET /store-credit/{phone} answers it.</summary>
public static class StoreCreditEndpoint
{
    /// <summary>The store credit of the customer whose phone is given: $0.00 for a customer with none.</summary>
    [WolverineGet("/store-credit/{phone}")]
    public static async Task<StoreCredit> Get(string phone, IQuerySession session, CancellationToken cancellation)
    {
        var customerId = Customer.IdFor(phone);
        return await session.LoadAsync<StoreCredit>(customerId, cancellation) ?? new StoreCredit(customerId, 0m);
    }
}
````

## Appendix C — `src/CritterCards/Tournaments/FinishTournament.cs`

````csharp
using CritterCards.Credit;
using JasperFx.Events;
using Marten;
using Microsoft.AspNetCore.Mvc;
using Wolverine.Http;
using Wolverine.Marten;
using Wolverine.Persistence;
using ConcurrencyStyle = Wolverine.Marten.ConcurrencyStyle;

namespace CritterCards.Tournaments;

/// <summary>
/// Slice 20: the clerk finishes a tournament once its last round is reported, or once drops leave fewer than two
/// players still in. A cash-fee tournament shares its prize pool in store credit, in proportion to match points; a
/// free or buy-in tournament pays none.
/// </summary>
public sealed record FinishTournament(Guid TournamentId);

/// <summary>
/// A tournament finished, on the tournament's stream, with its prize pool: every cash fee its players paid. Each
/// player's prize is a PrizeAwarded on their credit stream.
/// </summary>
public sealed record TournamentFinished(
    Guid TournamentId,
    decimal PrizePool,
    DateTimeOffset FinishedAt);

/// <summary>One player's prize: the match points it pays for, and the credit, their share of the pool.</summary>
public sealed record Prize(Guid CustomerId, int MatchPoints, decimal Credit);

/// <summary>The credit streams of the players a finish pays, by customer id, each fetched for exclusive writing.</summary>
public sealed record PrizeCredit(IReadOnlyDictionary<Guid, IEventStream<StoreCredit>> Streams);

/// <summary>
/// Handles FinishTournament as a Wolverine message and as an HTTP endpoint, POST /tournaments/finish, in Wolverine's
/// aggregate handler workflow. Wolverine fetches the tournament for exclusive writing and refuses one never scheduled.
/// Then LoadAsync fetches the credit stream of each player the finish pays, each for exclusive writing, in order of
/// customer id, then Validate refuses or lets it go on, then Handle records the finish and the prizes, and Wolverine
/// saves once. A finish so takes the tournament first and then the players' credit, always in the same order, so two
/// finishes that pay one player cannot each wait on the other, and a sale for store credit, which never takes a
/// tournament, can hold a player's credit only until it is saved: the finish waits for it, then pays on top.
/// </summary>
public static class FinishTournamentHandler
{
    /// <summary>Why the tournament cannot finish, or null if it can.</summary>
    public static string? RefusalOf(Tournament tournament) => tournament switch
    {
        { Stage: TournamentStage.Finished } => "That tournament is already finished.",
        { Stage: TournamentStage.DidNotFire } => "That tournament did not fire.",
        { Stage: not TournamentStage.RegistrationClosed } => "That tournament's registration is still open.",
        { LastRound.AllReported: false } => $"Every match of round {tournament.Rounds.Count} must be reported first.",
        _ when tournament.Rounds.Count < tournament.RoundsToPlay && tournament.StillIn.Count >= 2 =>
            $"Round {tournament.Rounds.Count + 1} is still to pair.",
        _ => null,
    };

    /// <summary>The credit stream of each player the finish pays, none if it is refused.</summary>
    public static async Task<PrizeCredit> LoadAsync(
        Tournament tournament, IDocumentSession session, CancellationToken cancellation)
    {
        var streams = new Dictionary<Guid, IEventStream<StoreCredit>>();
        if (RefusalOf(tournament) is null)
        {
            foreach (var prize in Prizes.Of(tournament))
                streams[prize.CustomerId] =
                    await session.Events.FetchForExclusiveWriting<StoreCredit>(prize.CustomerId, cancellation);
        }

        return new PrizeCredit(streams);
    }

    /// <summary>Refuses with problem details, a 400 over HTTP with the reason as its detail, or lets the finish go on.</summary>
    public static ProblemDetails Validate(Tournament tournament) =>
        RefusalOf(tournament) is { } reason
            ? new ProblemDetails { Detail = reason, Status = 400 }
            : WolverineContinue.NoProblems;

    /// <summary>Finishes the tournament, and awards each prize on its player's credit stream.</summary>
    [WolverinePost("/tournaments/finish"), EmptyResponse]
    public static TournamentFinished Handle(
        FinishTournament command,
        [WriteAggregate(LoadStyle = ConcurrencyStyle.Exclusive,
            OnMissing = OnMissing.ProblemDetailsWith400, MissingMessage = RegisterForTournamentHandler.NeverScheduled)]
        Tournament tournament,
        PrizeCredit credit,
        TimeProvider clock)
    {
        var now = clock.GetUtcNow();
        foreach (var prize in Prizes.Of(tournament))
            credit.Streams[prize.CustomerId].AppendOne(
                new PrizeAwarded(prize.CustomerId, tournament.Id, prize.MatchPoints, prize.Credit, now));

        return new TournamentFinished(tournament.Id, tournament.CashFeesPaid, now);
    }
}

/// <summary>How a tournament's prize pool is shared.</summary>
public static class Prizes
{
    /// <summary>
    /// Each player's prize, dropped or not, in order of customer id: the whole pool of cash fees, shared in proportion
    /// to match points, so equal records get equal credit whatever their tiebreakers, each prize rounded down to the
    /// cent. What rounding leaves stays with the shop. A player with no match points, and every player of a free or
    /// buy-in tournament, is paid nothing.
    /// </summary>
    public static IReadOnlyList<Prize> Of(Tournament tournament)
    {
        var pool = tournament.CashFeesPaid;
        var records = Swiss.Rank(tournament);
        var matchPoints = records.Sum(record => record.MatchPoints);
        if (pool <= 0m || matchPoints == 0)
            return [];

        return
        [
            .. records
                .Where(record => record.MatchPoints > 0)
                .OrderBy(record => record.CustomerId)
                .Select(record => new Prize(
                    record.CustomerId,
                    record.MatchPoints,
                    Math.Floor(pool * record.MatchPoints * 100m / matchPoints) / 100m)),
        ];
    }
}
````

## Appendix D — `src/CritterCards/Tournaments/PairRound.cs`

````csharp
using Microsoft.AspNetCore.Mvc;
using Wolverine.Http;
using Wolverine.Marten;
using Wolverine.Persistence;

namespace CritterCards.Tournaments;

/// <summary>
/// Slice 16: the clerk pairs the tournament's next round, Swiss, worked out from the tournament's own events: round 1
/// at random, later rounds by match points, no rematch while any other pairing is left, and a bye for an odd player.
/// </summary>
public sealed record PairRound(
    Guid TournamentId,
    int Round);

/// <summary>A round paired, on the tournament's stream: its tables, and the player given the bye, if the count was odd.</summary>
public sealed record RoundPaired(
    Guid TournamentId,
    int Round,
    IReadOnlyList<Table> Tables,
    Guid? Bye,
    DateTimeOffset PairedAt);

/// <summary>One table of a round: its number, and the customer ids of the two players who meet there.</summary>
public sealed record Table(
    int Number,
    Guid FirstPlayer,
    Guid SecondPlayer);

/// <summary>
/// Handles PairRound as a Wolverine message and as an HTTP endpoint, POST /tournaments/rounds, in Wolverine's
/// aggregate handler workflow. Wolverine fetches the tournament for exclusive writing, refuses one never scheduled,
/// then runs Validate, then Handle, and saves. A drop or a result being saved as the round is paired finishes first,
/// so the round is paired on it.
/// </summary>
public static class PairRoundHandler
{
    /// <summary>Refuses with problem details, a 400 over HTTP with the reason as its detail, or lets the pairing go on.</summary>
    public static ProblemDetails Validate(PairRound command, Tournament tournament)
    {
        var next = tournament.Rounds.Count + 1;
        var reason = tournament switch
        {
            { Stage: TournamentStage.Open } => "Round 1 waits for registration to close.",
            { Stage: not TournamentStage.RegistrationClosed } => "That tournament is over.",
            _ when command.Round > tournament.RoundsToPlay =>
                $"That tournament plays {tournament.RoundsToPlay} rounds.",
            _ when command.Round != next => $"The next round to pair is round {next}.",
            { LastRound.AllReported: false } => $"Every match of round {next - 1} must be reported first.",
            { StillIn.Count: < 2 } => "A round needs at least two players still in.",
            _ => null,
        };

        return reason is not null ? new ProblemDetails { Detail = reason, Status = 400 } : WolverineContinue.NoProblems;
    }

    /// <summary>Pairs the round, Swiss.</summary>
    [WolverinePost("/tournaments/rounds"), EmptyResponse]
    public static RoundPaired Handle(
        PairRound command,
        [WriteAggregate(LoadStyle = ConcurrencyStyle.Exclusive,
            OnMissing = OnMissing.ProblemDetailsWith400, MissingMessage = RegisterForTournamentHandler.NeverScheduled)]
        Tournament tournament,
        Draw draw,
        TimeProvider clock)
    {
        var (tables, bye) = Swiss.Pair(tournament, draw);
        return new RoundPaired(tournament.Id, command.Round, tables, bye, clock.GetUtcNow());
    }
}
````

## Appendix E — `tests/CritterCards.Specs/FridayNight.cs`

````csharp
using CritterCards.Credit;
using CritterCards.Sealed;
using CritterCards.Tournaments;

namespace CritterCards.Specs;

/// <summary>
/// The tournaments the specs of chapter 4 run, their players, and the rounds they play. Friday Thicket starts at
/// 7:00 PM on Friday 18 December 2026 at the shop, which is 01:00 UTC on 19 December, with a $10.00 cash fee.
/// Wildwood Draft starts at the same time, with a buy-in of 3 Wildwood booster packs, $5.00 each. The night itself is
/// Friday Thicket's eight players and three rounds.
/// </summary>
public static class FridayNight
{
    public static readonly Guid FridayThicketId = new("0f1d4c2e-5b6a-4f7e-9c3d-2a1b0e9f8d71");

    public static readonly Guid WildwoodDraftId = new("6c2e8a41-3d5f-4b9a-8e07-1f4c6d2b9a53");

    /// <summary>7:00 PM on Friday 18 December 2026 at the shop.</summary>
    public static readonly DateTimeOffset StartsAt = new(2026, 12, 19, 1, 0, 0, TimeSpan.Zero);

    public static readonly Guid WildwoodPack = SealedListing.IdFor(Games.Thicket, "Wildwood", Kind.BoosterPack);

    public static readonly Entry TenDollars = Entry.CashFee(10.00m);

    public static readonly Entry ThreePacks = Entry.BuyInOf(WildwoodPack, 3);

    /// <summary>The players, each by a phone and the name they give.</summary>
    public static readonly (string Phone, string Name)[] Players =
    [
        ("555-0142", "Robin"),
        ("555-0177", "Sam"),
        ("555-0123", "Alex"),
        ("555-0164", "Jordan"),
        ("555-0188", "Casey"),
        ("555-0131", "Morgan"),
        ("555-0119", "Riley"),
        ("555-0155", "Quinn"),
    ];

    public static ScheduleTournament Schedule(int seats = 16, int minimum = 4, Entry? entry = null) =>
        new(FridayThicketId, Games.Thicket, "Friday Thicket", StartsAt, seats, minimum, entry ?? TenDollars);

    public static TournamentScheduled Scheduled(int seats = 16, int minimum = 4, Entry? entry = null) =>
        new(FridayThicketId, Games.Thicket, "Friday Thicket", StartsAt, seats, minimum, entry ?? TenDollars, ShopHost.Now);

    public static TournamentScheduled WildwoodDraft(int seats = 8, int minimum = 4) =>
        new(WildwoodDraftId, Games.Thicket, "Wildwood Draft", StartsAt, seats, minimum, ThreePacks, ShopHost.Now);

    public static SealedStocked WildwoodPacksStocked(int count) =>
        new(WildwoodPack, Games.Thicket, "Wildwood", Kind.BoosterPack, 5.00m, count);

    public static SealedSold WildwoodPackSold() =>
        new(WildwoodPack, Games.Thicket, Kind.BoosterPack, 5.00m, ShopHost.Now);

    /// <summary>The player at a place in <see cref="Players"/>, registered for a tournament with its entry.</summary>
    public static PlayerRegistered Registered(int player, Guid? tournamentId = null, Entry? entry = null) =>
        new(tournamentId ?? FridayThicketId, Customer.IdFor(Players[player].Phone), Players[player].Name, entry ?? TenDollars,
            ShopHost.Now);

    /// <summary>The first players in <see cref="Players"/>, each registered for a tournament with its entry.</summary>
    public static PlayerRegistered[] RegisteredFirst(int count, Guid? tournamentId = null, Entry? entry = null) =>
        [.. Enumerable.Range(0, count).Select(player => Registered(player, tournamentId, entry))];

    /// <summary>The places of the players in <see cref="Players"/>, by name, for the night's rounds.</summary>
    public const int Robin = 0, Sam = 1, Alex = 2, Jordan = 3, Casey = 4, Morgan = 5, Riley = 6, Quinn = 7;

    /// <summary>The customer id of the player at a place in <see cref="Players"/>.</summary>
    public static Guid Id(int player) => Customer.IdFor(Players[player].Phone);

    /// <summary>
    /// Friday Thicket under way: scheduled with a minimum to fire of two and its entry, $10.00 unless one is given, the
    /// first players in <see cref="Players"/> registered, and registration closed at the start.
    /// </summary>
    public static object[] Underway(int players, Entry? entry = null) =>
    [
        Scheduled(minimum: 2, entry: entry), .. RegisteredFirst(players, entry: entry),
        new RegistrationClosed(FridayThicketId, players, StartsAt),
    ];

    /// <summary>A round of Friday Thicket paired, table 1 first, each table by the places of its two players.</summary>
    public static RoundPaired Paired(int round, params (int First, int Second)[] tables) =>
        PairedWithBye(round, null, tables);

    /// <summary>A round of Friday Thicket paired, with the player at a place given the bye.</summary>
    public static RoundPaired PairedWithBye(int round, int? bye, params (int First, int Second)[] tables) =>
        new(FridayThicketId, round,
            [.. tables.Select((table, at) => new Table(at + 1, Id(table.First), Id(table.Second)))],
            bye is { } player ? Id(player) : null, ShopHost.Now);

    /// <summary>A match of Friday Thicket reported, with the games each player won, the table's first player first.</summary>
    public static MatchReported Reported(int round, int table, int firstPlayerGames, int secondPlayerGames) =>
        new(FridayThicketId, round, table, firstPlayerGames, secondPlayerGames, ShopHost.Now);

    /// <summary>A match of Friday Thicket reported again, with the games each player won.</summary>
    public static MatchCorrected Corrected(int round, int table, int firstPlayerGames, int secondPlayerGames) =>
        new(FridayThicketId, round, table, firstPlayerGames, secondPlayerGames, ShopHost.Now);

    /// <summary>The player at a place dropped from Friday Thicket after a round.</summary>
    public static PlayerDropped Dropped(int player, int afterRound) =>
        new(FridayThicketId, Id(player), afterRound, ShopHost.Now);

    /// <summary>
    /// Friday Thicket with four players, both its rounds paired and reported: round 1 Robin beat Sam 2-0 and Alex
    /// beat Jordan 2-1, and round 2 Robin beat Alex 2-0 and Jordan beat Sam 2-0. The entry is $10.00 unless one is given.
    /// </summary>
    public static object[] BothRoundsPlayed(Entry? entry = null) =>
    [
        .. Underway(4, entry),
        Paired(1, (Robin, Sam), (Alex, Jordan)), Reported(1, 1, 2, 0), Reported(1, 2, 2, 1),
        Paired(2, (Robin, Alex), (Jordan, Sam)), Reported(2, 1, 2, 0), Reported(2, 2, 2, 0),
    ];

    /// <summary>
    /// Friday Thicket with eight players, its two rounds paired and reported: round 1 Robin beat Sam, Alex beat Jordan,
    /// Casey beat Morgan and Riley beat Quinn, and round 2 Robin beat Alex, Casey beat Riley, Sam beat Jordan and Morgan
    /// beat Quinn.
    /// </summary>
    public static object[] TwoOfThreeRoundsPlayed() =>
    [
        .. Underway(8),
        Paired(1, (Robin, Sam), (Alex, Jordan), (Casey, Morgan), (Riley, Quinn)),
        Reported(1, 1, 2, 0), Reported(1, 2, 2, 1), Reported(1, 3, 2, 0), Reported(1, 4, 2, 1),
        Paired(2, (Robin, Alex), (Casey, Riley), (Sam, Jordan), (Morgan, Quinn)),
        Reported(2, 1, 2, 0), Reported(2, 2, 2, 1), Reported(2, 3, 2, 0), Reported(2, 4, 2, 1),
    ];

    /// <summary>
    /// The night: Friday Thicket with eight players at $10.00, all three rounds paired and reported, round 3 Robin beat
    /// Casey, Alex beat Sam, Riley beat Morgan and Jordan beat Quinn. Robin ends 3-0; Casey, Alex and Riley 2-1; Sam,
    /// Morgan and Jordan 1-2; and Quinn 0-3: 36 match points in all, and $80.00 in fees.
    /// </summary>
    public static object[] TheNight() =>
    [
        .. TwoOfThreeRoundsPlayed(),
        Paired(3, (Robin, Casey), (Alex, Sam), (Riley, Morgan), (Jordan, Quinn)),
        Reported(3, 1, 2, 1), Reported(3, 2, 2, 0), Reported(3, 3, 2, 1), Reported(3, 4, 2, 0),
    ];

    /// <summary>Friday Thicket finished, with its prize pool, the four players' $40.00 unless another is given.</summary>
    public static TournamentFinished Finished(decimal prizePool = 40.00m) => new(FridayThicketId, prizePool, ShopHost.Now);

    /// <summary>The prize of the player at a place in Friday Thicket, for their match points, on their credit stream.</summary>
    public static PrizeAwarded Prize(int player, int matchPoints, decimal credit) =>
        new(Id(player), FridayThicketId, matchPoints, credit, ShopHost.Now);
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

## Appendix G — `tests/CritterCards.Specs/StoreCreditSpecs.cs`

````csharp
using Bobcat;
using Bobcat.TUnit;
using CritterCards.Credit;

namespace CritterCards.Specs;

/// <summary>
/// See store credit runs on the shop's host, in Bobcat's step vocabulary. Each spec arranges a customer's credit events
/// and reads their store credit as a clerk does, by phone, from the endpoint GET /store-credit/{phone}. Store credit is
/// kept by an inline projection, so it is up to date as soon as the events are saved. It counts credit issued for a
/// trade-in and prizes awarded in a tournament, less credit spent.
/// </summary>
[BobcatFeature("See store credit"), BobcatScenario]
[BobcatSlice(SliceType = typeof(StoreCredit), Chapter = "Trade-ins")]
[NotInParallel(SpecStore.NotInParallelKey)]
[ClassDataSource<ShopHost>(Shared = SharedType.PerTestSession)]
public class StoreCreditSpecs(ShopHost shop) : ShopSpec(shop)
{
    private static readonly Guid TheCustomer = Customer.IdFor("555-0142");

    private static readonly Guid ATradeIn = new("8c3f1a6e-2b7d-4e9a-b5c0-7d1e4f2a9c35");

    private static readonly Guid AnotherTradeIn = new("1d9b4e7c-6a2f-4c8e-9b3d-5e0a7f1c2b84");

    private static StoreCreditIssued Issued(Guid tradeIn, decimal credit) => new(TheCustomer, tradeIn, credit, ShopHost.Now);

    private static StoreCreditSpent Spent(decimal amount) => new(TheCustomer, amount, ShopHost.Now);

    private static PrizeAwarded Prize(decimal credit) =>
        new(TheCustomer, FridayNight.FridayThicketId, 3, credit, ShopHost.Now);

    [Test]
    public async Task Shows_a_customers_balance()
    {
        await GivenEvents<StoreCredit>(TheCustomer, Issued(ATradeIn, 5.20m), Issued(AnotherTradeIn, 1.62m), Spent(2.50m));

        var credit = await WhenReading<StoreCredit>("/store-credit/555-0142");

        ThenMatches(credit, new StoreCredit(TheCustomer, 4.32m));
    }

    [Test]
    public async Task Shows_none_for_a_customer_with_none()
    {
        await GivenEvents<StoreCredit>(TheCustomer, Issued(ATradeIn, 5.20m));

        var credit = await WhenReading<StoreCredit>("/store-credit/555-0199");

        ThenMatches(credit, new StoreCredit(Customer.IdFor("555-0199"), 0.00m));
    }

    [Test]
    public async Task Finds_a_customer_however_their_phone_is_written()
    {
        await GivenEvents<StoreCredit>(TheCustomer, Issued(ATradeIn, 5.20m));

        var credit = await WhenReading<StoreCredit>("/store-credit/(555) 0142");

        ThenMatches(credit, new StoreCredit(TheCustomer, 5.20m));
    }

    [Test]
    public async Task Answers_over_http()
    {
        await GivenEvents<StoreCredit>(TheCustomer, Issued(ATradeIn, 5.20m));

        var credit = await WhenReading<StoreCredit>("/store-credit/555-0142");

        ThenResponseIs(200);
        ThenMatches(credit, new StoreCredit(TheCustomer, 5.20m));
    }

    [Test]
    public async Task Counts_prizes()
    {
        await GivenEvents<StoreCredit>(TheCustomer, Issued(ATradeIn, 5.20m), Prize(10.00m));

        var credit = await WhenReading<StoreCredit>("/store-credit/555-0142");

        ThenMatches(credit, new StoreCredit(TheCustomer, 15.20m));
    }

    [Test]
    public async Task Spends_prize_credit_like_any_other()
    {
        await GivenEvents<StoreCredit>(TheCustomer, Prize(10.00m), Spent(2.50m));

        var credit = await WhenReading<StoreCredit>("/store-credit/555-0142");

        ThenMatches(credit, new StoreCredit(TheCustomer, 7.50m));
    }
}
````

## Appendix H — `tests/CritterCards.Specs/PairRoundSpecs.cs`

````csharp
using Bobcat;
using Bobcat.TUnit;
using CritterCards.Tournaments;
using static CritterCards.Specs.FridayNight;

namespace CritterCards.Specs;

/// <summary>
/// Pair a round runs on the shop's host, in Bobcat's step vocabulary. Each spec sends its command through Wolverine, as
/// a message, and the last two post it to the HTTP endpoint. Round 1 is seated by the draw, which on the specs' host
/// seats players in reverse order of registration, so a spec can name round 1's tables. A later round is paired by the
/// standings: each player, from the top, meets the highest-placed player they have not met, and the bye goes to the
/// lowest-placed player who has not had one.
/// </summary>
[BobcatFeature("Pair a round"), BobcatScenario]
[BobcatSlice(SliceType = typeof(PairRound), Chapter = "In-store events")]
[NotInParallel(SpecStore.NotInParallelKey)]
[ClassDataSource<ShopHost>(Shared = SharedType.PerTestSession)]
public class PairRoundSpecs(ShopHost shop) : ShopSpec(shop)
{
    private static PairRound Round(int round) => new(FridayThicketId, round);

    [Test]
    public async Task Pairs_round_1_at_random()
    {
        await GivenEvents<Tournament>(FridayThicketId, Underway(4));

        await WhenInvoked(Round(1));

        ThenEvents(Paired(1, (Jordan, Alex), (Sam, Robin)));
    }

    [Test]
    public async Task Gives_the_bye_when_the_count_is_odd()
    {
        await GivenEvents<Tournament>(FridayThicketId, Underway(5));

        await WhenInvoked(Round(1));

        ThenEvents(PairedWithBye(1, Robin, (Casey, Jordan), (Alex, Sam)));
    }

    [Test]
    public async Task Pairs_later_rounds_by_match_points()
    {
        await GivenEvents<Tournament>(FridayThicketId,
        [
            .. Underway(4),
            Paired(1, (Robin, Sam), (Alex, Jordan)), Reported(1, 1, 2, 0), Reported(1, 2, 2, 1),
        ]);

        await WhenInvoked(Round(2));

        ThenEvents(Paired(2, (Robin, Alex), (Jordan, Sam)));
    }

    [Test]
    public async Task Never_pairs_two_players_a_second_time()
    {
        await GivenEvents<Tournament>(FridayThicketId,
        [
            .. Underway(6),
            Paired(1, (Robin, Sam), (Alex, Jordan), (Casey, Morgan)),
            Reported(1, 1, 2, 0), Reported(1, 2, 2, 0), Reported(1, 3, 2, 0),
            Paired(2, (Robin, Alex), (Casey, Sam), (Jordan, Morgan)),
            Reported(2, 1, 2, 0), Reported(2, 2, 2, 0), Reported(2, 3, 2, 0),
        ]);

        await WhenInvoked(Round(3));

        ThenEvents(Paired(3, (Robin, Casey), (Alex, Morgan), (Jordan, Sam)));
    }

    [Test]
    public async Task Never_gives_one_player_a_second_bye()
    {
        await GivenEvents<Tournament>(FridayThicketId,
        [
            .. Underway(5),
            PairedWithBye(1, Casey, (Robin, Sam), (Alex, Jordan)), Reported(1, 1, 2, 0), Reported(1, 2, 2, 0),
            PairedWithBye(2, Jordan, (Robin, Alex), (Casey, Sam)), Reported(2, 1, 0, 2), Reported(2, 2, 0, 2),
        ]);

        await WhenInvoked(Round(3));

        ThenEvents(PairedWithBye(3, Sam, (Alex, Casey), (Jordan, Robin)));
    }

    [Test]
    public async Task Pairs_a_rematch_only_when_no_other_pairing_is_left()
    {
        await GivenEvents<Tournament>(FridayThicketId, [.. Underway(2), Paired(1, (Robin, Sam)), Reported(1, 1, 2, 0)]);

        await WhenInvoked(Round(2));

        ThenEvents(Paired(2, (Robin, Sam)));
    }

    [Test]
    public async Task Leaves_out_a_player_dropped_as_the_round_is_paired()
    {
        await GivenEvents<Tournament>(FridayThicketId,
        [
            .. Underway(4),
            Paired(1, (Robin, Sam), (Alex, Jordan)), Reported(1, 1, 2, 0), Reported(1, 2, 2, 1),
        ]);

        await using (await AnotherClerk.Records<Tournament>(FridayThicketId, Dropped(Robin, afterRound: 1)))
            await WhenInvoked(Round(2));

        ThenEvents(PairedWithBye(2, Jordan, (Alex, Sam)));
    }

    [Test]
    public async Task Refuses_a_round_while_registration_is_still_open()
    {
        await GivenEvents<Tournament>(FridayThicketId, [Scheduled(minimum: 2), .. RegisteredFirst(4)]);

        await WhenInvoked(Round(1));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_round_with_fewer_than_two_players()
    {
        await GivenEvents<Tournament>(FridayThicketId,
            [.. Underway(2), Paired(1, (Robin, Sam)), Reported(1, 1, 2, 0), Dropped(Sam, afterRound: 1)]);

        await WhenInvoked(Round(2));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_round_while_a_match_of_the_round_before_is_unreported()
    {
        await GivenEvents<Tournament>(FridayThicketId,
            [.. Underway(4), Paired(1, (Robin, Sam), (Alex, Jordan)), Reported(1, 1, 2, 0)]);

        await WhenInvoked(Round(2));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_round_already_paired()
    {
        await GivenEvents<Tournament>(FridayThicketId,
        [
            .. Underway(4),
            Paired(1, (Robin, Sam), (Alex, Jordan)), Reported(1, 1, 2, 0), Reported(1, 2, 2, 1),
        ]);

        await WhenInvoked(Round(1));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_round_ahead_of_the_next()
    {
        await GivenEvents<Tournament>(FridayThicketId, Underway(4));

        await WhenInvoked(Round(2));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_round_past_the_last()
    {
        await GivenEvents<Tournament>(FridayThicketId, BothRoundsPlayed());

        await WhenInvoked(Round(3));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_tournament_never_scheduled()
    {
        await GivenNoEventsFor<Tournament>(FridayThicketId);

        await WhenInvoked(Round(1));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_tournament_already_finished()
    {
        await GivenEvents<Tournament>(FridayThicketId, [.. BothRoundsPlayed(), Finished()]);

        await WhenInvoked(Round(3));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Answers_over_http()
    {
        await GivenEvents<Tournament>(FridayThicketId, Underway(4));

        await WhenPosted(Round(1), "/tournaments/rounds");

        ThenResponseIs(204);
        ThenEvents(Paired(1, (Jordan, Alex), (Sam, Robin)));
    }

    [Test]
    public async Task Refuses_over_http_with_its_reason()
    {
        await GivenEvents<Tournament>(FridayThicketId, [Scheduled(minimum: 2), .. RegisteredFirst(4)]);

        await WhenPosted(Round(1), "/tournaments/rounds");

        ThenResponseIs(400);
        ThenRefusedWith("Round 1 waits for registration to close.");
        ThenNoEvents();
    }
}
````

## Appendix I — `tests/CritterCards.Specs/ReportMatchSpecs.cs`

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

## Appendix J — `tests/CritterCards.Specs/StandingsSpecs.cs`

````csharp
using Bobcat;
using Bobcat.TUnit;
using CritterCards.Tournaments;
using static CritterCards.Specs.FridayNight;

namespace CritterCards.Specs;

/// <summary>
/// See the pairings and standings runs on the shop's host, in Bobcat's step vocabulary. Each spec arranges a
/// tournament's events and reads its standings as a clerk does, from GET /tournaments/{id}/standings, which answers 200
/// unless it says otherwise. The standings are read from the tournament's events as they stand, ranked as the next
/// round is paired: by match points, then opponents' match-win share, each opponent's floored at 33%, then game-win
/// share, then opponents' game-win share, then earlier registration. Each share is shown, and ranked by, to four places.
/// </summary>
[BobcatFeature("See the pairings and standings"), BobcatScenario]
[BobcatSlice(SliceType = typeof(Standings), Chapter = "In-store events")]
[NotInParallel(SpecStore.NotInParallelKey)]
[ClassDataSource<ShopHost>(Shared = SharedType.PerTestSession)]
public class StandingsSpecs(ShopHost shop) : ShopSpec(shop)
{
    private static PlayerStanding NoMatchesYet(int player) => new(Id(player), Players[player].Name, 0, 0, 0, 0, 0m, 0m, 0m, false);

    /// <summary>The standings rank these players, each by name and match points, in this order, and no others.</summary>
    [Then("the standings rank, in this order, {players}")]
    internal void ThenTheStandingsRank(Standings? standings, params string[] players) =>
        SpecAssert.Check(
            "the players, in order, with their match points",
            string.Join(", ", (standings?.Players ?? []).Select(player => $"{player.Name} {player.MatchPoints}")),
            string.Join(", ", players));

    [Test]
    public async Task Shows_this_rounds_tables()
    {
        await GivenEvents<Tournament>(FridayThicketId, [.. Underway(4), Paired(1, (Robin, Sam), (Alex, Jordan))]);

        var standings = await WhenReading<Standings>("/tournaments/{id}/standings", FridayThicketId);

        ThenResponseIs(200);
        ThenMatches(standings, new Standings(
            FridayThicketId,
            1,
            [NoMatchesYet(Robin), NoMatchesYet(Sam), NoMatchesYet(Alex), NoMatchesYet(Jordan)],
            [new StandingsTable(1, "Robin", "Sam", null, null), new StandingsTable(2, "Alex", "Jordan", null, null)],
            null));
    }

    [Test]
    public async Task Shows_the_latest_rounds_tables()
    {
        await GivenEvents<Tournament>(FridayThicketId,
        [
            .. Underway(4),
            Paired(1, (Robin, Sam), (Alex, Jordan)), Reported(1, 1, 2, 0), Reported(1, 2, 2, 1),
            Paired(2, (Robin, Alex), (Jordan, Sam)), Reported(2, 1, 2, 0),
        ]);

        var standings = await WhenReading<Standings>("/tournaments/{id}/standings", FridayThicketId);

        ThenMatches(standings?.Round, 2);
        ThenMatches(standings?.Tables.ToArray(), new[]
        {
            new StandingsTable(1, "Robin", "Alex", 2, 0),
            new StandingsTable(2, "Jordan", "Sam", null, null),
        });
    }

    [Test]
    public async Task Shows_each_share_to_four_places()
    {
        await GivenEvents<Tournament>(FridayThicketId, [.. Underway(2), Paired(1, (Robin, Sam)), Reported(1, 1, 2, 1)]);

        var standings = await WhenReading<Standings>("/tournaments/{id}/standings", FridayThicketId);

        ThenMatches(standings?.Players.ToArray(), new[]
        {
            new PlayerStanding(Id(Robin), "Robin", 3, 1, 0, 0, 0.33m, 0.6667m, 0.3333m, false),
            new PlayerStanding(Id(Sam), "Sam", 0, 0, 1, 0, 1m, 0.3333m, 0.6667m, false),
        });
    }

    [Test]
    public async Task Ranks_players_by_match_points()
    {
        await GivenEvents<Tournament>(FridayThicketId,
            [.. Underway(4), Paired(1, (Robin, Sam), (Alex, Jordan)), Reported(1, 1, 2, 0), Reported(1, 2, 1, 1)]);

        var standings = await WhenReading<Standings>("/tournaments/{id}/standings", FridayThicketId);

        ThenTheStandingsRank(standings, "Robin 3", "Alex 1", "Jordan 1", "Sam 0");
    }

    [Test]
    public async Task Ranks_on_a_corrected_result()
    {
        await GivenEvents<Tournament>(FridayThicketId,
        [
            .. Underway(4), Paired(1, (Robin, Sam), (Alex, Jordan)), Reported(1, 1, 2, 1), Corrected(1, 1, 1, 2),
        ]);

        var standings = await WhenReading<Standings>("/tournaments/{id}/standings", FridayThicketId);

        ThenTheStandingsRank(standings, "Sam 3", "Robin 0", "Alex 0", "Jordan 0");
        ThenMatches(standings?.Tables.FirstOrDefault(), new StandingsTable(1, "Robin", "Sam", 1, 2));
    }

    [Test]
    public async Task Breaks_ties_by_opponents_match_win_then_game_win()
    {
        // Jordan and Casey have 6 match points each: Jordan's opponents won more, though Casey won more of their
        // games. Sam and Alex have 3 each, and Morgan and Robin none, with opponents level on match-win share, so
        // game-win share ranks them, though Alex's and Robin's opponents won more of their games.
        await GivenEvents<Tournament>(FridayThicketId,
        [
            .. Underway(6),
            Paired(1, (Robin, Sam), (Alex, Jordan), (Casey, Morgan)),
            Reported(1, 1, 0, 1), Reported(1, 2, 0, 2), Reported(1, 3, 1, 0),
            Paired(2, (Sam, Jordan), (Casey, Robin), (Alex, Morgan)),
            Reported(2, 1, 1, 2), Reported(2, 2, 1, 0), Reported(2, 3, 2, 1),
        ]);

        var standings = await WhenReading<Standings>("/tournaments/{id}/standings", FridayThicketId);

        ThenTheStandingsRank(standings, "Jordan 6", "Casey 6", "Sam 3", "Alex 3", "Morgan 0", "Robin 0");
        ThenMatches(standings?.Players.ToArray(), new[]
        {
            new PlayerStanding(Id(Jordan), "Jordan", 6, 2, 0, 0, 0.5m, 0.8m, 0.45m, false),
            new PlayerStanding(Id(Casey), "Casey", 6, 2, 0, 0, 0.33m, 1m, 0.125m, false),
            new PlayerStanding(Id(Sam), "Sam", 3, 1, 1, 0, 0.665m, 0.5m, 0.4m, false),
            new PlayerStanding(Id(Alex), "Alex", 3, 1, 1, 0, 0.665m, 0.4m, 0.525m, false),
            new PlayerStanding(Id(Morgan), "Morgan", 0, 0, 2, 0, 0.75m, 0.25m, 0.7m, false),
            new PlayerStanding(Id(Robin), "Robin", 0, 0, 2, 0, 0.75m, 0m, 0.75m, false),
        });
    }

    [Test]
    public async Task Breaks_ties_by_opponents_game_win()
    {
        // Sam and Robin have 4 match points each, from a win and a 0-0 draw with each other, and are level on
        // opponents' match-win share and on game-win share; Sam's opponents won more of their games, so Sam ranks first,
        // though Robin registered earlier.
        await GivenEvents<Tournament>(FridayThicketId,
        [
            .. Underway(5),
            PairedWithBye(1, Alex, (Jordan, Casey), (Sam, Robin)), Reported(1, 1, 2, 1), Reported(1, 2, 0, 0),
            PairedWithBye(2, Casey, (Jordan, Robin), (Alex, Sam)), Reported(2, 1, 1, 2), Reported(2, 2, 1, 2),
        ]);

        var standings = await WhenReading<Standings>("/tournaments/{id}/standings", FridayThicketId);

        ThenTheStandingsRank(standings, "Sam 4", "Robin 4", "Alex 3", "Jordan 3", "Casey 3");
        ThenMatches(standings?.Players.Take(2).ToArray(), new[]
        {
            new PlayerStanding(Id(Sam), "Sam", 4, 1, 0, 1, 0.5833m, 0.6667m, 0.6333m, false),
            new PlayerStanding(Id(Robin), "Robin", 4, 1, 0, 1, 0.5833m, 0.6667m, 0.5833m, false),
        });
    }

    [Test]
    public async Task Counts_a_bye_as_a_match_won_2_0()
    {
        await GivenEvents<Tournament>(FridayThicketId,
            [.. Underway(5), PairedWithBye(1, Casey, (Robin, Sam), (Alex, Jordan))]);

        var standings = await WhenReading<Standings>("/tournaments/{id}/standings", FridayThicketId);

        ThenMatches(standings?.Bye, "Casey");
        ThenMatches(standings?.Players.FirstOrDefault(), new PlayerStanding(Id(Casey), "Casey", 3, 1, 0, 0, 0m, 1m, 0m, false));
    }

    [Test]
    public async Task Answers_404_for_a_tournament_never_scheduled()
    {
        await GivenNoEventsFor<Tournament>(FridayThicketId);

        await WhenReading<Standings>("/tournaments/{id}/standings", FridayThicketId);

        ThenNotFound();
    }
}
````

---

## Report skeleton

The pass writes `docs/handoffs/box-5-pass-3-report.md` in this form. Plan and Projected spend are committed before the work starts; the rest is written after it.

````markdown
# Box 5 · pass 3 — report

## Plan

1. <Each step, in order.>

## Projected spend

- **Wall-clock:** <estimate, taken from box 5, pass 2's actual>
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

<What the context held, and anything in it that turned out not to be true. Each skill's finding.>

## Constraints

<How each constraint was kept.>

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| <yyyy-MM-dd hh:mm:ss> | `<skill>` | <files> | Nothing | <finding> |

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
