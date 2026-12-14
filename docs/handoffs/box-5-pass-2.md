# Box 5 · pass 2 — the night itself, green

*Drafted 2026-12-14 (US Central and UTC) on Erik's PC, after box 5, pass 1 went Green (pull request 44) and its retrospective (pull request 45), with three questions put to Erik in the thread while it was drafted. Frozen when it merges to `main` on Erik's yes. Not edited after that; a revised handoff is a new file. Branch: `box-5/pass-2-the-night-itself`. Base: `main` at the commit that adds this file. What `AGENTS.md` and `docs/rulings.md` say stands; this handoff names only how its pass differs.*

## Task

Build the night of a tournament: its rounds, from the first pairing to the last result, with the players who drop and the standings a clerk reads.
- A tournament's stream keeps its rounds. `Tournament` folds `RoundPaired`, `MatchReported`, `MatchCorrected`, `PlayerDropped` and `TournamentFinished` in its one `Evolve`, and keeps each player's name.
- `Swiss` ranks a tournament's players and pairs its next round. Pairing a round and reading the standings both rank by it.
- Pair a round, report a match and drop a player each get a handler in Wolverine's aggregate handler workflow that takes the tournament with an exclusive fetch, and each answers an HTTP endpoint: `POST /tournaments/rounds`, `POST /tournaments/matches` and `POST /tournaments/drops`.
- Round 1 is seated by a `Draw`, which the shop's host provides at random and the specs' host provides in reverse order of registration.
- See the pairings and standings answers `GET /tournaments/{id}/standings`, read from the tournament's events with `[ReadAggregate]`, and 404 for a tournament never scheduled. No view is stored.
- `ShopHost`'s summary comment is mended: it said today's sales' specs catch the host's daemon up, where they pause it and run their own.
- CritterWatch and Wolverine.CritterWatch move to 2.0.2, the newest on NuGet.

When the pass is done:
- The 47 specs of the four slices pass: 16 for pair a round, 12 for report a match, 13 for drop a player and 6 for see the pairings and standings.
- The 123 other specs that passed before stay green, 170 passing in all.
- The 15 pending specs of finish a tournament and see store credit's change stay pending, each reported skipped, and no other spec is skipped.
- Pair a round, Report a match, Drop a player and See the pairings and standings move to Green with the state-page rewrite.

This pass is mechanical. Every file it writes is given below, word for word, and every check below was run on these exact files before the freeze.

**First:** commit `docs/handoffs/box-5-pass-2-report.md` holding only `## Plan` and `## Projected spend` (the seven currencies that the glossary's "Spend" names). Box 5, pass 1 placed eighteen files and ran five state-page commands the same way, in about 10 minutes of work; this pass places fourteen and runs four, so project the wall-clock from its report's actual.

**Then check Docker.** This pass runs in a Remote Control session on Erik's PC, in `C:\Code\CritterCards`. Every command in this handoff runs there in Git Bash, at the repo root. The specs need a running Docker engine, because Testcontainers starts PostgreSQL in it; Docker Desktop provides it on Erik's PC. Run:

```sh
docker info --format '{{.ServerVersion}}'
```

It prints a version number. If it prints an error, ask Erik in the thread to start Docker Desktop, and go on once it runs. That is not a stop. Do not install or reconfigure Docker.

**Then place the files.** Each appendix holds one file's full text, between a line of four backticks with a language tag and the next line of four backticks. Run the command below at the repo root, as a shell command at the prompt, once for each appendix, with `X` the appendix letter and `FILE` the file's path. Every appendix replaces a file already there. Run no `dotnet new`, `dotnet add` or `dotnet sln` command, and write no script file.

```sh
awk -v h="## Appendix X " 'index($0,h)==1{f=1;next} f&&/^````/{if(o)exit;o=1;next} f&&o{print}' docs/handoffs/box-5-pass-2.md > FILE
```

| Appendix | File | Change |
|---|---|---|
| A | `Directory.Packages.props` | CritterWatch and Wolverine.CritterWatch moved to 2.0.2 |
| B | `src/CritterCards/Program.cs` | The draw registered, at random |
| C | `src/CritterCards/Tournaments/Tournament.cs` | The rounds, results, drops, names and finish folded by `Evolve` |
| D | `src/CritterCards/Tournaments/Swiss.cs` | The ranking, the pairing and the draw |
| E | `src/CritterCards/Tournaments/PairRound.cs` | Its handler and `POST /tournaments/rounds` |
| F | `src/CritterCards/Tournaments/ReportMatch.cs` | Its handler and `POST /tournaments/matches`, which reports or corrects |
| G | `src/CritterCards/Tournaments/DropPlayer.cs` | Its handler and `POST /tournaments/drops` |
| H | `src/CritterCards/Tournaments/Standings.cs` | The standings read from the tournament, and `GET /tournaments/{id}/standings` |
| I | `tests/CritterCards.Specs/ShopHost.cs` | The draw in reverse order of registration, and the summary comment mended |
| J | `tests/CritterCards.Specs/FridayNight.cs` | The rounds, results, drops and finish the night's specs share |
| K | `tests/CritterCards.Specs/PairRoundSpecs.cs` | Sixteen specs in Bobcat's step vocabulary, on `ShopSpec` |
| L | `tests/CritterCards.Specs/ReportMatchSpecs.cs` | Twelve specs, one of them two tables reported at once |
| M | `tests/CritterCards.Specs/DropPlayerSpecs.cs` | Thirteen specs, one of them a drop made as the next round is paired |
| N | `tests/CritterCards.Specs/StandingsSpecs.cs` | Six specs, each reading `GET /tournaments/{id}/standings` |

**Then update the state page.** Run these four commands at the repo root. They are the state-page rewrite: each changes one row of the slice stages from Handed off to Green. The state page has no appendix; check 2's hash says whether the commands wrote what the freeze expects.

```sh
DOTNET_NOLOGO=1 DOTNET_CLI_TELEMETRY_OPTOUT=1 dotnet run scripts/state-page.cs -- stage "Pair a round" Green
DOTNET_NOLOGO=1 DOTNET_CLI_TELEMETRY_OPTOUT=1 dotnet run scripts/state-page.cs -- stage "Report a match" Green
DOTNET_NOLOGO=1 DOTNET_CLI_TELEMETRY_OPTOUT=1 dotnet run scripts/state-page.cs -- stage "Drop a player" Green
DOTNET_NOLOGO=1 DOTNET_CLI_TELEMETRY_OPTOUT=1 dotnet run scripts/state-page.cs -- stage "See the pairings and standings" Green
```

Commit the fourteen files and the state page, in one or more commits, staging by path.

**Then run the skills.** Once the files are placed and checks 1 to 8 have come out as below, run each of the four JasperFx AI skills that Constraints names over the files it names there, as a review. Log each run in the report, and report what each finds under Context. A finding changes no file.

**Done when.** Checks that are commands go into the report's Verified, each as the command and its full output, as the charter's Oracle requires. The rest are for the look-over to judge.
- Run every `dotnet` command with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set, so its output holds no first-run banner.
- Where a check names an exit code, show it as `$ echo $?` and its output, run in the same shell straight after the command.
- `BASE` is the hash of the base commit: the commit on `main` that adds this handoff. Use the hash itself, never a local `main`, which may be behind, and name it in the report.
- Where a check gives the lines a command must print, compare them with `diff --strip-trailing-cr`, so Windows line endings are not a difference.
- Checks 1 to 8 are commands, run at the repo root after the files are committed. Checks 9 to 11 are for the look-over.

1. `git diff --name-only BASE...HEAD` prints exactly these 16 paths, and nothing else: `Directory.Packages.props`, `docs/handoffs/box-5-pass-2-report.md`, `docs/state.md`, `src/CritterCards/Program.cs`, `src/CritterCards/Tournaments/DropPlayer.cs`, `src/CritterCards/Tournaments/PairRound.cs`, `src/CritterCards/Tournaments/ReportMatch.cs`, `src/CritterCards/Tournaments/Standings.cs`, `src/CritterCards/Tournaments/Swiss.cs`, `src/CritterCards/Tournaments/Tournament.cs`, `tests/CritterCards.Specs/DropPlayerSpecs.cs`, `tests/CritterCards.Specs/FridayNight.cs`, `tests/CritterCards.Specs/PairRoundSpecs.cs`, `tests/CritterCards.Specs/ReportMatchSpecs.cs`, `tests/CritterCards.Specs/ShopHost.cs`, `tests/CritterCards.Specs/StandingsSpecs.cs`.
2. The command below prints exactly the hashes below it. `-t` makes Git Bash print two spaces before each path, as Linux does. A mismatch means a file is not its appendix, or the state page is not what the commands write. It is a stop, not a fix by hand.

```sh
sha256sum -t Directory.Packages.props src/CritterCards/Program.cs src/CritterCards/Tournaments/Tournament.cs src/CritterCards/Tournaments/Swiss.cs src/CritterCards/Tournaments/PairRound.cs src/CritterCards/Tournaments/ReportMatch.cs src/CritterCards/Tournaments/DropPlayer.cs src/CritterCards/Tournaments/Standings.cs tests/CritterCards.Specs/ShopHost.cs tests/CritterCards.Specs/FridayNight.cs tests/CritterCards.Specs/PairRoundSpecs.cs tests/CritterCards.Specs/ReportMatchSpecs.cs tests/CritterCards.Specs/DropPlayerSpecs.cs tests/CritterCards.Specs/StandingsSpecs.cs docs/state.md
```

```text
8d7242e2dbcf877f1321bdd629b35741d76fa8468fc50f9610e661371db4b3e3  Directory.Packages.props
0c6b7747390add087663dacabfe1ae515ff20852c478e9857cd379a4c31808ad  src/CritterCards/Program.cs
3581a0f28e133ca2dd4ec7669dcb53bfc56af0168513390a876d0011c079f26f  src/CritterCards/Tournaments/Tournament.cs
7308f0c75808357bac352b9ab7a4ebba357434de39502cfcb5de78c22307e3cf  src/CritterCards/Tournaments/Swiss.cs
f72a2d89d8adfee95b0fd19ec8968d65444e7973c8eb4d0470935760c39ddd61  src/CritterCards/Tournaments/PairRound.cs
160ea12855f8189c084fc97bc8b3825d4605e48f0d62d3bd63d5b1fcd3c38fe7  src/CritterCards/Tournaments/ReportMatch.cs
9b02af49c14dade5c00f1a76ded39dd894bdf1aa55b071cc6032accdbc873882  src/CritterCards/Tournaments/DropPlayer.cs
19f472d5e78d216789e5945ba55c8cff66e638982ee8de8b0ab4016d9f4d7d91  src/CritterCards/Tournaments/Standings.cs
e484952bef6d559964d8a4a3b4452a56d31f59a96a99c985f6acd7b2ed33ae74  tests/CritterCards.Specs/ShopHost.cs
ed3f7d4f5397a326833fbb62e66ece2e2866b60f1f4fc8d21cc65f1ab8456c9e  tests/CritterCards.Specs/FridayNight.cs
971ab1fa20f33aa7de3666c2fd814dc35f06201aa5f23f3f5856ee5d1053e84b  tests/CritterCards.Specs/PairRoundSpecs.cs
e5ceca4caf4492b0f8301408a4967f03be6547d6ff549f949a2c8c535089983e  tests/CritterCards.Specs/ReportMatchSpecs.cs
f5fc3e99d7db7d4a2dd66ff0186d25cc4c6324d29c0f54bc4042d905de3d0269  tests/CritterCards.Specs/DropPlayerSpecs.cs
731ce42d2b67d9c978d1288084539810ca9686237eaecec711ca2e407d5032d4  tests/CritterCards.Specs/StandingsSpecs.cs
2410af4aba5a2fef49211dafe4167d0dc294ae207049a49d4eef03307c640643  docs/state.md
```

3. The command below prints nothing and exits 1: the four spec classes use no TUnit assert, no `SpecStore` helper but its key and its store, and no pending `throw`; and the tournament's handlers, its standings and `Swiss` return no `MartenOps` side effect and have no `Create` or `Apply`.

```sh
git grep -nE 'Assert\.That|SpecStore\.(Given|EventsOf|EventCount)|NotImplementedException|MartenOps|MediatorOnly|\b(Create|Apply)\(' -- tests/CritterCards.Specs/PairRoundSpecs.cs tests/CritterCards.Specs/ReportMatchSpecs.cs tests/CritterCards.Specs/DropPlayerSpecs.cs tests/CritterCards.Specs/StandingsSpecs.cs tests/CritterCards.Specs/ShopHost.cs src/CritterCards/Tournaments/Tournament.cs src/CritterCards/Tournaments/Swiss.cs src/CritterCards/Tournaments/PairRound.cs src/CritterCards/Tournaments/ReportMatch.cs src/CritterCards/Tournaments/DropPlayer.cs src/CritterCards/Tournaments/Standings.cs
```

4. `git diff -U0 BASE...HEAD -- docs/state.md | grep '^[-+]|'` prints exactly these eight lines, in this order: the state page changed in the rows of the four slices, and nowhere else.

```text
-| Pair a round | `PairRoundSpecs` | Handed off |
-| Report a match | `ReportMatchSpecs` | Handed off |
-| Drop a player | `DropPlayerSpecs` | Handed off |
-| See the pairings and standings | `StandingsSpecs` | Handed off |
+| Pair a round | `PairRoundSpecs` | Green |
+| Report a match | `ReportMatchSpecs` | Green |
+| Drop a player | `DropPlayerSpecs` | Green |
+| See the pairings and standings | `StandingsSpecs` | Green |
```

5. `dotnet build CritterCards.slnx` exits 0, and its last lines say `0 Warning(s)` and `0 Error(s)`.
6. `dotnet test --solution CritterCards.slnx` exits 0, and its summary says `total: 185`, `failed: 0`, `succeeded: 170` and `skipped: 15`.
7. `dotnet test --solution CritterCards.slnx --output Detailed | grep -E '^(passed|skipped|failed) ' | sed 's/ (.*//' | sort` prints the 185 lines below: 170 pass and 15 are skipped, and none fails. A name shows more than once where specs of different slices share it. Against the list pull request 44 left, seven specs are new, `Pairs_a_rematch_only_when_no_other_pairing_is_left`, `Leaves_out_a_player_dropped_as_the_round_is_paired`, `Records_two_tables_reported_at_once`, `Refuses_a_drop_made_as_the_next_round_is_paired`, `Ranks_on_a_corrected_result`, and `Refuses_a_tournament_never_scheduled` twice, for report a match and drop a player; no spec is renamed or removed.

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
passed Answers_over_http_for_a_single
passed Answers_over_http_for_sealed_product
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
passed Refuses_a_round_already_paired
passed Refuses_a_round_not_paired
passed Refuses_a_round_past_the_last
passed Refuses_a_round_while_a_match_of_the_round_before_is_unreported
passed Refuses_a_round_while_registration_is_still_open
passed Refuses_a_round_with_fewer_than_two_players
passed Refuses_a_score_no_best_of_three_match_ends_on
passed Refuses_a_sealed_listing_never_stocked
passed Refuses_a_single_over_http_with_its_reason
passed Refuses_a_start_that_has_passed
passed Refuses_a_table_not_in_the_round
passed Refuses_a_table_whose_next_round_is_already_paired
passed Refuses_a_tournament_already_finished
passed Refuses_a_tournament_already_finished
passed Refuses_a_tournament_already_finished
passed Refuses_a_tournament_id_already_used
passed Refuses_a_tournament_never_scheduled
passed Refuses_a_tournament_never_scheduled
passed Refuses_a_tournament_never_scheduled
passed Refuses_a_tournament_never_scheduled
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
passed Refuses_sealed_product_over_http_with_its_reason
passed Refuses_sealed_product_when_none_are_left
passed Refuses_sealed_product_when_the_credit_is_short
passed Refuses_the_sale_that_loses_the_race_for_the_customers_credit
passed Refuses_the_sale_that_loses_the_race_for_the_last_copy
passed Refuses_the_sale_that_loses_the_race_for_the_last_copy
passed Refuses_the_sale_that_loses_the_race_for_the_last_pack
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
passed Schedules_a_tournament
passed Schedules_one_with_a_buy_in
passed Sells_a_single_for_store_credit
passed Sells_one_at_the_listings_price
passed Sells_one_at_the_listings_price
passed Sells_sealed_product_for_store_credit
passed Sells_the_buy_in
passed Shows_a_customers_balance
passed Shows_a_listing_a_trade_in_opened
passed Shows_none_for_a_customer_with_none
passed Shows_none_sold_on_a_quiet_day
passed Shows_this_rounds_tables
passed Takes_off_fees_refunded
skipped Answers_over_http
skipped Awards_no_credit_for_a_buy_in_tournament
skipped Awards_no_credit_for_a_free_tournament
skipped Counts_prizes
skipped Pays_a_player_who_dropped
skipped Pays_equal_records_equally
skipped Refuses_a_tournament_already_finished
skipped Refuses_a_tournament_never_scheduled
skipped Refuses_a_tournament_that_did_not_fire
skipped Refuses_over_http_with_its_reason
skipped Refuses_to_finish_with_a_match_unreported
skipped Refuses_to_finish_with_a_round_still_to_pair
skipped Rounds_each_prize_down_to_the_cent
skipped Shares_the_pool_by_match_points
skipped Spends_prize_credit_like_any_other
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
  TUnit 1.92.1: newest 1.92.1, newest stable 1.92.1; pin is newest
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

**Why this pass.** It is the second of box 5's three passes, as Erik ruled on a card while box 5, pass 1's handoff was drafted: "Three passes, your lean." Pass 2 is the night itself: pair a round, report a match, drop a player and see the pairings and standings. Pass 3 is finish a tournament, with store credit counting prizes.

**Decided before this pass.** All of these are in `docs/rulings.md` at the commit that adds this handoff.
- The in-store events modelling session's rulings on chapter 4: the shop pairs each round itself, Swiss, round 1 at random, later rounds by match points, no rematches, and a bye for an odd player counted as a match won 2-0; enough rounds to leave one player unbeaten; 3 match points for a win and 1 for a draw; the tiebreakers and their fine print; a drop between rounds with no refund; a correction until the next round is paired; a best-of-three match slip; a player as a customer, by phone, named by the name they gave.
- Erik's ruling that handlers use Wolverine's aggregate handler workflow, also called the decider pattern, wherever a slice's shape fits it, and the Critter Stack's own idioms and features in general.
- Box 4, pass 1's rulings on the exclusive fetch, `ShopSpec`, `WhenInvoked` and `AnotherClerk`, and box 5, pass 1's on the tournament's stream, its handlers' exclusive fetches, the specs' host in solo mode, and the retry on a lock timeout.
- The ruling of pull request 39 that `ShopSpec` keeps `FailOnAWrongStep` and that no spec reads an inline view with `ThenReadModel`, until Bobcat ships the fixes. Neither fix has shipped: Bobcat.TUnit and WolverineFx.Bobcat are still at 1.3.8 and 7.1.1 on NuGet.
- Three questions put to Erik in the thread while this handoff was drafted, each with the option Claude recommended first: how the specs fix round 1's draw, whether the standings are stored or read live, and what pairing does when no pairing avoids a rematch. Each is named below where it applies.
- The rulings this handoff proposes, which its freeze rules: the pins, the draw, the standings, the rematch, the tournament's handlers, the specs, and the stages, as below.

The pull request that adds this handoff also set the four slices to Handed off and wrote the glossary's entries for the draw and a rematch, and brought its entries for Swiss and the standings in line. The four rows read Handed off when this pass starts.

**How the pins move.** CritterWatch and Wolverine.CritterWatch move from 2.0.1 to 2.0.2, the newest on NuGet, checked on 2026-12-14 UTC with `scripts/nuget-check.cs`. CritterWatch 2.0.2 needs Marten 10.1.0, Wolverine.CritterWatch 2.0.2, WolverineFx 7.1.1 and WolverineFx.Http.Marten 7.1.1 or later, all met. No project references either package yet, so the move changes no build. Every other pin is already the newest on NuGet.

**How round 1 is drawn.** `Draw` seats round 1's players before they are paired down, table by table: `Draw.Seat` shuffles them with `Random.Shared`. `Program.cs` registers one with `TryAddSingleton`, as it registers the clock, and `PairRoundHandler.Handle` takes it as a parameter. `ShopHost` replaces it with a draw that seats players in reverse order of registration, so round 1's specs name its tables, and a handler that skipped the draw would pair the players in registration order and fail them. With an odd count, the last player seated takes the bye. This was the first question: option 1, the option Claude recommended. The others were claiming only what any fair draw holds, which a handler pairing in registration order would pass, and a seeded `Random`, whose tables no reader could explain.

**How the standings are read.** `GET /tournaments/{id}/standings` takes the tournament as a `[ReadAggregate]` parameter, which Wolverine reads with `FetchLatest`, folding its stream as it stands, and answers 404 for a tournament never scheduled. `Standings.Of` ranks it with `Swiss.Rank`, the ranking the next round is paired by. No document is stored, so the view has no projection and no `IncludeType` list; the retrospectives' lesson on `IncludeType` has nothing to guard here. Reading the codegen preview of the route: Wolverine parses `id`, answers 404 if it is not a GUID or the tournament is null, and writes the standings as JSON. This was the second question: option 1, the option Claude recommended. The others were an inline projection with a stored document, which would have to keep every player's opponents and games to rank them, and so repeat the tournament's state and its ranking with seven `IncludeType` events to guard; and an inline snapshot of `Tournament`, which would change how pass 1's handlers fetch the tournament. The declared `StandingsSpecs` said the view would be kept inline; its summary comment now says how it is read.

**How a round is paired.** `Swiss.Pair` pairs the players still in, those who have not dropped. Round 1 places them as the draw seats them; a later round places them as `Swiss.Rank` ranks them. With an odd count, the bye goes to the lowest-placed player who has not had one; the others are paired down from the top, each with the highest-placed player they have not met, backtracking where a pairing further down would need a rematch. If no pairing of the rest avoids a rematch with that bye, the next-lowest player without one is tried. Only when none works are the players paired down from the top as if none had met, with the bye to the lowest-placed player who has not had one. That happens in a two-player tournament's second round, or when drops leave only players who have met. This was the third question: option 1, the option Claude recommended, which amends "no rematches" to "no rematch while any other pairing is left". The others were refusing the round with its reason, which would leave a two-player tournament unable to play its second round, and pass 3's finish, which refuses while a round is still to pair, unable to finish it; and capping rounds at players less one, which mends the two-player case but not drops.
- A tournament plays 2 rounds for up to 4 players, 3 for up to 8 and 4 for up to 16, as ruled, and one more each time the players double after that, since a tournament's seats are not capped at 16.
- `Swiss.Rank` ranks every player registered, dropped or not: by match points, then opponents' match-win share, then game-win share, then opponents' game-win share, then earlier registration. Only reported matches count. A bye counts as a match won 2-0 and is not an opponent. Each opponent's match-win share is floored at 33%, as ruled; their game-win share is not, since the ruling floors only the first. A player with no opponent yet has opponents' shares of 0, and a player with no game played a game-win share of 0.
- Each share is rounded to four places, as the standings show it, before players are ranked by it, so the order a clerk sees is explained by the numbers shown.

**How the tournament is decided.**
- `Tournament` keeps its rounds as `PairedRound`s, each with its tables, its bye, and a `MatchResult` for each table reported, by table number; the players who dropped; and each player's name. `MatchReported` and `MatchCorrected` both set a table's result. `TournamentFinished`, pass 3's event, sets a new `TournamentStage`, `Finished`, added last to the enum, so the three commands refuse a finished tournament now. A tournament is under way while its `TournamentStage` is `RegistrationClosed`: after registration closes, and until it is finished.
- Pair a round, report a match and drop a player take the tournament as `[WriteAggregate(LoadStyle = ConcurrencyStyle.Exclusive, OnMissing = OnMissing.ProblemDetailsWith400)]`, with pass 1's message for a tournament never scheduled. Each `Handle` returns its event, which Wolverine appends to the tournament, as the codegen preview of each shows: `AppendOne` for pair a round and drop a player, `AppendMany` for report a match. Two clerks writing one tournament wait for each other, so each spec of a race below claims the second save's outcome.
- Pair a round's `Validate` refuses, in order: registration still open, a tournament not under way, a round past the last, a round other than the next, a match of the round before unreported, and fewer than two players still in.
- Report a match's `Validate` refuses, in order: a score no best-of-three match ends on, a round not paired, a tournament not under way, a table not in the round, and a round whose next round is paired. A table reported before is corrected, with `MatchCorrected`.
- Drop a player's `Validate` refuses, in order: no phone, a player not registered, a player already dropped, a drop before round 1 is paired, a tournament not under way, and a round under way. The player drops after the last round paired.
- Report a match and drop a player check for the one `TournamentStage` they require, `RegistrationClosed`, and refuse every other, after `wolverine-http-marten-integration` said a guard that lists the states it refuses fails open on any it did not list.

**How the specs run.** The four spec classes each derive from `ShopSpec`, take `ShopHost` through `[ClassDataSource<ShopHost>(Shared = SharedType.PerTestSession)]`, and carry `[NotInParallel(SpecStore.NotInParallelKey)]`. `ShopSpec`, `SpecStore` and `AnotherClerk` do not change. `FridayNight` gains the places of six players by name, Robin, Sam, Alex, Jordan, Casey and Morgan, a tournament under way with a minimum to fire of two, and helpers for a round paired, a match reported or corrected, a player dropped, both rounds of four players played, and the tournament finished.
- The specs keep the names they were declared with, and no spec is removed. Each refusal reason has a spec; a tournament never scheduled gains one for report a match and for drop a player, as pair a round already had.
- "Never gives one player a second bye" was declared after round 1, where Casey, with the bye's 3 match points, could not be the lowest-placed player, so a pairing that gave a second bye would have passed it. It now pairs round 3 of five players, after round 2 leaves Casey lowest-placed: the bye goes to Sam.
- "Breaks ties by opponents' match-win then game-win" plays two rounds of six players. Jordan and Casey have 6 match points each, and Jordan's opponents won more, though Casey won more games; Sam and Alex have 3, and Morgan and Robin none, with opponents level, so game-win share ranks them, though Alex's and Robin's opponents won more games. It was found by a search over random results while drafting, since a first scenario ranked the same with the opponents' tiebreaker taken out.
- Each command that writes the tournament has one spec of a race with `AnotherClerk`, as the retrospectives ask of a stream two commands write: pair a round with a drop being saved, which the round leaves out; report a match with another table being reported, both recorded; and drop a player with the next round being paired, refused with its reason, a 400.
- The standings' specs read with `WhenReading` over `GET /tournaments/{id}/standings`. They claim the order with an own step, since `ThenMatches` compares a collection as a set; "Ranks on a corrected result" gives `MatchCorrected` a spec in the standings. The 404 spec claims `ThenNotFound`.

**Not in this pass.**
- No change to `global.json`, either `.csproj`, `CritterCards.slnx` or the CI workflow.
- None of these is touched: `Entry.cs`, `FinishTournament.cs`, the handlers of pass 1, `UpcomingTournament.cs`, `EventStore.cs`, everything under `src/CritterCards/Credit/`, `src/CritterCards/Sealed/`, `src/CritterCards/Singles/` and `src/CritterCards/TradeIns/`, `ShopSpec.cs`, `SpecStore.cs`, `AnotherClerk.cs`, and every spec class but the four of this pass.
- Finish a tournament, prizes and see store credit's change are pass 3's. Their 15 specs stay pending.
- No spec of the retry on a lock timeout, as in pass 1. Over HTTP, a lock that times out stays parked on the cut list.
- The ledger on the state page is not touched; the coordinator adds the sessions as Erik counts them.
- No change to `README.md`, `AGENTS.md`, `docs/charter.md`, `docs/constraints.md`, `docs/cut-list.md`, `docs/glossary.md`, `docs/rulings.md`, `docs/tooling-triggers.md` or `docs/handoffs/template.md`. The pull request that adds this handoff wrote this pass's rulings and glossary entries.
- The canvas is not touched here. When the four slices go Green, the retrospective's thread brings them in line, with the seven new specs, the two declared specs whose scenarios changed, and the grey answer to "Can a tournament be cancelled, or a player drop out?", which still says drops are parked: drops became slice 18, and this pass builds it.
- The open items on `docs/state.md` stay open.

**Checked before the freeze**, on 2026-12-14 UTC on Erik's PC, on SDK 11.0.101 with Docker 29.10.1. In a scratch clone of `main` at `f1372e6`, with this handoff's companion changes to the docs made, these exact files were placed and the state-page commands run as above. They gave every output above: the build had no warnings, `codegen test` compiled every chain, and `dotnet test` reported 185 specs, 170 passing and 15 skipped. The full suite then ran 20 more times in a row, the same each time; no spec failed on a repeat run. Each of these changes, made one at a time to the placed files and then undone, failed the specs named:
- pair a round without its exclusive fetch, `Leaves_out_a_player_dropped_as_the_round_is_paired`; report a match without it, `Records_two_tables_reported_at_once`; drop a player without it, `Refuses_a_drop_made_as_the_next_round_is_paired`;
- round 1 not seated by the draw, `Pairs_round_1_at_random`, `Gives_the_bye_when_the_count_is_odd` and pair a round's `Answers_over_http`;
- a second bye allowed, `Never_gives_one_player_a_second_bye`; only the first bye tried, `Leaves_a_dropped_player_out_of_later_rounds` and `Leaves_out_a_player_dropped_as_the_round_is_paired`; rematches not avoided, those two, `Never_gives_one_player_a_second_bye` and `Never_pairs_two_players_a_second_time`; no last resort, `Pairs_a_rematch_only_when_no_other_pairing_is_left`;
- `MatchCorrected` not folded, `Ranks_on_a_corrected_result`; a report always recorded as new, `Corrects_a_result_before_the_next_round`; a correction let through after the next round, `Refuses_a_table_whose_next_round_is_already_paired`;
- `PlayerDropped` not folded, five specs, among them `Keeps_a_dropped_player_in_the_standings` and `Refuses_a_player_already_dropped`; `TournamentFinished` not folded, report a match's and drop a player's `Refuses_a_tournament_already_finished`, though not pair a round's, which asks for round 3 of two, as declared, and is refused as past the last round either way;
- a drop let through mid-round, `Refuses_a_drop_while_a_round_is_paired_but_not_all_reported` and the race above; a round let through with a match unreported, `Refuses_a_round_while_a_match_of_the_round_before_is_unreported`; always 2 rounds, `Never_gives_one_player_a_second_bye` and `Never_pairs_two_players_a_second_time`;
- no floor on opponents' match-win share, `Breaks_ties_by_opponents_match_win_then_game_win` and `Keeps_a_dropped_player_in_the_standings`; no opponents' match-win tiebreaker, `Breaks_ties_by_opponents_match_win_then_game_win`; no game-win tiebreaker, it, `Keeps_a_dropped_player_in_the_standings` and `Pairs_later_rounds_by_match_points`; the bye not counted, ten specs; later registration first, `Ranks_players_by_match_points` and `Ranks_on_a_corrected_result`.

One change stayed green: leaving out the third tiebreaker, opponents' game-win share. No spec ranks two players level on match points, opponents' match-win share and game-win share; the declared specs name none, so it is guarded by the ruling, not a spec, as pass 1's retrospective found of three others.

The code Wolverine generates for the three handlers and `GET /tournaments/{id}/standings` was read with `codegen-preview`: each handler fetches the tournament for exclusive writing, stops on a tournament never scheduled, runs `Validate`, then `Handle`, appends what it returns and saves once; the standings fetch the tournament with `FetchLatest`.

**Skills run while drafting.** The JasperFx AI skills on Erik's PC, run by the thread that wrote this handoff. None was copied or committed.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 2026-12-14 15:18:55 | `critterstack-sdd-bobcat-authoring` | The four declared spec classes, before they were written | Nothing | `WhenReading` returns null on a 4xx and `ThenNotFound` claims a 404; a collection is matched as a set, so order takes an own step; an act wrapped in an own helper loses its slice's trigger (BOBCAT045), so the standings' specs call `WhenReading` themselves |
| 2026-12-14 15:31 (about) | `marten-aggregate-handler-workflow` | `PairRound.cs`, `ReportMatch.cs`, `DropPlayer.cs` and `Tournament.cs` | Nothing | A single event or `IEnumerable<object>` returned is appended; read the codegen preview and run `codegen test`, which compiled every chain |
| 2026-12-14 15:32 (about) | `wolverine-http-marten-integration` | `Standings.cs` and the three POST endpoints | `ReportMatch.cs` and `DropPlayer.cs`: their guards check for the `TournamentStage` they require | `[ReadAggregate]` takes the route's `id` and answers 404 by default; `EmptyResponse` keeps an event out of the body; a guard that lists the states it refuses fails open on the rest |

**From earlier reports**, still true where they apply on Erik's PC. None of these is a deviation, and none is to be worked around:
- A GitHub tool may append a footer to a pull request body it writes, and the platform may put an attribution header on top of it. The look-over thread keeps any header and footer out of the squash commit, and the squash merge carries Erik's name.
- The session may name its own working branch, `claude/project-thread-…`; the pass uses the branch this handoff names.
- CI runs only on a pull request, so the pass may open its pull request with a placeholder body and then set the body to the report's Summary.
- Any version NuGet gained since the freeze is a finding, not a deviation, when the NuGet check exits 0 and every floor is met.
- A `dotnet` command may log that it could not reach Microsoft's telemetry hosts. The environment variables above turn that off; if it shows anyway, it is not a deviation.
- The specs' host logs "The async daemon is disabled" at startup: Marten's own daemon is off because Wolverine runs it. It is not a deviation.
- Typing the placement command once inside a shell function, with `X` and `FILE` as its two arguments, is fine.
- Running `sha256sum -c` against the hashes above before check 2 is fine.
- To show an exit code, capture it straight after the command, before anything else prints.
- Requesting Erik's review on the pull request may not take, since he is its author on GitHub; assigning him is enough.
- A skill review may read the code Wolverine generates, with `dotnet run --no-build --project src/CritterCards -- wolverine-diagnostics codegen-preview` or `codegen test`, and `ConnectionStrings__Marten` set in the shell to a placeholder for a server that does not exist, writing the previews outside the repo. It changes no file. `dotnet run -- describe` prints the shell's environment; do not run it.
- The report's "The record" counts every commit on the branch, its own last one included, from `git log --oneline BASE..HEAD` once that commit is made.
- After a file is restored over a changed one, a build may skip it, since the restored file can be older than the last build; touch it first.

## Constraints

- Touch nothing this handoff does not name.
  - No behaviour beyond the appendices: no other handler, endpoint, projection, event record or setting changes.
  - No change to any spec, `ShopSpec`, `SpecStore` or `AnotherClerk` beyond Appendices I to N.
  - No package reference beyond Appendix A, no change to the CI workflow, no skill file and no `.claude/` folder.
  - No change to `README.md`, `AGENTS.md`, `docs/charter.md`, `docs/constraints.md`, `docs/cut-list.md`, `docs/glossary.md`, `docs/rulings.md`, `docs/tooling-triggers.md` or `docs/handoffs/template.md`.
  - The four state-page commands are run once each, as above, and the state page is changed in no other way.
- Use the JasperFx AI skills this handoff names, only to review the frozen code once it is placed and checks 1 to 8 have come out as above:
  - `marten-aggregate-handler-workflow`, over `PairRound.cs`, `ReportMatch.cs`, `DropPlayer.cs` and `Tournament.cs`;
  - `wolverine-http-marten-integration`, over `Standings.cs` and the three handlers' endpoints;
  - `critterstack-troubleshooting-concurrency`, over the three handlers' exclusive fetches and the three race specs;
  - `critterstack-sdd-bobcat-authoring`, over the four spec classes, `ShopHost.cs` and `FridayNight.cs`.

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
    <PackageVersion Include="TUnit" Version="1.92.1" />
    <PackageVersion Include="Testcontainers.PostgreSql" Version="4.17.0" />
  </ItemGroup>
</Project>
````

## Appendix B — `src/CritterCards/Program.cs`

````csharp
using CritterCards;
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
// dead letter queue. Round 1 of a tournament seats its players by a draw at random.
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
});
builder.Services.AddWolverineHttp();

var app = builder.Build();

app.MapWolverineEndpoints();

return await app.RunJasperFxCommands(args);

/// <summary>The shop's entry point, public so the specs can start the host with Alba.</summary>
public partial class Program;
````

## Appendix C — `src/CritterCards/Tournaments/Tournament.cs`

````csharp
using System.Collections.Immutable;
using JasperFx.Events;

namespace CritterCards.Tournaments;

/// <summary>Where a tournament is in its life, as its commands decide on it.</summary>
public enum TournamentStage
{
    /// <summary>No TournamentScheduled has opened its stream.</summary>
    NotScheduled,

    /// <summary>Scheduled, and open for registration until its start.</summary>
    Open,

    /// <summary>Registration closed at the start, with at least the minimum to fire registered: its rounds are played.</summary>
    RegistrationClosed,

    /// <summary>Called off at the start, short of its minimum to fire.</summary>
    DidNotFire,

    /// <summary>Finished, with its prizes paid.</summary>
    Finished
}

/// <summary>
/// A tournament as its commands decide on it, and as its standings are read: what TournamentScheduled set, the
/// customer ids of the players registered, in the order they registered, and the names they gave, the cash fees they
/// paid, its stage, its rounds as paired with each result reported, and the players who dropped. Marten folds a
/// tournament's stream with Evolve, event by event, starting from a tournament not yet scheduled.
/// </summary>
public sealed record Tournament(
    Guid Id,
    string Game,
    string Name,
    DateTimeOffset StartsAt,
    int Seats,
    int MinimumToFire,
    Entry Entry,
    IReadOnlyList<Guid> Players,
    decimal CashFeesPaid,
    TournamentStage Stage)
{
    /// <summary>A tournament not yet scheduled, which Marten starts folding from.</summary>
    public Tournament() : this(Guid.Empty, "", "", default, 0, 0, Entry.CashFee(0m), [], 0m, TournamentStage.NotScheduled)
    {
    }

    /// <summary>The name each player gave, by their customer id.</summary>
    public ImmutableDictionary<Guid, string> Names { get; init; } = ImmutableDictionary<Guid, string>.Empty;

    /// <summary>The rounds paired so far, round 1 first.</summary>
    public ImmutableList<PairedRound> Rounds { get; init; } = [];

    /// <summary>The customer ids of the players who dropped.</summary>
    public ImmutableHashSet<Guid> Dropped { get; init; } = [];

    /// <summary>The seats no player has taken yet.</summary>
    public int SeatsLeft => Seats - Players.Count;

    /// <summary>
    /// The rounds the tournament plays, enough to leave one player unbeaten: 2 for up to 4 players, 3 for up to 8,
    /// 4 for up to 16, and one more each time the players double.
    /// </summary>
    public int RoundsToPlay
    {
        get
        {
            var rounds = 2;
            while (1 << rounds < Players.Count)
                rounds++;
            return rounds;
        }
    }

    /// <summary>The round paired last, or none before round 1.</summary>
    public PairedRound? LastRound => Rounds.IsEmpty ? null : Rounds[^1];

    /// <summary>The players who have not dropped, in the order they registered.</summary>
    public IReadOnlyList<Guid> StillIn => [.. Players.Where(player => !Dropped.Contains(player))];

    /// <summary>The tournament after one more of its events.</summary>
    public Tournament Evolve(IEvent e) => e.Data switch
    {
        TournamentScheduled scheduled => this with
        {
            Id = scheduled.TournamentId,
            Game = scheduled.Game,
            Name = scheduled.Name,
            StartsAt = scheduled.StartsAt,
            Seats = scheduled.Seats,
            MinimumToFire = scheduled.MinimumToFire,
            Entry = scheduled.Entry,
            Stage = TournamentStage.Open,
        },
        PlayerRegistered registered => this with
        {
            Players = [.. Players, registered.CustomerId],
            Names = Names.SetItem(registered.CustomerId, registered.PlayerName),
            CashFeesPaid = CashFeesPaid + (registered.EntryPaid.Fee ?? 0m),
        },
        RegistrationClosed => this with { Stage = TournamentStage.RegistrationClosed },
        TournamentDidNotFire => this with { Stage = TournamentStage.DidNotFire },
        RoundPaired paired => this with
        {
            Rounds = Rounds.Add(new PairedRound(paired.Round, paired.Tables, paired.Bye, ImmutableDictionary<int, MatchResult>.Empty)),
        },
        MatchReported reported => WithResult(reported.Round, reported.Table,
            new MatchResult(reported.FirstPlayerGames, reported.SecondPlayerGames)),
        MatchCorrected corrected => WithResult(corrected.Round, corrected.Table,
            new MatchResult(corrected.FirstPlayerGames, corrected.SecondPlayerGames)),
        PlayerDropped dropped => this with { Dropped = Dropped.Add(dropped.CustomerId) },
        TournamentFinished => this with { Stage = TournamentStage.Finished },
        _ => this,
    };

    /// <summary>The tournament with a table's result, reported or corrected, standing in its round.</summary>
    private Tournament WithResult(int round, int table, MatchResult result) =>
        Rounds.FirstOrDefault(paired => paired.Number == round) is { } paired
            ? this with { Rounds = Rounds.Replace(paired, paired with { Results = paired.Results.SetItem(table, result) }) }
            : this;
}

/// <summary>A round as paired, with the result of each of its tables reported so far, by table number.</summary>
public sealed record PairedRound(
    int Number,
    IReadOnlyList<Table> Tables,
    Guid? Bye,
    ImmutableDictionary<int, MatchResult> Results)
{
    /// <summary>Whether every table of the round has a result.</summary>
    public bool AllReported => Tables.All(table => Results.ContainsKey(table.Number));
}

/// <summary>A match's result from its slip: the games each player won, the table's first player first.</summary>
public sealed record MatchResult(int FirstPlayerGames, int SecondPlayerGames);
````

## Appendix D — `src/CritterCards/Tournaments/Swiss.cs`

````csharp
namespace CritterCards.Tournaments;

/// <summary>
/// How the shop runs a Swiss tournament: the match points for a win and a draw, the floor on each opponent's match-win
/// share, how players are ranked, and how a round is paired. Pairing a round and reading the standings both rank by
/// it, so the standings a clerk reads are the ones the next round is paired by.
/// </summary>
public static class Swiss
{
    /// <summary>The match points for a match won, a bye included.</summary>
    public const int PointsForAWin = 3;

    /// <summary>The match points for a match drawn.</summary>
    public const int PointsForADraw = 1;

    /// <summary>The least an opponent's match-win share counts for in a player's tiebreaker: 33%.</summary>
    public const decimal OpponentsMatchWinFloor = 0.33m;

    /// <summary>Whether a match slip's score is one a best-of-three match ends on: 2-0, 2-1 or 1-0 either way, 1-1 or 0-0.</summary>
    public static bool IsBestOfThree(int firstPlayerGames, int secondPlayerGames) =>
        firstPlayerGames is >= 0 and <= 2 && secondPlayerGames is >= 0 and <= 2
        && !(firstPlayerGames == 2 && secondPlayerGames == 2);

    /// <summary>
    /// Every player registered, dropped or not, ranked: by match points, then opponents' match-win share, then
    /// game-win share, then opponents' game-win share, then earlier registration. Only the matches reported count, and
    /// a bye counts as a match won 2-0 with no opponent. Each share is rounded to four places, as the standings show
    /// it, before players are ranked by it.
    /// </summary>
    public static IReadOnlyList<SwissRecord> Rank(Tournament tournament)
    {
        var played = tournament.Players.ToDictionary(player => player, _ => new Played());
        foreach (var round in tournament.Rounds)
        {
            if (round.Bye is { } bye)
                played[bye].Add(gamesWon: 2, gamesLost: 0, opponent: null);

            foreach (var table in round.Tables)
            {
                if (!round.Results.TryGetValue(table.Number, out var result))
                    continue;

                played[table.FirstPlayer].Add(result.FirstPlayerGames, result.SecondPlayerGames, table.SecondPlayer);
                played[table.SecondPlayer].Add(result.SecondPlayerGames, result.FirstPlayerGames, table.FirstPlayer);
            }
        }

        return
        [
            .. tournament.Players
                .Select((player, registered) =>
                {
                    var record = played[player];
                    var opponents = record.Opponents.Select(opponent => played[opponent]).ToList();
                    return new SwissRecord(
                        player,
                        record.MatchPoints,
                        record.Wins,
                        record.Losses,
                        record.Draws,
                        Share(opponents.Count == 0 ? 0m
                            : opponents.Average(opponent => Math.Max(opponent.MatchWin, OpponentsMatchWinFloor))),
                        Share(record.GameWin),
                        Share(opponents.Count == 0 ? 0m : opponents.Average(opponent => opponent.GameWin)),
                        registered,
                        tournament.Dropped.Contains(player));
                })
                .OrderByDescending(record => record.MatchPoints)
                .ThenByDescending(record => record.OpponentsMatchWin)
                .ThenByDescending(record => record.GameWin)
                .ThenByDescending(record => record.OpponentsGameWin)
                .ThenBy(record => record.Registered),
        ];
    }

    /// <summary>
    /// Pairs the tournament's next round from the players still in, table 1 first, each table's first player the
    /// higher placed. Round 1 places them as the draw seats them; a later round places them as they rank. With an odd
    /// count, the bye goes to the lowest-placed player who has not had one, and the rest are paired down from the top,
    /// each with the highest-placed player they have not met. When no pairing avoids a rematch, as in a two-player
    /// tournament's second round, the players are paired down from the top as if none had met.
    /// </summary>
    public static (IReadOnlyList<Table> Tables, Guid? Bye) Pair(Tournament tournament, Draw draw)
    {
        var stillIn = tournament.StillIn;
        var placed = tournament.Rounds.IsEmpty
            ? draw.Seat(stillIn)
            : [.. Rank(tournament).Select(record => record.CustomerId).Where(stillIn.Contains)];

        var met = tournament.Rounds
            .SelectMany(round => round.Tables)
            .SelectMany(table => new[] { (table.FirstPlayer, table.SecondPlayer), (table.SecondPlayer, table.FirstPlayer) })
            .ToHashSet();
        var hadABye = tournament.Rounds.Select(round => round.Bye).OfType<Guid>().ToHashSet();

        IReadOnlyList<Guid?> byes = placed.Count % 2 == 0
            ? [null]
            : [.. placed.Reverse().Where(player => !hadABye.Contains(player)).Cast<Guid?>().DefaultIfEmpty(placed[^1])];

        foreach (var bye in byes)
        {
            if (PairDown([.. placed.Where(player => player != bye)], met) is { } pairs)
                return (Number(pairs), bye);
        }

        var lastResort = byes[0];
        return (Number(PairDown([.. placed.Where(player => player != lastResort)], new HashSet<(Guid, Guid)>())!), lastResort);
    }

    /// <summary>The players paired from the top, each with the highest-placed player they have not met, or none if no such pairing exists.</summary>
    private static List<(Guid, Guid)>? PairDown(IReadOnlyList<Guid> placed, IReadOnlySet<(Guid, Guid)> met)
    {
        if (placed.Count == 0)
            return [];

        var first = placed[0];
        for (var next = 1; next < placed.Count; next++)
        {
            if (met.Contains((first, placed[next])))
                continue;

            var rest = placed.Where((_, at) => at != 0 && at != next).ToList();
            if (PairDown(rest, met) is { } pairs)
                return [(first, placed[next]), .. pairs];
        }

        return null;
    }

    private static IReadOnlyList<Table> Number(List<(Guid First, Guid Second)> pairs) =>
        [.. pairs.Select((pair, at) => new Table(at + 1, pair.First, pair.Second))];

    private static decimal Share(decimal share) => Math.Round(share, 4, MidpointRounding.AwayFromZero);

    /// <summary>One player's matches so far.</summary>
    private sealed class Played
    {
        public int Wins { get; private set; }
        public int Losses { get; private set; }
        public int Draws { get; private set; }
        public List<Guid> Opponents { get; } = [];
        private int gamesWon;
        private int gamesPlayed;

        public int MatchPoints => Wins * PointsForAWin + Draws * PointsForADraw;

        public decimal MatchWin =>
            Wins + Losses + Draws == 0 ? 0m : MatchPoints / (decimal)(PointsForAWin * (Wins + Losses + Draws));

        public decimal GameWin => gamesPlayed == 0 ? 0m : gamesWon / (decimal)gamesPlayed;

        public void Add(int gamesWon, int gamesLost, Guid? opponent)
        {
            if (gamesWon > gamesLost)
                Wins++;
            else if (gamesWon < gamesLost)
                Losses++;
            else
                Draws++;

            this.gamesWon += gamesWon;
            gamesPlayed += gamesWon + gamesLost;
            if (opponent is { } met)
                Opponents.Add(met);
        }
    }
}

/// <summary>
/// One player's record as Swiss ranks it: match points, their record, the three tiebreakers, each a share from 0 to 1
/// rounded to four places, the place they registered in, from 0, and whether they dropped.
/// </summary>
public sealed record SwissRecord(
    Guid CustomerId,
    int MatchPoints,
    int Wins,
    int Losses,
    int Draws,
    decimal OpponentsMatchWin,
    decimal GameWin,
    decimal OpponentsGameWin,
    int Registered,
    bool Dropped);

/// <summary>
/// How round 1 seats a tournament's players before they are paired down, table by table: at random. The shop's host
/// provides one; the specs' host provides its own, so a spec can say what round 1's tables are.
/// </summary>
public class Draw
{
    /// <summary>The players in the order round 1 seats them.</summary>
    public virtual IReadOnlyList<Guid> Seat(IReadOnlyList<Guid> players)
    {
        var seated = players.ToArray();
        Random.Shared.Shuffle(seated);
        return seated;
    }
}
````

## Appendix E — `src/CritterCards/Tournaments/PairRound.cs`

````csharp
using Microsoft.AspNetCore.Mvc;
using Wolverine.Http;
using Wolverine.Marten;
using Wolverine.Persistence;

namespace CritterCards.Tournaments;

/// <summary>
/// Slice 16: the clerk pairs the tournament's next round, Swiss, worked out from the tournament's own events: round 1
/// at random, later rounds by match points, no rematches, and a bye for an odd player.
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

## Appendix F — `src/CritterCards/Tournaments/ReportMatch.cs`

````csharp
using Microsoft.AspNetCore.Mvc;
using Wolverine.Http;
using Wolverine.Marten;
using Wolverine.Persistence;

namespace CritterCards.Tournaments;

/// <summary>
/// Slice 17: the clerk reports a match from its match slip: the round, the table, and the games each player won, the
/// table's first player first. A table reported again before the next round is paired corrects its result.
/// </summary>
public sealed record ReportMatch(
    Guid TournamentId,
    int Round,
    int Table,
    int FirstPlayerGames,
    int SecondPlayerGames);

/// <summary>A match reported, on the tournament's stream.</summary>
public sealed record MatchReported(
    Guid TournamentId,
    int Round,
    int Table,
    int FirstPlayerGames,
    int SecondPlayerGames,
    DateTimeOffset ReportedAt);

/// <summary>A match reported again before the next round was paired, on the tournament's stream. Its result stands in place of the first.</summary>
public sealed record MatchCorrected(
    Guid TournamentId,
    int Round,
    int Table,
    int FirstPlayerGames,
    int SecondPlayerGames,
    DateTimeOffset CorrectedAt);

/// <summary>
/// Handles ReportMatch as a Wolverine message and as an HTTP endpoint, POST /tournaments/matches, in Wolverine's
/// aggregate handler workflow. Wolverine fetches the tournament for exclusive writing, refuses one never scheduled,
/// then runs Validate, then Handle, and saves. Two clerks reporting two tables at once are both recorded, one after
/// the other, and a result being saved as the next round is paired is either in that pairing or refused.
/// </summary>
public static class ReportMatchHandler
{
    /// <summary>Refuses with problem details, a 400 over HTTP with the reason as its detail, or lets the report go on.</summary>
    public static ProblemDetails Validate(ReportMatch command, Tournament tournament)
    {
        var round = tournament.Rounds.FirstOrDefault(paired => paired.Number == command.Round);
        var reason = command switch
        {
            _ when !Swiss.IsBestOfThree(command.FirstPlayerGames, command.SecondPlayerGames) =>
                "A match slip's score is 2-0, 2-1 or 1-0 either way for a win, or 1-1 or 0-0 for a draw.",
            _ when round is null => $"Round {command.Round} is not paired.",
            _ when tournament.Stage != TournamentStage.RegistrationClosed => "That tournament is over.",
            _ when round.Tables.All(table => table.Number != command.Table) =>
                $"Round {command.Round} has no table {command.Table}.",
            _ when tournament.Rounds.Count > command.Round =>
                $"Round {command.Round}'s results stand, since round {command.Round + 1} is paired.",
            _ => null,
        };

        return reason is not null ? new ProblemDetails { Detail = reason, Status = 400 } : WolverineContinue.NoProblems;
    }

    /// <summary>Records the table's result, or corrects it if the table was reported before.</summary>
    [WolverinePost("/tournaments/matches"), EmptyResponse]
    public static IEnumerable<object> Handle(
        ReportMatch command,
        [WriteAggregate(LoadStyle = ConcurrencyStyle.Exclusive,
            OnMissing = OnMissing.ProblemDetailsWith400, MissingMessage = RegisterForTournamentHandler.NeverScheduled)]
        Tournament tournament,
        TimeProvider clock)
    {
        var now = clock.GetUtcNow();
        if (tournament.Rounds[command.Round - 1].Results.ContainsKey(command.Table))
            yield return new MatchCorrected(tournament.Id, command.Round, command.Table,
                command.FirstPlayerGames, command.SecondPlayerGames, now);
        else
            yield return new MatchReported(tournament.Id, command.Round, command.Table,
                command.FirstPlayerGames, command.SecondPlayerGames, now);
    }
}
````

## Appendix G — `src/CritterCards/Tournaments/DropPlayer.cs`

````csharp
using CritterCards.Credit;
using Microsoft.AspNetCore.Mvc;
using Wolverine.Http;
using Wolverine.Marten;
using Wolverine.Persistence;

namespace CritterCards.Tournaments;

/// <summary>
/// Slice 18: the clerk drops a player between rounds, by their phone. There is no refund; the player is left out of
/// later pairings and still ranked on the results they played.
/// </summary>
public sealed record DropPlayer(
    Guid TournamentId,
    string Phone);

/// <summary>A player dropped, on the tournament's stream, after the round they last played.</summary>
public sealed record PlayerDropped(
    Guid TournamentId,
    Guid CustomerId,
    int AfterRound,
    DateTimeOffset DroppedAt);

/// <summary>
/// Handles DropPlayer as a Wolverine message and as an HTTP endpoint, POST /tournaments/drops, in Wolverine's
/// aggregate handler workflow. Wolverine fetches the tournament for exclusive writing, refuses one never scheduled,
/// then runs Validate, then Handle, and saves. A drop made as the next round is being paired waits for the pairing,
/// and is then refused, since that round is under way.
/// </summary>
public static class DropPlayerHandler
{
    /// <summary>Refuses with problem details, a 400 over HTTP with the reason as its detail, or lets the drop go on.</summary>
    public static ProblemDetails Validate(DropPlayer command, Tournament tournament)
    {
        var player = Customer.IdFor(command.Phone);
        var round = tournament.LastRound;
        var reason = command switch
        {
            _ when Customer.DigitsOf(command.Phone).Length == 0 => "A drop needs the player's phone.",
            _ when !tournament.Players.Contains(player) => "That player is not registered.",
            _ when tournament.Dropped.Contains(player) => "That player has already dropped.",
            _ when round is null => "A player drops between rounds, once round 1 is paired.",
            _ when tournament.Stage != TournamentStage.RegistrationClosed => "That tournament is over.",
            _ when !round.AllReported => $"A player drops between rounds, and round {round.Number} is under way.",
            _ => null,
        };

        return reason is not null ? new ProblemDetails { Detail = reason, Status = 400 } : WolverineContinue.NoProblems;
    }

    /// <summary>Drops the player after the round they last played.</summary>
    [WolverinePost("/tournaments/drops"), EmptyResponse]
    public static PlayerDropped Handle(
        DropPlayer command,
        [WriteAggregate(LoadStyle = ConcurrencyStyle.Exclusive,
            OnMissing = OnMissing.ProblemDetailsWith400, MissingMessage = RegisterForTournamentHandler.NeverScheduled)]
        Tournament tournament,
        TimeProvider clock) =>
        new(tournament.Id, Customer.IdFor(command.Phone), tournament.Rounds.Count, clock.GetUtcNow());
}
````

## Appendix H — `src/CritterCards/Tournaments/Standings.cs`

````csharp
using Wolverine.Http;
using Wolverine.Marten;

namespace CritterCards.Tournaments;

/// <summary>
/// Slice 19: one tournament's pairings and standings, read from its events: each player, ranked as the next round is
/// paired, and the last round's tables, as reported or corrected, with the player on its bye. Round is 0 before round 1
/// is paired.
/// </summary>
public sealed record Standings(
    Guid TournamentId,
    int Round,
    IReadOnlyList<PlayerStanding> Players,
    IReadOnlyList<StandingsTable> Tables,
    string? Bye)
{
    /// <summary>The standings of a tournament, as Swiss ranks its players.</summary>
    public static Standings Of(Tournament tournament)
    {
        var round = tournament.LastRound;
        return new Standings(
            tournament.Id,
            round?.Number ?? 0,
            [
                .. Swiss.Rank(tournament).Select(record => new PlayerStanding(
                    record.CustomerId, tournament.Names[record.CustomerId], record.MatchPoints, record.Wins,
                    record.Losses, record.Draws, record.OpponentsMatchWin, record.GameWin, record.OpponentsGameWin,
                    record.Dropped)),
            ],
            round is null
                ? []
                :
                [
                    .. round.Tables.Select(table => new StandingsTable(
                        table.Number,
                        tournament.Names[table.FirstPlayer],
                        tournament.Names[table.SecondPlayer],
                        round.Results.GetValueOrDefault(table.Number)?.FirstPlayerGames,
                        round.Results.GetValueOrDefault(table.Number)?.SecondPlayerGames)),
                ],
            round?.Bye is { } bye ? tournament.Names[bye] : null);
    }
}

/// <summary>
/// One player's place in the standings, by the name they gave: match points, their record, and the tiebreakers they
/// are ranked by when tied on points, each a share from 0 to 1, rounded to four places.
/// </summary>
public sealed record PlayerStanding(
    Guid CustomerId,
    string Name,
    int MatchPoints,
    int Wins,
    int Losses,
    int Draws,
    decimal OpponentsMatchWin,
    decimal GameWin,
    decimal OpponentsGameWin,
    bool Dropped);

/// <summary>One table of this round, by the players' names, with the games each won, or none until it is reported.</summary>
public sealed record StandingsTable(
    int Number,
    string FirstPlayer,
    string SecondPlayer,
    int? FirstPlayerGames,
    int? SecondPlayerGames);

/// <summary>Slice 19's view as a clerk asks for it, and as the endpoint GET /tournaments/{id}/standings answers it.</summary>
public static class StandingsEndpoint
{
    /// <summary>
    /// The tournament's standings. Wolverine reads the tournament, folded from its events as they stand, and answers
    /// 404 for a tournament never scheduled.
    /// </summary>
    [WolverineGet("/tournaments/{id}/standings")]
    public static Standings Get([ReadAggregate] Tournament tournament) => Standings.Of(tournament);
}
````

## Appendix I — `tests/CritterCards.Specs/ShopHost.cs`

````csharp
using Alba;
using CritterCards.Tournaments;
using JasperFx.CommandLine;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using TUnit.Core.Interfaces;
using Wolverine;

namespace CritterCards.Specs;

/// <summary>
/// The shop's host as the specs run it: started once per spec run with Alba, on the PostgreSQL container SpecStore
/// starts, with a clock stopped at Now and a draw that seats round 1 in reverse order of registration. Wolverine runs
/// in solo mode, with no external transports. It keeps its message store in PostgreSQL, so a handler can schedule a
/// message for later, as scheduling a tournament schedules the close of its registration. Solo mode also starts the
/// agents a node runs, so the host runs Marten's async daemon for today's sales; the specs of today's sales pause it
/// and then run a daemon of their own, since two on one store would race on its progress.
/// </summary>
public sealed class ShopHost : IAsyncInitializer, IAsyncDisposable
{
    /// <summary>The time the host's clock is stopped at: 4 PM UTC on 10 December 2026.</summary>
    public static readonly DateTimeOffset Now = new(2026, 12, 10, 16, 0, 0, TimeSpan.Zero);

    public IAlbaHost Host { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        JasperFxEnvironment.AutoStartHost = true;

        Host = await AlbaHost.For<Program>(builder =>
        {
            builder.UseSetting("ConnectionStrings:Marten", SpecStore.ConnectionString);
            builder.ConfigureServices(services =>
            {
                services.RemoveAll<TimeProvider>();
                services.AddSingleton<TimeProvider>(new FixedClock(Now));
                services.RemoveAll<Draw>();
                services.AddSingleton<Draw>(new InReverseOrder());
                services.DisableAllExternalWolverineTransports();
                services.RunWolverineInSoloMode();
            });
        });
    }

    public async ValueTask DisposeAsync()
    {
        if (Host is not null)
            await Host.DisposeAsync();
    }

    /// <summary>
    /// A draw that seats round 1 in reverse order of registration, so a spec can say what round 1's tables are, and a
    /// handler that skipped the draw would pair them otherwise.
    /// </summary>
    private sealed class InReverseOrder : Draw
    {
        public override IReadOnlyList<Guid> Seat(IReadOnlyList<Guid> players) => [.. players.Reverse()];
    }

    /// <summary>A clock stopped at one time, so a spec can say when something happened.</summary>
    private sealed class FixedClock(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }
}
````

## Appendix J — `tests/CritterCards.Specs/FridayNight.cs`

````csharp
using CritterCards.Credit;
using CritterCards.Sealed;
using CritterCards.Tournaments;

namespace CritterCards.Specs;

/// <summary>
/// The tournaments the specs of chapter 4 run, their players, and the rounds they play. Friday Thicket starts at
/// 7:00 PM on Friday 18 December 2026 at the shop, which is 01:00 UTC on 19 December, with a $10.00 cash fee.
/// Wildwood Draft starts at the same time, with a buy-in of 3 Wildwood booster packs, $5.00 each.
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
    public const int Robin = 0, Sam = 1, Alex = 2, Jordan = 3, Casey = 4, Morgan = 5;

    /// <summary>The customer id of the player at a place in <see cref="Players"/>.</summary>
    public static Guid Id(int player) => Customer.IdFor(Players[player].Phone);

    /// <summary>
    /// Friday Thicket under way: scheduled with a minimum to fire of two, the first players in <see cref="Players"/>
    /// registered, and registration closed at the start.
    /// </summary>
    public static object[] Underway(int players) =>
        [Scheduled(minimum: 2), .. RegisteredFirst(players), new RegistrationClosed(FridayThicketId, players, StartsAt)];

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
    /// beat Jordan 2-1, and round 2 Robin beat Alex 2-0 and Jordan beat Sam 2-0.
    /// </summary>
    public static object[] BothRoundsPlayed() =>
    [
        .. Underway(4),
        Paired(1, (Robin, Sam), (Alex, Jordan)), Reported(1, 1, 2, 0), Reported(1, 2, 2, 1),
        Paired(2, (Robin, Alex), (Jordan, Sam)), Reported(2, 1, 2, 0), Reported(2, 2, 2, 0),
    ];

    /// <summary>Friday Thicket finished, with the four players' $40.00 as its prize pool.</summary>
    public static TournamentFinished Finished() => new(FridayThicketId, 40.00m, ShopHost.Now);
}
````

## Appendix K — `tests/CritterCards.Specs/PairRoundSpecs.cs`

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
        await GivenEvents<Tournament>(FridayThicketId, [.. Underway(4), Paired(1, (Robin, Sam), (Alex, Jordan))]);

        await WhenInvoked(Round(1));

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

## Appendix L — `tests/CritterCards.Specs/ReportMatchSpecs.cs`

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

## Appendix M — `tests/CritterCards.Specs/DropPlayerSpecs.cs`

````csharp
using Bobcat;
using Bobcat.TUnit;
using CritterCards.Tournaments;
using static CritterCards.Specs.FridayNight;

namespace CritterCards.Specs;

/// <summary>
/// Drop a player runs on the shop's host, in Bobcat's step vocabulary. Each spec sends its command through Wolverine,
/// as a message, but those that read the standings or post to the HTTP endpoint. A player drops between rounds, by
/// their phone, with no refund. In these specs Robin's phone is 555-0142, and round 1 is Robin beating Sam 2-0 and
/// Alex beating Jordan 2-1.
/// </summary>
[BobcatFeature("Drop a player"), BobcatScenario]
[BobcatSlice(SliceType = typeof(DropPlayer), Chapter = "In-store events")]
[NotInParallel(SpecStore.NotInParallelKey)]
[ClassDataSource<ShopHost>(Shared = SharedType.PerTestSession)]
public class DropPlayerSpecs(ShopHost shop) : ShopSpec(shop)
{
    private static DropPlayer DropRobin() => new(FridayThicketId, "555-0142");

    private static object[] RoundOnePlayed() =>
    [
        .. Underway(4),
        Paired(1, (Robin, Sam), (Alex, Jordan)), Reported(1, 1, 2, 0), Reported(1, 2, 2, 1),
    ];

    [Test]
    public async Task Drops_a_player_between_rounds()
    {
        await GivenEvents<Tournament>(FridayThicketId, RoundOnePlayed());

        await WhenInvoked(DropRobin());

        ThenEvents(Dropped(Robin, afterRound: 1));
    }

    [Test]
    public async Task Leaves_a_dropped_player_out_of_later_rounds()
    {
        await GivenEvents<Tournament>(FridayThicketId, [.. RoundOnePlayed(), Dropped(Robin, afterRound: 1)]);

        await WhenInvoked(new PairRound(FridayThicketId, 2));

        ThenEvents(PairedWithBye(2, Jordan, (Alex, Sam)));
    }

    [Test]
    public async Task Keeps_a_dropped_player_in_the_standings()
    {
        await GivenEvents<Tournament>(FridayThicketId, [.. RoundOnePlayed(), Dropped(Robin, afterRound: 1)]);

        var standings = await WhenReading<Standings>("/tournaments/{id}/standings", FridayThicketId);

        ThenResponseIs(200);
        ThenMatches(standings?.Players.FirstOrDefault(),
            new PlayerStanding(Id(Robin), "Robin", 3, 1, 0, 0, 0.33m, 1m, 0m, Dropped: true));
    }

    [Test]
    public async Task Refuses_a_drop_with_no_phone()
    {
        await GivenEvents<Tournament>(FridayThicketId, RoundOnePlayed());

        await WhenInvoked(DropRobin() with { Phone = "" });

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_player_not_registered()
    {
        await GivenEvents<Tournament>(FridayThicketId, RoundOnePlayed());

        await WhenInvoked(DropRobin() with { Phone = "555-0199" });

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_player_already_dropped()
    {
        await GivenEvents<Tournament>(FridayThicketId, [.. RoundOnePlayed(), Dropped(Robin, afterRound: 1)]);

        await WhenInvoked(DropRobin());

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_drop_while_a_round_is_paired_but_not_all_reported()
    {
        await GivenEvents<Tournament>(FridayThicketId,
            [.. Underway(4), Paired(1, (Robin, Sam), (Alex, Jordan)), Reported(1, 2, 2, 1)]);

        await WhenInvoked(DropRobin());

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_drop_before_round_1_is_paired()
    {
        await GivenEvents<Tournament>(FridayThicketId, Underway(4));

        await WhenInvoked(DropRobin());

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_tournament_already_finished()
    {
        await GivenEvents<Tournament>(FridayThicketId, [.. BothRoundsPlayed(), Finished()]);

        await WhenInvoked(DropRobin());

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_tournament_never_scheduled()
    {
        await GivenNoEventsFor<Tournament>(FridayThicketId);

        await WhenInvoked(DropRobin());

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_drop_made_as_the_next_round_is_paired()
    {
        await GivenEvents<Tournament>(FridayThicketId, RoundOnePlayed());

        await using (await AnotherClerk.Records<Tournament>(FridayThicketId, Paired(2, (Robin, Alex), (Jordan, Sam))))
            await WhenPosted(DropRobin(), "/tournaments/drops");

        ThenResponseIs(400);
        ThenRefusedWith("A player drops between rounds, and round 2 is under way.");
        ThenNoEvents();
    }

    [Test]
    public async Task Answers_over_http()
    {
        await GivenEvents<Tournament>(FridayThicketId, RoundOnePlayed());

        await WhenPosted(DropRobin(), "/tournaments/drops");

        ThenResponseIs(204);
        ThenEvents(Dropped(Robin, afterRound: 1));
    }

    [Test]
    public async Task Refuses_over_http_with_its_reason()
    {
        await GivenEvents<Tournament>(FridayThicketId, RoundOnePlayed());

        await WhenPosted(DropRobin() with { Phone = "" }, "/tournaments/drops");

        ThenResponseIs(400);
        ThenRefusedWith("A drop needs the player's phone.");
        ThenNoEvents();
    }
}
````

## Appendix N — `tests/CritterCards.Specs/StandingsSpecs.cs`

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


## Report skeleton

The pass writes `docs/handoffs/box-5-pass-2-report.md` in this form. Plan and Projected spend are committed before the work starts; the rest is written after it.

````markdown
# Box 5 · pass 2 — report

## Plan

1. <Each step, in order.>

## Projected spend

- **Wall-clock:** <estimate, taken from box 5, pass 1's actual>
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
