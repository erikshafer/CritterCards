# Box 4 · pass 4 — chapter 3's trade-ins on the newer idioms, green

*Drafted 2026-12-13 (US Central and UTC) on Erik's PC, after in-store events were declared (pull request 39), with two cards put to Erik while it was drafted. Frozen when it merges to `main` on Erik's yes. Not edited after that; a revised handoff is a new file. Branch: `box-4/pass-4-trade-ins-on-the-newer-idioms`. Base: `main` at the commit that adds this file. What `AGENTS.md` and `docs/rulings.md` say stands; this handoff names only how its pass differs.*

## Task

Bring chapter 3's trade-ins and its store credit view onto the newer idioms, and their specs onto Bobcat's step vocabulary.
- Store credit is folded by one `Evolve` on `StoreCreditProjection`, in place of its `Create` and two `Apply` methods. It names the two events it folds with `IncludeType`, since Marten cannot see them inside `Evolve`.
- Trade in for store credit takes the customer's credit as a `[WriteAggregate]` parameter, fetched for writing, and appends the credit it issues to it, in place of `MartenOps.Append`. That mends a fault measured while this handoff was drafted: a trade-in for credit that raced a sale for credit left the stored balance wrong. Such a trade-in now answers 409 and records nothing.
- The store says in its setup that it keeps an aggregate a handler fetches for writing in the session's identity map, with `UseIdentityMapForAggregates`, Marten 10's default, so the inline projection that keeps store credit reuses it at the save.
- Trade in for cash's handler does not change. Where the aggregate handler workflow fits the trade-ins, and where it does not, is under Context.
- The specs of trade in for cash, trade in for store credit and see store credit are written in Bobcat's step vocabulary, on `ShopSpec`. Each trade-in's HTTP spec is split in two, one that the endpoint answers and one that it refuses with its reason, as the other command slices have them. Store credit's specs read it over `GET /store-credit/{phone}` with `WhenReading`.

When the pass is done:
- The 25 specs of the three slices pass: 10 for trade in for cash, 11 for trade in for store credit and 4 for see store credit.
- The 54 other specs that passed before stay green, 79 passing in all.
- The 95 pending specs of chapter 4 and of slices 4's and 10's changes for tournaments stay pending, each reported skipped, and no other spec is skipped.
- Trade in for cash, Trade in for store credit and See store credit move to Green with the state-page rewrite.

This pass is mechanical. Every file it writes is given below, word for word, and every check below was run on these exact files before the freeze.

**First:** commit `docs/handoffs/box-4-pass-4-report.md` holding only `## Plan` and `## Projected spend` (the seven currencies that the glossary's "Spend" names). Box 4, pass 3 placed seven files and ran three state-page commands the same way, in about 6 minutes of work; project the wall-clock from its report's actual.

**Then check Docker.** This pass runs in a Remote Control session on Erik's PC, in `C:\Code\CritterCards`. Every command in this handoff runs there in Git Bash, at the repo root. The specs need a running Docker engine, because Testcontainers starts PostgreSQL in it; Docker Desktop provides it on Erik's PC. Run:

```sh
docker info --format '{{.ServerVersion}}'
```

It prints a version number. If it prints an error, ask Erik in the thread to start Docker Desktop, and go on once it runs. That is not a stop. Do not install or reconfigure Docker.

**Then place the files.** Each appendix holds one file's full text, between a line of four backticks with a language tag and the next line of four backticks. Run the command below at the repo root, as a shell command at the prompt, once for each appendix, with `X` the appendix letter and `FILE` the file's path. Every appendix replaces a file already there. Run no `dotnet new`, `dotnet add` or `dotnet sln` command, and write no script file.

```sh
awk -v h="## Appendix X " 'index($0,h)==1{f=1;next} f&&/^````/{if(o)exit;o=1;next} f&&o{print}' docs/handoffs/box-4-pass-4.md > FILE
```

| Appendix | File | Change |
|---|---|---|
| A | `src/CritterCards/EventStore.cs` | `UseIdentityMapForAggregates`, said in the store's setup |
| B | `src/CritterCards/Credit/StoreCredit.cs` | `StoreCreditProjection` folds store credit with one `Evolve` |
| C | `src/CritterCards/TradeIns/TradeInForCredit.cs` | The customer's credit as a `[WriteAggregate]` parameter, in place of `MartenOps.Append` |
| D | `tests/CritterCards.Specs/TradeInForCashSpecs.cs` | Ten specs in Bobcat's step vocabulary, on `ShopSpec` |
| E | `tests/CritterCards.Specs/TradeInForCreditSpecs.cs` | Eleven specs in Bobcat's step vocabulary, on `ShopSpec`, one of them the race for the customer's credit |
| F | `tests/CritterCards.Specs/StoreCreditSpecs.cs` | Four specs in Bobcat's step vocabulary, each reading `GET /store-credit/{phone}`, and the two pending specs as they are |

**Then update the state page.** Run these three commands at the repo root. They are the state-page rewrite: each changes one row of the slice stages from Handed off to Green. The state page has no appendix; check 2's hash says whether the commands wrote what the freeze expects.

```sh
DOTNET_NOLOGO=1 DOTNET_CLI_TELEMETRY_OPTOUT=1 dotnet run scripts/state-page.cs -- stage "Trade in for cash" Green
DOTNET_NOLOGO=1 DOTNET_CLI_TELEMETRY_OPTOUT=1 dotnet run scripts/state-page.cs -- stage "Trade in for store credit" Green
DOTNET_NOLOGO=1 DOTNET_CLI_TELEMETRY_OPTOUT=1 dotnet run scripts/state-page.cs -- stage "See store credit" Green
```

Commit the six files and the state page, in one or more commits, staging by path.

**Then run the skills.** Once the files are placed and checks 1 to 8 have come out as below, run each of the five JasperFx AI skills that Constraints names over the files it names there, as a review. Log each run in the report, and report what each finds under Context. A finding changes no file.

**Done when.** Checks that are commands go into the report's Verified, each as the command and its full output, as the charter's Oracle requires. The rest are for the look-over to judge.
- Run every `dotnet` command with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set, so its output holds no first-run banner.
- Where a check names an exit code, show it as `$ echo $?` and its output, run in the same shell straight after the command.
- `BASE` is the hash of the base commit: the commit on `main` that adds this handoff. Use the hash itself, never a local `main`, which may be behind, and name it in the report.
- Where a check gives the lines a command must print, compare them with `diff --strip-trailing-cr`, so Windows line endings are not a difference.
- Checks 1 to 8 are commands, run at the repo root after the files are committed. Checks 9 to 11 are for the look-over.

1. `git diff --name-only BASE...HEAD` prints exactly these 8 paths, and nothing else: `docs/handoffs/box-4-pass-4-report.md`, `docs/state.md`, `src/CritterCards/Credit/StoreCredit.cs`, `src/CritterCards/EventStore.cs`, `src/CritterCards/TradeIns/TradeInForCredit.cs`, `tests/CritterCards.Specs/StoreCreditSpecs.cs`, `tests/CritterCards.Specs/TradeInForCashSpecs.cs`, `tests/CritterCards.Specs/TradeInForCreditSpecs.cs`.
2. The command below prints exactly the hashes below it. `-t` makes Git Bash print two spaces before each path, as Linux does. A mismatch means a file is not its appendix, or the state page is not what the commands write. It is a stop, not a fix by hand.

```sh
sha256sum -t src/CritterCards/EventStore.cs src/CritterCards/Credit/StoreCredit.cs src/CritterCards/TradeIns/TradeInForCredit.cs tests/CritterCards.Specs/TradeInForCashSpecs.cs tests/CritterCards.Specs/TradeInForCreditSpecs.cs tests/CritterCards.Specs/StoreCreditSpecs.cs docs/state.md
```

```text
efdfac427dc00b2a0385a6e0fbcc096d771b000917bb756c09b3c7dc91cd5231  src/CritterCards/EventStore.cs
7d02686398e97ffd498a790b0d7bae438163ae6128af1a6259284c5be5c47c04  src/CritterCards/Credit/StoreCredit.cs
d20c91c8546b6d9d68b086df5bd4f3c84a428ee6a80adda8f291b8b9f6832120  src/CritterCards/TradeIns/TradeInForCredit.cs
6e62f13c333ce0b9fabee2614bb600f319a41f1bfe93adfeb225290e348d9149  tests/CritterCards.Specs/TradeInForCashSpecs.cs
e0e93510a4d38663dfbfd7504dcbcf2f1fcdb35a00bf5a5c438751953e369fd0  tests/CritterCards.Specs/TradeInForCreditSpecs.cs
f69e39cc66846d560859d3d9d9af68e8a02af6e7dc525365d14ec0dc58efcac0  tests/CritterCards.Specs/StoreCreditSpecs.cs
ebdd2a42143d631f32bab44b3df06f2cff2d70250f1ccf80bfee30ae355828ef  docs/state.md
```

3. `git grep -nE 'Assert\.That|SpecStore\.(Given|EventsOf|EventCount)|MartenOps|\b(Create|Apply)\(' -- tests/CritterCards.Specs/TradeInForCashSpecs.cs tests/CritterCards.Specs/TradeInForCreditSpecs.cs tests/CritterCards.Specs/StoreCreditSpecs.cs src/CritterCards/Credit/StoreCredit.cs src/CritterCards/TradeIns/TradeInForCredit.cs` prints nothing and exits 1: the three spec classes use no TUnit assert and no `SpecStore` helper but its key, store credit has no `Create` or `Apply`, and trade in for store credit returns no `MartenOps` side effect.
4. `git diff -U0 BASE...HEAD -- docs/state.md | grep '^[-+]|'` prints exactly these six lines, in this order: the state page changed in the rows of the three slices, and nowhere else.

```text
-| Trade in for cash | `TradeInForCashSpecs` | Handed off |
-| Trade in for store credit | `TradeInForCreditSpecs` | Handed off |
-| See store credit | `StoreCreditSpecs` | Handed off |
+| Trade in for cash | `TradeInForCashSpecs` | Green |
+| Trade in for store credit | `TradeInForCreditSpecs` | Green |
+| See store credit | `StoreCreditSpecs` | Green |
```

5. `dotnet build CritterCards.slnx` exits 0, and its last lines say `0 Warning(s)` and `0 Error(s)`.
6. `dotnet test --solution CritterCards.slnx` exits 0, and its summary says `total: 174`, `failed: 0`, `succeeded: 79` and `skipped: 95`.
7. `dotnet test --solution CritterCards.slnx --output Detailed | grep -E '^(passed|skipped|failed) ' | sed 's/ (.*//' | sort` prints the 174 lines below: 79 pass and 95 are skipped, and none fails. A name shows more than once where specs of different slices share it. Against the list pull request 39 left, three specs are new, `Refuses_over_http_with_its_reason` for each trade-in and `Loses_the_race_for_the_customers_credit_with_a_409`, and no spec is renamed or removed.

```text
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
passed Loses_the_race_for_the_customers_credit_with_a_409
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
skipped Allows_a_free_tournament
skipped Answers_404_for_a_tournament_never_scheduled
skipped Answers_over_http
skipped Answers_over_http
skipped Answers_over_http
skipped Answers_over_http
skipped Answers_over_http
skipped Answers_over_http
skipped Awards_no_credit_for_a_buy_in_tournament
skipped Awards_no_credit_for_a_free_tournament
skipped Breaks_ties_by_opponents_match_win_then_game_win
skipped Calls_off_a_tournament_short_of_its_minimum
skipped Closes_registration_at_the_start
skipped Corrects_a_result_before_the_next_round
skipped Counts_a_buy_in_once
skipped Counts_a_bye_as_a_match_won_2_0
skipped Counts_entry_fees
skipped Counts_prizes
skipped Does_nothing_after_a_tournament_did_not_fire
skipped Does_nothing_the_second_time
skipped Drops_a_player_between_rounds
skipped Gives_the_bye_when_the_count_is_odd
skipped Gives_the_last_seat_to_one_of_two_clerks
skipped Keeps_a_dropped_player_in_the_standings
skipped Leaves_a_dropped_player_out_of_later_rounds
skipped Leaves_out_a_tournament_once_registration_closes
skipped Lists_each_tournament_open_for_registration
skipped Lists_none_when_none_are_scheduled
skipped Lists_them_by_start
skipped Never_gives_one_player_a_second_bye
skipped Never_pairs_two_players_a_second_time
skipped Pairs_later_rounds_by_match_points
skipped Pairs_round_1_at_random
skipped Pays_a_player_who_dropped
skipped Pays_equal_records_equally
skipped Ranks_players_by_match_points
skipped Refunds_nothing_for_a_buy_in
skipped Refuses_a_buy_in_count_under_one
skipped Refuses_a_buy_in_of_a_sealed_listing_never_stocked
skipped Refuses_a_buy_in_of_another_game
skipped Refuses_a_drop_before_round_1_is_paired
skipped Refuses_a_drop_while_a_round_is_paired_but_not_all_reported
skipped Refuses_a_drop_with_no_phone
skipped Refuses_a_game_the_shop_does_not_sell
skipped Refuses_a_minimum_above_the_seats
skipped Refuses_a_minimum_under_two
skipped Refuses_a_player_already_dropped
skipped Refuses_a_player_already_registered_however_their_phone_is_written
skipped Refuses_a_player_not_registered
skipped Refuses_a_registration_with_no_name
skipped Refuses_a_registration_with_no_phone
skipped Refuses_a_round_already_paired
skipped Refuses_a_round_not_paired
skipped Refuses_a_round_past_the_last
skipped Refuses_a_round_while_a_match_of_the_round_before_is_unreported
skipped Refuses_a_round_while_registration_is_still_open
skipped Refuses_a_round_with_fewer_than_two_players
skipped Refuses_a_score_no_best_of_three_match_ends_on
skipped Refuses_a_start_that_has_passed
skipped Refuses_a_table_not_in_the_round
skipped Refuses_a_table_whose_next_round_is_already_paired
skipped Refuses_a_tournament_already_finished
skipped Refuses_a_tournament_already_finished
skipped Refuses_a_tournament_already_finished
skipped Refuses_a_tournament_already_finished
skipped Refuses_a_tournament_id_already_used
skipped Refuses_a_tournament_never_scheduled
skipped Refuses_a_tournament_never_scheduled
skipped Refuses_a_tournament_never_scheduled
skipped Refuses_a_tournament_that_did_not_fire
skipped Refuses_a_tournament_with_no_name
skipped Refuses_an_entry_fee_under_zero
skipped Refuses_fewer_than_two_seats
skipped Refuses_once_registration_has_closed
skipped Refuses_over_http_with_its_reason
skipped Refuses_over_http_with_its_reason
skipped Refuses_over_http_with_its_reason
skipped Refuses_over_http_with_its_reason
skipped Refuses_over_http_with_its_reason
skipped Refuses_over_http_with_its_reason
skipped Refuses_to_finish_with_a_match_unreported
skipped Refuses_to_finish_with_a_round_still_to_pair
skipped Refuses_when_no_seats_are_left
skipped Refuses_when_too_few_of_the_buy_in_are_left
skipped Registers_a_player
skipped Reports_a_draw
skipped Reports_a_win
skipped Rounds_each_prize_down_to_the_cent
skipped Schedules_a_tournament
skipped Schedules_one_with_a_buy_in
skipped Sells_the_buy_in
skipped Shares_the_pool_by_match_points
skipped Shows_this_rounds_tables
skipped Spends_prize_credit_like_any_other
skipped Takes_off_fees_refunded
```

8. `dotnet run scripts/nuget-check.cs` exits 0 and prints the lines below. A line that differs only in a version NuGet gained since the freeze, stable or prerelease, is a finding when the check exits 0 and every floor is met. Name it under Context in the report, not as a numbered deviation. It is not a stop.

```text
Pins against NuGet (newest of every version NuGet holds, listed or not)
  CritterWatch 2.0.0: newest 2.0.1, newest stable 2.0.1; pin is behind
  Wolverine.CritterWatch 2.0.0: newest 2.0.1, newest stable 2.0.1; pin is behind
  WolverineFx 7.0.1: newest 7.1.1, newest stable 7.1.1; pin is behind
  WolverineFx.Bobcat 7.0.1: newest 7.1.1, newest stable 7.1.1; pin is behind
  WolverineFx.Bobcat.Http 7.0.1: newest 7.1.1, newest stable 7.1.1; pin is behind
  WolverineFx.Http.Marten 7.0.1: newest 7.1.1, newest stable 7.1.1; pin is behind
  WolverineFx.RuntimeCompilation 7.0.1: newest 7.1.1, newest stable 7.1.1; pin is behind
  Microsoft.Bcl.Cryptography 11.0.1: newest 11.0.1, newest stable 11.0.1; pin is newest
  Marten 10.0.1: newest 10.1.0, newest stable 10.1.0; pin is behind
  Bobcat 1.3.7: newest 1.3.8, newest stable 1.3.8; pin is behind
  Bobcat.Generators 1.3.7: newest 1.3.8, newest stable 1.3.8; pin is behind
  Bobcat.TUnit 1.3.7: newest 1.3.8, newest stable 1.3.8; pin is behind
  Alba 9.0.0: newest 9.0.0, newest stable 9.0.0; pin is newest
  TUnit 1.92.1: newest 1.92.1, newest stable 1.92.1; pin is newest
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
```

9. The CI workflow ran on the pull request, and its check passed. The report names the run at the last commit pushed before its Summary was written, since a report cannot name the run that its own commit starts. The look-over names the run at the pull request's head.
10. The report is complete. After `## Projected spend` come this handoff's four headings (Task, Role, Context, Constraints), with what was done under each, and the skills log under Constraints. Then comes `## Summary`, with exactly `### Verified`, `### Deviations` and `### Spent against projected`. Verified holds every check that is a command, each as its command and output. Formatting this handoff does not specify (blank lines, commit messages, the pull request's title) is not a deviation.
11. A pull request is open from the branch to `main`. Its body is the report's Summary.

## Role

You are placing code and records for an owner who ruled every choice in them on cards, and whose yes on this handoff's pull request froze this code. Every word is given. Place it, check it, review it with the named skills, and report anything that did not go as written. Do not reword, reorder or improve anything in the appendices, and do not write behaviour beyond them: no other record, handler, endpoint, projection, setting or spec changes. A skill's finding is reported, not acted on. If a line looks wrong, place it as written and say so in a numbered deviation.

## Context

**Why this pass.** It reaches box 4's sixth good state on `docs/state.md`: chapter 3's trade-ins and store credit view on the newer idioms, trade in for cash and trade in for store credit in the aggregate handler workflow wherever it fits, store credit folded by one `Evolve`, and their three spec classes in Bobcat's step vocabulary, green. With it, every spec class in the repo but the pending ones of chapter 4 runs on `ShopSpec`.

**Decided before this pass.** All of these are in `docs/rulings.md` at the commit that adds this handoff.
- The Wolverine move retrospective's ruling on box 4's sixth good state, cut first, written as a box 4, pass 4 after in-store events were declared, and its cut-list row on chapter 3's idioms taken off when this pass is handed off.
- Erik's ruling that handlers use Wolverine's aggregate handler workflow, also called the decider pattern, wherever a slice's shape fits it, and the Critter Stack's own idioms and features in general.
- Box 3, pass 1's and pass 2's rulings on the two trade-in handlers, `TradeIn`'s `Fetch`, `RefusalOf`, `Buy` and `Pays`, the 204 both endpoints answer, and the store credit view, kept by an inline projection and read by phone, with $0.00 for a customer with none.
- Box 4, pass 1's rulings on `ShopSpec` and Bobcat's step vocabulary, and the ruling, proposed in pull request 39, that `ShopSpec` keeps `FailOnAWrongStep` until a Bobcat.TUnit above 1.3.7 ships the fix, and that no spec reads an inline view with `ThenReadModel` until a WolverineFx.Bobcat above 7.0.1 ships its fix.
- The rulings on chapter 4 that change see store credit so that it counts prizes. Its two specs for that, `Counts_prizes` and `Spends_prize_credit_like_any_other`, stay pending, word for word, until chapter 4's build handoff.
- Two cards put to Erik while this handoff was drafted, each named below where it applies: how trade in for store credit writes the customer's credit, and `UseIdentityMapForAggregates`.
- The rulings this handoff proposes, which its freeze rules: the fold, trade in for cash's handler left as it is, the specs, and the stages, as below.

The pull request that adds this handoff also set Trade in for cash, Trade in for store credit and See store credit to Handed off, and took the cut list's row on chapter 3's idioms off. Those three rows read Handed off when this pass starts.

**Where the aggregate handler workflow fits trade-ins.** The workflow loads one stream for each `[WriteAggregate]` parameter, by an id the command gives. A trade-in decides on every listing its stack names, as many as it has lines, so its listings cannot be `[WriteAggregate]` parameters. `marten-aggregate-handler-workflow` says as much, and names `FetchManyForWriting` in a handler that takes the session for that case: that is `TradeIn.Fetch`, run by each handler's `LoadAsync`, and its `Validate` and `Handle` are Wolverine's compound handler around it. Each handler saves once after `Handle`, so the stack and its payment are recorded together or not at all, and each listing's stream is guarded by the version it was fetched at.
- Trade in for cash starts the trade-in's own stream with `MartenOps.StartStream`, the skill's idiom for a new stream. Nothing is decided on it; a trade-in id used before fails the save, as box 3, pass 1 ruled.
- Trade in for store credit issues its credit on the customer's credit stream, whose id the command's phone gives, and that stream does fit a `[WriteAggregate]` parameter. It appended with `MartenOps.Append`, which carries no aggregate state and no version: `marten-operation-side-effects` keeps it for a stream the handler does not own, and Marten's own docs prefer `FetchForWriting` to a hand-rolled append. Measured on Erik's PC while this handoff was drafted: with another clerk's sale for store credit holding the customer's credit stream, a trade-in for credit waited, appended after the sale and answered 204, and its events were right, but the stored `StoreCredit` was the balance from before the sale plus the credit issued, $6.82 where the events give $4.32. The handler now takes the customer's credit as `[WriteAggregate(Required = false, FromMethod = nameof(CustomerIdOf))] IEventStream<StoreCredit>` and appends `StoreCreditIssued` to it. Wolverine fetches it for writing, with no lock, before `LoadAsync`, and the save checks its version. The same race then answers 409, records nothing, and leaves the stored credit right. A customer with no credit yet has a stream with no aggregate, and their first trade-in for credit starts it. An exclusive fetch of the credit was measured too: the trade-in waited and the credit landed right, but against a sale for store credit that held a listing in the stack it deadlocked, since the trade-in holds the credit and its save then takes the listings, the reverse of the order every sale takes them in. PostgreSQL broke the deadlock after about a second, and the trade-in answered 409. How trade in for store credit writes the customer's credit went to Erik on a card with these measurements, after the reading and the experiment he asked for; he picked the fetch without a lock, the option Claude recommended.

So trade in for cash's handler does not change in this pass, and trade in for store credit's changes only in how it takes and writes the customer's credit.

**How store credit is folded.** `StoreCreditProjection` stays a `SingleStreamProjection<StoreCredit, Guid>`, added inline with `Projections.Add`, as the ruling on Marten 10.0.1 and JasperFx/marten#6275 keeps it: `Snapshot<StoreCredit>` still throws for a document keyed by `Identity(...)`. Its `Create` and two `Apply` methods give way to one override of `Evolve(StoreCredit?, Guid, IEvent)`: credit issued adds to the balance, and credit spent takes from it, each from a customer's credit of $0.00 if none is stored. Each case binds its event and reads its fields, never the envelope's. Any other event leaves the credit as it was; `PrizeAwarded`, declared in pull request 39, is folded when chapter 4 is built.

Marten cannot see the events an `Evolve` handles, as it sees those a `Create` or an `Apply` takes, so the projection names them in its constructor with `IncludeType<StoreCreditIssued>()` and `IncludeType<StoreCreditSpent>()`. Each event `Evolve` folds must be named there. Measured while drafting: with `IncludeType<StoreCreditSpent>()` taken out and the other left in, a credit spent saved through a fetch for writing, as every sale for credit saves it, was left out of the stored balance, and the two race specs for the customer's credit failed; with both taken out, every spec passed. When chapter 4 folds `PrizeAwarded`, it is named there too.

**How the identity map is set.** `EventStore.Configure` sets `options.Events.UseIdentityMapForAggregates = true`. Marten 10.0.1 already has it on by default, which a check of `new StoreOptions().Events.UseIdentityMapForAggregates` on that package showed while this handoff was drafted, so the line changes nothing at run time: it says in the store's setup what the shop relies on. A sale for store credit and a trade-in for store credit fetch the customer's `StoreCredit` for writing; the session keeps it, and the inline projection reuses it at the save, in place of loading the stored document again. `Listing` and `SealedListing` are aggregated live by each fetch and stored nowhere, so the setting does not touch them. Marten's docs and `marten-projections-single-stream` warn that it is safe only while no handler changes an aggregate it fetched; every handler only appends events, `StoreCredit` is an immutable record, and `Evolve` returns a new one. Saying it in the store's setup went to Erik on a card while this handoff was drafted; he picked it, the option Claude recommended, over leaving the default unsaid. The pass changes the store setup and a handler the specs share, so the full suite ran 20 more times before the freeze, as the template asks.

**How the specs run.** `TradeInForCashSpecs`, `TradeInForCreditSpecs` and `StoreCreditSpecs` each derive from `ShopSpec`, take `ShopHost` through `[ClassDataSource<ShopHost>(Shared = SharedType.PerTestSession)]`, and carry `[NotInParallel(SpecStore.NotInParallelKey)]`, as the nine spec classes on `ShopSpec` do. `ShopSpec`, `ShopHost`, `SpecStore` and `AnotherClerk` do not change.
- A trade-in's specs arrange with `GivenEvents` and `GivenNoEventsFor`, act once, with `WhenInvoked` on the bus or `WhenPosted` over HTTP, and claim with `ThenEvents`, `ThenNoEvents`, `ThenCommandRefused`, `ThenResponseIs`, `ThenRefusedWith` and, for the count on hand, `ThenAggregate`.
- Trade in for cash's specs claim with `ThenEvents`: every event the act appended, in order, across all the streams it wrote, each listing's `SinglesTradedIn` in the order of the stack's lines, then the trade-in's payment. The payment's stream has no aggregate type to name in `ThenEventsOn`, and each event carries the id of the stream it was appended to.
- Trade in for store credit's specs claim with `ThenEventsInAnyOrder`: the same events, and only those, in any order. Wolverine fetches the customer's credit before `LoadAsync` fetches the listings, so the credit issued is saved ahead of the listings' events on one path and not on the other; measured while drafting, `ThenEvents` failed on the order for the HTTP spec alone. The order across streams says nothing about the trade-in, and each stack in these specs puts one line on each listing.
- "Loses the race for the customer's credit with a 409" is new. Another clerk's sale for store credit, `AnotherClerk`, holds the customer's credit while a trade-in for credit is posted; it claims the 409, no events, and with `ThenAggregate` that the stored credit is the balance after the sale. It fails against the handler as it was, with a 204 and the wrong balance.
- A refusal on the bus is `ThenCommandRefused` with `ThenNoEvents`, as the other command slices claim theirs.
- Each trade-in's HTTP spec, which posted twice, is split, since a spec acts once: "Answers over http" posts a stack and claims the 204 and the events, and "Refuses over http with its reason" posts a refused one and claims the 400, its reason and no events. The second is new, for each trade-in.
- Store credit's four specs arrange the customer's credit with `GivenEvents<StoreCredit>` and read it with `WhenReading` over `GET /store-credit/{phone}`, as a clerk does, and claim it with `ThenMatches`; "Answers over http" also claims the 200. Store credit is an inline view, so no spec reads it with `ThenReadModel`. `StoreCreditEndpoint.Get` is no longer called directly by any spec.
- The two pending specs of slice 10's change for tournaments keep their comments and their `throw`, word for word, under `[BobcatScenario(Lifecycle = Lifecycle.Acceptance)]`, and are reported skipped. `ShopSpec` empties the store before each and fails none after it, since a pending spec's steps gather no wrong.
- Every spec keeps its name, and no spec is removed. Store credit's specs keep the store credit amounts they had; their events are now stamped at the host's clock, `ShopHost.Now`, which no claim reads.

**Not in this pass.**
- No change to `global.json`, `Directory.Packages.props`, either `.csproj`, `CritterCards.slnx`, `Program.cs` or the CI workflow. No pin moves; check 8 names the versions NuGet has gained.
- None of these is touched: `TradeInForCash.cs`, `TradeIn.cs`, `TradeInLine.cs`, `SinglesTradedIn.cs`, `Customer.cs`, `SellForCredit.cs`, `Shop.cs`, everything under `src/CritterCards/Singles/`, `src/CritterCards/Sealed/` and `src/CritterCards/Tournaments/`, `ShopHost.cs`, `ShopSpec.cs`, `SpecStore.cs`, `AnotherClerk.cs`, and every spec class but the three of this pass.
- Catching a trade-in id used twice for store credit stays parked on the cut list, with its trigger.
- No spec of a trade-in that races a sale of the same listing; it loses with the event store's version check, a 409, as it did before. Measured while drafting, it still does so with the handler as this pass leaves it, and no deadlock.
- The ledger on the state page is not touched; the coordinator adds box 4's sessions as Erik counts them.
- No change to `README.md`, `AGENTS.md`, `docs/charter.md`, `docs/constraints.md`, `docs/cut-list.md`, `docs/glossary.md`, `docs/rulings.md`, `docs/tooling-triggers.md` or `docs/handoffs/template.md`. The pull request that adds this handoff wrote this pass's rulings, the glossary's entry for the identity map, and took the cut-list row off.
- The canvas is not touched here. When the three slices go Green, the retrospective's thread brings them in line, with the two new HTTP specs.
- The open items on `docs/state.md` stay open.

**Checked before the freeze**, on 2026-12-13 and 2026-12-14 UTC on Erik's PC, on SDK 11.0.101 with Docker 29.10.1. In a scratch clone of the branch that adds this handoff, these exact files were placed with the command above and the state-page commands run as above. They gave every output above: the build had no warnings, and `dotnet test` reported 174 specs, 79 passing and 95 skipped. The full suite then ran 20 more times in a row, the same each time; no spec failed on a repeat run. Each of these changes, made one at a time to the placed files and then undone, failed the specs named: credit spent adding to the balance, `Shows_a_customers_balance`, both races for the customer's credit and `Refuses_sealed_product_over_http_with_its_reason`; rounding each card to the nearest cent, both `Rounds_each_card_down_to_the_cent`; no check of the phone, `Refuses_a_trade_in_with_no_customers_phone` and trade in for store credit's `Refuses_over_http_with_its_reason`; and trade in for store credit's handler as it was, with `MartenOps.Append`, `Loses_the_race_for_the_customers_credit_with_a_409` alone. The code Wolverine generates for `POST /trade-ins/credit` was read with `codegen-preview`: it fetches the customer's credit for writing, then runs `LoadAsync`, `Validate` and `Handle`, then saves once.

**Skills run while drafting.** The JasperFx AI skills on Erik's PC, run by the thread that wrote this handoff. None was copied or committed.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 2026-12-13 15:59:15 | `marten-aggregate-handler-workflow` | The two trade-in handlers and `TradeIn.cs` | Nothing | `[WriteAggregate]` binds one stream for each parameter; a variable set of streams is `FetchManyForWriting` in a handler that takes the session; `MartenOps.StartStream` starts a new aggregate; `MartenOps.Append` is no substitute for the workflow |
| 2026-12-13 16:00:45 | `critterstack-sdd-bobcat-authoring` | The three spec classes as drafted | Nothing | `ThenEvents` is exact and ordered across streams; `ThenEventsOn` needs an aggregate type; an Acceptance spec is reported skipped; step helpers must be `public` or `internal` |
| 2026-12-13 16:01:38 | `marten-projections-single-stream` | `StoreCredit.cs` and `EventStore.cs` | Nothing | The `Evolve` override's signature; `IncludeType` for the events an `Evolve` hides; bind each case's event, never the envelope; mutate no aggregate the identity map keeps |
| 2026-12-13 16:04:20 | `critterstack-troubleshooting-concurrency` | How trade in for store credit could write the credit | Nothing | Which store exceptions a race raises; Marten's write pipeline retries a deadlock, `40P01`; WolverineFx 7.0.1's HTTP chains answer the version check's family with a 409 |
| 2026-12-13 17:14:04 | `marten-operation-side-effects` | `TradeInForCredit.cs` | Nothing | `MartenOps.Append` "is not the aggregate handler workflow": it is for a stream the handler does not own, with no aggregate state and no concurrency protection |
| 2026-12-13 17:15:17 | `marten-advanced-cross-stream-operations` | The trade-ins' streams | Nothing | Several `[WriteAggregate]` parameters are fetched without a lock and saved once; a dynamic set of streams is a case for DCB, not for them |
| 2026-12-13 17:16:18 | `marten-advanced-dynamic-consistency-boundary` | Trade in for store credit | Nothing | DCB fits a rule that spans streams; issuing credit depends on no balance, so it would add tag types and a table for nothing |

**From earlier reports**, still true where they apply on Erik's PC. None of these is a deviation, and none is to be worked around:
- A GitHub tool may append a footer to a pull request body it writes, and the platform may put an attribution header on top of it. The look-over thread keeps any header and footer out of the squash commit, and the squash merge carries Erik's name.
- The session may name its own working branch, `claude/project-thread-…`; the pass uses the branch this handoff names.
- CI runs only on a pull request, so the pass may open its pull request with a placeholder body and then set the body to the report's Summary.
- Any version NuGet gained since the freeze is a finding, not a deviation, when the NuGet check exits 0 and every floor is met.
- A `dotnet` command may log that it could not reach Microsoft's telemetry hosts. The environment variables above turn that off; if it shows anyway, it is not a deviation.
- Typing the placement command once inside a shell function, with `X` and `FILE` as its two arguments, is fine.
- Running `sha256sum -c` against the hashes above before check 2 is fine.
- To show an exit code, capture it straight after the command, before anything else prints.
- Requesting Erik's review on the pull request may not take, since he is its author on GitHub; assigning him is enough.
- A skill review may read the code Wolverine generates, with `dotnet run --no-build --project src/CritterCards -- wolverine-diagnostics codegen-preview`, and `ConnectionStrings__Marten` set in the shell to a placeholder for a server that does not exist, writing the previews outside the repo. It changes no file.
- The report's "The record" counts every commit on the branch, its own last one included, from `git log --oneline BASE..HEAD` once that commit is made.

## Constraints

- Touch nothing this handoff does not name.
  - No behaviour beyond the appendices: neither trade in for cash's handler, nor `TradeIn.cs`, `TradeInLine.cs`, `SinglesTradedIn.cs`, `Customer.cs` or `SellForCredit.cs`, changes.
  - No change to any spec, the specs' host, `ShopSpec`, `SpecStore` or `AnotherClerk` beyond Appendices D, E and F.
  - No package reference or pin, no change to the CI workflow, no skill file and no `.claude/` folder.
  - No change to `README.md`, `AGENTS.md`, `docs/charter.md`, `docs/constraints.md`, `docs/cut-list.md`, `docs/glossary.md`, `docs/rulings.md`, `docs/tooling-triggers.md` or `docs/handoffs/template.md`.
  - The three state-page commands are run once each, as above, and the state page is changed in no other way.
- Use the JasperFx AI skills this handoff names, only to review the frozen code once it is placed and checks 1 to 8 have come out as above:
  - `marten-projections-single-stream`, over `StoreCredit.cs` and `EventStore.cs`;
  - `marten-aggregate-handler-workflow`, over `TradeInForCash.cs`, `TradeInForCredit.cs`, `TradeIn.cs` and `SellForCredit.cs`;
  - `critterstack-troubleshooting-concurrency`, over `TradeInForCredit.cs`, `SellForCredit.cs` and `EventStore.cs`;
  - `wolverine-http-marten-integration`, over `StoreCredit.cs`, `TradeInForCash.cs` and `TradeInForCredit.cs`;
  - `critterstack-sdd-bobcat-authoring`, over `TradeInForCashSpecs.cs`, `TradeInForCreditSpecs.cs` and `StoreCreditSpecs.cs`.

  Log each run in the report's skills log, under Constraints. A skill's finding is reported under Context; it changes no file. Never copy, upload or commit the skills.
- Do not edit this file. Do not merge. Commit messages and the pull request body carry no AI attribution.
- Every departure from this handoff, and every choice it left open, is one numbered deviation in the report.
- **Stop clause.** Stop if:
  - a check cannot run at all (no SDK, or Docker still not running once Erik has been asked);
  - a hash does not match after placing a file with the command above, or after running the state-page commands;
  - a TUnit assert or a `SpecStore` helper is still used by the three spec classes, or store credit still has a `Create` or an `Apply`, as check 3 says;
  - the build or the specs do not come out as checks 5 to 7 say.

  To stop, finish the report's Summary with what you found, push the branch and open the pull request, so the stop arrives as a report. A failing CI check is reported, not fixed. A NuGet check that differs from check 8 is a finding, not a stop.
- If Docker Desktop is not running on Erik's PC, ask him in the thread to start it, and go on once it runs. That is not a stop.

---

## Appendix A — `src/CritterCards/EventStore.cs`

````csharp
using CritterCards.Credit;
using CritterCards.Sealed;
using CritterCards.Singles;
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
    }

    public static DocumentStore For(string connectionString) =>
        DocumentStore.For(options => Configure(options, connectionString));
}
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
/// Slice 10: one customer's store credit balance, built from StoreCreditIssued and StoreCreditSpent: credit issued
/// less credit spent. A clerk looks it up by the customer's phone.
/// </summary>
public sealed record StoreCredit(
    Guid CustomerId,
    decimal Balance);

/// <summary>
/// Keeps each customer's StoreCredit, updated inline, in the same save as the event that changes it. A sale for store
/// credit and a trade-in for store credit each fetch it for writing, so a sale checks the balance a clerk sees, and
/// each save checks the credit stream's version.
/// </summary>
public sealed class StoreCreditProjection : SingleStreamProjection<StoreCredit, Guid>
{
    /// <summary>
    /// The events it folds, named for Marten, which cannot see them inside Evolve. A customer's credit stream holds
    /// no others yet: a prize is folded when tournaments are built.
    /// </summary>
    public StoreCreditProjection()
    {
        IncludeType<StoreCreditIssued>();
        IncludeType<StoreCreditSpent>();
    }

    /// <summary>
    /// The customer's credit after one more of their events, starting from none: credit issued adds to the balance,
    /// and credit spent takes from it.
    /// </summary>
    public override StoreCredit? Evolve(StoreCredit? snapshot, Guid id, IEvent e)
    {
        var credit = snapshot ?? new StoreCredit(id, 0m);
        return e.Data switch
        {
            StoreCreditIssued issued => credit with { Balance = credit.Balance + issued.Credit },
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
/// aggregate handler workflow. Wolverine fetches the customer's store credit for writing, by the id their phone gives,
/// then runs Load, which fetches the stack's listings, then Validate, then Handle, and saves once after Handle, so the
/// stack and the credit issued for it are recorded together or not at all. Neither fetch takes a lock: a trade-in
/// that another clerk's sale or trade-in beats to the customer's credit or to a listing fails at the save, a 409 over
/// HTTP, and records nothing.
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

## Appendix D — `tests/CritterCards.Specs/TradeInForCashSpecs.cs`

````csharp
using Bobcat;
using Bobcat.TUnit;
using CritterCards.Singles;
using CritterCards.TradeIns;

namespace CritterCards.Specs;

/// <summary>
/// Trade in for cash runs on the shop's host, in Bobcat's step vocabulary. Each spec sends its command through
/// Wolverine, as a message, and the last two post it to the HTTP endpoint. Over the bus a refused trade-in records
/// nothing; over HTTP it is a 400 with its reason.
/// </summary>
[BobcatFeature("Trade in for cash"), BobcatScenario]
[BobcatSlice(SliceType = typeof(TradeInForCash), Chapter = "Trade-ins")]
[NotInParallel(SpecStore.NotInParallelKey)]
[ClassDataSource<ShopHost>(Shared = SharedType.PerTestSession)]
public class TradeInForCashSpecs(ShopHost shop) : ShopSpec(shop)
{
    private static readonly Guid MossbackBadger = Listing.IdFor(
        Games.Thicket, "Mossback Badger", "Wildwood", Finish.NonFoil, Condition.NearMint);

    private static readonly Guid CinderWolf = Listing.IdFor(
        Games.Emberhowl, "Cinder Wolf", "Ashfall", Finish.Foil, Condition.LightlyPlayed);

    private static readonly Guid TheTradeIn = new("5b0e7c1a-9d2f-4c6b-8e3a-1f4d7a2c9b60");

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

    private static TradeInPaidInCash Paid(int cards, decimal cash) => new(TheTradeIn, cards, cash, ShopHost.Now);

    private static TradeInForCash TradeIn(params TradeInLine[] lines) => new(TheTradeIn, lines);

    [Test]
    public async Task Buys_a_stack_for_cash()
    {
        await GivenNoEventsFor<Listing>(MossbackBadger);
        await GivenNoEventsFor<Listing>(CinderWolf);

        await WhenInvoked(TradeIn(MossbackBadgerLine(2.50m, 2), CinderWolfLine(4.00m, 1)));

        ThenEvents(MossbackBadgerTradedIn(2.50m, 2), CinderWolfTradedIn(4.00m, 1), Paid(3, 4.50m));
    }

    [Test]
    public async Task Adds_to_a_listing()
    {
        await GivenEvents<Listing>(MossbackBadger, MossbackBadgerStocked(2.50m, 3));

        await WhenInvoked(TradeIn(MossbackBadgerLine(2.50m, 2)));

        ThenEvents(MossbackBadgerTradedIn(2.50m, 2), Paid(2, 2.50m));
        await ThenAggregate<Listing>(MossbackBadger, Specify<Listing>().With(listing => listing.OnHand, 5));
    }

    [Test]
    public async Task Rounds_each_card_down_to_the_cent()
    {
        await GivenNoEventsFor<Listing>(MossbackBadger);

        await WhenInvoked(TradeIn(MossbackBadgerLine(2.99m, 1)));

        ThenEvents(MossbackBadgerTradedIn(2.99m, 1), Paid(1, 1.49m));
    }

    [Test]
    public async Task Refuses_an_empty_stack()
    {
        await WhenInvoked(TradeIn());

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_price_of_zero_or_less()
    {
        await GivenNoEventsFor<Listing>(MossbackBadger);
        await GivenNoEventsFor<Listing>(CinderWolf);

        await WhenInvoked(TradeIn(MossbackBadgerLine(2.50m, 2), CinderWolfLine(0.00m, 1)));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_count_under_one()
    {
        await GivenNoEventsFor<Listing>(MossbackBadger);
        await GivenNoEventsFor<Listing>(CinderWolf);

        await WhenInvoked(TradeIn(MossbackBadgerLine(2.50m, 2), CinderWolfLine(4.00m, 0)));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_game_the_shop_does_not_sell()
    {
        await GivenNoEventsFor<Listing>(MossbackBadger);

        await WhenInvoked(TradeIn(MossbackBadgerLine(2.50m, 2), DriftmoorLine()));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_price_that_is_not_its_listings()
    {
        await GivenEvents<Listing>(MossbackBadger, MossbackBadgerStocked(2.50m, 3));
        await GivenNoEventsFor<Listing>(CinderWolf);

        await WhenInvoked(TradeIn(MossbackBadgerLine(3.00m, 2), CinderWolfLine(4.00m, 1)));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Answers_over_http()
    {
        await GivenNoEventsFor<Listing>(MossbackBadger);

        await WhenPosted(TradeIn(MossbackBadgerLine(2.50m, 2)), "/trade-ins/cash");

        ThenResponseIs(204);
        ThenEvents(MossbackBadgerTradedIn(2.50m, 2), Paid(2, 2.50m));
    }

    [Test]
    public async Task Refuses_over_http_with_its_reason()
    {
        await WhenPosted(TradeIn(), "/trade-ins/cash");

        ThenResponseIs(400);
        ThenRefusedWith("A trade-in must have at least one line.");
        ThenNoEvents();
    }
}
````

## Appendix E — `tests/CritterCards.Specs/TradeInForCreditSpecs.cs`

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
/// 409 over HTTP and records nothing. A trade-in writes to its listings and to the customer's credit, and the order of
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

## Appendix F — `tests/CritterCards.Specs/StoreCreditSpecs.cs`

````csharp
using Bobcat;
using Bobcat.TUnit;
using CritterCards.Credit;

namespace CritterCards.Specs;

/// <summary>
/// See store credit runs on the shop's host, in Bobcat's step vocabulary. Each spec arranges a customer's credit events
/// and reads their store credit as a clerk does, by phone, from the endpoint GET /store-credit/{phone}. Store credit is
/// kept by an inline projection, so it is up to date as soon as the events are saved.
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

    /// <summary>Slice 10's change for tournaments, pending until it is built: store credit counts prizes.</summary>
    [Test, BobcatScenario(Lifecycle = Lifecycle.Acceptance)]
    public void Counts_prizes()
    {
        // Given StoreCreditIssued to the customer with phone 555-0142: $5.20
        // And PrizeAwarded to that customer: $10.00
        // Then store credit for 555-0142 shows $15.20
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    /// <summary>Slice 10's change for tournaments, pending until it is built: prize credit is spent like any other.</summary>
    [Test, BobcatScenario(Lifecycle = Lifecycle.Acceptance)]
    public void Spends_prize_credit_like_any_other()
    {
        // Given PrizeAwarded to the customer with phone 555-0142: $10.00
        // And StoreCreditSpent by that customer: $2.50
        // Then store credit for 555-0142 shows $7.50
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }
}
````

---

## Report skeleton

The pass writes `docs/handoffs/box-4-pass-4-report.md` in this form. Plan and Projected spend are committed before the work starts; the rest is written after it.

````markdown
# Box 4 · pass 4 — report

## Plan

1. <Each step, in order.>

## Projected spend

- **Wall-clock:** <estimate, taken from box 4, pass 3's actual>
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
