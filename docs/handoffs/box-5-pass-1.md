# Box 5 · pass 1 — the calendar and registration, green

*Drafted 2026-12-13 (US Central; 2026-12-14 UTC) on Erik's PC, after in-store events were declared (pull request 39) and chapter 3's trade-ins went onto the newer idioms (pull request 41), with two cards put to Erik while it was drafted. Frozen when it merges to `main` on Erik's yes. Not edited after that; a revised handoff is a new file. Branch: `box-5/pass-1-calendar-and-registration`. Base: `main` at the commit that adds this file. What `AGENTS.md` and `docs/rulings.md` say stand; this handoff names only how its pass differs.*

## Task

Build the first half of chapter 4: a tournament from the calendar to the close of its registration, with today's sales counting entry fees.
- A tournament is one stream, `Tournament`, folded by one `Evolve`. Schedule a tournament, register for a tournament and close registration each get a handler in Wolverine's aggregate handler workflow; the first two also answer an HTTP endpoint, `POST /tournaments` and `POST /tournaments/registrations`. Close registration is a message only, scheduled for the tournament's start when the tournament is scheduled.
- Registering takes the tournament with an exclusive fetch and then, for a buy-in, the sealed listing, and sells the buy-in on the listing's stream in the same save. Closing registration takes the tournament with an exclusive fetch, so a registration being saved at the start is counted.
- See upcoming tournaments is kept by an inline projection with one `Evolve` and answers `GET /tournaments`, by start.
- See today's sales counts entries: a registration with a cash fee adds one entry and the fee, and a tournament called off takes its entries and its fees refunded off the day it was called off.
- The shop's host keeps a scheduled message in Wolverine's message store, and tries a message again when its handler cannot take a stream's lock in time.
- The specs' host runs Wolverine in solo mode, in place of a mediator only, since a mediator-only host refuses to schedule a message. Today's sales' specs stop the host's async daemon before they run their own.
- The pins move to the newest on NuGet.
- `TradeInForCreditHandler`'s summary comment is mended: it said the customer's credit is fetched before `LoadAsync`, which is true over HTTP only.

When the pass is done:
- The 44 specs of the five slices pass: 17 for schedule a tournament, 12 for register for a tournament, 7 for close registration, 5 for see upcoming tournaments, and the 3 new ones of see today's sales, with its 3 others.
- The 79 other specs that passed before stay green, 123 passing in all.
- The 55 pending specs of pair a round, report a match, drop a player, see the pairings and standings, finish a tournament and see store credit's change stay pending, each reported skipped, and no other spec is skipped.
- Schedule a tournament, See upcoming tournaments, Register for a tournament, Close registration and See today's sales move to Green with the state-page rewrite.

This pass is mechanical. Every file it writes is given below, word for word, and every check below was run on these exact files before the freeze.

**First:** commit `docs/handoffs/box-5-pass-1-report.md` holding only `## Plan` and `## Projected spend` (the seven currencies that the glossary's "Spend" names). Box 4, pass 4 placed six files and ran three state-page commands the same way, in about 8 minutes of work; this pass places eighteen and runs five, so project the wall-clock from its report's actual.

**Then check Docker.** This pass runs in a Remote Control session on Erik's PC, in `C:\Code\CritterCards`. Every command in this handoff runs there in Git Bash, at the repo root. The specs need a running Docker engine, because Testcontainers starts PostgreSQL in it; Docker Desktop provides it on Erik's PC. Run:

```sh
docker info --format '{{.ServerVersion}}'
```

It prints a version number. If it prints an error, ask Erik in the thread to start Docker Desktop, and go on once it runs. That is not a stop. Do not install or reconfigure Docker.

**Then place the files.** Each appendix holds one file's full text, between a line of four backticks with a language tag and the next line of four backticks. Run the command below at the repo root, as a shell command at the prompt, once for each appendix, with `X` the appendix letter and `FILE` the file's path. Appendices D and M are new files; every other appendix replaces a file already there. Run no `dotnet new`, `dotnet add` or `dotnet sln` command, and write no script file.

```sh
awk -v h="## Appendix X " 'index($0,h)==1{f=1;next} f&&/^````/{if(o)exit;o=1;next} f&&o{print}' docs/handoffs/box-5-pass-1.md > FILE
```

| Appendix | File | Change |
|---|---|---|
| A | `Directory.Packages.props` | The pins moved to the newest on NuGet |
| B | `src/CritterCards/Program.cs` | Scheduled messages kept in the message store; a message tried again on `StreamLockedException` |
| C | `src/CritterCards/EventStore.cs` | The upcoming tournaments projection, inline, keyed by tournament id |
| D | `src/CritterCards/Tournaments/Tournament.cs` | New: the tournament aggregate, folded by one `Evolve` |
| E | `src/CritterCards/Tournaments/ScheduleTournament.cs` | Its handler and `POST /tournaments`, which schedules the close |
| F | `src/CritterCards/Tournaments/RegisterForTournament.cs` | Its handler and `POST /tournaments/registrations`, which sells a buy-in |
| G | `src/CritterCards/Tournaments/CloseRegistration.cs` | Its handler, a message only |
| H | `src/CritterCards/Tournaments/UpcomingTournament.cs` | Its projection, with one `Evolve`, and `GET /tournaments` |
| I | `src/CritterCards/Singles/TodaysSales.cs` | Entries counted, and fees refunded taken off |
| J | `src/CritterCards/TradeIns/TradeInForCredit.cs` | The handler's summary comment mended, and nothing else |
| K | `tests/CritterCards.Specs/ShopHost.cs` | Solo mode, in place of a mediator only |
| L | `tests/CritterCards.Specs/ShopSpec.cs` | `Shop`, the host a spec runs on, and two comments brought up to date |
| M | `tests/CritterCards.Specs/FridayNight.cs` | New: the tournaments, players and entries the tournament specs share |
| N | `tests/CritterCards.Specs/ScheduleTournamentSpecs.cs` | Seventeen specs in Bobcat's step vocabulary, on `ShopSpec` |
| O | `tests/CritterCards.Specs/RegisterForTournamentSpecs.cs` | Twelve specs, one of them the race for the last seat |
| P | `tests/CritterCards.Specs/CloseRegistrationSpecs.cs` | Seven specs, one of them the race with a registration, and one running the scheduled close |
| Q | `tests/CritterCards.Specs/UpcomingTournamentsSpecs.cs` | Five specs, each reading `GET /tournaments` |
| R | `tests/CritterCards.Specs/TodaysSalesSpecs.cs` | The three specs of entries, and the host's daemon stopped before each count |

**Then update the state page.** Run these five commands at the repo root. They are the state-page rewrite: each changes one row of the slice stages from Handed off to Green. The state page has no appendix; check 2's hash says whether the commands wrote what the freeze expects.

```sh
DOTNET_NOLOGO=1 DOTNET_CLI_TELEMETRY_OPTOUT=1 dotnet run scripts/state-page.cs -- stage "Schedule a tournament" Green
DOTNET_NOLOGO=1 DOTNET_CLI_TELEMETRY_OPTOUT=1 dotnet run scripts/state-page.cs -- stage "See upcoming tournaments" Green
DOTNET_NOLOGO=1 DOTNET_CLI_TELEMETRY_OPTOUT=1 dotnet run scripts/state-page.cs -- stage "Register for a tournament" Green
DOTNET_NOLOGO=1 DOTNET_CLI_TELEMETRY_OPTOUT=1 dotnet run scripts/state-page.cs -- stage "Close registration" Green
DOTNET_NOLOGO=1 DOTNET_CLI_TELEMETRY_OPTOUT=1 dotnet run scripts/state-page.cs -- stage "See today's sales" Green
```

Commit the eighteen files and the state page, in one or more commits, staging by path.

**Then run the skills.** Once the files are placed and checks 1 to 8 have come out as below, run each of the six JasperFx AI skills that Constraints names over the files it names there, as a review. Log each run in the report, and report what each finds under Context. A finding changes no file.

**Done when.** Checks that are commands go into the report's Verified, each as the command and its full output, as the charter's Oracle requires. The rest are for the look-over to judge.
- Run every `dotnet` command with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set, so its output holds no first-run banner.
- Where a check names an exit code, show it as `$ echo $?` and its output, run in the same shell straight after the command.
- `BASE` is the hash of the base commit: the commit on `main` that adds this handoff. Use the hash itself, never a local `main`, which may be behind, and name it in the report.
- Where a check gives the lines a command must print, compare them with `diff --strip-trailing-cr`, so Windows line endings are not a difference.
- Checks 1 to 8 are commands, run at the repo root after the files are committed. Checks 9 to 11 are for the look-over.

1. `git diff --name-only BASE...HEAD` prints exactly these 20 paths, and nothing else: `Directory.Packages.props`, `docs/handoffs/box-5-pass-1-report.md`, `docs/state.md`, `src/CritterCards/EventStore.cs`, `src/CritterCards/Program.cs`, `src/CritterCards/Singles/TodaysSales.cs`, `src/CritterCards/Tournaments/CloseRegistration.cs`, `src/CritterCards/Tournaments/RegisterForTournament.cs`, `src/CritterCards/Tournaments/ScheduleTournament.cs`, `src/CritterCards/Tournaments/Tournament.cs`, `src/CritterCards/Tournaments/UpcomingTournament.cs`, `src/CritterCards/TradeIns/TradeInForCredit.cs`, `tests/CritterCards.Specs/CloseRegistrationSpecs.cs`, `tests/CritterCards.Specs/FridayNight.cs`, `tests/CritterCards.Specs/RegisterForTournamentSpecs.cs`, `tests/CritterCards.Specs/ScheduleTournamentSpecs.cs`, `tests/CritterCards.Specs/ShopHost.cs`, `tests/CritterCards.Specs/ShopSpec.cs`, `tests/CritterCards.Specs/TodaysSalesSpecs.cs`, `tests/CritterCards.Specs/UpcomingTournamentsSpecs.cs`.
2. The command below prints exactly the hashes below it. `-t` makes Git Bash print two spaces before each path, as Linux does. A mismatch means a file is not its appendix, or the state page is not what the commands write. It is a stop, not a fix by hand.

```sh
sha256sum -t Directory.Packages.props src/CritterCards/Program.cs src/CritterCards/EventStore.cs src/CritterCards/Tournaments/Tournament.cs src/CritterCards/Tournaments/ScheduleTournament.cs src/CritterCards/Tournaments/RegisterForTournament.cs src/CritterCards/Tournaments/CloseRegistration.cs src/CritterCards/Tournaments/UpcomingTournament.cs src/CritterCards/Singles/TodaysSales.cs src/CritterCards/TradeIns/TradeInForCredit.cs tests/CritterCards.Specs/ShopHost.cs tests/CritterCards.Specs/ShopSpec.cs tests/CritterCards.Specs/FridayNight.cs tests/CritterCards.Specs/ScheduleTournamentSpecs.cs tests/CritterCards.Specs/RegisterForTournamentSpecs.cs tests/CritterCards.Specs/CloseRegistrationSpecs.cs tests/CritterCards.Specs/UpcomingTournamentsSpecs.cs tests/CritterCards.Specs/TodaysSalesSpecs.cs docs/state.md
```

```text
23eaf65a3984a9d801d2303d14b3d1e17a0bc6e4d67c1e020f636b5c572b3d8d  Directory.Packages.props
64583aa9498296230d9d72245f5d19a1340948b040fdd52209672fa972c9e324  src/CritterCards/Program.cs
56841335bec122ad84fa2a45c0da787872b6cf2470bad675494a09456af99827  src/CritterCards/EventStore.cs
b043b0d30427e89bab3412b8c8bd3e545a6c5a5d423405a408bebc728c6f2dbf  src/CritterCards/Tournaments/Tournament.cs
c7a86fdcd21029387fe8720896110cc21a81c76d306ef0fca12e3f6d9f539c5d  src/CritterCards/Tournaments/ScheduleTournament.cs
cef6cd5164e934f998db508cf1bb88b602cc895ae8e0c2785b47095e3c6348b8  src/CritterCards/Tournaments/RegisterForTournament.cs
50765e3ce42ab763b54192d7e92f8f30bfdb79a274ecec1109fb0f64584a8eff  src/CritterCards/Tournaments/CloseRegistration.cs
b9610560903ba7e77939acfb7bda706d0a0e24a6dd1711ad568e995d0f42196b  src/CritterCards/Tournaments/UpcomingTournament.cs
7e1336551d2ad71258230f81edf56ddf0f22c8ca92e479c90e2031f596de1eeb  src/CritterCards/Singles/TodaysSales.cs
8f5478ec40fefe268e4cff613049242a8a7a5d1890500b52d010ba7a1c03c944  src/CritterCards/TradeIns/TradeInForCredit.cs
3fb9750980499230a34141bff36f05366347f5b629aa9c263ae4077a3897ac64  tests/CritterCards.Specs/ShopHost.cs
c249bba6c2d9e48d0a202afba7c0ff19f97475aec36bb1ea5559d0352de6ad5e  tests/CritterCards.Specs/ShopSpec.cs
f15591c74fdb4addaef6bd2320ee5818cad58965286df3ffed51b74dc5ac4195  tests/CritterCards.Specs/FridayNight.cs
832c353f2d0b2a2672e7d2f7800324be654aae812448907ef68acfed6b44635a  tests/CritterCards.Specs/ScheduleTournamentSpecs.cs
04e9f4d15ac3baab0caf42f8de665fa8207e15e1e9778fd790cc51ca2621053d  tests/CritterCards.Specs/RegisterForTournamentSpecs.cs
58e9b6326e12749f48364f8da74e716975502f3b7fdf3d6be4ab5301a451011e  tests/CritterCards.Specs/CloseRegistrationSpecs.cs
172c153575bf547ca8eaf3a76f447cffffa02dd3b96bf02bb42427acf5b0c81e  tests/CritterCards.Specs/UpcomingTournamentsSpecs.cs
15e14f015e6f76ac9f3a587a9338f4415ac8fea73218f7e2087bafe91caa1f45  tests/CritterCards.Specs/TodaysSalesSpecs.cs
c64b1be419902a6bbf4387908f9947fbcdbda9540771ca28a3c07683df0d02a8  docs/state.md
```

3. The command below prints nothing and exits 1: the five spec classes use no TUnit assert, no `SpecStore` helper but its key and its store, and no pending `throw`; the specs' host no longer names mediator-only mode; and the tournament's handlers and projection return no `MartenOps` side effect and have no `Create` or `Apply`.

```sh
git grep -nE 'Assert\.That|SpecStore\.(Given|EventsOf|EventCount)|NotImplementedException|MartenOps|MediatorOnly|\b(Create|Apply)\(' -- tests/CritterCards.Specs/ScheduleTournamentSpecs.cs tests/CritterCards.Specs/RegisterForTournamentSpecs.cs tests/CritterCards.Specs/CloseRegistrationSpecs.cs tests/CritterCards.Specs/UpcomingTournamentsSpecs.cs tests/CritterCards.Specs/TodaysSalesSpecs.cs tests/CritterCards.Specs/ShopHost.cs src/CritterCards/Tournaments/Tournament.cs src/CritterCards/Tournaments/ScheduleTournament.cs src/CritterCards/Tournaments/RegisterForTournament.cs src/CritterCards/Tournaments/CloseRegistration.cs src/CritterCards/Tournaments/UpcomingTournament.cs
```

4. `git diff -U0 BASE...HEAD -- docs/state.md | grep '^[-+]|'` prints exactly these ten lines, in this order: the state page changed in the rows of the five slices, and nowhere else.

```text
-| See today's sales | `TodaysSalesSpecs` | Handed off |
+| See today's sales | `TodaysSalesSpecs` | Green |
-| Schedule a tournament | `ScheduleTournamentSpecs` | Handed off |
-| See upcoming tournaments | `UpcomingTournamentsSpecs` | Handed off |
-| Register for a tournament | `RegisterForTournamentSpecs` | Handed off |
-| Close registration | `CloseRegistrationSpecs` | Handed off |
+| Schedule a tournament | `ScheduleTournamentSpecs` | Green |
+| See upcoming tournaments | `UpcomingTournamentsSpecs` | Green |
+| Register for a tournament | `RegisterForTournamentSpecs` | Green |
+| Close registration | `CloseRegistrationSpecs` | Green |
```

5. `dotnet build CritterCards.slnx` exits 0, and its last lines say `0 Warning(s)` and `0 Error(s)`.
6. `dotnet test --solution CritterCards.slnx` exits 0, and its summary says `total: 178`, `failed: 0`, `succeeded: 123` and `skipped: 55`.
7. `dotnet test --solution CritterCards.slnx --output Detailed | grep -E '^(passed|skipped|failed) ' | sed 's/ (.*//' | sort` prints the 178 lines below: 123 pass and 55 are skipped, and none fails. A name shows more than once where specs of different slices share it. Against the list pull request 41 left, four specs are new, `Refuses_an_entry_that_is_neither_a_fee_nor_a_buy_in`, `Counts_a_registration_saved_as_registration_closes`, `Closes_when_the_scheduled_close_arrives` and `Leaves_out_a_tournament_called_off`, and no spec is renamed or removed.

```text
passed Adds_to_a_listing
passed Adds_to_a_listing
passed Adds_to_a_sealed_listing
passed Allows_a_free_tournament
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
passed Buys_a_stack_for_cash
passed Buys_a_stack_for_store_credit
passed Calls_off_a_tournament_short_of_its_minimum
passed Closes_registration_at_the_start
passed Closes_when_the_scheduled_close_arrives
passed Counts_a_buy_in_once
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
passed Drops_a_sealed_listing_at_zero
passed Finds_a_customer_however_their_phone_is_written
passed Gives_the_last_seat_to_one_of_two_clerks
passed Keeps_a_listing_with_one_left
passed Keeps_a_sealed_listing_with_one_left
passed Leaves_out_a_tournament_called_off
passed Leaves_out_a_tournament_once_registration_closes
passed Lists_each_listing_under_its_game
passed Lists_each_sealed_listing_under_its_game
passed Lists_each_tournament_open_for_registration
passed Lists_none_when_none_are_scheduled
passed Lists_them_by_start
passed Loses_the_race_for_the_customers_credit_with_a_409
passed Opens_a_listing
passed Opens_a_sealed_listing
passed Refunds_nothing_for_a_buy_in
passed Refuses_a_buy_in_count_under_one
passed Refuses_a_buy_in_of_a_sealed_listing_never_stocked
passed Refuses_a_buy_in_of_another_game
passed Refuses_a_count_under_one
passed Refuses_a_count_under_one
passed Refuses_a_count_under_one
passed Refuses_a_count_under_one
passed Refuses_a_game_the_shop_does_not_sell
passed Refuses_a_game_the_shop_does_not_sell
passed Refuses_a_game_the_shop_does_not_sell
passed Refuses_a_game_the_shop_does_not_sell
passed Refuses_a_game_the_shop_does_not_sell
passed Refuses_a_listing_never_stocked
passed Refuses_a_listing_never_stocked
passed Refuses_a_minimum_above_the_seats
passed Refuses_a_minimum_under_two
passed Refuses_a_player_already_registered_however_their_phone_is_written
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
passed Refuses_a_sealed_listing_never_stocked
passed Refuses_a_single_over_http_with_its_reason
passed Refuses_a_start_that_has_passed
passed Refuses_a_tournament_id_already_used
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
passed Takes_off_fees_refunded
skipped Answers_404_for_a_tournament_never_scheduled
skipped Answers_over_http
skipped Answers_over_http
skipped Answers_over_http
skipped Answers_over_http
skipped Awards_no_credit_for_a_buy_in_tournament
skipped Awards_no_credit_for_a_free_tournament
skipped Breaks_ties_by_opponents_match_win_then_game_win
skipped Corrects_a_result_before_the_next_round
skipped Counts_a_bye_as_a_match_won_2_0
skipped Counts_prizes
skipped Drops_a_player_between_rounds
skipped Gives_the_bye_when_the_count_is_odd
skipped Keeps_a_dropped_player_in_the_standings
skipped Leaves_a_dropped_player_out_of_later_rounds
skipped Never_gives_one_player_a_second_bye
skipped Never_pairs_two_players_a_second_time
skipped Pairs_later_rounds_by_match_points
skipped Pairs_round_1_at_random
skipped Pays_a_player_who_dropped
skipped Pays_equal_records_equally
skipped Ranks_players_by_match_points
skipped Refuses_a_drop_before_round_1_is_paired
skipped Refuses_a_drop_while_a_round_is_paired_but_not_all_reported
skipped Refuses_a_drop_with_no_phone
skipped Refuses_a_player_already_dropped
skipped Refuses_a_player_not_registered
skipped Refuses_a_round_already_paired
skipped Refuses_a_round_not_paired
skipped Refuses_a_round_past_the_last
skipped Refuses_a_round_while_a_match_of_the_round_before_is_unreported
skipped Refuses_a_round_while_registration_is_still_open
skipped Refuses_a_round_with_fewer_than_two_players
skipped Refuses_a_score_no_best_of_three_match_ends_on
skipped Refuses_a_table_not_in_the_round
skipped Refuses_a_table_whose_next_round_is_already_paired
skipped Refuses_a_tournament_already_finished
skipped Refuses_a_tournament_already_finished
skipped Refuses_a_tournament_already_finished
skipped Refuses_a_tournament_already_finished
skipped Refuses_a_tournament_never_scheduled
skipped Refuses_a_tournament_never_scheduled
skipped Refuses_a_tournament_that_did_not_fire
skipped Refuses_over_http_with_its_reason
skipped Refuses_over_http_with_its_reason
skipped Refuses_over_http_with_its_reason
skipped Refuses_over_http_with_its_reason
skipped Refuses_to_finish_with_a_match_unreported
skipped Refuses_to_finish_with_a_round_still_to_pair
skipped Reports_a_draw
skipped Reports_a_win
skipped Rounds_each_prize_down_to_the_cent
skipped Shares_the_pool_by_match_points
skipped Shows_this_rounds_tables
skipped Spends_prize_credit_like_any_other
```

8. `dotnet run scripts/nuget-check.cs` exits 0 and prints the lines below. A line that differs only in a version NuGet gained since the freeze, stable or prerelease, is a finding when the check exits 0 and every floor is met. Name it under Context in the report, not as a numbered deviation. It is not a stop.

```text
Pins against NuGet (newest of every version NuGet holds, listed or not)
  CritterWatch 2.0.1: newest 2.0.1, newest stable 2.0.1; pin is newest
  Wolverine.CritterWatch 2.0.1: newest 2.0.1, newest stable 2.0.1; pin is newest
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
  CritterWatch 2.0.1 needs Marten >= 10.0.1: pinned 10.1.0, met
  CritterWatch 2.0.1 needs Wolverine.CritterWatch >= 2.0.1: pinned 2.0.1, met
  CritterWatch 2.0.1 needs WolverineFx >= 7.0.2: pinned 7.1.1, met
  CritterWatch 2.0.1 needs WolverineFx.Http.Marten >= 7.0.2: pinned 7.1.1, met
  Wolverine.CritterWatch 2.0.1 needs WolverineFx >= 7.0.2: pinned 7.1.1, met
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

You are placing code and records for an owner who ruled every choice in them on cards, and whose yes on this handoff's pull request froze this code. Every word is given. Place it, check it, review it with the named skills, and report anything that did not go as written. Do not reword, reorder or improve anything in the appendices, and do not write behaviour beyond them: no other record, handler, endpoint, projection, setting or spec changes. A skill's finding is reported, not acted on. If a line looks wrong, place it as written and say so in a numbered deviation.

## Context

**Why this pass.** It is the first of box 5's three passes, as Erik ruled on a card while this handoff was drafted: "Three passes, your lean." Pass 1 is the calendar and registration, pass 2 the night itself, pair a round, report a match, drop a player and see the pairings and standings, and pass 3 finish a tournament, with store credit counting prizes. Box 4 met its six good states with pull request 41. Box 5's plan is not yet on `docs/state.md`; writing it there, with box 4's close, is the coordinator's.

**Decided before this pass.** All of these are in `docs/rulings.md` at the commit that adds this handoff.
- The in-store events modelling session's rulings on chapter 4: the tournament's stream and its events, the entry as a cash fee or a buy-in, a buy-in sold as at the counter, the minimum to fire, the scheduled close at a tournament's start, and the last seat given to one of two clerks, the other refused with its reason.
- Erik's ruling that handlers use Wolverine's aggregate handler workflow, also called the decider pattern, wherever a slice's shape fits it, and the Critter Stack's own idioms and features in general.
- Box 4, pass 1's rulings on the exclusive fetch, `ShopSpec`, `WhenInvoked` and `AnotherClerk`, and box 4, pass 4's on `Evolve` with `IncludeType`, each event `Evolve` folds named there.
- The ruling of pull request 39 that `ShopSpec` keeps `FailOnAWrongStep` and that no spec reads an inline view with `ThenReadModel`, until Bobcat ships the fixes.
- The cut list's row on a lock that times out, parked by box 4, pass 2's look-over, whose trigger, commands first arriving as real messages, the scheduled close fires.
- Two cards put to Erik while this handoff was drafted: how to split chapter 4 into passes, and what a message does when its handler cannot take a stream's lock in time. Each is named below where it applies.
- The rulings this handoff proposes, which its freeze rules: the pins, the specs' host, the durable scheduled message, the tournament's handlers and view, today's sales' entries, the specs, and the stages, as below.

The pull request that adds this handoff also set the five slices to Handed off, rewrote the cut list's row on a lock that times out, and wrote the glossary's entries for the dead letter queue, the lock timeout, the message store and the retry policy. The five rows read Handed off when this pass starts.

**How the pins move.** Every pin moves to the newest on NuGet, checked on 2026-12-14 UTC with `scripts/nuget-check.cs`: WolverineFx, WolverineFx.Http.Marten, WolverineFx.RuntimeCompilation, WolverineFx.Bobcat and WolverineFx.Bobcat.Http from 7.0.1 to 7.1.1, Marten from 10.0.1 to 10.1.0, Bobcat, Bobcat.Generators and Bobcat.TUnit from 1.3.7 to 1.3.8, and CritterWatch and Wolverine.CritterWatch from 2.0.0 to 2.0.1, which needs WolverineFx 7.0.2 or later. Neither Bobcat fix ships in them. Measured with the public repro repo for the two Bobcat findings, on TUnit 1.92.1, Bobcat 1.3.8, WolverineFx.Bobcat 7.1.1 and Marten 10.1.0: a spec with a wrong step still reports passed, and `ThenReadModel` on an inline view still waits on every async shard, timing out after 20 seconds. So `ShopSpec` keeps `FailOnAWrongStep`, and the specs keep reading inline views over their endpoints. With the pins moved and nothing else changed, the build had no warnings and the 174 specs of pull request 41 came out as before.

**How the specs' host changes.** A mediator-only host refuses to schedule a message: "This operation is not allowed with Wolverine is bootstrapped in MediatorOnly mode". Scheduling a tournament schedules `CloseRegistration`, so `ShopHost` runs Wolverine in solo mode, with `RunWolverineInSoloMode`, in place of mediator-only mode, which box 3, pass 2 ruled when the host's daemon raced the one today's sales' specs run.
- `DisableAllWolverineMessagePersistence` was tried and not taken: Wolverine's Marten outbox then refuses to start, since it is "not using Postgresql + Marten as the backing message persistence".
- Solo mode keeps Wolverine's message store in PostgreSQL and starts the agents a node runs, so the host runs Marten's async daemon for today's sales again. `TodaysSalesSpecs` counts the sales by stopping it first, with the projection coordinator's `PauseAsync`, and then running a daemon of its own until it has caught up, so only one daemon at a time writes the projection's progress.
- Catching up the host's own daemon with `PauseThenCatchUpOnMartenDaemonActivityAsync`, the way `wolverine-testing-integration-marten` names, was measured and not taken. The first spec of the class passed; after Bobcat's reset between specs, the host's daemon left `TodaysSales:All` at sequence 0 with the high water mark at 2, and every later catch-up timed out after 60 seconds: "The projection shards (in total of 2) haven't been completely started within the timeout span".
- `ShopSpec` gains `Shop`, the host the spec runs on, so `TodaysSalesSpecs` reaches the host's projection coordinator without capturing its constructor's parameter twice, which C# warns of. `WhenInvoked` stays: Bobcat's `WhenReceived` would send the command to a local queue, and a refusal would not come back to the act.
- Wolverine 7.1 schedules by the clock in the host's container, so the specs' fixed clock, 4 PM UTC on 10 December 2026, decides what is scheduled for later, and no spec depends on the wall clock.

**How a scheduled close is kept.** `Program.cs` sets `AlwaysMakeScheduledMessagesDurable`. WolverineFx 7 has it on by default, so the line changes nothing at run time: it says in the host's setup what the shop relies on, that a scheduled close survives a restart. `wolverine-messaging-scheduled-messages` says a default local queue holds a schedule in memory even with a message store; that is true of Wolverine before 7.0, and a finding against the skill.

**How a lock that times out is retried.** `Program.cs` sets a retry policy for every message handler: on `StreamLockedException` a message is tried again after half a second, 2.5 seconds and 10 seconds, and then goes to the dead letter queue. A retried command decides afresh on what was saved, so a retry is always safe. Measured while drafting: with another session holding the tournament's lock for 34 seconds and a registration appended in it, the close waited, timed out after about 31 seconds without the policy, and with it was tried again, took the lock when it was released, and recorded `RegistrationClosed` with the late registration counted. Marten 10's `StreamLockedException` is JasperFx's, `JasperFx.Events.StreamLockedException`, which the policy names. Over HTTP the policy does not apply: Wolverine 7.1's concurrency middleware answers, as `codegen-preview` of `POST /tournaments` shows. A spec for the retry would hold a lock for over 30 seconds, so there is none; the measurement is the evidence. What a message does on a lock timeout went to Erik on a card while this handoff was drafted, with this measurement, which was made with waits of 1, 5 and 15 seconds; option 1, a retry and then the dead letter queue, was the option Claude recommended. Erik answered that 1, 5 and 15 seconds were a good basis, and proposed half a second, 2.5 seconds and 10 seconds instead, which Claude agreed with: a first retry after half a second takes the same path as the one measured, since it too waits on the lock until it is released.
- Checked against the Wolverine and Marten docs through Context7 before that answer, for anything that contradicts this policy. Nothing did. The docs' own examples retry `ConcurrencyException` after 50 to 500 milliseconds, and `critterstack-troubleshooting-concurrency` keeps a cooldown to a few hundred milliseconds, anything longer going to `ScheduleRetry`. Their failures are optimistic and immediate, but a lock timeout has already spent about 31 seconds waiting on the lock, so the cooldown is short against it; the four attempts take a little over two minutes in all before the dead letter queue. `ScheduleRetry` would free the local queue between attempts, but Wolverine's docs say only `Retry` and `RetryWithCooldown` apply inside `InvokeAsync`, which the specs use.
- On Marten 10, `JasperFx.Events.StreamLockedException` derives from `JasperFx.ConcurrencyException`, as Marten's docs say and as reflection over JasperFx.Events 3.24.2 shows; `critterstack-troubleshooting-concurrency` says it does not, a finding against the skill. The policy names `StreamLockedException`, not `ConcurrencyException`, so a command that failed on an expected version, which a retry could never fix, is not retried.

**How the tournament is decided.**
- `Tournament` is a record folded by one instance `Evolve`, starting from a tournament not yet scheduled. It keeps what `TournamentScheduled` set, the customer ids of the players in the order they registered, the cash fees they paid, and its stage: open, registration closed, or did not fire.
- Schedule a tournament takes the tournament as `[WriteAggregate(Required = false)]`, so an id already used is refused with its reason, after the rest. `LoadAsync` reads a buy-in's sealed listing with `AggregateStreamAsync`, since the query session's event store has no `FetchLatest`. `Validate` refuses, in order: a game the shop does not sell, no name, an entry that is both a fee and a buy-in or neither, a fee under zero, a buy-in's listing never stocked, a buy-in of another game, a buy-in count under one, fewer than two seats, a minimum to fire under two or over the seats, a start at or before the host's clock, and an id already used. `Handle` returns `TournamentScheduled` and `OutgoingMessages` with `CloseRegistration` scheduled at the start, saved together.
- Register for a tournament takes the tournament as `[WriteAggregate(LoadStyle = ConcurrencyStyle.Exclusive, OnMissing = OnMissing.ProblemDetailsWith400)]` and, in `LoadAsync`, a buy-in's sealed listing with an exclusive fetch: the tournament first, then the listing. No other handler takes both, so no two can wait on each other. `Validate` refuses no phone, no name, a tournament no longer open, a player already registered, by the customer id the phone gives, no seat left, and too few of the buy-in left for one player. `Handle` is void and appends to both streams through their `IEventStream`. Measured with `codegen-preview` while drafting: a `Handle` that returned `PlayerRegistered` while also taking the listing's stream had the event sent as a cascading message, not appended to the tournament.
- Close registration takes the tournament as `[WriteAggregate(Required = false, LoadStyle = ConcurrencyStyle.Exclusive)]`, so a registration being saved at the start finishes first and is counted. It records `TournamentDidNotFire` with the cash fees paid when fewer than the minimum registered, else `RegistrationClosed`, and nothing for a tournament not open, so a close delivered twice does no harm.
- When chapter 4's finish writes many customers' credit streams, the order this pass sets holds: the tournament first, then a listing, then credit.

**How the views count.**
- `UpcomingTournamentProjection` is a `SingleStreamProjection<UpcomingTournament, Guid>`, added inline with `Projections.Add`, keyed by `Identity(...)` on the tournament id, as marten#6275 keeps it. Its `Evolve` puts a tournament on the calendar when it is scheduled, takes a seat for each registration, and returns null, which deletes it, when registration closes or the tournament is called off. It names its four events with `IncludeType`. Measured while drafting: with none named, every spec passed; with any one taken out, the specs that go through the handlers failed, `Registers_a_player`, `Closes_registration_at_the_start` or `Calls_off_a_tournament_short_of_its_minimum`. A partial list is worse than none, as box 4, pass 4 found, so those three specs read the calendar too.
- `SalesByDayProjection` keeps `Create` and `Apply`, since each event folds differently, and gains two pairs. A registration whose cash fee is over $0.00 adds one entry and the fee; a buy-in or a free tournament adds nothing, since the buy-in is counted once, as the sealed product it sells. A tournament called off with fees refunded takes its players' entries and the fees off the day it was called off, by the shop's day of `CalledOffAt`. A day can so show fewer entries than none when the fees were paid on an earlier day; the specs register and call off on one day.

**How the specs run.** The five spec classes each derive from `ShopSpec`, take `ShopHost` through `[ClassDataSource<ShopHost>(Shared = SharedType.PerTestSession)]`, and carry `[NotInParallel(SpecStore.NotInParallelKey)]`. `SpecStore` and `AnotherClerk` do not change. `FridayNight` holds the tournaments, players and entries the tournament specs share: Friday Thicket, starting 7 PM on 18 December 2026 at the shop, the Wildwood Draft with a buy-in of three Wildwood booster packs, and eight players, each by a phone and a name.
- Schedule a tournament's specs claim the scheduled close with an own step, `ThenTheCloseIsScheduledForTheStart`, which reads the act's scheduled envelopes: Bobcat's `ThenMessageScheduled<T>(delay)` counts the delay from the wall clock, not the host's, a finding against Bobcat. A refusal claims no events and no close scheduled.
- Register for a tournament's buy-in spec claims its events in any order, since the order across streams says nothing, and the count left on the listing. "Gives the last seat to one of two clerks" posts while `AnotherClerk` holds the tournament with another registration: the act is refused with its reason, a 400, and the tournament keeps the other clerk's player.
- Close registration's specs act with `WhenInvoked`. "Counts a registration saved as registration closes" closes while `AnotherClerk` holds the tournament with a fourth registration, and claims `RegistrationClosed` for four, which the minimum is. "Closes when the scheduled close arrives" schedules a tournament and then runs its scheduled close with `WhenScheduledMessagesAreExecuted`. The two specs where the close does nothing claim `ThenTheActSucceeded` with no events.
- See upcoming tournaments' specs read the calendar with `WhenReading` over `GET /tournaments`, and claim its order with an own step, since `ThenMatches` compares a collection as a set.
- Today's sales' three new specs arrange a registration, a tournament called off, and a buy-in with its sealed product sold, and claim the day with `ThenMatches`.
- The specs keep the names they were declared with, and no spec is removed. "Leaves out a tournament once registration closes" registers two players before the close, since a close records the players registered.

**Not in this pass.**
- No change to `global.json`, either `.csproj`, `CritterCards.slnx` or the CI workflow.
- None of these is touched: the event records of chapter 4 but where an appendix holds them, `Entry.cs`, `Swiss.cs`, `PairRound.cs`, `ReportMatch.cs`, `DropPlayer.cs`, `Standings.cs`, `FinishTournament.cs`, everything under `src/CritterCards/Credit/` and `src/CritterCards/Sealed/`, `SpecStore.cs`, `AnotherClerk.cs`, and every spec class but the five of this pass.
- No spec of the retry on a lock timeout; see above. Over HTTP, a lock that times out stays parked on the cut list, in its rewritten row.
- No HTTP endpoint for close registration: nobody sends it but the shop.
- The ledger on the state page is not touched; the coordinator adds the sessions as Erik counts them.
- No change to `README.md`, `AGENTS.md`, `docs/charter.md`, `docs/constraints.md`, `docs/cut-list.md`, `docs/glossary.md`, `docs/rulings.md`, `docs/tooling-triggers.md` or `docs/handoffs/template.md`. The pull request that adds this handoff wrote this pass's rulings and glossary entries and rewrote the cut-list row.
- The canvas is not touched here. When the five slices go Green, the retrospective's thread brings them in line, with the four new specs.
- The open items on `docs/state.md` stay open.

**Checked before the freeze**, on 2026-12-14 UTC on Erik's PC, on SDK 11.0.101 with Docker 29.10.1. In a scratch clone of `main` at 7089100, with this handoff's companion changes to the docs made, these exact files were placed and the state-page commands run as above. They gave every output above: the build had no warnings, and `dotnet test` reported 178 specs, 123 passing and 55 skipped. The full suite then ran 20 more times in a row, the same each time; no spec failed on a repeat run. Each of these changes, made one at a time to the placed files and then undone, failed the specs named:
- close registration without its exclusive fetch, `Counts_a_registration_saved_as_registration_closes`;
- register for a tournament without its exclusive fetch, `Gives_the_last_seat_to_one_of_two_clerks`;
- a tournament called off at its minimum, not under it, `Counts_a_registration_saved_as_registration_closes`;
- no close scheduled, `Schedules_a_tournament`, schedule a tournament's `Answers_over_http` and `Closes_when_the_scheduled_close_arrives`;
- the buy-in not sold, `Sells_the_buy_in`;
- a tournament called off keeping its entries on today's sales, `Takes_off_fees_refunded`;
- one event left out of the calendar's `IncludeType` list, the spec that goes through its handler, as above.

The code Wolverine generates for `CloseRegistration` and `POST /tournaments` was read with `codegen-preview`: the close fetches the tournament for exclusive writing and appends what `Handle` returns; scheduling fetches the tournament for writing, runs `LoadAsync` and `Validate`, appends the event, enqueues the scheduled close, and saves once.

**Skills run while drafting.** The JasperFx AI skills on Erik's PC, run by the thread that wrote this handoff. None was copied or committed.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 2026-12-14 04:37:36 | `wolverine-messaging-scheduled-messages` | How scheduling a tournament schedules its close | Nothing | `OutgoingMessages.Schedule` from a handler's return value rides the outbox; a default local queue holds a schedule in memory, fixed by `AlwaysMakeScheduledMessagesDurable` (on by default since WolverineFx 7.0, a finding against the skill); the scheduled handler checks on arrival whether it still applies |
| 2026-12-14 04:37:41 | `critterstack-sdd-bobcat-authoring` | The five spec classes as drafted | Nothing | A scheduled message is run with `WhenScheduledMessagesAreExecuted`; `ThenTheActSucceeded` passes on a message only scheduled; `ThenMatches` compares a collection as a set |
| 2026-12-14 04:43:34 | `wolverine-testing-integration-marten` | `ShopHost.cs` and `TodaysSalesSpecs.cs` | Nothing | Solo mode for the test host; `PauseThenCatchUpOnMartenDaemonActivityAsync` to catch up the host's own daemon, which stalled after Bobcat's reset here, as above |
| 2026-12-14 04:52:34 | `wolverine-messaging-resiliency-policies` | What the close does on a lock timeout | Nothing | `RetryWithCooldown` applies inside `InvokeAsync`, the other actions only to queued messages; a message is moved to the dead letter queue once its retries are spent |
| 2026-12-14 05:05 (about) | `wolverine-messaging-resiliency-policies` | `Program.cs`, while the policy would not compile | Nothing | `OnException<T>()` is an extension method in `Wolverine.ErrorHandling`, which needs its `using` |
| 2026-12-14 05:12:22 | `marten-aggregate-handler-workflow` | The three tournament handlers | Nothing | `codegen-preview` over reasoning; a void `Handle` with `IEventStream<T>` for direct appends; `MartenOps.StartStream` for a new aggregate, where this handoff keeps `[WriteAggregate(Required = false)]` so an id already used is refused with its reason |
| 2026-12-14 05:12:47 | `critterstack-troubleshooting-concurrency` | The retry policy and the exclusive fetches | Nothing | Marten 10's `StreamLockedException` is JasperFx's; Wolverine.HTTP answers it itself; keep a cooldown to a few hundred milliseconds and use `ScheduleRetry` for longer waits, taken up on the card as above; it says `StreamLockedException` does not derive from `ConcurrencyException`, which on Marten 10 it does |
| 2026-12-14 05:13:03 | `marten-projections-multi-stream` | `TodaysSales.cs` | Nothing | Keep `Apply` methods when every event folds differently; `Evolve` needs no `IncludeType`, which matches the measurement that a projection with none passes |
| 2026-12-14 05:21:05 | `marten-projections-single-stream` | `Tournament.cs` and `UpcomingTournament.cs` | Nothing | `Evolve` returns null to delete; bind each case's event, never the envelope; prefer `FetchLatest` to `AggregateStreamAsync`, which the query session's event store does not offer |
| 2026-12-14 05:21:12 | `wolverine-http-marten-integration` | `POST /tournaments`, `POST /tournaments/registrations` and `GET /tournaments` | Nothing | `StreamMany` streams the calendar; `Validate` names the state a command requires; `CreationResponse` with `MartenOps.StartStream` for a new aggregate, where the shop's endpoints answer 204, as box 4 ruled |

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
- A skill review may read the code Wolverine generates, with `dotnet run --no-build --project src/CritterCards -- wolverine-diagnostics codegen-preview`, and `ConnectionStrings__Marten` set in the shell to a placeholder for a server that does not exist, writing the previews outside the repo. It changes no file.
- The report's "The record" counts every commit on the branch, its own last one included, from `git log --oneline BASE..HEAD` once that commit is made.

## Constraints

- Touch nothing this handoff does not name.
  - No behaviour beyond the appendices: no other handler, endpoint, projection, event record or setting changes.
  - No change to any spec, `SpecStore` or `AnotherClerk` beyond Appendices K to R.
  - No package reference beyond Appendix A, no change to the CI workflow, no skill file and no `.claude/` folder.
  - No change to `README.md`, `AGENTS.md`, `docs/charter.md`, `docs/constraints.md`, `docs/cut-list.md`, `docs/glossary.md`, `docs/rulings.md`, `docs/tooling-triggers.md` or `docs/handoffs/template.md`.
  - The five state-page commands are run once each, as above, and the state page is changed in no other way.
- Use the JasperFx AI skills this handoff names, only to review the frozen code once it is placed and checks 1 to 8 have come out as above:
  - `marten-aggregate-handler-workflow`, over `ScheduleTournament.cs`, `RegisterForTournament.cs`, `CloseRegistration.cs` and `Tournament.cs`;
  - `marten-projections-single-stream`, over `UpcomingTournament.cs`, `Tournament.cs` and `EventStore.cs`;
  - `marten-projections-multi-stream`, over `TodaysSales.cs`;
  - `wolverine-messaging-scheduled-messages`, over `Program.cs`, `ScheduleTournament.cs` and `CloseRegistration.cs`;
  - `wolverine-messaging-resiliency-policies`, over `Program.cs`;
  - `critterstack-sdd-bobcat-authoring`, over the five spec classes, `ShopSpec.cs`, `ShopHost.cs` and `FridayNight.cs`.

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
    <PackageVersion Include="CritterWatch" Version="2.0.1" />
    <PackageVersion Include="Wolverine.CritterWatch" Version="2.0.1" />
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
// dead letter queue.
var builder = WebApplication.CreateBuilder(args);

builder.Services.TryAddSingleton(TimeProvider.System);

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

## Appendix C — `src/CritterCards/EventStore.cs`

````csharp
using CritterCards.Credit;
using CritterCards.Sealed;
using CritterCards.Singles;
using CritterCards.Tournaments;
using JasperFx.Events.Projections;
using Marten;
using Weasel.Core;

namespace CritterCards;

/// <summary>
/// How the shop's event store is set up: Marten on PostgreSQL, in its own schema. The shelf and the sealed shelf
/// are kept by inline projections, so each is up to date as soon as a save returns, and so is each customer's store
/// credit. The sales of each day are kept by an async projection, which Marten's async daemon runs after the save.
/// Marten writes JSON in camel case, as the shop's endpoints answer, so a view streamed straight from the store
/// has the same shape as every other answer. An aggregate a handler fetches for writing is kept in the session's
/// identity map, so the inline projection that keeps it reuses it at the save instead of loading it again. Marten 10
/// does that by default; the store says so here because it is safe only while no handler changes an aggregate it
/// fetched, and every handler only appends events.
/// </summary>
public static class EventStore
{
    public const string Schema = "crittercards";

    /// <summary>The event store's options, used by the shop's host and by the specs' own store alike.</summary>
    public static void Configure(StoreOptions options, string connectionString)
    {
        options.Connection(connectionString);
        options.DatabaseSchemaName = Schema;
        options.UseSystemTextJsonForSerialization(casing: Casing.CamelCase);
        options.Events.UseIdentityMapForAggregates = true;

        options.Schema.For<ShelfListing>().Identity(listing => listing.ListingId);
        options.Projections.Add<ShelfProjection>(ProjectionLifecycle.Inline);
        options.Schema.For<SealedShelfListing>().Identity(listing => listing.SealedListingId);
        options.Projections.Add<SealedShelfProjection>(ProjectionLifecycle.Inline);
        options.Projections.Add<SalesByDayProjection>(ProjectionLifecycle.Async);
        options.Schema.For<StoreCredit>().Identity(credit => credit.CustomerId);
        options.Projections.Add<StoreCreditProjection>(ProjectionLifecycle.Inline);
        options.Schema.For<UpcomingTournament>().Identity(tournament => tournament.TournamentId);
        options.Projections.Add<UpcomingTournamentProjection>(ProjectionLifecycle.Inline);
    }

    public static DocumentStore For(string connectionString) =>
        DocumentStore.For(options => Configure(options, connectionString));
}
````

## Appendix D — `src/CritterCards/Tournaments/Tournament.cs`

````csharp
using JasperFx.Events;

namespace CritterCards.Tournaments;

/// <summary>Where a tournament is in its life, as its commands decide on it.</summary>
public enum TournamentStage
{
    /// <summary>No TournamentScheduled has opened its stream.</summary>
    NotScheduled,

    /// <summary>Scheduled, and open for registration until its start.</summary>
    Open,

    /// <summary>Registration closed at the start, with at least the minimum to fire registered.</summary>
    RegistrationClosed,

    /// <summary>Called off at the start, short of its minimum to fire.</summary>
    DidNotFire
}

/// <summary>
/// A tournament as its commands decide on it: what TournamentScheduled set, the customer ids of the players registered,
/// in the order they registered, the cash fees they paid, and its stage. Marten folds a tournament's stream with Evolve,
/// event by event, starting from a tournament not yet scheduled.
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

    /// <summary>The seats no player has taken yet.</summary>
    public int SeatsLeft => Seats - Players.Count;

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
            CashFeesPaid = CashFeesPaid + (registered.EntryPaid.Fee ?? 0m),
        },
        RegistrationClosed => this with { Stage = TournamentStage.RegistrationClosed },
        TournamentDidNotFire => this with { Stage = TournamentStage.DidNotFire },
        _ => this,
    };
}
````

## Appendix E — `src/CritterCards/Tournaments/ScheduleTournament.cs`

````csharp
using CritterCards.Sealed;
using Marten;
using Microsoft.AspNetCore.Mvc;
using Wolverine;
using Wolverine.Http;
using Wolverine.Marten;

namespace CritterCards.Tournaments;

/// <summary>
/// Slice 12: the clerk schedules a tournament: its game, its name, when it starts, how many seats it has, the fewest
/// players it needs to fire, and its entry. The tournament id is minted by whoever sends the command, a new UUID for
/// each tournament, so the command carries it, as a trade-in's does.
/// </summary>
public sealed record ScheduleTournament(
    Guid TournamentId,
    string Game,
    string Name,
    DateTimeOffset StartsAt,
    int Seats,
    int MinimumToFire,
    Entry Entry);

/// <summary>
/// A tournament scheduled, the first event on the tournament's own stream, under its tournament id. Scheduling it also
/// schedules CloseRegistration for its start.
/// </summary>
public sealed record TournamentScheduled(
    Guid TournamentId,
    string Game,
    string Name,
    DateTimeOffset StartsAt,
    int Seats,
    int MinimumToFire,
    Entry Entry,
    DateTimeOffset ScheduledAt);

/// <summary>
/// Handles ScheduleTournament as a Wolverine message and as an HTTP endpoint, POST /tournaments, in Wolverine's
/// aggregate handler workflow. Wolverine fetches the tournament for writing by the command's tournament id, as none if
/// the id is new, then runs Load, which reads the buy-in's sealed listing, if the entry is a buy-in, then Validate,
/// then Handle. Handle starts the tournament's stream and schedules CloseRegistration for its start, and Wolverine
/// saves once after it, so the tournament and its scheduled close are recorded together or not at all.
/// </summary>
public static class ScheduleTournamentHandler
{
    public static Task<SealedListing?> LoadAsync(
        ScheduleTournament command, IQuerySession session, CancellationToken cancellation) =>
        command.Entry.BuyIn is { } buyIn
            ? session.Events.AggregateStreamAsync<SealedListing>(buyIn.SealedListingId, token: cancellation)
            : Task.FromResult<SealedListing?>(null);

    /// <summary>Refuses with problem details, a 400 over HTTP with the reason as its detail, or lets the tournament go on.</summary>
    public static ProblemDetails Validate(
        ScheduleTournament command, Tournament? tournament, SealedListing? buyInListing, TimeProvider clock)
    {
        var reason = command switch
        {
            _ when !Games.All.Contains(command.Game) => $"The shop does not sell {command.Game}.",
            _ when string.IsNullOrWhiteSpace(command.Name) => "A tournament needs a name.",
            { Entry: { Fee: null, BuyIn: null } or { Fee: not null, BuyIn: not null } } =>
                "A tournament's entry is a cash fee or a buy-in, never both or neither.",
            { Entry.Fee: < 0m } => "An entry fee cannot be under zero.",
            { Entry.BuyIn: not null } when buyInListing is null => SellSealedHandler.NeverStocked,
            { Entry.BuyIn: not null } when buyInListing!.Game != command.Game =>
                $"A buy-in for a {command.Game} tournament must be {command.Game} sealed product.",
            { Entry.BuyIn.Count: < 1 } => "A buy-in count must be at least one.",
            { Seats: < 2 } => "A tournament needs at least two seats.",
            { MinimumToFire: < 2 } => "A tournament's minimum to fire must be at least two.",
            _ when command.MinimumToFire > command.Seats =>
                "A tournament's minimum to fire cannot be more than its seats.",
            _ when command.StartsAt <= clock.GetUtcNow() => "A tournament cannot start in the past.",
            _ when tournament is not null => "That tournament id is already used.",
            _ => null,
        };

        return reason is not null ? new ProblemDetails { Detail = reason, Status = 400 } : WolverineContinue.NoProblems;
    }

    /// <summary>Schedules the tournament, and its close for registration at its start.</summary>
    [WolverinePost("/tournaments"), EmptyResponse]
    public static (TournamentScheduled, OutgoingMessages) Handle(
        ScheduleTournament command,
        [WriteAggregate(Required = false)] Tournament? tournament,
        TimeProvider clock)
    {
        var close = new OutgoingMessages();
        close.Schedule(new CloseRegistration(command.TournamentId), command.StartsAt);
        return (
            new TournamentScheduled(
                command.TournamentId, command.Game, command.Name, command.StartsAt, command.Seats,
                command.MinimumToFire, command.Entry, clock.GetUtcNow()),
            close);
    }
}
````

## Appendix F — `src/CritterCards/Tournaments/RegisterForTournament.cs`

````csharp
using CritterCards.Credit;
using CritterCards.Sealed;
using JasperFx.Events;
using Marten;
using Microsoft.AspNetCore.Mvc;
using Wolverine.Http;
using Wolverine.Marten;
using Wolverine.Persistence;
using ConcurrencyStyle = Wolverine.Marten.ConcurrencyStyle;

namespace CritterCards.Tournaments;

/// <summary>
/// Slice 14: the clerk registers a player for a tournament, by the player's phone and the name they give. The clerk
/// takes the cash fee, or rings up the buy-in, which records the same SealedSold as a counter sale, one for each item.
/// </summary>
public sealed record RegisterForTournament(
    Guid TournamentId,
    string Phone,
    string PlayerName);

/// <summary>
/// A player registered, on the tournament's stream. The player is a customer, kept by their customer id, as store
/// credit keeps one; their phone stays out of the event. The name they gave is kept so pairings and standings can name
/// them. The entry paid is the tournament's own.
/// </summary>
public sealed record PlayerRegistered(
    Guid TournamentId,
    Guid CustomerId,
    string PlayerName,
    Entry EntryPaid,
    DateTimeOffset RegisteredAt);

/// <summary>
/// Handles RegisterForTournament as a Wolverine message and as an HTTP endpoint, POST /tournaments/registrations, in
/// Wolverine's aggregate handler workflow. Wolverine fetches the tournament for exclusive writing, refuses one never
/// scheduled, then runs Load, which fetches the buy-in's sealed listing for exclusive writing, if the entry is a
/// buy-in, then Validate, then Handle, and saves once. A second registration for the same tournament waits for the
/// first to be saved, then decides on the seats it left, so of two clerks taking the last seat one is refused with its
/// reason. Every command that writes a tournament and a sealed listing takes the tournament first.
/// </summary>
public static class RegisterForTournamentHandler
{
    public const string NeverScheduled = "That tournament was never scheduled.";

    public static async Task<IEventStream<SealedListing>?> LoadAsync(
        Tournament tournament, IDocumentSession session, CancellationToken cancellation) =>
        tournament.Entry.BuyIn is { } buyIn
            ? await session.Events.FetchForExclusiveWriting<SealedListing>(buyIn.SealedListingId, cancellation)
            : null;

    /// <summary>Refuses with problem details, a 400 over HTTP with the reason as its detail, or lets the registration go on.</summary>
    public static ProblemDetails Validate(
        RegisterForTournament command, Tournament tournament, IEventStream<SealedListing>? buyInListing)
    {
        var reason = command switch
        {
            _ when Customer.DigitsOf(command.Phone).Length == 0 => "A registration needs the player's phone.",
            _ when string.IsNullOrWhiteSpace(command.PlayerName) => "A registration needs the player's name.",
            _ when tournament.Stage != TournamentStage.Open => "Registration for that tournament has closed.",
            _ when tournament.Players.Contains(Customer.IdFor(command.Phone)) => "That player is already registered.",
            _ when tournament.SeatsLeft < 1 => "No seats are left in that tournament.",
            _ when tournament.Entry.BuyIn is { } buyIn && (buyInListing?.Aggregate?.OnHand ?? 0) < buyIn.Count =>
                $"Too few are left on the buy-in's sealed listing: each player needs {buyIn.Count}.",
            _ => null,
        };

        return reason is not null ? new ProblemDetails { Detail = reason, Status = 400 } : WolverineContinue.NoProblems;
    }

    /// <summary>Registers the player, and sells the buy-in, if the entry is one, as at the counter.</summary>
    [WolverinePost("/tournaments/registrations"), EmptyResponse]
    public static void Handle(
        RegisterForTournament command,
        [WriteAggregate(LoadStyle = ConcurrencyStyle.Exclusive,
            OnMissing = OnMissing.ProblemDetailsWith400, MissingMessage = NeverScheduled)]
        IEventStream<Tournament> tournament,
        IEventStream<SealedListing>? buyInListing,
        TimeProvider clock)
    {
        var now = clock.GetUtcNow();
        var entry = tournament.Aggregate!.Entry;
        tournament.AppendOne(new PlayerRegistered(tournament.Id, Customer.IdFor(command.Phone), command.PlayerName, entry, now));

        if (entry.BuyIn is { } buyIn && buyInListing?.Aggregate is { } listing)
        {
            for (var item = 0; item < buyIn.Count; item++)
                buyInListing.AppendOne(new SealedSold(listing.Id, listing.Game, listing.Kind, listing.Price, now));
        }
    }
}
````

## Appendix G — `src/CritterCards/Tournaments/CloseRegistration.cs`

````csharp
using Wolverine.Marten;

namespace CritterCards.Tournaments;

/// <summary>
/// Slice 15: an automation. Wolverine delivers it as a scheduled message at the tournament's start, scheduled when
/// slice 12 scheduled the tournament; no clerk sends it. It closes registration, or calls the tournament off if fewer
/// players registered than its minimum to fire.
/// </summary>
public sealed record CloseRegistration(Guid TournamentId);

/// <summary>Registration closed at the start, with at least the minimum to fire registered. Round 1 waits for it.</summary>
public sealed record RegistrationClosed(
    Guid TournamentId,
    int Players,
    DateTimeOffset ClosedAt);

/// <summary>
/// A tournament called off at its start, short of its minimum to fire. The cash fees its players paid are refunded;
/// a buy-in's player keeps the product.
/// </summary>
public sealed record TournamentDidNotFire(
    Guid TournamentId,
    int Players,
    decimal CashFeesRefunded,
    DateTimeOffset CalledOffAt);

/// <summary>
/// Handles CloseRegistration, a message only, in Wolverine's aggregate handler workflow. Wolverine fetches the
/// tournament for exclusive writing, so a registration being saved at the start finishes first and is counted, then
/// Handle decides, and Wolverine saves. A close that finds registration already closed, or the tournament called off,
/// records nothing, so a close delivered twice does no harm.
/// </summary>
public static class CloseRegistrationHandler
{
    public static IEnumerable<object> Handle(
        CloseRegistration command,
        [WriteAggregate(Required = false, LoadStyle = ConcurrencyStyle.Exclusive)] Tournament? tournament,
        TimeProvider clock)
    {
        if (tournament is not { Stage: TournamentStage.Open })
            yield break;

        var now = clock.GetUtcNow();
        if (tournament.Players.Count < tournament.MinimumToFire)
            yield return new TournamentDidNotFire(tournament.Id, tournament.Players.Count, tournament.CashFeesPaid, now);
        else
            yield return new RegistrationClosed(tournament.Id, tournament.Players.Count, now);
    }
}
````

## Appendix H — `src/CritterCards/Tournaments/UpcomingTournament.cs`

````csharp
using JasperFx.Events;
using Marten;
using Marten.Events.Aggregation;
using Wolverine.Http;
using Marten.AspNetCore;

namespace CritterCards.Tournaments;

/// <summary>
/// Slice 13: one tournament still open for registration, built from TournamentScheduled, PlayerRegistered,
/// RegistrationClosed and TournamentDidNotFire. A tournament leaves the calendar once its registration closes.
/// </summary>
public sealed record UpcomingTournament(
    Guid TournamentId,
    string Game,
    string Name,
    DateTimeOffset StartsAt,
    Entry Entry,
    int Seats,
    int SeatsTaken)
{
    /// <summary>The seats no player has taken yet.</summary>
    public int SeatsLeft => Seats - SeatsTaken;
}

/// <summary>
/// Keeps one UpcomingTournament for each tournament open for registration, updated inline, in the same save as the
/// event that changes it, and deleted when registration closes or the tournament is called off.
/// </summary>
public sealed class UpcomingTournamentProjection : SingleStreamProjection<UpcomingTournament, Guid>
{
    /// <summary>
    /// The events it folds, named for Marten, which cannot see them inside Evolve. Every one must be named: an event
    /// left out is left out of the stored calendar.
    /// </summary>
    public UpcomingTournamentProjection()
    {
        IncludeType<TournamentScheduled>();
        IncludeType<PlayerRegistered>();
        IncludeType<RegistrationClosed>();
        IncludeType<TournamentDidNotFire>();
    }

    /// <summary>
    /// The tournament's place on the calendar after one more of its events: scheduling puts it there, a registration
    /// takes a seat, and closing registration or calling the tournament off takes it off. An event for a tournament
    /// not on the calendar leaves it off.
    /// </summary>
    public override UpcomingTournament? Evolve(UpcomingTournament? snapshot, Guid id, IEvent e) => e.Data switch
    {
        TournamentScheduled scheduled => new UpcomingTournament(
            scheduled.TournamentId, scheduled.Game, scheduled.Name, scheduled.StartsAt, scheduled.Entry,
            scheduled.Seats, 0),
        PlayerRegistered when snapshot is not null => snapshot with { SeatsTaken = snapshot.SeatsTaken + 1 },
        RegistrationClosed or TournamentDidNotFire => null,
        _ => snapshot,
    };
}

/// <summary>Slice 13's view as a clerk asks for it, and as the endpoint GET /tournaments answers it.</summary>
public static class UpcomingTournamentsEndpoint
{
    /// <summary>Every tournament open for registration, by its start, streamed straight from the store.</summary>
    [WolverineGet("/tournaments")]
    public static StreamMany<UpcomingTournament> Get(IQuerySession session) =>
        new(session.Query<UpcomingTournament>().OrderBy(tournament => tournament.StartsAt));
}
````

## Appendix I — `src/CritterCards/Singles/TodaysSales.cs`

````csharp
using System.Globalization;
using CritterCards.Sealed;
using CritterCards.Tournaments;
using Marten;
using Marten.Events.Projections;
using Wolverine.Http;

namespace CritterCards.Singles;

/// <summary>
/// Slice 4: the count of singles, the count of sealed product and the count of tournament entries sold on one of the
/// shop's days, and their total, built from SingleSold, SealedSold, PlayerRegistered and TournamentDidNotFire. An entry
/// is a cash fee paid; a buy-in is counted once, as the sealed product it sells.
/// </summary>
public sealed record TodaysSales(
    DateOnly Day,
    int Singles,
    int Sealed,
    int Entries,
    decimal Total)
{
    /// <summary>The document's id: its day, written as yyyy-MM-dd, since Marten cannot key a document by a DateOnly.</summary>
    public string Id => IdFor(Day);

    public static string IdFor(DateOnly day) => day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
}

/// <summary>
/// Keeps one TodaysSales for each of the shop's days, from the SingleSold of every listing, the SealedSold of every
/// sealed listing, and the PlayerRegistered and TournamentDidNotFire of every tournament: a sale adds one item and its
/// price to the day it was sold on, in the shop's time zone, and a registration with a cash fee adds one entry and the
/// fee. A tournament called off takes its players' entries and the fees refunded off the day it was called off, so a
/// day can show fewer entries than none when the fees were paid on an earlier day. Marten's async daemon runs it after
/// the save that appends the event, so it can be a moment behind the till.
/// </summary>
public sealed class SalesByDayProjection : MultiStreamProjection<TodaysSales, string>
{
    public SalesByDayProjection()
    {
        Identity<SingleSold>(sold => TodaysSales.IdFor(Shop.DayOf(sold.SoldAt)));
        Identity<SealedSold>(sold => TodaysSales.IdFor(Shop.DayOf(sold.SoldAt)));
        Identity<PlayerRegistered>(registered => TodaysSales.IdFor(Shop.DayOf(registered.RegisteredAt)));
        Identity<TournamentDidNotFire>(calledOff => TodaysSales.IdFor(Shop.DayOf(calledOff.CalledOffAt)));
    }

    public static TodaysSales Create(SingleSold sold) => new(Shop.DayOf(sold.SoldAt), 1, 0, 0, sold.Price);

    public static TodaysSales Create(SealedSold sold) => new(Shop.DayOf(sold.SoldAt), 0, 1, 0, sold.Price);

    public static TodaysSales Create(PlayerRegistered registered) =>
        Apply(registered, new TodaysSales(Shop.DayOf(registered.RegisteredAt), 0, 0, 0, 0m));

    public static TodaysSales Create(TournamentDidNotFire calledOff) =>
        Apply(calledOff, new TodaysSales(Shop.DayOf(calledOff.CalledOffAt), 0, 0, 0, 0m));

    public static TodaysSales Apply(SingleSold sold, TodaysSales sales) =>
        sales with { Singles = sales.Singles + 1, Total = sales.Total + sold.Price };

    public static TodaysSales Apply(SealedSold sold, TodaysSales sales) =>
        sales with { Sealed = sales.Sealed + 1, Total = sales.Total + sold.Price };

    public static TodaysSales Apply(PlayerRegistered registered, TodaysSales sales) =>
        registered.EntryPaid.Fee is decimal fee and > 0m
            ? sales with { Entries = sales.Entries + 1, Total = sales.Total + fee }
            : sales;

    public static TodaysSales Apply(TournamentDidNotFire calledOff, TodaysSales sales) =>
        calledOff.CashFeesRefunded > 0m
            ? sales with { Entries = sales.Entries - calledOff.Players, Total = sales.Total - calledOff.CashFeesRefunded }
            : sales;
}

/// <summary>Slice 4's view as a clerk asks for it, and as the endpoint GET /sales/today answers it.</summary>
public static class TodaysSalesEndpoint
{
    /// <summary>Today's sales: the shop's day the clock is on, with none sold if no sale has been counted on it.</summary>
    [WolverineGet("/sales/today")]
    public static async Task<TodaysSales> Get(IQuerySession session, TimeProvider clock, CancellationToken cancellation)
    {
        var today = Shop.DayOf(clock.GetUtcNow());
        return await session.LoadAsync<TodaysSales>(TodaysSales.IdFor(today), cancellation)
            ?? new TodaysSales(today, 0, 0, 0, 0m);
    }
}
````

## Appendix J — `src/CritterCards/TradeIns/TradeInForCredit.cs`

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
/// ConcurrencyException as a message.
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

## Appendix K — `tests/CritterCards.Specs/ShopHost.cs`

````csharp
using Alba;
using JasperFx.CommandLine;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using TUnit.Core.Interfaces;
using Wolverine;

namespace CritterCards.Specs;

/// <summary>
/// The shop's host as the specs run it: started once per spec run with Alba, on the PostgreSQL container SpecStore
/// starts, with a clock stopped at Now. Wolverine runs in solo mode, with no external transports. It keeps its message
/// store in PostgreSQL, so a handler can schedule a message for later, as scheduling a tournament schedules the close
/// of its registration. Solo mode also starts the agents a node runs, so the host runs Marten's async daemon for today's
/// sales; the specs of today's sales catch it up rather than run a daemon of their own, since two on one store would
/// race on its progress.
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

    /// <summary>A clock stopped at one time, so a spec can say when something happened.</summary>
    private sealed class FixedClock(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }
}
````

## Appendix L — `tests/CritterCards.Specs/ShopSpec.cs`

````csharp
using Bobcat;
using Bobcat.Engine;
using Wolverine.Bobcat.Http;

namespace CritterCards.Specs;

/// <summary>
/// A spec in Bobcat's step vocabulary, on the shop's host. It empties the store before each spec, and fails the spec
/// when a step found a wrong, which Bobcat.TUnit 1.3.8 still does not do on its own.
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

## Appendix M — `tests/CritterCards.Specs/FridayNight.cs`

````csharp
using CritterCards.Credit;
using CritterCards.Sealed;
using CritterCards.Tournaments;

namespace CritterCards.Specs;

/// <summary>
/// The tournaments the specs of chapter 4 run, and their players. Friday Thicket starts at 7:00 PM on Friday
/// 18 December 2026 at the shop, which is 01:00 UTC on 19 December, with a $10.00 cash fee. Wildwood Draft starts at
/// the same time, with a buy-in of 3 Wildwood booster packs, $5.00 each.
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
}
````

## Appendix N — `tests/CritterCards.Specs/ScheduleTournamentSpecs.cs`

````csharp
using Bobcat;
using Bobcat.TUnit;
using CritterCards.Sealed;
using CritterCards.Tournaments;
using static CritterCards.Specs.FridayNight;

namespace CritterCards.Specs;

/// <summary>
/// Schedule a tournament runs on the shop's host, in Bobcat's step vocabulary. Each spec sends its command through
/// Wolverine, as a message, and the last two post it to the HTTP endpoint. The tournament in these specs is Friday
/// Thicket, starting at 7:00 PM on Friday 18 December 2026 at the shop, which is 01:00 UTC on 19 December; the host's
/// clock is on 10 December. A tournament scheduled also schedules CloseRegistration for its start. A refused one
/// records nothing and schedules nothing.
/// </summary>
[BobcatFeature("Schedule a tournament"), BobcatScenario]
[BobcatSlice(SliceType = typeof(ScheduleTournament), Chapter = "In-store events")]
[NotInParallel(SpecStore.NotInParallelKey)]
[ClassDataSource<ShopHost>(Shared = SharedType.PerTestSession)]
public class ScheduleTournamentSpecs(ShopHost shop) : ShopSpec(shop)
{
    private static readonly Guid AshfallPack = SealedListing.IdFor(Games.Emberhowl, "Ashfall", Kind.BoosterPack);

    /// <summary>The act was refused: nothing recorded, and no close scheduled.</summary>
    [Then("the tournament is refused, and nothing is recorded or scheduled")]
    internal void ThenRefusedAndNothingScheduled()
    {
        ThenCommandRefused();
        ThenNoEvents();
        ThenNoMessageScheduled<CloseRegistration>();
    }

    /// <summary>
    /// The close the act scheduled is due at the tournament's start. Bobcat's own step for a scheduled message's time
    /// counts its delay from the wall clock, not from the host's clock, so this one reads the time the act gave it.
    /// </summary>
    [Then("CloseRegistration is scheduled for the tournament's start")]
    internal void ThenTheCloseIsScheduledForTheStart()
    {
        var close = LastAct?.Session?.Scheduled.Envelopes().SingleOrDefault(envelope => envelope.Message is CloseRegistration);
        SpecAssert.Check("when CloseRegistration is due", close?.ScheduledTime, StartsAt);
    }

    [Test]
    public async Task Schedules_a_tournament()
    {
        await GivenNoEventsFor<Tournament>(FridayThicketId);

        await WhenInvoked(Schedule(seats: 16, minimum: 4, entry: TenDollars));

        ThenEvents(Scheduled(seats: 16, minimum: 4, entry: TenDollars));
        ThenMessageScheduled(new CloseRegistration(FridayThicketId));
        ThenTheCloseIsScheduledForTheStart();
    }

    [Test]
    public async Task Schedules_one_with_a_buy_in()
    {
        await GivenEvents<SealedListing>(WildwoodPack, WildwoodPacksStocked(5));

        await WhenInvoked(Schedule(seats: 8, minimum: 4, entry: ThreePacks));

        ThenEvents(Scheduled(seats: 8, minimum: 4, entry: ThreePacks));
    }

    [Test]
    public async Task Allows_a_free_tournament()
    {
        await GivenNoEventsFor<Tournament>(FridayThicketId);

        await WhenInvoked(Schedule(entry: Entry.CashFee(0.00m)));

        ThenEvents(Scheduled(entry: Entry.CashFee(0.00m)));
    }

    [Test]
    public async Task Refuses_a_game_the_shop_does_not_sell()
    {
        await GivenNoEventsFor<Tournament>(FridayThicketId);

        await WhenInvoked(Schedule() with { Game = "Driftmoor" });

        ThenRefusedAndNothingScheduled();
    }

    [Test]
    public async Task Refuses_a_tournament_with_no_name()
    {
        await GivenNoEventsFor<Tournament>(FridayThicketId);

        await WhenInvoked(Schedule() with { Name = "" });

        ThenRefusedAndNothingScheduled();
    }

    [Test]
    public async Task Refuses_an_entry_that_is_neither_a_fee_nor_a_buy_in()
    {
        await GivenNoEventsFor<Tournament>(FridayThicketId);

        await WhenInvoked(Schedule(entry: new Entry(null, null)));

        ThenRefusedAndNothingScheduled();
    }

    [Test]
    public async Task Refuses_an_entry_fee_under_zero()
    {
        await GivenNoEventsFor<Tournament>(FridayThicketId);

        await WhenInvoked(Schedule(entry: Entry.CashFee(-1.00m)));

        ThenRefusedAndNothingScheduled();
    }

    [Test]
    public async Task Refuses_a_buy_in_of_a_sealed_listing_never_stocked()
    {
        await GivenNoEventsFor<SealedListing>(WildwoodPack);

        await WhenInvoked(Schedule(entry: ThreePacks));

        ThenRefusedAndNothingScheduled();
    }

    [Test]
    public async Task Refuses_a_buy_in_of_another_game()
    {
        await GivenEvents<SealedListing>(AshfallPack,
            new SealedStocked(AshfallPack, Games.Emberhowl, "Ashfall", Kind.BoosterPack, 4.50m, 9));

        await WhenInvoked(Schedule(entry: Entry.BuyInOf(AshfallPack, 3)));

        ThenRefusedAndNothingScheduled();
    }

    [Test]
    public async Task Refuses_a_buy_in_count_under_one()
    {
        await GivenEvents<SealedListing>(WildwoodPack, WildwoodPacksStocked(5));

        await WhenInvoked(Schedule(entry: Entry.BuyInOf(WildwoodPack, 0)));

        ThenRefusedAndNothingScheduled();
    }

    [Test]
    public async Task Refuses_fewer_than_two_seats()
    {
        await GivenNoEventsFor<Tournament>(FridayThicketId);

        await WhenInvoked(Schedule(seats: 1, minimum: 1));

        ThenRefusedAndNothingScheduled();
    }

    [Test]
    public async Task Refuses_a_minimum_under_two()
    {
        await GivenNoEventsFor<Tournament>(FridayThicketId);

        await WhenInvoked(Schedule(seats: 16, minimum: 1));

        ThenRefusedAndNothingScheduled();
    }

    [Test]
    public async Task Refuses_a_minimum_above_the_seats()
    {
        await GivenNoEventsFor<Tournament>(FridayThicketId);

        await WhenInvoked(Schedule(seats: 8, minimum: 9));

        ThenRefusedAndNothingScheduled();
    }

    [Test]
    public async Task Refuses_a_start_that_has_passed()
    {
        await GivenNoEventsFor<Tournament>(FridayThicketId);

        await WhenInvoked(Schedule() with { StartsAt = new DateTimeOffset(2026, 12, 10, 1, 0, 0, TimeSpan.Zero) });

        ThenRefusedAndNothingScheduled();
    }

    [Test]
    public async Task Refuses_a_tournament_id_already_used()
    {
        await GivenEvents<Tournament>(FridayThicketId, Scheduled());

        await WhenInvoked(Schedule() with { Game = Games.Emberhowl, Name = "Emberhowl Sunday" });

        ThenRefusedAndNothingScheduled();
    }

    [Test]
    public async Task Answers_over_http()
    {
        await GivenNoEventsFor<Tournament>(FridayThicketId);

        await WhenPosted(Schedule(), "/tournaments");

        ThenResponseIs(204);
        ThenEvents(Scheduled());
        ThenMessageScheduled(new CloseRegistration(FridayThicketId));
    }

    [Test]
    public async Task Refuses_over_http_with_its_reason()
    {
        await GivenNoEventsFor<Tournament>(FridayThicketId);

        await WhenPosted(Schedule() with { Name = "" }, "/tournaments");

        ThenResponseIs(400);
        ThenRefusedWith("A tournament needs a name.");
        ThenNoEvents();
        ThenNoMessageScheduled<CloseRegistration>();
    }
}
````

## Appendix O — `tests/CritterCards.Specs/RegisterForTournamentSpecs.cs`

````csharp
using Bobcat;
using Bobcat.TUnit;
using CritterCards.Credit;
using CritterCards.Sealed;
using CritterCards.Tournaments;
using Marten;
using static CritterCards.Specs.FridayNight;

namespace CritterCards.Specs;

/// <summary>
/// Register for a tournament runs on the shop's host, in Bobcat's step vocabulary. Each spec sends its command through
/// Wolverine, as a message, and the last three post it to the HTTP endpoint. A buy-in is sold as at the counter, so
/// registering with one records on the tournament's stream and on the sealed listing's stream in one save. Robin's
/// phone is 555-0142 and Sam's 555-0177.
/// </summary>
[BobcatFeature("Register for a tournament"), BobcatScenario]
[BobcatSlice(SliceType = typeof(RegisterForTournament), Chapter = "In-store events")]
[NotInParallel(SpecStore.NotInParallelKey)]
[ClassDataSource<ShopHost>(Shared = SharedType.PerTestSession)]
public class RegisterForTournamentSpecs(ShopHost shop) : ShopSpec(shop)
{
    private static RegisterForTournament Robin(Guid? tournamentId = null) =>
        new(tournamentId ?? FridayThicketId, "555-0142", "Robin");

    /// <summary>The calendar, as the store keeps it, shows this many of the tournament's seats taken.</summary>
    [Then("the calendar shows {seatsTaken} of {tournamentId}'s seats taken")]
    internal async Task ThenTheCalendarShowsSeatsTaken(Guid tournamentId, int seatsTaken)
    {
        await using var session = SpecStore.Store.QuerySession();
        SpecAssert.Check("the seats taken on the calendar",
            (await session.LoadAsync<UpcomingTournament>(tournamentId))?.SeatsTaken, seatsTaken);
    }

    private static PlayerRegistered RobinRegistered(Guid? tournamentId = null, Entry? entry = null) =>
        new(tournamentId ?? FridayThicketId, Customer.IdFor("555-0142"), "Robin", entry ?? TenDollars, ShopHost.Now);

    [Test]
    public async Task Registers_a_player()
    {
        await GivenEvents<Tournament>(FridayThicketId, Scheduled(seats: 16, entry: TenDollars));

        await WhenInvoked(Robin());

        ThenEvents(RobinRegistered(entry: TenDollars));
        await ThenTheCalendarShowsSeatsTaken(FridayThicketId, 1);
    }

    [Test]
    public async Task Sells_the_buy_in()
    {
        await GivenEvents<SealedListing>(WildwoodPack, WildwoodPacksStocked(5));
        await GivenEventsOn<Tournament>(WildwoodDraftId, WildwoodDraft(seats: 8));

        await WhenInvoked(Robin(WildwoodDraftId));

        ThenEventsInAnyOrder(
            RobinRegistered(WildwoodDraftId, ThreePacks),
            WildwoodPackSold(),
            WildwoodPackSold(),
            WildwoodPackSold());
        await ThenAggregate<SealedListing>(WildwoodPack, Specify<SealedListing>().With(listing => listing.OnHand, 2));
    }

    [Test]
    public async Task Refuses_when_no_seats_are_left()
    {
        await GivenEvents<Tournament>(FridayThicketId,
            [Scheduled(seats: 2, minimum: 2), Registered(1), Registered(2)]);

        await WhenInvoked(Robin());

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_when_too_few_of_the_buy_in_are_left()
    {
        await GivenEvents<SealedListing>(WildwoodPack, WildwoodPacksStocked(2));
        await GivenEventsOn<Tournament>(WildwoodDraftId, WildwoodDraft());

        await WhenInvoked(Robin(WildwoodDraftId));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_once_registration_has_closed()
    {
        await GivenEvents<Tournament>(FridayThicketId,
            [Scheduled(), new RegistrationClosed(FridayThicketId, 0, StartsAt)]);

        await WhenInvoked(Robin());

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_player_already_registered_however_their_phone_is_written()
    {
        await GivenEvents<Tournament>(FridayThicketId, Scheduled(), RobinRegistered());

        await WhenInvoked(Robin() with { Phone = "(555) 0142" });

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_registration_with_no_phone()
    {
        await GivenEvents<Tournament>(FridayThicketId, Scheduled());

        await WhenInvoked(Robin() with { Phone = "" });

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_registration_with_no_name()
    {
        await GivenEvents<Tournament>(FridayThicketId, Scheduled());

        await WhenInvoked(Robin() with { PlayerName = "" });

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_tournament_never_scheduled()
    {
        await GivenNoEventsFor<Tournament>(FridayThicketId);

        await WhenInvoked(Robin());

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Gives_the_last_seat_to_one_of_two_clerks()
    {
        await GivenEvents<Tournament>(FridayThicketId, Scheduled(seats: 2, minimum: 2), Registered(2));

        await using (await AnotherClerk.Records<Tournament>(FridayThicketId, Registered(1)))
            await WhenPosted(Robin(), "/tournaments/registrations");

        ThenResponseIs(400);
        ThenRefusedWith("No seats are left in that tournament.");
        ThenNoEvents();
        await ThenAggregate<Tournament>(FridayThicketId,
            Specify<Tournament>().With(tournament => tournament.Players,
                Expect.Exactly(Customer.IdFor(Players[2].Phone), Customer.IdFor(Players[1].Phone))));
    }

    [Test]
    public async Task Answers_over_http()
    {
        await GivenEvents<Tournament>(FridayThicketId, Scheduled());

        await WhenPosted(Robin(), "/tournaments/registrations");

        ThenResponseIs(204);
        ThenEvents(RobinRegistered());
    }

    [Test]
    public async Task Refuses_over_http_with_its_reason()
    {
        await GivenEvents<Tournament>(FridayThicketId, Scheduled());

        await WhenPosted(Robin() with { Phone = "" }, "/tournaments/registrations");

        ThenResponseIs(400);
        ThenRefusedWith("A registration needs the player's phone.");
        ThenNoEvents();
    }
}
````

## Appendix P — `tests/CritterCards.Specs/CloseRegistrationSpecs.cs`

````csharp
using Bobcat;
using Bobcat.TUnit;
using CritterCards.Sealed;
using CritterCards.Tournaments;
using Marten;
using static CritterCards.Specs.FridayNight;

namespace CritterCards.Specs;

/// <summary>
/// Close registration runs on the shop's host, in Bobcat's step vocabulary. Nobody sends CloseRegistration but the
/// shop itself, as a message scheduled for the start, so it has no HTTP spec. Each spec but the last sends it through
/// Wolverine as a message; the last schedules a tournament and runs the message it scheduled, as the start would.
/// </summary>
[BobcatFeature("Close registration"), BobcatScenario]
[BobcatSlice(SliceType = typeof(CloseRegistration), Chapter = "In-store events")]
[NotInParallel(SpecStore.NotInParallelKey)]
[ClassDataSource<ShopHost>(Shared = SharedType.PerTestSession)]
public class CloseRegistrationSpecs(ShopHost shop) : ShopSpec(shop)
{
    private static CloseRegistration Close(Guid? tournamentId = null) => new(tournamentId ?? FridayThicketId);

    /// <summary>The calendar, as the store keeps it, no longer lists the tournament.</summary>
    [Then("the calendar no longer lists {tournamentId}")]
    internal async Task ThenTheCalendarNoLongerLists(Guid tournamentId)
    {
        await using var session = SpecStore.Store.QuerySession();
        SpecAssert.Check("the tournament on the calendar", await session.LoadAsync<UpcomingTournament>(tournamentId), null);
    }

    [Test]
    public async Task Closes_registration_at_the_start()
    {
        await GivenEvents<Tournament>(FridayThicketId, [Scheduled(minimum: 4), .. RegisteredFirst(5)]);

        await WhenInvoked(Close());

        ThenEvents(new RegistrationClosed(FridayThicketId, 5, ShopHost.Now));
        await ThenTheCalendarNoLongerLists(FridayThicketId);
    }

    [Test]
    public async Task Calls_off_a_tournament_short_of_its_minimum()
    {
        await GivenEvents<Tournament>(FridayThicketId,
            [Scheduled(minimum: 4, entry: TenDollars), .. RegisteredFirst(3, entry: TenDollars)]);

        await WhenInvoked(Close());

        ThenEvents(new TournamentDidNotFire(FridayThicketId, 3, 30.00m, ShopHost.Now));
        await ThenTheCalendarNoLongerLists(FridayThicketId);
    }

    [Test]
    public async Task Refunds_nothing_for_a_buy_in()
    {
        await GivenEvents<SealedListing>(WildwoodPack, WildwoodPacksStocked(5));
        await GivenEventsOn<Tournament>(WildwoodDraftId,
            [WildwoodDraft(minimum: 4), .. RegisteredFirst(3, WildwoodDraftId, ThreePacks)]);

        await WhenInvoked(Close(WildwoodDraftId));

        ThenEvents(new TournamentDidNotFire(WildwoodDraftId, 3, 0.00m, ShopHost.Now));
        await ThenAggregate<SealedListing>(WildwoodPack, Specify<SealedListing>().With(listing => listing.OnHand, 5));
    }

    [Test]
    public async Task Does_nothing_the_second_time()
    {
        await GivenEvents<Tournament>(FridayThicketId,
            [Scheduled(), .. RegisteredFirst(5), new RegistrationClosed(FridayThicketId, 5, StartsAt)]);

        await WhenInvoked(Close());

        ThenTheActSucceeded();
        ThenNoEvents();
    }

    [Test]
    public async Task Does_nothing_after_a_tournament_did_not_fire()
    {
        await GivenEvents<Tournament>(FridayThicketId,
            [Scheduled(minimum: 4), .. RegisteredFirst(3), new TournamentDidNotFire(FridayThicketId, 3, 30.00m, StartsAt)]);

        await WhenInvoked(Close());

        ThenTheActSucceeded();
        ThenNoEvents();
    }

    [Test]
    public async Task Counts_a_registration_saved_as_registration_closes()
    {
        await GivenEvents<Tournament>(FridayThicketId, [Scheduled(minimum: 4), .. RegisteredFirst(3)]);

        await using (await AnotherClerk.Records<Tournament>(FridayThicketId, Registered(3)))
            await WhenInvoked(Close());

        ThenEvents(new RegistrationClosed(FridayThicketId, 4, ShopHost.Now));
    }

    [Test]
    public async Task Closes_when_the_scheduled_close_arrives()
    {
        await GivenNoEventsFor<Tournament>(FridayThicketId);
        await WhenInvoked(Schedule(minimum: 2));

        await WhenScheduledMessagesAreExecuted();

        ThenEvents(new TournamentDidNotFire(FridayThicketId, 0, 0.00m, ShopHost.Now));
    }
}
````

## Appendix Q — `tests/CritterCards.Specs/UpcomingTournamentsSpecs.cs`

````csharp
using Bobcat;
using Bobcat.TUnit;
using CritterCards.Tournaments;
using static CritterCards.Specs.FridayNight;

namespace CritterCards.Specs;

/// <summary>
/// See upcoming tournaments runs on the shop's host, in Bobcat's step vocabulary. Each spec arranges tournaments'
/// events and reads the calendar as a clerk does, from the endpoint GET /tournaments, which answers 200. The view is
/// kept by an inline projection, so it is up to date as soon as the events are saved; its specs read it over its
/// endpoint, not with ThenReadModel, which on the specs' host waits on today's sales' async projection.
/// </summary>
[BobcatFeature("See upcoming tournaments"), BobcatScenario]
[BobcatSlice(SliceType = typeof(UpcomingTournament), Chapter = "In-store events")]
[NotInParallel(SpecStore.NotInParallelKey)]
[ClassDataSource<ShopHost>(Shared = SharedType.PerTestSession)]
public class UpcomingTournamentsSpecs(ShopHost shop) : ShopSpec(shop)
{
    private static readonly Guid EmberhowlSundayId = new("b3e1f7a2-9c4d-4e58-a6b0-7d2f1c8e5a94");

    /// <summary>1:00 PM on Sunday 20 December 2026 at the shop.</summary>
    private static readonly DateTimeOffset SundayAfternoon = new(2026, 12, 20, 19, 0, 0, TimeSpan.Zero);

    private static TournamentScheduled EmberhowlSunday() =>
        new(EmberhowlSundayId, Games.Emberhowl, "Emberhowl Sunday", SundayAfternoon, 12, 4, TenDollars, ShopHost.Now);

    /// <summary>The calendar lists these tournaments, each by its name, in this order, and no others.</summary>
    [Then("the calendar lists, in this order, {names}")]
    internal void ThenTheCalendarListsInOrder(UpcomingTournament[]? calendar, params string[] names) =>
        SpecAssert.Check(
            "the tournaments, in order",
            string.Join(", ", (calendar ?? []).Select(tournament => tournament.Name)),
            string.Join(", ", names));

    [Test]
    public async Task Lists_each_tournament_open_for_registration()
    {
        await GivenEvents<Tournament>(FridayThicketId,
            Scheduled(seats: 16, entry: TenDollars), Registered(0), Registered(1));

        var calendar = await WhenReading<UpcomingTournament[]>("/tournaments");

        ThenResponseIs(200);
        ThenMatches(calendar, new[]
        {
            new UpcomingTournament(FridayThicketId, Games.Thicket, "Friday Thicket", StartsAt, TenDollars, 16, 2),
        });
        ThenMatches(calendar?.Single().SeatsLeft, 14);
    }

    [Test]
    public async Task Lists_them_by_start()
    {
        await GivenEvents<Tournament>(EmberhowlSundayId, EmberhowlSunday());
        await GivenEventsOn<Tournament>(FridayThicketId, Scheduled());

        var calendar = await WhenReading<UpcomingTournament[]>("/tournaments");

        ThenTheCalendarListsInOrder(calendar, "Friday Thicket", "Emberhowl Sunday");
    }

    [Test]
    public async Task Leaves_out_a_tournament_once_registration_closes()
    {
        await GivenEvents<Tournament>(FridayThicketId,
            Scheduled(minimum: 2), Registered(0), Registered(1), new RegistrationClosed(FridayThicketId, 2, StartsAt));

        var calendar = await WhenReading<UpcomingTournament[]>("/tournaments");

        ThenMatches(calendar, Array.Empty<UpcomingTournament>());
    }

    [Test]
    public async Task Leaves_out_a_tournament_called_off()
    {
        await GivenEvents<Tournament>(FridayThicketId,
            Scheduled(minimum: 4), Registered(0), new TournamentDidNotFire(FridayThicketId, 1, 10.00m, StartsAt));

        var calendar = await WhenReading<UpcomingTournament[]>("/tournaments");

        ThenMatches(calendar, Array.Empty<UpcomingTournament>());
    }

    [Test]
    public async Task Lists_none_when_none_are_scheduled()
    {
        await GivenNoEventsFor<Tournament>(FridayThicketId);

        var calendar = await WhenReading<UpcomingTournament[]>("/tournaments");

        ThenResponseIs(200);
        ThenMatches(calendar, Array.Empty<UpcomingTournament>());
    }
}
````

## Appendix R — `tests/CritterCards.Specs/TodaysSalesSpecs.cs`

````csharp
using Bobcat;
using Bobcat.TUnit;
using CritterCards.Sealed;
using CritterCards.Singles;
using CritterCards.Tournaments;
using Marten;
using Marten.Events.Daemon.Coordination;
using Microsoft.Extensions.DependencyInjection;
using static CritterCards.Specs.FridayNight;

namespace CritterCards.Specs;

/// <summary>
/// See today's sales runs on the shop's host, in Bobcat's step vocabulary. Each spec arranges sales, counts them, and
/// reads today's sales as a clerk does, from the endpoint GET /sales/today, on the host's clock: 10 AM on
/// 10 December 2026 at the shop. Today's sales are kept by an async projection. The host runs Marten's async daemon,
/// so each spec counts the sales by stopping the host's daemon, then running a daemon of its own until it has caught
/// up, so that only one daemon at a time writes the projection's progress.
/// </summary>
[BobcatFeature("See today's sales"), BobcatScenario]
[BobcatSlice(SliceType = typeof(TodaysSales), Chapter = "Shelf to counter sale")]
[NotInParallel(SpecStore.NotInParallelKey)]
[ClassDataSource<ShopHost>(Shared = SharedType.PerTestSession)]
public class TodaysSalesSpecs(ShopHost shop) : ShopSpec(shop)
{
    /// <summary>The shop's day the host's clock is on.</summary>
    private static readonly DateOnly Today = new(2026, 12, 10);

    /// <summary>8:30 PM on 9 December at the shop: yesterday there, though already 10 December in UTC.</summary>
    private static readonly DateTimeOffset YesterdayEvening = new(2026, 12, 10, 2, 30, 0, TimeSpan.Zero);

    /// <summary>8 AM on 10 December at the shop.</summary>
    private static readonly DateTimeOffset EarlyThisMorning = new(2026, 12, 10, 14, 0, 0, TimeSpan.Zero);

    /// <summary>9:30 AM on 10 December at the shop.</summary>
    private static readonly DateTimeOffset ThisMorning = new(2026, 12, 10, 15, 30, 0, TimeSpan.Zero);

    private static Guid ListingOf(string game, string card, string set) =>
        Listing.IdFor(game, card, set, Finish.NonFoil, Condition.NearMint);

    /// <summary>One copy of a card stocked and sold. A sale needs a listing stocked first, so both are its events.</summary>
    private static object[] Sold(string game, string card, string set, decimal price, DateTimeOffset soldAt)
    {
        var listing = ListingOf(game, card, set);
        return
        [
            new SinglesStocked(listing, game, card, set, Finish.NonFoil, Condition.NearMint, price, 1),
            new SingleSold(listing, game, price, soldAt),
        ];
    }

    /// <summary>One sealed product stocked and sold. A sale needs a sealed listing stocked first, so both are its events.</summary>
    private static object[] SoldSealed(string game, string set, Kind kind, decimal price, DateTimeOffset soldAt)
    {
        var sealedListing = SealedListing.IdFor(game, set, kind);
        return
        [
            new SealedStocked(sealedListing, game, set, kind, price, 1),
            new SealedSold(sealedListing, game, kind, price, soldAt),
        ];
    }

    /// <summary>
    /// The async daemon has counted every sale: the host's daemon stopped, and a daemon of the spec's own run until it
    /// has caught up.
    /// </summary>
    [Given("the sales are counted")]
    internal async Task GivenTheSalesAreCounted()
    {
        await Shop.Host.Services.GetRequiredService<IProjectionCoordinator>().PauseAsync();
        using var daemon = await SpecStore.Store.BuildProjectionDaemonAsync();
        await daemon.CatchUpAsync(CancellationToken.None);
    }

    [Test]
    public async Task Counts_todays_sales_only()
    {
        await GivenEvents<Listing>(ListingOf(Games.Thicket, "Fernback Toad", "Wildwood"),
            Sold(Games.Thicket, "Fernback Toad", "Wildwood", 3.00m, YesterdayEvening));
        await GivenEvents<Listing>(ListingOf(Games.Thicket, "Mossback Badger", "Wildwood"),
            Sold(Games.Thicket, "Mossback Badger", "Wildwood", 2.50m, EarlyThisMorning));
        await GivenEvents<Listing>(ListingOf(Games.Emberhowl, "Cinder Wolf", "Ashfall"),
            Sold(Games.Emberhowl, "Cinder Wolf", "Ashfall", 4.00m, ThisMorning));
        await GivenTheSalesAreCounted();

        var sales = await WhenReading<TodaysSales>("/sales/today");

        ThenResponseIs(200);
        ThenMatches(sales, new TodaysSales(Today, 2, 0, 0, 6.50m));
    }

    [Test]
    public async Task Shows_none_sold_on_a_quiet_day()
    {
        await GivenEvents<Listing>(ListingOf(Games.Thicket, "Fernback Toad", "Wildwood"),
            Sold(Games.Thicket, "Fernback Toad", "Wildwood", 3.00m, YesterdayEvening));
        await GivenTheSalesAreCounted();

        var sales = await WhenReading<TodaysSales>("/sales/today");

        ThenMatches(sales, new TodaysSales(Today, 0, 0, 0, 0m));
    }

    [Test]
    public async Task Counts_sealed_product_too()
    {
        await GivenEvents<Listing>(ListingOf(Games.Thicket, "Mossback Badger", "Wildwood"),
            Sold(Games.Thicket, "Mossback Badger", "Wildwood", 2.50m, EarlyThisMorning));
        await GivenEvents<SealedListing>(SealedListing.IdFor(Games.Thicket, "Wildwood", Kind.BoosterBox),
            SoldSealed(Games.Thicket, "Wildwood", Kind.BoosterBox, 110.00m, ThisMorning));
        await GivenEvents<SealedListing>(SealedListing.IdFor(Games.Emberhowl, "Ashfall", Kind.BoosterPack),
            SoldSealed(Games.Emberhowl, "Ashfall", Kind.BoosterPack, 4.50m, YesterdayEvening));
        await GivenTheSalesAreCounted();

        var sales = await WhenReading<TodaysSales>("/sales/today");

        ThenMatches(sales, new TodaysSales(Today, 1, 1, 0, 112.50m));
    }

    [Test]
    public async Task Counts_entry_fees()
    {
        await GivenEvents<Listing>(ListingOf(Games.Thicket, "Mossback Badger", "Wildwood"),
            Sold(Games.Thicket, "Mossback Badger", "Wildwood", 2.50m, EarlyThisMorning));
        await GivenEventsOn<Tournament>(FridayThicketId, Scheduled(entry: TenDollars), Registered(0, entry: TenDollars));
        await GivenTheSalesAreCounted();

        var sales = await WhenReading<TodaysSales>("/sales/today");

        ThenMatches(sales, new TodaysSales(Today, 1, 0, 1, 12.50m));
    }

    [Test]
    public async Task Takes_off_fees_refunded()
    {
        await GivenEvents<Tournament>(FridayThicketId,
            [Scheduled(minimum: 4, entry: TenDollars), .. RegisteredFirst(3, entry: TenDollars),
                new TournamentDidNotFire(FridayThicketId, 3, 30.00m, ShopHost.Now)]);
        await GivenTheSalesAreCounted();

        var sales = await WhenReading<TodaysSales>("/sales/today");

        ThenMatches(sales, new TodaysSales(Today, 0, 0, 0, 0m));
    }

    [Test]
    public async Task Counts_a_buy_in_once()
    {
        await GivenEvents<SealedListing>(WildwoodPack,
            WildwoodPacksStocked(5), WildwoodPackSold(), WildwoodPackSold(), WildwoodPackSold());
        await GivenEventsOn<Tournament>(WildwoodDraftId, WildwoodDraft(), Registered(0, WildwoodDraftId, ThreePacks));
        await GivenTheSalesAreCounted();

        var sales = await WhenReading<TodaysSales>("/sales/today");

        ThenMatches(sales, new TodaysSales(Today, 0, 3, 0, 15.00m));
    }
}
````

## Report skeleton

The pass writes `docs/handoffs/box-5-pass-1-report.md` in this form. Plan and Projected spend are committed before the work starts; the rest is written after it.

````markdown
# Box 5 · pass 1 — report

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

<What the context held, and anything in it that turned out not to be true. Each skill's finding, and any version NuGet gained since the freeze.>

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
