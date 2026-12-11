# Box 3 · pass 2 — store credit on Wolverine, green

*Drafted 2026-12-10 on Erik's PC, after trade in for cash went green (pull request 25), its retrospective, and Erik's cards on the credit handoff. Frozen when it merges to `main` on Erik's yes. Not edited after that; a revised handoff is a new file. Branch: `box-3/pass-2-store-credit`. Base: `main` at the commit that adds this file. What `AGENTS.md` and `docs/rulings.md` say stands; this handoff names only how its pass differs.*

## Task

Build chapter 3's last three slices on Wolverine: trade in for store credit, see store credit, and sell for store credit.
- Trade in for store credit is one hybrid handler, a Wolverine message handler that is also the endpoint `POST /trade-ins/credit`. It buys the stack as a trade-in for cash does, and issues the customer store credit on their credit stream.
- See store credit is a view kept by an inline projection, one document per customer, read by phone, and by the endpoint `GET /store-credit/{phone}`.
- Sell for store credit is two hybrid handlers, `POST /sales/single-for-credit` and `POST /sales/sealed-for-credit`. Each records the same sale as a counter sale, plus the credit spent, in one save.
- A customer's id comes from the digits of their phone only.
- The specs' host runs no async daemon, so it no longer races the daemon that today's sales' specs run.

When the pass is done:
- The twenty-two specs of the three slices pass: the eleven that were pending, rewritten as rulings 116 to 118 ask, and eleven more.
- The forty specs that passed before stay green.
- No spec is skipped.
- Trade in for store credit, See store credit and Sell for store credit move to Green with the state-page rewrite.

This pass is mechanical. Every file it writes is given below, word for word, and every check below was run on these exact files before the freeze.

**First:** commit `docs/handoffs/box-3-pass-2-report.md` holding only `## Plan` and `## Projected spend` (the seven currencies that the glossary's "Spend" names). Box 3, pass 1 built a slice the same way; project from its report.

**Then check Docker.** This pass runs in a Remote Control session on Erik's PC, in `C:\Code\CritterCards`. Every command in this handoff runs there in Git Bash, at the repo root. The specs need a running Docker engine, because Testcontainers starts PostgreSQL in it; Docker Desktop provides it on Erik's PC. Run:

```sh
docker info --format '{{.ServerVersion}}'
```

It prints a version number. If it prints an error, Docker cannot run, which is the stop clause's "no Docker". Do not start, install or reconfigure Docker; the stop reaches Erik as a report.

**Then place the files.** Each appendix holds one file's full text, between a line of four backticks with a language tag and the next line of four backticks. Run the command below at the repo root, as a shell command at the prompt, once for each appendix, with `X` the appendix letter and `FILE` the file's path. Every appendix replaces a file already there. Run no `dotnet new`, `dotnet add` or `dotnet sln` command, and write no script file.

```sh
awk -v h="## Appendix X " 'index($0,h)==1{f=1;next} f&&/^````/{if(o)exit;o=1;next} f&&o{print}' docs/handoffs/box-3-pass-2.md > FILE
```

| Appendix | File | Change |
|---|---|---|
| A | `src/CritterCards/EventStore.cs` | Keeps each customer's store credit with an inline projection, keyed by customer id |
| B | `src/CritterCards/Credit/Customer.cs` | `Customer.IdFor` takes the digits of a phone only; `Customer.DigitsOf` gives them |
| C | `src/CritterCards/Credit/StoreCredit.cs` | Gains `StoreCreditProjection`, and `StoreCreditEndpoint`, the view as a clerk reads it and `GET /store-credit/{phone}` |
| D | `src/CritterCards/Credit/SellForCredit.cs` | Gains `CreditSale` and the hybrid handlers `SellSingleForCreditHandler` and `SellSealedForCreditHandler` |
| E | `src/CritterCards/TradeIns/TradeInForCredit.cs` | Gains its hybrid handler, `TradeInForCreditHandler` |
| F | `tests/CritterCards.Specs/TradeInForCreditSpecs.cs` | The nine specs written, sent through Wolverine, plus one HTTP spec; now regression specs |
| G | `tests/CritterCards.Specs/StoreCreditSpecs.cs` | The four specs written, one of them HTTP; now regression specs |
| H | `tests/CritterCards.Specs/SellForCreditSpecs.cs` | The nine specs written, sent through Wolverine, two of them HTTP; now regression specs |
| I | `tests/CritterCards.Specs/ShopHost.cs` | Runs Wolverine as a mediator only, so the specs' host starts no async daemon |

**Then update the state page.** Run these three commands at the repo root. They are the state-page rewrite: each changes one row of the slice stages from Handed off to Green. The state page has no appendix; check 2's hash says whether the commands wrote what the freeze expects.

```sh
DOTNET_NOLOGO=1 DOTNET_CLI_TELEMETRY_OPTOUT=1 dotnet run scripts/state-page.cs -- stage "Trade in for store credit" Green
DOTNET_NOLOGO=1 DOTNET_CLI_TELEMETRY_OPTOUT=1 dotnet run scripts/state-page.cs -- stage "See store credit" Green
DOTNET_NOLOGO=1 DOTNET_CLI_TELEMETRY_OPTOUT=1 dotnet run scripts/state-page.cs -- stage "Sell for store credit" Green
```

Commit the ten files, in one or more commits, staging by path.

**Then run the skills.** Once the files are placed and checks 1 to 7 have come out as below, run each of the five JasperFx AI skills that Constraints names over the files it names there, as a review. Log each run in the report, and report what each finds under Context. A finding changes no file.

**Done when.** Checks that are commands go into the report's Verified, each as the command and its full output, as the charter's Oracle requires. The rest are for the look-over to judge.
- Run every `dotnet` command with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set, so its output holds no first-run banner.
- Where a check names an exit code, show it as `$ echo $?` and its output, run in the same shell straight after the command.
- `BASE` is the hash of the base commit: the commit on `main` that adds this handoff. Use the hash itself, never a local `main`, which may be behind, and name it in the report.
- Where a check gives the lines a command must print, compare them with `diff --strip-trailing-cr`, so Windows line endings are not a difference.
- Checks 1 to 7 are commands, run at the repo root after the files are committed. Checks 8 to 10 are for the look-over.

1. `git diff --name-only BASE...HEAD` prints exactly these 11 paths, and nothing else: `docs/handoffs/box-3-pass-2-report.md`, `docs/state.md`, `src/CritterCards/Credit/Customer.cs`, `src/CritterCards/Credit/SellForCredit.cs`, `src/CritterCards/Credit/StoreCredit.cs`, `src/CritterCards/EventStore.cs`, `src/CritterCards/TradeIns/TradeInForCredit.cs`, `tests/CritterCards.Specs/SellForCreditSpecs.cs`, `tests/CritterCards.Specs/ShopHost.cs`, `tests/CritterCards.Specs/StoreCreditSpecs.cs`, `tests/CritterCards.Specs/TradeInForCreditSpecs.cs`.
2. The command below prints exactly the hashes below it. `-t` makes Git Bash print two spaces before each path, as Linux does. A mismatch means a file is not its appendix, or the state page is not what the commands write. It is a stop, not a fix by hand.

```sh
sha256sum -t src/CritterCards/EventStore.cs src/CritterCards/Credit/Customer.cs src/CritterCards/Credit/StoreCredit.cs src/CritterCards/Credit/SellForCredit.cs src/CritterCards/TradeIns/TradeInForCredit.cs tests/CritterCards.Specs/TradeInForCreditSpecs.cs tests/CritterCards.Specs/StoreCreditSpecs.cs tests/CritterCards.Specs/SellForCreditSpecs.cs tests/CritterCards.Specs/ShopHost.cs docs/state.md
```

```text
99537d7dd4aca438ee2d168a5713ceb72ed6472def6ad357a4aff2ac639c25a5  src/CritterCards/EventStore.cs
1c1955df19f9331bb7cabbe8d58f1fdbbcd8fb6cd8aeb23809b9e5748c350dcb  src/CritterCards/Credit/Customer.cs
dc4abbda3c17167763ef22e4e3149257c82a0735d28f4b34f905c69029af1846  src/CritterCards/Credit/StoreCredit.cs
0cf3eea2cd742a09e003b30a7f7a3668351b46baba1f244db513a7a2fd50547b  src/CritterCards/Credit/SellForCredit.cs
7f95ec431918fd798b33f9f69680d45d204982f49bb8fa7a8a52b1ca856b6dc0  src/CritterCards/TradeIns/TradeInForCredit.cs
b6b45bd7128d3a5b6dc7a063db0e8963913787f429eba5d6f4ff90fe334cc6ff  tests/CritterCards.Specs/TradeInForCreditSpecs.cs
83512942135c7b924b1cebad07e35e5b3c0bf91fe50e728b341ae00ee22bcc7b  tests/CritterCards.Specs/StoreCreditSpecs.cs
21d6ac52cb8c4056d768665b8bc54b6b98d8bf44c411eca2127714d8bfbc30cd  tests/CritterCards.Specs/SellForCreditSpecs.cs
adb56d9b9bf3d76ff83c46e1e8931ac894455fb01f6faa08cff227a7ee197984  tests/CritterCards.Specs/ShopHost.cs
3175ef25dcad5cff292b0f84a9e29f33699a1d71c61e4284ae0c54c775de3592  docs/state.md
```

3. `git diff -U0 BASE...HEAD -- docs/state.md | grep '^[-+]|'` prints exactly these six lines, in this order: the state page changed in the rows of the three credit slices, and nowhere else. The three rows are next to each other on the page, so `git diff` prints their old lines, then their new ones.

```text
-| Trade in for store credit | `TradeInForCreditSpecs` | Handed off |
-| See store credit | `StoreCreditSpecs` | Handed off |
-| Sell for store credit | `SellForCreditSpecs` | Handed off |
+| Trade in for store credit | `TradeInForCreditSpecs` | Green |
+| See store credit | `StoreCreditSpecs` | Green |
+| Sell for store credit | `SellForCreditSpecs` | Green |
```

4. `dotnet build CritterCards.slnx` exits 0, and its last lines say `0 Warning(s)` and `0 Error(s)`.
5. `dotnet test --solution CritterCards.slnx` exits 0, and its summary says `total: 62`, `failed: 0`, `succeeded: 62` and `skipped: 0`.
6. `dotnet test --solution CritterCards.slnx --output Detailed | grep -E '^(passed|skipped|failed) ' | sed 's/ (.*//' | sort` prints the 62 lines below. All pass. A name shows more than once where specs of different slices share it.

```text
passed Adds_to_a_listing
passed Adds_to_a_listing
passed Adds_to_a_sealed_listing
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
passed Refuses_a_trade_in_with_no_customers_phone
passed Refuses_an_empty_stack
passed Refuses_an_empty_stack
passed Refuses_sealed_product_when_none_are_left
passed Refuses_sealed_product_when_the_credit_is_short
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

7. `dotnet run scripts/nuget-check.cs` exits 0 and prints the lines below. A line that differs only in a version NuGet gained since the freeze, stable or prerelease, is a finding when the check exits 0 and every floor is met. Name it under Context in the report, not as a numbered deviation. It is not a stop.

```text
Pins against NuGet (newest of every version NuGet holds, listed or not)
  CritterWatch 2.0.0-alpha.1: newest 2.0.0-alpha.1, newest stable 1.5.3; pin is newest
  Wolverine.CritterWatch 2.0.0-alpha.1: newest 2.0.0-alpha.1, newest stable 1.5.3; pin is newest
  WolverineFx 7.0.0-rc.10: newest 7.0.0-rc.10, newest stable 6.68.2; pin is newest
  WolverineFx.Bobcat 7.0.0-rc.10: newest 7.0.0-rc.10, newest stable 6.68.2; pin is newest
  WolverineFx.Http.Marten 7.0.0-rc.10: newest 7.0.0-rc.10, newest stable 6.68.2; pin is newest
  WolverineFx.RuntimeCompilation 7.0.0-rc.10: newest 7.0.0-rc.10, newest stable 6.68.2; pin is newest
  Microsoft.Bcl.Cryptography 11.0.1: newest 11.0.1, newest stable 11.0.1; pin is newest
  Marten 10.0.0: newest 10.0.0, newest stable 10.0.0; pin is newest
  Bobcat 1.3.5: newest 1.3.5, newest stable 1.3.5; pin is newest
  Bobcat.Generators 1.3.5: newest 1.3.5, newest stable 1.3.5; pin is newest
  Bobcat.TUnit 1.3.5: newest 1.3.5, newest stable 1.3.5; pin is newest
  Alba 9.0.0: newest 9.0.0, newest stable 9.0.0; pin is newest
  TUnit 1.91.0: newest 1.91.0, newest stable 1.91.0; pin is newest
  Testcontainers.PostgreSql 4.17.0: newest 4.17.0, newest stable 4.17.0; pin is newest

Floors the pinned packages declare on each other
  CritterWatch 2.0.0-alpha.1 needs Marten >= 10.0.0-rc.3: pinned 10.0.0, met
  CritterWatch 2.0.0-alpha.1 needs Wolverine.CritterWatch >= 2.0.0-alpha.1: pinned 2.0.0-alpha.1, met
  CritterWatch 2.0.0-alpha.1 needs WolverineFx >= 7.0.0-rc.1: pinned 7.0.0-rc.10, met
  CritterWatch 2.0.0-alpha.1 needs WolverineFx.Http.Marten >= 7.0.0-rc.1: pinned 7.0.0-rc.10, met
  Wolverine.CritterWatch 2.0.0-alpha.1 needs WolverineFx >= 7.0.0-rc.1: pinned 7.0.0-rc.10, met
  WolverineFx.Bobcat 7.0.0-rc.10 needs Bobcat >= 1.3.5: pinned 1.3.5, met
  WolverineFx.Bobcat 7.0.0-rc.10 needs WolverineFx >= 7.0.0-rc.10: pinned 7.0.0-rc.10, met
  WolverineFx.RuntimeCompilation 7.0.0-rc.10 needs WolverineFx >= 7.0.0-rc.10: pinned 7.0.0-rc.10, met
  Bobcat.TUnit 1.3.5 needs Bobcat >= 1.3.5: pinned 1.3.5, met

Every floor is met.
```

8. The CI workflow ran on the pull request, and its check passed. The report names the run at the last commit pushed before its Summary was written, since a report cannot name the run that its own commit starts. The look-over names the run at the pull request's head.
9. The report is complete. After `## Projected spend` come this handoff's four headings (Task, Role, Context, Constraints), with what was done under each, and the skills log under Constraints. Then comes `## Summary`, with exactly `### Verified`, `### Deviations` and `### Spent against projected`. Verified holds every check that is a command, each as its command and output. Formatting this handoff does not specify (blank lines, commit messages, the pull request's title) is not a deviation.
10. A pull request is open from the branch to `main`. Its body is the report's Summary.

## Role

You are placing code and records for an owner who ruled every choice in them on cards, and whose yes on this handoff's pull request froze this code. Every word is given. Place it, check it, review it with the named skills, and report anything that did not go as written. Do not reword, reorder or improve anything in the appendices, and do not write behaviour beyond them: no other record, handler, endpoint, projection, setting or spec changes. A skill's finding is reported, not acted on. If a line looks wrong, place it as written and say so in a numbered deviation.

## Context

**Why this pass.** It reaches box 3's fifth good state on `docs/state.md`: a trade-in for store credit built, with its specs green, and store credit spent as the modelling session ruled. With it every slice is Green, which is CritterCards' exit.

**Decided before this pass.** All of these are in `docs/rulings.md` at the commit that adds this handoff.
- The trade-ins modelling rulings:
  - a trade-in is a stack bought together or refused together, whose copies go onto their listings;
  - the shop pays 65% of a line's price in store credit for each card, rounded down to the cent, written once in `src/CritterCards/Shop.cs`;
  - store credit is spent at the counter on one single or one sealed product, recorded as the same SingleSold or SealedSold as a counter sale, plus StoreCreditSpent, and a sale the credit does not cover is refused;
  - a customer's credit is kept under a customer id derived from their phone; it has no cash value and does not expire;
  - one sale cannot be paid partly in credit and partly in cash.
- Box 3, pass 1's rulings on the credit handoff:
  - `Customer.IdFor` derives a customer's id from the digits of their phone only;
  - the refusals in `TradeInForCreditSpecs` are split one spec per reason;
  - a sale of sealed product for credit is refused when the credit is short, and may be when none are left.
- Box 3, pass 1's rulings on Wolverine: the host, hybrid handlers, specs on one Alba host with one HTTP spec per endpoint, and `TradeIn`'s `Fetch`, `RefusalOf`, `Buy` and `Pays` for both trade-in slices.
- The trade in for cash retrospective's rulings: the skills used and logged, only the look-over thread merging, HTTP specs on the canvas as specs, ledger row 3·3, and the template's two check fixes.
- Erik's cards on the credit handoff:
  - both trade-in endpoints answer 204, since no route reads a trade-in back;
  - CritterStackDefaults and the durability settings are parked with the Release build;
  - chapter 3's three credit slices are built on Wolverine, each command as a hybrid handler with its endpoint, and the balance with a GET.
- A fourth card, put to Erik while this handoff was drafted and in `docs/rulings.md` as the option Claude recommended: a trade-in id used twice for store credit is parked on the cut list. If Erik picks another, this handoff is revised before it is frozen.
- The rulings this handoff proposes, which its freeze rules: how the three slices are built, as below.

The pull request that adds this handoff also set the three credit slices to Handed off. Those three rows read Handed off when this pass starts.

**How trade in for store credit is built.** `TradeInForCreditHandler` is a hybrid handler, built as `TradeInForCashHandler` is. Wolverine runs its three steps in order, then saves once, so the stack and the credit issued for it are recorded together or not at all:
1. `LoadAsync` fetches every listing the stack names in one round trip, with `TradeIn.Fetch`.
2. `Validate` refuses a phone with no digits, "A trade-in for store credit needs the customer's phone.", and then whatever `TradeIn.RefusalOf` refuses. It returns problem details with the reason, and Wolverine stops there.
3. `Handle` appends the stack with `TradeIn.Buy`, and appends `StoreCreditIssued` to the customer's credit stream: the customer id, the trade-in id, `TradeIn.Pays` at `Shop.CreditTradeInRate`, and the time its clock gives. It returns the append as `MartenOps.Append`, and Wolverine applies it before it saves.

The credit stream is appended to, not started: a customer's first trade-in for credit starts it, and the rest add to it. So, unlike a trade-in for cash, a trade-in id used twice for credit is not caught; the cut list parks it.

**How see store credit is built.**
- `StoreCreditProjection` keeps one `StoreCredit` document for each customer, keyed by customer id, updated inline in the same save as the event that changes it. `StoreCreditIssued` opens it or adds its credit, and `StoreCreditSpent` takes its amount off.
- `StoreCreditEndpoint.Get` loads the document for a phone's customer id, or gives a balance of $0.00 for a customer with none. It is the view as a clerk reads it, and the endpoint `GET /store-credit/{phone}`. It handles no message: it is a read, not a command.

**How sell for store credit is built.** `SellSingleForCreditHandler` and `SellSealedForCreditHandler` are hybrid handlers, each in three steps:
1. `LoadAsync` fetches the listing or sealed listing for writing, and the customer's store credit for writing, by the phone's customer id.
2. `Validate` refuses, in this order: a listing never stocked, a listing with none left, and a sale the credit does not cover. A customer with no store credit has $0.00. The first two reasons are the counter sale's own.
3. `Handle` appends the same `SingleSold` or `SealedSold` as a counter sale, at the listing's price and the clock's time, and `StoreCreditSpent` for that price to the credit stream.

Wolverine saves once after Handle, so the sale and the credit spent are recorded together or not at all. Both streams were fetched for writing, so the save checks both versions: a second sale of the last copy, or a second spend of the same credit, that loses the race fails the save and records nothing. No spec covers that race. Over HTTP the loser sees the event store's own exception, as the cut list's row on the race for a listing's last copy describes.

How a refusal shows, for every command in this pass:
- Over HTTP, a refused command is a 400 whose problem details give the reason as their detail, and an accepted one is a 204 with no body.
- Sent as a message, a refused command records nothing and raises no exception.

**How the specs run.** Every spec class of this pass takes `ShopHost`, carries `[NotInParallel(SpecStore.NotInParallelKey)]`, empties the store before each spec, and loses `Lifecycle = Lifecycle.Acceptance`, so its specs are regression specs.
- `TradeInForCreditSpecs`: the two declared specs that buy, the declared refusal of no phone, and the declared refusal of a bad line split into five, one per reason, as `TradeInForCashSpecs` has them. A ninth, "Answers over http", posts an accepted stack and then one with no phone.
- `StoreCreditSpecs`: the two declared specs, read through `StoreCreditEndpoint.Get` on `SpecStore`'s session. A third, "Finds a customer however their phone is written", gives the ruling on the customer id a spec. A fourth, "Answers over http", reads `GET /store-credit/555-0142`.
- `SellForCreditSpecs`: the five declared specs. Two more refuse sealed product, when the credit is short and when none are left, as the ruling on sealed product for credit asks. Then one HTTP spec for each endpoint, "Answers over http for a single" and "Answers over http for sealed product".
- Each spec of a command sends it through Wolverine with `InvokeMessageAndWaitAsync` and asserts with TUnit on the event store; a refusal is asserted as no event appended. Each spec of the view reads it as a clerk does.
- Every spec keeps its Given, When and Then as comments, with the code for each step under its comment. A spec's Givens are events, written with `SpecStore.Given`.

**How the specs' host changes.** `ShopHost` runs Wolverine as a mediator only, in place of solo mode. Wolverine then keeps no inbox or outbox and starts no agents, so the specs' host runs no async daemon. Before, the host's daemon, started by the first spec that took `ShopHost`, ran beside the daemon that each of today's sales' specs builds and catches up, on the same store, while each spec empties it. The two raced on today's sales: on the first version of this handoff, `TodaysSalesSpecs` failed 3 runs of 16 in the look-over, with a duplicate key on the projection's progress or a sale missing from the day's count, and 1 run of 20 on Erik's PC. On `main` the look-over saw no failure in 16 runs. Why the race shows only with this pass's specs was not pinned down; they are the first specs that take `ShopHost` besides trade in for cash's. The specs that take `ShopHost` need no async projection: store credit and the shelf are inline. Messages are still handled, in process, and the endpoints still answer. The shop's own host, in `Program.cs`, is unchanged.

**Not in this pass.**
- No change to `global.json`, `Directory.Packages.props`, either project file, `CritterCards.slnx`, `Program.cs` or the CI workflow. No pin moves, and no package is added.
- None of these is touched: `Shop.cs`, `Refused.cs`, everything under `src/CritterCards/Singles/` and `src/CritterCards/Sealed/`, `TradeIn.cs`, `TradeInForCash.cs`, `TradeInLine.cs`, `SinglesTradedIn.cs`, `SpecStore.cs`, and every spec class but the three of this pass.
- The ledger on the state page is not touched; the coordinator adds box 3's sessions as Erik counts them.
- No change to `README.md`, `AGENTS.md`, `docs/charter.md`, `docs/constraints.md`, `docs/cut-list.md`, `docs/glossary.md`, `docs/rulings.md`, `docs/tooling-triggers.md` or `docs/handoffs/template.md`. The pull request that adds this handoff wrote this pass's rulings and terms.
- The canvas is not touched here. When the slices go Green, the retrospective's thread brings chapter 3 in line, with the specs as named here.
- The open items on `docs/state.md` stay open.

**Checked before the freeze**, on 2026-12-10 on Erik's PC, on SDK 11.0.101 with Docker 29.10.1. In a scratch copy of the branch that adds this handoff, these exact files were placed and the state-page commands run as above. They gave every output above: the build had no warnings, and `dotnet test` reported 62 specs, all passing. With the specs' host as a mediator only, the specs ran 70 times, 62 passing each time and no run failing: 40 times with an earlier form of the change that set solo mode and then overrode it, and 30 times with Appendix I as written. A probe that appended a sale and waited six seconds found today's sales advanced by the specs' host without Appendix I, and untouched with it.

Each of four changes made by hand, then undone, failed the run with exit 2, so the specs can fail:
- `SellSingleForCreditHandler.Validate` without its credit check failed "Refuses when the credit is short" and "Answers over http for a single".
- `StoreCreditProjection` not taking a spend off the balance failed "Shows a customers balance" and "Answers over http for sealed product".
- `TradeInForCreditHandler` paying at the cash rate failed "Buys a stack for store credit", "Rounds each card down to the cent" and its "Answers over http".
- `TradeInForCreditHandler.Validate` without its phone check failed "Refuses a trade in with no customers phone" and its "Answers over http".

A fifth, `Customer.IdFor` taking the whole phone rather than its digits, failed "Finds a customer however their phone is written", and nothing else.

**Findings while drafting**, none of which changes this pass:
- Marten's `Projections.Snapshot<StoreCredit>(SnapshotLifecycle.Inline)` threw `ArgumentNullException` from `MakeGenericType` when the store was built, with `StoreCredit` keyed by `Schema.For<StoreCredit>().Identity(...)` and no `Id` member. A `SingleStreamProjection<StoreCredit, Guid>` registered inline, as the shelf's is, works. It may be a Marten 10.0.0 bug, for Erik as a JasperFx core team member.
- The specs' output still carries Marten's line that the async daemon is disabled, from `SpecStore`'s own store, as in pass 1. It is not a warning of the build.
- Today's sales' specs and the specs' host raced, as **How the specs' host changes** says. The look-over found it; Appendix I is the fix.

**Skills run while drafting.** The JasperFx AI skills on Erik's PC, run by the thread that wrote this handoff. None was copied or committed.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 00:27:48 | `critterstack-arch-new-project-wolverine-marten` | `Program.cs` | Nothing | CritterStackDefaults' Development settings are what the host does now. Its Production settings (static code generation, no schema auto-create, asserting every generated type exists) matter only once the shop is deployed. The durability settings tune Wolverine's inbox and outbox, which the shop does not use. Parked with the Release build, as the rulings have it. |
| 00:27:54 | `wolverine-http-marten-integration` | The trade-in endpoints, the sale endpoints and the balance GET | Nothing | A `CreationResponse` (201 with a Location) is for a resource a route reads back; no route reads a trade-in back, so 204 fits, as the rulings have it. `MartenOps.Append` exists in Wolverine 7.0.0-rc.10. The skill favours `[WriteAggregate]` where the command carries the stream's id. |
| 00:28:08 | `marten-projections-single-stream` | `StoreCredit` | Nothing | An inline single-stream view is the right lifecycle for a balance a sale checks in the same save. Its `Snapshot<StoreCredit>` registration failed (see Findings), so a `SingleStreamProjection` class, as the shelf has, was used. The skill prefers `Evolve` for new code; `Create` and `Apply` were kept, as every other view in the shop has them. |
| 00:33:50 | `wolverine-http-hybrid-handlers` | The three credit handlers | Nothing | They match the skill: the `Handler` suffix, `Validate` guards returning problem details, no HTTP type in shared logic. `StoreCreditEndpoint`'s `Endpoint` suffix keeps it HTTP-only on purpose: it is a read, not a message. |
| 00:33:57 | `marten-aggregate-handler-workflow` | The two sale handlers | Nothing | The skill's preferred shape is two `[WriteAggregate]` parameters. The customer id is derived from the phone, not carried on the command, and a refusal must be a 400 with its reason on both surfaces, so the explicit `LoadAsync` of the cash slice was kept. `MartenOps.Append` is right for a second stream that is only added to. An inline view with `FetchForWriting` checks both versions. |
| 00:34:08 | `critterstack-sdd-bobcat-authoring` | The three spec classes | Nothing | The TUnit binding (`[BobcatScenario]` with `[BobcatSlice]`) is right, and dropping `Lifecycle.Acceptance` makes them regression specs. Renaming the split refusal specs changes their identities, so the canvas must be brought in line. The skill favours the `WolverineSpec` vocabulary; the rulings keep TUnit's asserts. |
| 00:53:19 | `marten-advanced-async-daemon-deep-dive` | `ShopHost.cs`, `Program.cs` and today's sales' specs | Nothing | Under Wolverine-managed distribution Wolverine's agents run the daemon, so solo mode still starts it; the skill names no switch to turn it off for one host. Wolverine's own docs for `DurabilityMode.MediatorOnly` say it disables all node persistence; a probe showed it starts no projection agent. |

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

## Constraints

- Touch nothing this handoff does not name.
  - No behaviour beyond the appendices, and no change to any spec or the specs' host beyond Appendices F to I.
  - No package reference or pin, no change to the CI workflow, no skill file and no `.claude/` folder.
  - No change to `README.md`, `AGENTS.md`, `docs/charter.md`, `docs/constraints.md`, `docs/cut-list.md`, `docs/glossary.md`, `docs/rulings.md`, `docs/tooling-triggers.md` or `docs/handoffs/template.md`.
  - The three state-page commands are run once each, as above, and the state page is changed in no other way.
- Use the JasperFx AI skills this handoff names, only to review the frozen code once it is placed and checks 1 to 7 have come out as above:
  - `wolverine-http-hybrid-handlers`, over `TradeInForCredit.cs` and `SellForCredit.cs`;
  - `wolverine-http-marten-integration`, over `TradeInForCredit.cs`, `SellForCredit.cs` and `StoreCredit.cs`;
  - `marten-aggregate-handler-workflow`, over `SellForCredit.cs`;
  - `marten-projections-single-stream`, over `StoreCredit.cs` and `EventStore.cs`;
  - `critterstack-sdd-bobcat-authoring`, over the three spec classes.

  Log each run in the report's skills log, under Constraints. A skill's finding is reported under Context; it changes no file. Never copy, upload or commit the skills.
- Do not edit this file. Do not merge. Commit messages and the pull request body carry no AI attribution.
- Every departure from this handoff, and every choice it left open, is one numbered deviation in the report.
- **Stop clause.** Stop if:
  - a check cannot run at all (no SDK, no Docker);
  - a hash does not match after placing a file with the command above, or after running the state-page commands;
  - the build or the specs do not come out as checks 4 to 6 say.

  To stop, finish the report's Summary with what you found, push the branch and open the pull request, so the stop arrives as a report. A failing CI check is reported, not fixed. A NuGet check that differs from check 7 is a finding, not a stop.

---

## Appendix A — `src/CritterCards/EventStore.cs`

````csharp
using CritterCards.Credit;
using CritterCards.Sealed;
using CritterCards.Singles;
using JasperFx.Events.Projections;
using Marten;

namespace CritterCards;

/// <summary>
/// How the shop's event store is set up: Marten on PostgreSQL, in its own schema. The shelf and the sealed shelf
/// are kept by inline projections, so each is up to date as soon as a save returns, and so is each customer's store
/// credit. The sales of each day are kept by an async projection, which Marten's async daemon runs after the save.
/// </summary>
public static class EventStore
{
    public const string Schema = "crittercards";

    /// <summary>The event store's options, used by the shop's host and by the specs' own store alike.</summary>
    public static void Configure(StoreOptions options, string connectionString)
    {
        options.Connection(connectionString);
        options.DatabaseSchemaName = Schema;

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


## Appendix B — `src/CritterCards/Credit/Customer.cs`

````csharp
namespace CritterCards.Credit;

/// <summary>
/// A customer, as store credit knows one: by a customer id derived from the digits of their phone number, so the
/// events hold only the id, and the same phone always gives the same id however it is written.
/// </summary>
public static class Customer
{
    /// <summary>
    /// A customer's id: a name-based UUID, version 5 of RFC 9562, of the digits of their phone number, in a namespace
    /// of its own. "555-0142" and "(555) 0142" give the same id.
    /// </summary>
    public static Guid IdFor(string phone) => NameBasedId.For(Namespace, DigitsOf(phone));

    /// <summary>The digits of a phone number, in order, with everything else left out. None, for no phone.</summary>
    public static string DigitsOf(string? phone) => new((phone ?? "").Where(char.IsAsciiDigit).ToArray());

    /// <summary>The namespace for customer ids. Fixed for good: changing it changes every customer's id.</summary>
    private static readonly Guid Namespace = new("2534cc94-c0c8-4230-a8de-44ec760d0c70");
}
````


## Appendix C — `src/CritterCards/Credit/StoreCredit.cs`

````csharp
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
/// Slice 10: one customer's store credit balance, built from StoreCreditIssued and StoreCreditSpent: credit issued
/// less credit spent. A clerk looks it up by the customer's phone.
/// </summary>
public sealed record StoreCredit(
    Guid CustomerId,
    decimal Balance);

/// <summary>
/// Keeps each customer's StoreCredit, updated inline, in the same save as the event that changes it. A sale for store
/// credit fetches it for writing, so it checks the balance a clerk sees, and its save checks the credit stream's version.
/// </summary>
public sealed class StoreCreditProjection : SingleStreamProjection<StoreCredit, Guid>
{
    public static StoreCredit Create(StoreCreditIssued issued) => new(issued.CustomerId, issued.Credit);

    public static StoreCredit Apply(StoreCreditIssued issued, StoreCredit credit) =>
        credit with { Balance = credit.Balance + issued.Credit };

    public static StoreCredit Apply(StoreCreditSpent spent, StoreCredit credit) =>
        credit with { Balance = credit.Balance - spent.Amount };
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


## Appendix D — `src/CritterCards/Credit/SellForCredit.cs`

````csharp
using CritterCards.Sealed;
using CritterCards.Singles;
using JasperFx.Events;
using Marten;
using Microsoft.AspNetCore.Mvc;
using Wolverine.Http;

namespace CritterCards.Credit;

/// <summary>
/// Slice 11: the clerk sells one single at its listing's price, paid from the store credit of the customer whose
/// phone is given. It records the same SingleSold as a counter sale, plus StoreCreditSpent.
/// </summary>
public sealed record SellSingleForCredit(
    Guid ListingId,
    string Phone);

/// <summary>
/// Slice 11: the clerk sells one sealed product at its sealed listing's price, paid from the store credit of the
/// customer whose phone is given. It records the same SealedSold as a counter sale, plus StoreCreditSpent.
/// </summary>
public sealed record SellSealedForCredit(
    Guid SealedListingId,
    string Phone);

/// <summary>A sale of a single for store credit: the listing and the customer's store credit, each fetched for writing.</summary>
public sealed record SingleForCredit(IEventStream<Listing> Listing, IEventStream<StoreCredit> Credit);

/// <summary>A sale of sealed product for store credit: the sealed listing and the customer's store credit, each fetched for writing.</summary>
public sealed record SealedForCredit(IEventStream<SealedListing> Listing, IEventStream<StoreCredit> Credit);

/// <summary>What a sale for store credit does, whatever it sells.</summary>
public static class CreditSale
{
    /// <summary>Why the customer's store credit does not cover a price, or null if it does. A customer with none has $0.00.</summary>
    public static string? ShortfallOf(IEventStream<StoreCredit> credit, decimal price) =>
        (credit.Aggregate?.Balance ?? 0m) < price
            ? $"The customer's store credit does not cover the price, {price}."
            : null;

    /// <summary>Refuses with problem details, a 400 over HTTP with the reason as its detail, or lets the sale go on.</summary>
    public static ProblemDetails Refuse(string? reason) =>
        reason is not null ? new ProblemDetails { Detail = reason, Status = 400 } : WolverineContinue.NoProblems;
}

/// <summary>
/// Handles SellSingleForCredit as a Wolverine message and as an HTTP endpoint, POST /sales/single-for-credit. Wolverine
/// runs Load, then Validate, then Handle, and saves once after Handle, so the sale and the credit spent are recorded
/// together or not at all, and the save checks the versions of both streams.
/// </summary>
public static class SellSingleForCreditHandler
{
    public static async Task<SingleForCredit> LoadAsync(
        SellSingleForCredit command, IDocumentSession session, CancellationToken cancellation) =>
        new(await session.Events.FetchForWriting<Listing>(command.ListingId, cancellation),
            await session.Events.FetchForWriting<StoreCredit>(Customer.IdFor(command.Phone), cancellation));

    public static ProblemDetails Validate(SingleForCredit sale) =>
        CreditSale.Refuse(sale.Listing.Aggregate switch
        {
            null => "That listing was never stocked.",
            { OnHand: < 1 } => "None are left on that listing.",
            var listing => CreditSale.ShortfallOf(sale.Credit, listing.Price),
        });

    [WolverinePost("/sales/single-for-credit"), EmptyResponse]
    public static void Handle(SellSingleForCredit command, SingleForCredit sale, TimeProvider clock)
    {
        var listing = sale.Listing.Aggregate!;
        var now = clock.GetUtcNow();
        sale.Listing.AppendOne(new SingleSold(listing.Id, listing.Game, listing.Price, now));
        sale.Credit.AppendOne(new StoreCreditSpent(sale.Credit.Id, listing.Price, now));
    }
}

/// <summary>
/// Handles SellSealedForCredit as a Wolverine message and as an HTTP endpoint, POST /sales/sealed-for-credit, as
/// SellSingleForCreditHandler handles a single.
/// </summary>
public static class SellSealedForCreditHandler
{
    public static async Task<SealedForCredit> LoadAsync(
        SellSealedForCredit command, IDocumentSession session, CancellationToken cancellation) =>
        new(await session.Events.FetchForWriting<SealedListing>(command.SealedListingId, cancellation),
            await session.Events.FetchForWriting<StoreCredit>(Customer.IdFor(command.Phone), cancellation));

    public static ProblemDetails Validate(SealedForCredit sale) =>
        CreditSale.Refuse(sale.Listing.Aggregate switch
        {
            null => "That sealed listing was never stocked.",
            { OnHand: < 1 } => "None are left on that sealed listing.",
            var listing => CreditSale.ShortfallOf(sale.Credit, listing.Price),
        });

    [WolverinePost("/sales/sealed-for-credit"), EmptyResponse]
    public static void Handle(SellSealedForCredit command, SealedForCredit sale, TimeProvider clock)
    {
        var listing = sale.Listing.Aggregate!;
        var now = clock.GetUtcNow();
        sale.Listing.AppendOne(new SealedSold(listing.Id, listing.Game, listing.Kind, listing.Price, now));
        sale.Credit.AppendOne(new StoreCreditSpent(sale.Credit.Id, listing.Price, now));
    }
}
````


## Appendix E — `src/CritterCards/TradeIns/TradeInForCredit.cs`

````csharp
using CritterCards.Credit;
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
/// Handles TradeInForCredit as a Wolverine message and as an HTTP endpoint, POST /trade-ins/credit. Wolverine runs
/// Load, then Validate, then Handle, and saves once after Handle, so the stack and the credit issued for it are
/// recorded together or not at all.
/// </summary>
public static class TradeInForCreditHandler
{
    public static Task<StackListings> LoadAsync(
        TradeInForCredit command, IDocumentSession session, CancellationToken cancellation) =>
        TradeIn.Fetch(command.Lines, session, cancellation);

    public static ProblemDetails Validate(TradeInForCredit command, StackListings listings) =>
        (Customer.DigitsOf(command.Phone).Length == 0
            ? "A trade-in for store credit needs the customer's phone."
            : TradeIn.RefusalOf(command.Lines, listings)) is { } reason
            ? new ProblemDetails { Detail = reason, Status = 400 }
            : WolverineContinue.NoProblems;

    [WolverinePost("/trade-ins/credit"), EmptyResponse]
    public static IMartenOp Handle(TradeInForCredit command, StackListings listings, TimeProvider clock)
    {
        TradeIn.Buy(command.TradeInId, command.Lines, listings);
        var customerId = Customer.IdFor(command.Phone);
        var issued = new StoreCreditIssued(
            customerId, command.TradeInId, TradeIn.Pays(command.Lines, Shop.CreditTradeInRate), clock.GetUtcNow());

        // The customer's credit stream: started by their first trade-in for store credit, appended to by the rest.
        return MartenOps.Append(customerId, issued);
    }
}
````


## Appendix F — `tests/CritterCards.Specs/TradeInForCreditSpecs.cs`

````csharp
using Alba;
using Bobcat;
using Bobcat.TUnit;
using CritterCards.Credit;
using CritterCards.Singles;
using CritterCards.TradeIns;
using Wolverine.Tracking;

namespace CritterCards.Specs;

/// <summary>
/// Trade in for store credit runs on the shop's host. Each spec sends its command through Wolverine, as a message, and
/// the last one posts it to the HTTP endpoint with Alba. Over the bus a refused trade-in records nothing; over HTTP it
/// is a 400 with its reason.
/// </summary>
[BobcatFeature("Trade in for store credit"), BobcatScenario]
[BobcatSlice(SliceType = typeof(TradeInForCredit), Chapter = "Trade-ins")]
[NotInParallel(SpecStore.NotInParallelKey)]
[ClassDataSource<ShopHost>(Shared = SharedType.PerTestSession)]
public class TradeInForCreditSpecs(ShopHost shop)
{
    private const string Phone = "555-0142";

    private static readonly Guid TheCustomer = Customer.IdFor(Phone);

    private static readonly Guid MossbackBadger = Listing.IdFor(
        Games.Thicket, "Mossback Badger", "Wildwood", Finish.NonFoil, Condition.NearMint);

    private static readonly Guid CinderWolf = Listing.IdFor(
        Games.Emberhowl, "Cinder Wolf", "Ashfall", Finish.Foil, Condition.LightlyPlayed);

    private static readonly Guid TheTradeIn = new("8c3f1a6e-2b7d-4e9a-b5c0-7d1e4f2a9c35");

    private static TradeInLine MossbackBadgerLine(decimal price, int count) =>
        new(Games.Thicket, "Mossback Badger", "Wildwood", Finish.NonFoil, Condition.NearMint, price, count);

    private static TradeInLine CinderWolfLine(decimal price, int count) =>
        new(Games.Emberhowl, "Cinder Wolf", "Ashfall", Finish.Foil, Condition.LightlyPlayed, price, count);

    private static SinglesStocked MossbackBadgerStocked(decimal price, int count) =>
        new(MossbackBadger, Games.Thicket, "Mossback Badger", "Wildwood", Finish.NonFoil, Condition.NearMint, price, count);

    private static SinglesTradedIn CinderWolfTradedIn(decimal price, int count) =>
        new(CinderWolf, Games.Emberhowl, "Cinder Wolf", "Ashfall", Finish.Foil, Condition.LightlyPlayed, price, count, TheTradeIn);

    private static StoreCreditIssued Issued(decimal credit) => new(TheCustomer, TheTradeIn, credit, ShopHost.Now);

    /// <summary>Sends TradeInForCredit through Wolverine and waits until it is handled.</summary>
    private Task Send(string phone, params TradeInLine[] lines) =>
        shop.Host.InvokeMessageAndWaitAsync(new TradeInForCredit(TheTradeIn, phone, lines));

    [Before(Test)]
    public Task EmptyTheStore() => SpecStore.Empty();

    [Test]
    public async Task Buys_a_stack_for_store_credit()
    {
        // Given nothing
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(0);

        // When TradeInForCredit for the customer with phone 555-0142,
        //   with one line: Emberhowl, Cinder Wolf, set Ashfall, foil, lightly played, $4.00, count 2
        await Send(Phone, CinderWolfLine(4.00m, 2));

        // Then SinglesTradedIn for the Cinder Wolf listing: $4.00, count 2, for that trade-in
        await Assert.That(await SpecStore.EventsOf(CinderWolf)).IsEquivalentTo(new object[] { CinderWolfTradedIn(4.00m, 2) });

        // And StoreCreditIssued to the customer with phone 555-0142, for that trade-in: $5.20
        await Assert.That(await SpecStore.EventsOf(TheCustomer)).IsEquivalentTo(new object[] { Issued(5.20m) });
    }

    [Test]
    public async Task Rounds_each_card_down_to_the_cent()
    {
        // Given nothing
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(0);

        // When TradeInForCredit for the customer with phone 555-0142,
        //   with one line: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 1
        await Send(Phone, MossbackBadgerLine(2.50m, 1));

        // Then StoreCreditIssued to that customer, for that trade-in: $1.62
        await Assert.That(await SpecStore.EventsOf(TheCustomer)).IsEquivalentTo(new object[] { Issued(1.62m) });
    }

    [Test]
    public async Task Refuses_a_trade_in_with_no_customers_phone()
    {
        // Given nothing
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(0);

        // When TradeInForCredit with no phone,
        //   with one line: Emberhowl, Cinder Wolf, set Ashfall, foil, lightly played, $4.00, count 2
        await Send("", CinderWolfLine(4.00m, 2));

        // Then the command is refused and no event is appended
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(0);
    }

    [Test]
    public async Task Refuses_an_empty_stack()
    {
        // Given nothing
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(0);

        // When TradeInForCredit for the customer with phone 555-0142, with no lines
        await Send(Phone);

        // Then the command is refused and no event is appended
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(0);
    }

    [Test]
    public async Task Refuses_a_price_of_zero_or_less()
    {
        // Given nothing
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(0);

        // When TradeInForCredit for the customer with phone 555-0142, with two lines:
        //   Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 2
        //   Emberhowl, Cinder Wolf, set Ashfall, foil, lightly played, $0.00, count 1
        await Send(Phone, MossbackBadgerLine(2.50m, 2), CinderWolfLine(0.00m, 1));

        // Then the command is refused and no event is appended, for either line
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(0);
    }

    [Test]
    public async Task Refuses_a_count_under_one()
    {
        // Given nothing
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(0);

        // When TradeInForCredit for the customer with phone 555-0142, with two lines:
        //   Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 2
        //   Emberhowl, Cinder Wolf, set Ashfall, foil, lightly played, $4.00, count 0
        await Send(Phone, MossbackBadgerLine(2.50m, 2), CinderWolfLine(4.00m, 0));

        // Then the command is refused and no event is appended, for either line
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(0);
    }

    [Test]
    public async Task Refuses_a_game_the_shop_does_not_sell()
    {
        // Given nothing
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(0);
        await Assert.That(Games.All).DoesNotContain("Driftmoor");

        // When TradeInForCredit for the customer with phone 555-0142, with two lines:
        //   Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 2
        //   a game the shop does not sell, a card, a set, foil, lightly played, $4.00, count 1
        await Send(
            Phone,
            MossbackBadgerLine(2.50m, 2),
            new TradeInLine("Driftmoor", "Gullwing Heron", "Saltmarsh", Finish.Foil, Condition.LightlyPlayed, 4.00m, 1));

        // Then the command is refused and no event is appended, for either line
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(0);
    }

    [Test]
    public async Task Refuses_a_price_that_is_not_its_listings()
    {
        // Given SinglesStocked: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 3
        await SpecStore.Given(MossbackBadger, MossbackBadgerStocked(2.50m, 3));

        // When TradeInForCredit for the customer with phone 555-0142, with two lines:
        //   Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $3.00, count 2
        //   Emberhowl, Cinder Wolf, set Ashfall, foil, lightly played, $4.00, count 1
        await Send(Phone, MossbackBadgerLine(3.00m, 2), CinderWolfLine(4.00m, 1));

        // Then the command is refused and no event is appended, for either line
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(1);
    }

    [Test]
    public async Task Answers_over_http()
    {
        // Given nothing
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(0);

        // When POST /trade-ins/credit for the customer with phone 555-0142,
        //   with one line: Emberhowl, Cinder Wolf, set Ashfall, foil, lightly played, $4.00, count 2
        // Then the answer is 204 No Content
        await shop.Host.Scenario(x =>
        {
            x.Post.Json(new TradeInForCredit(TheTradeIn, Phone, [CinderWolfLine(4.00m, 2)])).ToUrl("/trade-ins/credit");
            x.StatusCodeShouldBe(204);
        });

        // And StoreCreditIssued to that customer, for that trade-in: $5.20
        await Assert.That(await SpecStore.EventsOf(TheCustomer)).IsEquivalentTo(new object[] { Issued(5.20m) });

        // When POST /trade-ins/credit for another trade-in, with no phone, with the same line
        // Then the answer is 400, a problem whose detail gives the reason, and no event is appended
        await shop.Host.Scenario(x =>
        {
            x.Post.Json(new TradeInForCredit(Guid.NewGuid(), "", [CinderWolfLine(4.00m, 2)])).ToUrl("/trade-ins/credit");
            x.StatusCodeShouldBe(400);
            x.ContentShouldContain("A trade-in for store credit needs the customer's phone.");
        });
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(2);
    }
}
````


## Appendix G — `tests/CritterCards.Specs/StoreCreditSpecs.cs`

````csharp
using Alba;
using Bobcat;
using Bobcat.TUnit;
using CritterCards.Credit;

namespace CritterCards.Specs;

/// <summary>
/// See store credit reads the view an inline projection keeps in the event store, as a clerk asks for it by phone,
/// and the last spec reads it from the endpoint GET /store-credit/{phone} with Alba.
/// </summary>
[BobcatFeature("See store credit"), BobcatScenario]
[BobcatSlice(SliceType = typeof(StoreCredit), Chapter = "Trade-ins")]
[NotInParallel(SpecStore.NotInParallelKey)]
[ClassDataSource<ShopHost>(Shared = SharedType.PerTestSession)]
public class StoreCreditSpecs(ShopHost shop)
{
    private static readonly Guid TheCustomer = Customer.IdFor("555-0142");

    private static readonly Guid ATradeIn = new("8c3f1a6e-2b7d-4e9a-b5c0-7d1e4f2a9c35");

    private static readonly Guid AnotherTradeIn = new("1d9b4e7c-6a2f-4c8e-9b3d-5e0a7f1c2b84");

    private static readonly DateTimeOffset Now = new(2026, 12, 10, 15, 30, 0, TimeSpan.Zero);

    private static async Task<StoreCredit> StoreCreditFor(string phone)
    {
        await using var session = SpecStore.Store.QuerySession();
        return await StoreCreditEndpoint.Get(phone, session, CancellationToken.None);
    }

    [Before(Test)]
    public Task EmptyTheStore() => SpecStore.Empty();

    [Test]
    public async Task Shows_a_customers_balance()
    {
        // Given StoreCreditIssued to the customer with phone 555-0142: $5.20
        // And StoreCreditIssued to that customer: $1.62
        // And StoreCreditSpent by that customer: $2.50
        await SpecStore.Given(
            TheCustomer,
            new StoreCreditIssued(TheCustomer, ATradeIn, 5.20m, Now),
            new StoreCreditIssued(TheCustomer, AnotherTradeIn, 1.62m, Now),
            new StoreCreditSpent(TheCustomer, 2.50m, Now));

        // Then store credit for 555-0142 shows $4.32
        await Assert.That(await StoreCreditFor("555-0142")).IsEqualTo(new StoreCredit(TheCustomer, 4.32m));
    }

    [Test]
    public async Task Shows_none_for_a_customer_with_none()
    {
        // Given StoreCreditIssued to the customer with phone 555-0142: $5.20
        await SpecStore.Given(TheCustomer, new StoreCreditIssued(TheCustomer, ATradeIn, 5.20m, Now));

        // Then store credit for 555-0199 shows $0.00
        await Assert.That(await StoreCreditFor("555-0199")).IsEqualTo(new StoreCredit(Customer.IdFor("555-0199"), 0.00m));
    }

    [Test]
    public async Task Finds_a_customer_however_their_phone_is_written()
    {
        // Given StoreCreditIssued to the customer with phone 555-0142: $5.20
        await SpecStore.Given(TheCustomer, new StoreCreditIssued(TheCustomer, ATradeIn, 5.20m, Now));

        // Then store credit for (555) 0142 shows $5.20
        await Assert.That(await StoreCreditFor("(555) 0142")).IsEqualTo(new StoreCredit(TheCustomer, 5.20m));
    }

    [Test]
    public async Task Answers_over_http()
    {
        // Given StoreCreditIssued to the customer with phone 555-0142: $5.20
        await SpecStore.Given(TheCustomer, new StoreCreditIssued(TheCustomer, ATradeIn, 5.20m, Now));

        // When GET /store-credit/555-0142
        // Then the answer is 200 OK, with store credit for that customer of $5.20
        var answer = await shop.Host.Scenario(x =>
        {
            x.Get.Url("/store-credit/555-0142");
            x.StatusCodeShouldBeOk();
        });
        await Assert.That(await answer.ReadAsJsonAsync<StoreCredit>()).IsEqualTo(new StoreCredit(TheCustomer, 5.20m));
    }
}
````


## Appendix H — `tests/CritterCards.Specs/SellForCreditSpecs.cs`

````csharp
using Alba;
using Bobcat;
using Bobcat.TUnit;
using CritterCards.Credit;
using CritterCards.Sealed;
using CritterCards.Singles;
using Wolverine.Tracking;

namespace CritterCards.Specs;

/// <summary>
/// Slice 11 takes two commands, SellSingleForCredit and SellSealedForCredit; the slice is bound by the first. Each spec
/// sends its command through Wolverine, as a message, and the last two post to the HTTP endpoints with Alba. Over the
/// bus a refused sale records nothing; over HTTP it is a 400 with its reason.
/// </summary>
[BobcatFeature("Sell for store credit"), BobcatScenario]
[BobcatSlice(SliceType = typeof(SellSingleForCredit), Chapter = "Trade-ins")]
[NotInParallel(SpecStore.NotInParallelKey)]
[ClassDataSource<ShopHost>(Shared = SharedType.PerTestSession)]
public class SellForCreditSpecs(ShopHost shop)
{
    private const string Phone = "555-0142";

    private static readonly Guid TheCustomer = Customer.IdFor(Phone);

    private static readonly Guid MossbackBadger = Listing.IdFor(
        Games.Thicket, "Mossback Badger", "Wildwood", Finish.NonFoil, Condition.NearMint);

    private static readonly Guid WildwoodPack = SealedListing.IdFor(Games.Thicket, "Wildwood", Kind.BoosterPack);

    private static readonly Guid ATradeIn = new("8c3f1a6e-2b7d-4e9a-b5c0-7d1e4f2a9c35");

    private static SinglesStocked MossbackBadgerStocked(int count) =>
        new(MossbackBadger, Games.Thicket, "Mossback Badger", "Wildwood", Finish.NonFoil, Condition.NearMint, 2.50m, count);

    private static SingleSold MossbackBadgerSold() => new(MossbackBadger, Games.Thicket, 2.50m, ShopHost.Now);

    private static SealedStocked WildwoodPackStocked(int count) =>
        new(WildwoodPack, Games.Thicket, "Wildwood", Kind.BoosterPack, 4.50m, count);

    private static SealedSold WildwoodPackSold() => new(WildwoodPack, Games.Thicket, Kind.BoosterPack, 4.50m, ShopHost.Now);

    private static StoreCreditIssued Issued(decimal credit) => new(TheCustomer, ATradeIn, credit, ShopHost.Now);

    private static StoreCreditSpent Spent(decimal amount) => new(TheCustomer, amount, ShopHost.Now);

    /// <summary>Sends a command through Wolverine and waits until it is handled.</summary>
    private Task Send(object command) => shop.Host.InvokeMessageAndWaitAsync(command);

    [Before(Test)]
    public Task EmptyTheStore() => SpecStore.Empty();

    [Test]
    public async Task Sells_a_single_for_store_credit()
    {
        // Given SinglesStocked: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 3
        await SpecStore.Given(MossbackBadger, MossbackBadgerStocked(3));

        // And StoreCreditIssued to the customer with phone 555-0142: $5.20
        await SpecStore.Given(TheCustomer, Issued(5.20m));

        // When SellSingleForCredit for that listing, for 555-0142
        await Send(new SellSingleForCredit(MossbackBadger, Phone));

        // Then SingleSold for that listing, game Thicket, at $2.50
        await Assert.That(await SpecStore.EventsOf(MossbackBadger)).IsEquivalentTo(
            new object[] { MossbackBadgerStocked(3), MossbackBadgerSold() });

        // And StoreCreditSpent by that customer: $2.50
        await Assert.That(await SpecStore.EventsOf(TheCustomer)).IsEquivalentTo(new object[] { Issued(5.20m), Spent(2.50m) });
    }

    [Test]
    public async Task Sells_sealed_product_for_store_credit()
    {
        // Given SealedStocked: Thicket, set Wildwood, booster pack, $4.50, count 3
        await SpecStore.Given(WildwoodPack, WildwoodPackStocked(3));

        // And StoreCreditIssued to the customer with phone 555-0142: $5.20
        await SpecStore.Given(TheCustomer, Issued(5.20m));

        // When SellSealedForCredit for that sealed listing, for 555-0142
        await Send(new SellSealedForCredit(WildwoodPack, Phone));

        // Then SealedSold for that sealed listing, game Thicket, booster pack, at $4.50
        await Assert.That(await SpecStore.EventsOf(WildwoodPack)).IsEquivalentTo(
            new object[] { WildwoodPackStocked(3), WildwoodPackSold() });

        // And StoreCreditSpent by that customer: $4.50
        await Assert.That(await SpecStore.EventsOf(TheCustomer)).IsEquivalentTo(new object[] { Issued(5.20m), Spent(4.50m) });
    }

    [Test]
    public async Task Refuses_when_the_credit_is_short()
    {
        // Given SinglesStocked: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 3
        await SpecStore.Given(MossbackBadger, MossbackBadgerStocked(3));

        // And StoreCreditIssued to the customer with phone 555-0142: $1.62
        await SpecStore.Given(TheCustomer, Issued(1.62m));

        // When SellSingleForCredit for that listing, for 555-0142
        await Send(new SellSingleForCredit(MossbackBadger, Phone));

        // Then the command is refused and no event is appended
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(2);
    }

    [Test]
    public async Task Refuses_when_none_are_left()
    {
        // Given SinglesStocked: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 1
        // And SingleSold for that listing
        await SpecStore.Given(MossbackBadger, MossbackBadgerStocked(1), MossbackBadgerSold());

        // And StoreCreditIssued to the customer with phone 555-0142: $5.20
        await SpecStore.Given(TheCustomer, Issued(5.20m));

        // When SellSingleForCredit for that listing, for 555-0142
        await Send(new SellSingleForCredit(MossbackBadger, Phone));

        // Then the command is refused and no event is appended
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(3);
    }

    [Test]
    public async Task Refuses_a_listing_never_stocked()
    {
        // Given StoreCreditIssued to the customer with phone 555-0142: $5.20
        await SpecStore.Given(TheCustomer, Issued(5.20m));

        // When SellSingleForCredit for a listing id nothing has used, for 555-0142
        await Send(new SellSingleForCredit(Guid.NewGuid(), Phone));

        // Then the command is refused and no event is appended
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(1);
    }

    [Test]
    public async Task Refuses_sealed_product_when_the_credit_is_short()
    {
        // Given SealedStocked: Thicket, set Wildwood, booster pack, $4.50, count 3
        await SpecStore.Given(WildwoodPack, WildwoodPackStocked(3));

        // And StoreCreditIssued to the customer with phone 555-0142: $1.62
        await SpecStore.Given(TheCustomer, Issued(1.62m));

        // When SellSealedForCredit for that sealed listing, for 555-0142
        await Send(new SellSealedForCredit(WildwoodPack, Phone));

        // Then the command is refused and no event is appended
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(2);
    }

    [Test]
    public async Task Refuses_sealed_product_when_none_are_left()
    {
        // Given SealedStocked: Thicket, set Wildwood, booster pack, $4.50, count 1
        // And SealedSold for that sealed listing
        await SpecStore.Given(WildwoodPack, WildwoodPackStocked(1), WildwoodPackSold());

        // And StoreCreditIssued to the customer with phone 555-0142: $5.20
        await SpecStore.Given(TheCustomer, Issued(5.20m));

        // When SellSealedForCredit for that sealed listing, for 555-0142
        await Send(new SellSealedForCredit(WildwoodPack, Phone));

        // Then the command is refused and no event is appended
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(3);
    }

    [Test]
    public async Task Answers_over_http_for_a_single()
    {
        // Given SinglesStocked: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 3
        await SpecStore.Given(MossbackBadger, MossbackBadgerStocked(3));

        // And StoreCreditIssued to the customer with phone 555-0142: $5.20
        await SpecStore.Given(TheCustomer, Issued(5.20m));

        // When POST /sales/single-for-credit for that listing, for 555-0142
        // Then the answer is 204 No Content
        await shop.Host.Scenario(x =>
        {
            x.Post.Json(new SellSingleForCredit(MossbackBadger, Phone)).ToUrl("/sales/single-for-credit");
            x.StatusCodeShouldBe(204);
        });

        // And StoreCreditSpent by that customer: $2.50
        await Assert.That(await SpecStore.EventsOf(TheCustomer)).IsEquivalentTo(new object[] { Issued(5.20m), Spent(2.50m) });

        // When POST /sales/single-for-credit for that listing, for 555-0199, a customer with no store credit
        // Then the answer is 400, a problem whose detail gives the reason, and no event is appended
        await shop.Host.Scenario(x =>
        {
            x.Post.Json(new SellSingleForCredit(MossbackBadger, "555-0199")).ToUrl("/sales/single-for-credit");
            x.StatusCodeShouldBe(400);
            x.ContentShouldContain("The customer's store credit does not cover the price, 2.50.");
        });
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(4);
    }

    [Test]
    public async Task Answers_over_http_for_sealed_product()
    {
        // Given SealedStocked: Thicket, set Wildwood, booster pack, $4.50, count 3
        await SpecStore.Given(WildwoodPack, WildwoodPackStocked(3));

        // And StoreCreditIssued to the customer with phone 555-0142: $5.20
        await SpecStore.Given(TheCustomer, Issued(5.20m));

        // When POST /sales/sealed-for-credit for that sealed listing, for 555-0142
        // Then the answer is 204 No Content
        await shop.Host.Scenario(x =>
        {
            x.Post.Json(new SellSealedForCredit(WildwoodPack, Phone)).ToUrl("/sales/sealed-for-credit");
            x.StatusCodeShouldBe(204);
        });

        // And StoreCreditSpent by that customer: $4.50
        await Assert.That(await SpecStore.EventsOf(TheCustomer)).IsEquivalentTo(new object[] { Issued(5.20m), Spent(4.50m) });

        // When POST /sales/sealed-for-credit for that sealed listing, for 555-0142 again, with $0.70 left
        // Then the answer is 400, a problem whose detail gives the reason, and no event is appended
        await shop.Host.Scenario(x =>
        {
            x.Post.Json(new SellSealedForCredit(WildwoodPack, Phone)).ToUrl("/sales/sealed-for-credit");
            x.StatusCodeShouldBe(400);
            x.ContentShouldContain("The customer's store credit does not cover the price, 4.50.");
        });
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(4);
    }
}
````


## Appendix I — `tests/CritterCards.Specs/ShopHost.cs`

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
/// starts, with a clock stopped at Now. Wolverine runs as a mediator only, with no external transports: it keeps no
/// inbox or outbox and starts no agents, so the host runs no async daemon. The specs of today's sales run their own,
/// and two daemons on one store would race on its progress.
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
                services.ConfigureWolverine(options => options.Durability.Mode = DurabilityMode.MediatorOnly);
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

---

## Report skeleton

The pass writes `docs/handoffs/box-3-pass-2-report.md` in this form. Plan and Projected spend are committed before the work starts; the rest is written after it.

````markdown
# Box 3 · pass 2 — report

## Plan

1. <Each step, in order.>

## Projected spend

- **Wall-clock:** <estimate>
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
