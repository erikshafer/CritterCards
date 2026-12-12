# Box 4 · pass 2 — chapter 2 on Wolverine, green

*Drafted 2026-12-12 UTC on Erik's PC, after box 4, pass 1 merged (pull request 33), with one card put to Erik while it was drafted. Frozen when it merges to `main` on Erik's yes. Not edited after that; a revised handoff is a new file. Branch: `box-4/pass-2-chapter-2-on-wolverine`. Base: `main` at the commit that adds this file. What `AGENTS.md` and `docs/rulings.md` say stands; this handoff names only how its pass differs.*

## Task

Move chapter 2's two command slices onto Wolverine, and fix the race for a sealed listing's last pack.
- Stock sealed product and sell sealed product become Wolverine handlers in the aggregate handler workflow, each a message handler and an endpoint: `POST /stock/sealed` and `POST /sales/sealed`.
- `SealedListing` is folded with one `Evolve`.
- Sell sealed product fetches its sealed listing with an exclusive fetch, so a sale that loses the race for the last pack, to a counter sale or to a sale for store credit, is refused with its reason: a 400 over HTTP, and nothing recorded as a message.
- The sale for store credit of sealed product takes its two sealed reasons from sell sealed product, as the sale for store credit of a single takes its from sell a single.
- `Refused` is deleted: after this pass no handler throws it.
- The specs of the two slices are written in Bobcat's step vocabulary, on `ShopSpec`, with the race as a spec.

When the pass is done:
- The 14 specs of the two slices pass: the 9 there were, rewritten, and 5 more.
- The 62 other specs that passed before stay green, 76 in all.
- No spec is skipped.
- Stock sealed product and Sell sealed product move to Green with the state-page rewrite.

This pass is mechanical. Every file it writes is given below, word for word, and every check below was run on these exact files before the freeze.

**First:** commit `docs/handoffs/box-4-pass-2-report.md` holding only `## Plan` and `## Projected spend` (the seven currencies that the glossary's "Spend" names). Box 4, pass 1 built three slices the same way; project from its report.

**Then check Docker.** This pass runs in a Remote Control session on Erik's PC, in `C:\Code\CritterCards`. Every command in this handoff runs there in Git Bash, at the repo root. The specs need a running Docker engine, because Testcontainers starts PostgreSQL in it; Docker Desktop provides it on Erik's PC. Run:

```sh
docker info --format '{{.ServerVersion}}'
```

It prints a version number. If it prints an error, ask Erik in the thread to start Docker Desktop, and go on once it runs. That is not a stop. Do not install or reconfigure Docker.

**Then place the files.** Each appendix holds one file's full text, between a line of four backticks with a language tag and the next line of four backticks. Run the command below at the repo root, as a shell command at the prompt, once for each appendix, with `X` the appendix letter and `FILE` the file's path. Every appendix replaces a file already there. Run no `dotnet new`, `dotnet add` or `dotnet sln` command, and write no script file.

```sh
awk -v h="## Appendix X " 'index($0,h)==1{f=1;next} f&&/^````/{if(o)exit;o=1;next} f&&o{print}' docs/handoffs/box-4-pass-2.md > FILE
```

| Appendix | File | Change |
|---|---|---|
| A | `src/CritterCards/Sealed/SealedListing.cs` | One `Evolve` in place of `Create` and `Apply` |
| B | `src/CritterCards/Sealed/StockSealed.cs` | `StockSealedHandler` in the aggregate handler workflow, and the endpoint `POST /stock/sealed` |
| C | `src/CritterCards/Sealed/SellSealed.cs` | `SellSealedHandler` in the aggregate handler workflow, with an exclusive fetch, and the endpoint `POST /sales/sealed` |
| D | `src/CritterCards/Credit/SellForCredit.cs` | `SellSealedForCreditHandler` takes its two reasons from `SellSealedHandler` |
| E | `tests/CritterCards.Specs/StockSealedSpecs.cs` | Eight specs in Bobcat's step vocabulary, two of them HTTP |
| F | `tests/CritterCards.Specs/SellSealedSpecs.cs` | Six specs in Bobcat's step vocabulary, three of them HTTP, one of them the race |

**Then delete `Refused`.** Run this at the repo root. It removes the file and stages its removal.

```sh
git rm src/CritterCards/Refused.cs
```

**Then update the state page.** Run these two commands at the repo root. They are the state-page rewrite: each changes one row of the slice stages from Handed off to Green. The state page has no appendix; check 2's hash says whether the commands wrote what the freeze expects.

```sh
DOTNET_NOLOGO=1 DOTNET_CLI_TELEMETRY_OPTOUT=1 dotnet run scripts/state-page.cs -- stage "Stock sealed product" Green
DOTNET_NOLOGO=1 DOTNET_CLI_TELEMETRY_OPTOUT=1 dotnet run scripts/state-page.cs -- stage "Sell sealed product" Green
```

Commit the six files, the state page and the removal of `Refused.cs`, in one or more commits, staging by path.

**Then run the skills.** Once the files are placed and checks 1 to 8 have come out as below, run each of the five JasperFx AI skills that Constraints names over the files it names there, as a review. Log each run in the report, and report what each finds under Context. A finding changes no file.

**Done when.** Checks that are commands go into the report's Verified, each as the command and its full output, as the charter's Oracle requires. The rest are for the look-over to judge.
- Run every `dotnet` command with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set, so its output holds no first-run banner.
- Where a check names an exit code, show it as `$ echo $?` and its output, run in the same shell straight after the command.
- `BASE` is the hash of the base commit: the commit on `main` that adds this handoff. Use the hash itself, never a local `main`, which may be behind, and name it in the report.
- Where a check gives the lines a command must print, compare them with `diff --strip-trailing-cr`, so Windows line endings are not a difference.
- Checks 1 to 8 are commands, run at the repo root after the files are committed. Checks 9 to 11 are for the look-over.

1. `git diff --name-only BASE...HEAD` prints exactly these 9 paths, and nothing else: `docs/handoffs/box-4-pass-2-report.md`, `docs/state.md`, `src/CritterCards/Credit/SellForCredit.cs`, `src/CritterCards/Refused.cs`, `src/CritterCards/Sealed/SealedListing.cs`, `src/CritterCards/Sealed/SellSealed.cs`, `src/CritterCards/Sealed/StockSealed.cs`, `tests/CritterCards.Specs/SellSealedSpecs.cs`, `tests/CritterCards.Specs/StockSealedSpecs.cs`.
2. The command below prints exactly the hashes below it. `-t` makes Git Bash print two spaces before each path, as Linux does. A mismatch means a file is not its appendix, or the state page is not what the commands write. It is a stop, not a fix by hand.

```sh
sha256sum -t src/CritterCards/Sealed/SealedListing.cs src/CritterCards/Sealed/StockSealed.cs src/CritterCards/Sealed/SellSealed.cs src/CritterCards/Credit/SellForCredit.cs tests/CritterCards.Specs/StockSealedSpecs.cs tests/CritterCards.Specs/SellSealedSpecs.cs docs/state.md
```

```text
0d98a9ad859827d0c1679a2a0af07bed0c330f7b20d5b9e16fb05def12e0fb9f  src/CritterCards/Sealed/SealedListing.cs
df868490db77e0286ff69b102d90ad0c339ff1e80a31b1b061ac60dafa550ec1  src/CritterCards/Sealed/StockSealed.cs
1ce36e743a9edbf190cf0c7b2ab96b797f3ec04701b33c0b3cf149823aba13be  src/CritterCards/Sealed/SellSealed.cs
8d8daf5a0bec769a108b7898ce92a59f7c5973d0a46f40bf4cc351e4eef6b05d  src/CritterCards/Credit/SellForCredit.cs
b51813be23087ea39cfe703b7dd81539b2e7b6f740d6a7c9796543f6f35ea00a  tests/CritterCards.Specs/StockSealedSpecs.cs
3e8b298f1bd05019ad2e973ece5e438334b255746e5cfab2f47a1526d81d5e86  tests/CritterCards.Specs/SellSealedSpecs.cs
252c5cbbbf8c4de87362109b554769e19de18d626f3dd7de434a825e302b9eed  docs/state.md
```

3. `git diff --name-status BASE...HEAD -- src/CritterCards/Refused.cs` prints exactly `D	src/CritterCards/Refused.cs` (a tab between the two), and `git grep -nw Refused -- src tests` prints nothing and exits 1: the file is gone, and no tracked file under `src` or `tests` names the type.
4. `git diff -U0 BASE...HEAD -- docs/state.md | grep '^[-+]|'` prints exactly these four lines, in this order: the state page changed in the rows of the two slices, and nowhere else.

```text
-| Stock sealed product | `StockSealedSpecs` | Handed off |
+| Stock sealed product | `StockSealedSpecs` | Green |
-| Sell sealed product | `SellSealedSpecs` | Handed off |
+| Sell sealed product | `SellSealedSpecs` | Green |
```

5. `dotnet build CritterCards.slnx` exits 0, and its last lines say `0 Warning(s)` and `0 Error(s)`.
6. `dotnet test --solution CritterCards.slnx` exits 0, and its summary says `total: 76`, `failed: 0`, `succeeded: 76` and `skipped: 0`.
7. `dotnet test --solution CritterCards.slnx --output Detailed | grep -E '^(passed|skipped|failed) ' | sed 's/ (.*//' | sort` prints the 76 lines below. All pass. A name shows more than once where specs of different slices share it.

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

8. `dotnet run scripts/nuget-check.cs` exits 0 and prints the lines below. A line that differs only in a version NuGet gained since the freeze, stable or prerelease, is a finding when the check exits 0 and every floor is met. Name it under Context in the report, not as a numbered deviation. It is not a stop.

```text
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
```

9. The CI workflow ran on the pull request, and its check passed. The report names the run at the last commit pushed before its Summary was written, since a report cannot name the run that its own commit starts. The look-over names the run at the pull request's head.
10. The report is complete. After `## Projected spend` come this handoff's four headings (Task, Role, Context, Constraints), with what was done under each, and the skills log under Constraints. Then comes `## Summary`, with exactly `### Verified`, `### Deviations` and `### Spent against projected`. Verified holds every check that is a command, each as its command and output. Formatting this handoff does not specify (blank lines, commit messages, the pull request's title) is not a deviation.
11. A pull request is open from the branch to `main`. Its body is the report's Summary.

## Role

You are placing code and records for an owner who ruled every choice in them on cards, and whose yes on this handoff's pull request froze this code. Every word is given. Place it, check it, review it with the named skills, and report anything that did not go as written. Do not reword, reorder or improve anything in the appendices, and do not write behaviour beyond them: no other record, handler, endpoint, projection, setting or spec changes. A skill's finding is reported, not acted on. If a line looks wrong, place it as written and say so in a numbered deviation.

## Context

**Why this pass.** It reaches box 4's third good state on `docs/state.md`: stock sealed product and sell sealed product on Wolverine, each with an HTTP endpoint, in the aggregate handler workflow, and their specs green. It also carries the race fix to the one sale that pass 1 left without it.

**Decided before this pass.** All of these are in `docs/rulings.md` at the commit that adds this handoff.
- V2's plan: every slice on Wolverine, each command with an HTTP endpoint; chapter 2's two slices that run on Marten alone move in their own pass, after chapter 1's, and take up the JasperFx AI skills' newer idioms as they move.
- Erik's ruling that handlers use Wolverine's aggregate handler workflow, also called the decider pattern, wherever a slice's shape fits it, and the Critter Stack's own idioms and features in general.
- The ruling on the race, and box 4, pass 1's ruling that a sale fetches what it decides on with an exclusive fetch. Pass 1's report found, and its look-over carried forward, that sell sealed product still fetched its sealed listing without a lock, so a counter sale that raced a sale for store credit for the last pack lost with a 409. This pass makes the fix.
- Box 4, pass 1's rulings on how a moved slice is built and specified: `[WriteAggregate]`, `Validate` returning problem details, `[EmptyResponse]` for a 204, one `Evolve`, `ShopSpec`, `WhenInvoked`, `AnotherClerk`, and Bobcat's step vocabulary.
- Earlier rulings that still shape the code: a refused command is a 400 with problem details over HTTP and records nothing as a message; the specs' host, `ShopHost`, runs Wolverine as a mediator only.
- One card put to Erik while this handoff was drafted: none of the three views gets an HTTP endpoint in this pass, and a box 4, pass 3 gives all three GET endpoints. Erik picked it.
- The rulings this handoff proposes, which its freeze rules: how the two slices are built, the exclusive fetch for sell sealed product, the specs, the removal of `Refused`, and the stages, as below.

The pull request that adds this handoff also set Stock sealed product and Sell sealed product to Handed off. Those two rows read Handed off when this pass starts.

**How stock sealed product is built.** `StockSealedHandler` is a Wolverine handler in the aggregate handler workflow, a message handler and the endpoint `POST /stock/sealed`.
1. Wolverine fetches the sealed listing for writing by `SealedListingIdOf`, the id the command's game, set and kind give, through `[WriteAggregate]`'s `FromMethod`. A sealed listing not yet stocked is fetched as none (`Required = false`).
2. `Validate` refuses, in this order: a game the shop does not sell, a price of zero or less, a count under one, and a restock at another price than the sealed listing's. It returns problem details with the reason, and Wolverine stops there.
3. `Handle` returns one `SealedStocked`, which Wolverine appends to the sealed listing's stream before it saves.

Stock sealed product keeps a fetch without a lock: two clerks stocking the same sealed listing at once meet the version check, as stock singles does. No ruling covers that race, and no spec does.

**How sell sealed product is built.** `SellSealedHandler` is a Wolverine handler in the aggregate handler workflow, a message handler and the endpoint `POST /sales/sealed`.
1. Wolverine fetches the sealed listing by the command's `SealedListingId` with an exclusive fetch (`LoadStyle = ConcurrencyStyle.Exclusive`). A sealed listing never stocked is refused with "That sealed listing was never stocked." (`OnMissing.ProblemDetailsWith400`).
2. `Validate` refuses a sealed listing with none left, "None are left on that sealed listing.".
3. `Handle` returns one `SealedSold` at the sealed listing's price and the clock's time.

The two reasons are constants on `SellSealedHandler`, `NeverStocked` and `NoneLeft`. `SellSealedForCreditHandler` drops its own copy of the first, and its literal of the second, for them; its behaviour, endpoint and specs do not change, so Sell for store credit stays Green.

**How the race is fixed.** An exclusive fetch locks the sealed listing's stream until the sale's save. Both sales of sealed product now take that lock: the counter sale on its one stream, and the sale for store credit on the sealed listing first and the customer's store credit second. A second sale of the same sealed listing waits on the lock, then fetches what the first sale recorded, and its own `Validate` refuses it with its reason. A counter sale holds only one lock, so it can never wait on a sale that waits on it.

With the sealed listing fetched without a lock, the race spec fails: the loser is a 409 whose detail is "Unexpected starting version number for event stream '…', expected 1 but was 2", from the HTTP chain's built-in concurrency mapping on WolverineFx 7.0.1.

Box 4, pass 1's handoff said the two streams of a sale for store credit are "fetched one by one, in a fixed order". Its report read the generated code and found otherwise: Wolverine puts both exclusive fetches in one batched query, listing first and credit second, which runs its statements in order. The lock order holds, so the race fix stands; "one by one" was the wrong description.

How a refusal shows, for every command in this pass:
- Over HTTP, a refused command is a 400 whose problem details give the reason as their detail, and an accepted one is a 204 with no body.
- Sent as a message, a refused command records nothing and raises no exception.

**How `SealedListing` is folded.** `SealedListing` loses its `Create` and two `Apply` methods for one instance `Evolve(IEvent)`, the form `Listing` took in pass 1. The event that opens a sealed listing sets its id, game, kind and price, through `OpenedBy`, and no later one does; a restock adds its count, and a sale takes one off. Each case that reads fields binds its event and reads them, never the envelope's.

**How the specs run.** `StockSealedSpecs` and `SellSealedSpecs` each derive from `ShopSpec`, take `ShopHost` through `[ClassDataSource<ShopHost>(Shared = SharedType.PerTestSession)]`, and carry `[NotInParallel(SpecStore.NotInParallelKey)]`, as pass 1's three spec classes do. `ShopSpec`, `ShopHost`, `SpecStore` and `AnotherClerk` do not change.
- Givens are events (`GivenEvents`, `GivenNoEventsFor`), there is one act, `WhenInvoked` for a message and `WhenPosted` for HTTP, and the Thens are `ThenEvents`, `ThenNoEvents`, `ThenCommandRefused`, `ThenResponseIs` and `ThenRefusedWith`.
- Stock sealed product's specs said how many a sealed listing has on hand after it is opened and after a restock. They keep that, as `ThenAggregate<SealedListing>` with `Specify<SealedListing>().With(x => x.OnHand, …)`: only the count is judged. Pass 1's stock singles specs dropped the same check; here it stays, so a fold that loses a restock's count fails a spec.
- Each endpoint has one spec that it answers and one that it refuses with its reason.
- The race is "Refuses the sale that loses the race for the last pack": `AnotherClerk` holds the sealed listing's stream with its own sale of the last pack, so the spec's counter sale over HTTP waits, then is refused. The other clerk's sale is the same `SealedSold` whether it was rung up at the counter or for store credit, so the one spec covers both races the look-over named.

The specs added: two HTTP specs for stock sealed product, and two HTTP specs and the race for sell sealed product. The other 9 keep their names.

**Not in this pass.**
- No change to `global.json`, `Directory.Packages.props`, either `.csproj`, `CritterCards.slnx`, `Program.cs`, `EventStore.cs` or the CI workflow. No pin moves.
- None of these is touched: `Shop.cs`, `Kind.cs`, `SealedShelfListing.cs`, `ShelfListing.cs`, `TodaysSales.cs`, everything under `src/CritterCards/Singles/` and `src/CritterCards/TradeIns/`, `Customer.cs`, `StoreCredit.cs`, `ShopHost.cs`, `ShopSpec.cs`, `SpecStore.cs`, `AnotherClerk.cs`, and every spec class but the two of this pass.
- No view gets an HTTP endpoint; that is box 4, pass 3, as Erik ruled. `SealedShelfSpecs`, `ShelfListingSpecs` and `TodaysSalesSpecs` stay as they are.
- Trade in for store credit still appends to a customer's credit stream with `MartenOps.Append` and no fetch, so it takes no lock; pass 1's report named it. It stays with the cut list's row on chapter 3's idioms.
- The ledger on the state page is not touched; the coordinator adds box 4's sessions as Erik counts them.
- No change to `README.md`, `AGENTS.md`, `docs/charter.md`, `docs/constraints.md`, `docs/cut-list.md`, `docs/glossary.md`, `docs/rulings.md`, `docs/tooling-triggers.md` or `docs/handoffs/template.md`. The pull request that adds this handoff wrote this pass's rulings.
- The canvas is not touched here. When the slices go Green, the retrospective's thread brings chapter 2 in line, with the specs as named here.
- The open items on `docs/state.md` stay open.

**Checked before the freeze**, on 2026-12-12 UTC on Erik's PC, on SDK 11.0.101 with Docker 29.10.1. In a scratch clone of the branch that adds this handoff, these exact files were placed with the command above, `Refused.cs` removed and the state-page commands run as above. They gave every output above: the build had no warnings, and `dotnet test` reported 76 specs, all passing. The full suite then ran 20 more times in a row on the scratch copy these files were drafted in, 76 passing each time. `ShopSpec`, `ShopHost` and `SpecStore` do not change, so no longer run was needed.

Each of five changes made by hand, then undone, failed the specs that should catch it, so the specs can fail:
- Sell sealed product's sealed listing fetched without a lock failed the race spec: a 409 where a 400 was expected.
- `SealedListing.Evolve` setting a restock's count in place of adding it failed "Adds to a sealed listing", at its `ThenAggregate` step: 1 on hand where 3 were expected.
- `StockSealedHandler.Validate` without its check of a restock's price failed "Refuses a restock at another price" and "Refuses over http with its reason".
- `SellSealedHandler.Validate` without its check for none left failed "Refuses when none are left" and the race.
- `StockSealedHandler.Validate` taking a count of zero failed "Refuses a count under one".

**Findings while drafting**, none of which changes this pass:
- On Marten 10.0.1 the generated HTTP chains catch `JasperFx.Events.StreamLockedException`. `critterstack-troubleshooting-concurrency` says Marten's own type derives from `MartenException` until Marten 10; the generated code shows that move has landed.
- `wolverine-http-marten-integration` names `StreamMany<T>` and `StreamOne<T>`, which stream a Marten query's JSON straight to the response. They are candidates for pass 3's view endpoints.
- `marten-projections-single-stream` advises binding the event in every case of an `Evolve`. The `SealedSold` case binds nothing, as `Listing`'s `SingleSold` case does, and reads nothing from the envelope either, so the hazard the skill warns of does not arise.

**Skills run while drafting.** The JasperFx AI skills on Erik's PC, run by the thread that wrote this handoff. None was copied or committed.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 03:15:11 | `marten-aggregate-handler-workflow` | `StockSealed.cs`, `SellSealed.cs`, `SellForCredit.cs`, and the code Wolverine generates for `StockSealed` and `POST /sales/sealed` | Nothing | `[WriteAggregate]` with a returned event and a `Validate` on the loaded aggregate is the skill's preferred shape. `SealedListingId` on `SellSealed` matches the `{Aggregate}Id` convention; stock sealed product needs `FromMethod`. The generated code fetches with `FetchForWriting` for the stock and `FetchForExclusiveWriting` for the sale, as intended. |
| 03:15:46 | `critterstack-sdd-bobcat-authoring` | `StockSealedSpecs`, `SellSealedSpecs` | Nothing | Arrange with events, act once, pair a refusal with `ThenNoEvents`. `ThenAggregate` with `Specify<T>().With(...)` judges only the member named, so the on-hand check judges the count and nothing else. `ThenAggregate` returns a `Task` and must be awaited (BOBCAT043). |
| 03:18:23 | `critterstack-troubleshooting-concurrency` | `SellSealed.cs`, `SellForCredit.cs`, the race | Nothing | An optimistic loser is an `EventStreamUnexpectedMaxEventIdException`, a 409 through Wolverine.HTTP's mapping; a lock that cannot be taken is a `StreamLockedException`, which is not a `ConcurrencyException`. A counter sale that holds one lock cannot deadlock with a sale that takes two in a fixed order. |
| 03:18:27 | `marten-projections-single-stream` | `SealedListing.cs` | Nothing | One `Evolve` is the preferred form for new code; bind the payload in each case that reads it. `SealedListing` is aggregated live by each fetch, the lifecycle for a write-side aggregate. |
| 03:18:31 | `wolverine-http-marten-integration` | `StockSealed.cs`, `SellSealed.cs` | Nothing | Concrete event returns with `[EmptyResponse]`, `Validate` for the guards, `[WriteAggregate]` for a handler that is also a message handler, `OnMissing.ProblemDetailsWith400` with `MissingMessage` for a reason of the slice's own. `StreamMany<T>` and `StreamOne<T>` fit the views' GET endpoints in pass 3. |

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
- A skill review may read the code Wolverine generates, with `dotnet run --no-build --project src/CritterCards -- wolverine-diagnostics codegen-preview`, and `ConnectionStrings__Marten` set in the shell to a placeholder for a server that does not exist, writing the previews outside the repo. Box 4, pass 1 did so as a deviation; here it is allowed, and changes no file.
- Box 4, pass 1's report counted three commits on its branch where there were four. The report's "The record" counts every commit on the branch, its own last one included, from `git log --oneline BASE..HEAD` once that commit is made.

## Constraints

- Touch nothing this handoff does not name.
  - No behaviour beyond the appendices, and no change to any spec, the specs' host, `ShopSpec`, `SpecStore` or `AnotherClerk` beyond Appendices E and F.
  - No package reference or pin, no change to the CI workflow, no skill file and no `.claude/` folder.
  - No change to `README.md`, `AGENTS.md`, `docs/charter.md`, `docs/constraints.md`, `docs/cut-list.md`, `docs/glossary.md`, `docs/rulings.md`, `docs/tooling-triggers.md` or `docs/handoffs/template.md`.
  - `Refused.cs` is removed with the one `git rm` above. The two state-page commands are run once each, as above, and the state page is changed in no other way.
- Use the JasperFx AI skills this handoff names, only to review the frozen code once it is placed and checks 1 to 8 have come out as above:
  - `marten-aggregate-handler-workflow`, over `StockSealed.cs`, `SellSealed.cs` and `SellForCredit.cs`;
  - `critterstack-troubleshooting-concurrency`, over `SellSealed.cs`, `SellForCredit.cs` and `SellSealedSpecs.cs`;
  - `wolverine-http-marten-integration`, over `StockSealed.cs` and `SellSealed.cs`;
  - `marten-projections-single-stream`, over `SealedListing.cs`;
  - `critterstack-sdd-bobcat-authoring`, over `StockSealedSpecs.cs` and `SellSealedSpecs.cs`.

  Log each run in the report's skills log, under Constraints. A skill's finding is reported under Context; it changes no file. Never copy, upload or commit the skills.
- Do not edit this file. Do not merge. Commit messages and the pull request body carry no AI attribution.
- Every departure from this handoff, and every choice it left open, is one numbered deviation in the report.
- **Stop clause.** Stop if:
  - a check cannot run at all (no SDK, or Docker still not running once Erik has been asked);
  - a hash does not match after placing a file with the command above, or after running the state-page commands;
  - `Refused.cs` is still there, or something still uses it, as check 3 says;
  - the build or the specs do not come out as checks 5 to 7 say.

  To stop, finish the report's Summary with what you found, push the branch and open the pull request, so the stop arrives as a report. A failing CI check is reported, not fixed. A NuGet check that differs from check 8 is a finding, not a stop.
- If Docker Desktop is not running on Erik's PC, ask him in the thread to start it, and go on once it runs. That is not a stop.

---

## Appendix A — `src/CritterCards/Sealed/SealedListing.cs`

````csharp
using JasperFx.Events;

namespace CritterCards.Sealed;

/// <summary>
/// A sealed listing as stocking and selling decide on it: its game, kind and price, set by the SealedStocked
/// that opened it, and how many are on hand. A restock adds its count, and a sale takes one off.
/// </summary>
public sealed record SealedListing(Guid Id, string Game, Kind Kind, decimal Price, int OnHand)
{
    /// <summary>
    /// The sealed listing after one more of its events. Marten folds a sealed listing's stream with it, event by event,
    /// starting from an empty sealed listing, so the event that opens a sealed listing sets its id, game, kind and
    /// price, and no later one does.
    /// </summary>
    public SealedListing Evolve(IEvent e) => e.Data switch
    {
        SealedStocked stocked =>
            OpenedBy(stocked.SealedListingId, stocked.Game, stocked.Kind, stocked.Price)
                with { OnHand = OnHand + stocked.Count },
        SealedSold => this with { OnHand = OnHand - 1 },
        _ => this,
    };

    /// <summary>This sealed listing, opened with an id, a game, a kind and a price if no event has opened it yet.</summary>
    private SealedListing OpenedBy(Guid id, string game, Kind kind, decimal price) =>
        Game is null ? this with { Id = id, Game = game, Kind = kind, Price = price } : this;

    /// <summary>
    /// A sealed listing's id, derived from its game, set and kind, so the same three always give the
    /// same id: a name-based UUID, version 5 of RFC 9562, in a namespace of its own.
    /// </summary>
    public static Guid IdFor(string game, string set, Kind kind) =>
        NameBasedId.For(Namespace, $"{game}\n{set}\n{kind}");

    /// <summary>The namespace for sealed listing ids. Fixed for good: changing it changes every sealed listing's id.</summary>
    private static readonly Guid Namespace = new("a236ae13-b38f-4ed9-a590-772e52662d6b");
}
````

---

## Appendix B — `src/CritterCards/Sealed/StockSealed.cs`

````csharp
using Microsoft.AspNetCore.Mvc;
using Wolverine.Http;
using Wolverine.Marten;

namespace CritterCards.Sealed;

/// <summary>Slice 5: the clerk stocks sealed product, opening a sealed listing or adding to its count.</summary>
public sealed record StockSealed(
    string Game,
    string Set,
    Kind Kind,
    decimal Price,
    int Count);

public sealed record SealedStocked(
    Guid SealedListingId,
    string Game,
    string Set,
    Kind Kind,
    decimal Price,
    int Count);

/// <summary>
/// Handles StockSealed as a Wolverine message and as an HTTP endpoint, POST /stock/sealed, in Wolverine's aggregate
/// handler workflow. Wolverine fetches the sealed listing for writing, by the id its game, set and kind give, runs
/// Validate, then Handle, appends the event Handle returns, and saves. A sealed listing not yet stocked is fetched as
/// none, and the event opens it.
/// </summary>
public static class StockSealedHandler
{
    /// <summary>The sealed listing's id, derived from the command: Wolverine fetches the sealed listing by it.</summary>
    public static Guid SealedListingIdOf(StockSealed command) =>
        SealedListing.IdFor(command.Game, command.Set, command.Kind);

    /// <summary>Refuses with problem details, a 400 over HTTP with the reason as its detail, or lets the stock go on.</summary>
    public static ProblemDetails Validate(StockSealed command, SealedListing? listing)
    {
        var reason = command switch
        {
            _ when !Games.All.Contains(command.Game) => $"The shop does not sell {command.Game}.",
            { Price: <= 0m } => "A price must be more than zero.",
            { Count: < 1 } => "A count must be at least one.",
            _ when listing is not null && listing.Price != command.Price =>
                $"This sealed listing is priced at {listing.Price}; a restock must be too.",
            _ => null,
        };

        return reason is not null ? new ProblemDetails { Detail = reason, Status = 400 } : WolverineContinue.NoProblems;
    }

    [WolverinePost("/stock/sealed"), EmptyResponse]
    public static SealedStocked Handle(
        StockSealed command,
        [WriteAggregate(Required = false, FromMethod = nameof(SealedListingIdOf))] SealedListing? listing) =>
        new(SealedListingIdOf(command), command.Game, command.Set, command.Kind, command.Price, command.Count);
}
````

---

## Appendix C — `src/CritterCards/Sealed/SellSealed.cs`

````csharp
using Microsoft.AspNetCore.Mvc;
using Wolverine.Http;
using Wolverine.Marten;
using Wolverine.Persistence;

namespace CritterCards.Sealed;

/// <summary>Slice 7: the clerk sells one sealed product from a sealed listing, at the listing's price.</summary>
public sealed record SellSealed(Guid SealedListingId);

public sealed record SealedSold(
    Guid SealedListingId,
    string Game,
    Kind Kind,
    decimal Price,
    DateTimeOffset SoldAt);

/// <summary>
/// Handles SellSealed as a Wolverine message and as an HTTP endpoint, POST /sales/sealed, in Wolverine's aggregate
/// handler workflow. Wolverine fetches the sealed listing for writing and holds it until the sale is saved, refuses a
/// sealed listing never stocked, runs Validate, then Handle, appends the event Handle returns, and saves. A second sale
/// of the same sealed listing, at the counter or for store credit, waits for the first, then sees what the first left.
/// </summary>
public static class SellSealedHandler
{
    public const string NeverStocked = "That sealed listing was never stocked.";

    public const string NoneLeft = "None are left on that sealed listing.";

    /// <summary>Refuses with problem details, a 400 over HTTP with the reason as its detail, or lets the sale go on.</summary>
    public static ProblemDetails Validate(SealedListing listing) =>
        listing.OnHand < 1
            ? new ProblemDetails { Detail = NoneLeft, Status = 400 }
            : WolverineContinue.NoProblems;

    [WolverinePost("/sales/sealed"), EmptyResponse]
    public static SealedSold Handle(
        SellSealed command,
        [WriteAggregate(LoadStyle = ConcurrencyStyle.Exclusive, OnMissing = OnMissing.ProblemDetailsWith400, MissingMessage = NeverStocked)] SealedListing listing,
        TimeProvider clock) =>
        new(listing.Id, listing.Game, listing.Kind, listing.Price, clock.GetUtcNow());
}
````

---

## Appendix D — `src/CritterCards/Credit/SellForCredit.cs`

````csharp
using CritterCards.Sealed;
using CritterCards.Singles;
using JasperFx.Events;
using Microsoft.AspNetCore.Mvc;
using Wolverine.Http;
using Wolverine.Marten;
using Wolverine.Persistence;
using ConcurrencyStyle = Wolverine.Marten.ConcurrencyStyle;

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

/// <summary>What a sale for store credit does, whatever it sells.</summary>
public static class CreditSale
{
    /// <summary>The customer whose phone a sale is for: the id of their store credit stream.</summary>
    public static Guid CustomerIdOf(string phone) => Customer.IdFor(phone);

    /// <summary>Why the customer's store credit does not cover a price, or null if it does. A customer with none has $0.00.</summary>
    public static string? ShortfallOf(StoreCredit? credit, decimal price) =>
        (credit?.Balance ?? 0m) < price
            ? $"The customer's store credit does not cover the price, {price}."
            : null;

    /// <summary>Refuses with problem details, a 400 over HTTP with the reason as its detail, or lets the sale go on.</summary>
    public static ProblemDetails Refuse(string? reason) =>
        reason is not null ? new ProblemDetails { Detail = reason, Status = 400 } : WolverineContinue.NoProblems;
}

/// <summary>
/// Handles SellSingleForCredit as a Wolverine message and as an HTTP endpoint, POST /sales/single-for-credit, in
/// Wolverine's aggregate handler workflow. It fetches the listing, then the customer's store credit, each for exclusive
/// writing, so a second sale of either waits for this one to be saved and then decides on what it recorded. It saves
/// once, so the sale and the credit spent are recorded together or not at all.
/// </summary>
public static class SellSingleForCreditHandler
{
    public static Guid CustomerIdOf(SellSingleForCredit command) => CreditSale.CustomerIdOf(command.Phone);

    public static ProblemDetails Validate(Listing listing, StoreCredit? credit) =>
        CreditSale.Refuse(listing.OnHand < 1
            ? SellSingleHandler.NoneLeft
            : CreditSale.ShortfallOf(credit, listing.Price));

    [WolverinePost("/sales/single-for-credit"), EmptyResponse]
    public static void Handle(
        SellSingleForCredit command,
        [WriteAggregate(LoadStyle = ConcurrencyStyle.Exclusive,
            OnMissing = OnMissing.ProblemDetailsWith400, MissingMessage = SellSingleHandler.NeverStocked)]
        IEventStream<Listing> listing,
        [WriteAggregate(Required = false, LoadStyle = ConcurrencyStyle.Exclusive, FromMethod = nameof(CustomerIdOf))]
        IEventStream<StoreCredit> credit,
        TimeProvider clock)
    {
        var sold = listing.Aggregate!;
        var now = clock.GetUtcNow();
        listing.AppendOne(new SingleSold(sold.Id, sold.Game, sold.Price, now));
        credit.AppendOne(new StoreCreditSpent(credit.Id, sold.Price, now));
    }
}

/// <summary>
/// Handles SellSealedForCredit as a Wolverine message and as an HTTP endpoint, POST /sales/sealed-for-credit, as
/// SellSingleForCreditHandler handles a single.
/// </summary>
public static class SellSealedForCreditHandler
{
    public static Guid CustomerIdOf(SellSealedForCredit command) => CreditSale.CustomerIdOf(command.Phone);

    public static ProblemDetails Validate(SealedListing listing, StoreCredit? credit) =>
        CreditSale.Refuse(listing.OnHand < 1
            ? SellSealedHandler.NoneLeft
            : CreditSale.ShortfallOf(credit, listing.Price));

    [WolverinePost("/sales/sealed-for-credit"), EmptyResponse]
    public static void Handle(
        SellSealedForCredit command,
        [WriteAggregate(LoadStyle = ConcurrencyStyle.Exclusive,
            OnMissing = OnMissing.ProblemDetailsWith400, MissingMessage = SellSealedHandler.NeverStocked)]
        IEventStream<SealedListing> listing,
        [WriteAggregate(Required = false, LoadStyle = ConcurrencyStyle.Exclusive, FromMethod = nameof(CustomerIdOf))]
        IEventStream<StoreCredit> credit,
        TimeProvider clock)
    {
        var sold = listing.Aggregate!;
        var now = clock.GetUtcNow();
        listing.AppendOne(new SealedSold(sold.Id, sold.Game, sold.Kind, sold.Price, now));
        credit.AppendOne(new StoreCreditSpent(credit.Id, sold.Price, now));
    }
}
````

---

## Appendix E — `tests/CritterCards.Specs/StockSealedSpecs.cs`

````csharp
using Bobcat;
using Bobcat.TUnit;
using CritterCards.Sealed;

namespace CritterCards.Specs;

/// <summary>
/// Stock sealed product runs on the shop's host, in Bobcat's step vocabulary. Each spec sends its command through
/// Wolverine, as a message, and the last two post it to the HTTP endpoint. Over the bus a refused stock records nothing;
/// over HTTP it is a 400 with its reason.
/// </summary>
[BobcatFeature("Stock sealed product"), BobcatScenario]
[BobcatSlice(SliceType = typeof(StockSealed), Chapter = "Sealed product")]
[NotInParallel(SpecStore.NotInParallelKey)]
[ClassDataSource<ShopHost>(Shared = SharedType.PerTestSession)]
public class StockSealedSpecs(ShopHost shop) : ShopSpec(shop)
{
    private static readonly Guid WildwoodBox = SealedListing.IdFor(Games.Thicket, "Wildwood", Kind.BoosterBox);

    private static StockSealed Stock(string game, decimal price, int count) =>
        new(game, "Wildwood", Kind.BoosterBox, price, count);

    private static SealedStocked Stocked(decimal price, int count) =>
        new(WildwoodBox, Games.Thicket, "Wildwood", Kind.BoosterBox, price, count);

    private static Specified<SealedListing> WithOnHand(int onHand) => Specify<SealedListing>().With(x => x.OnHand, onHand);

    [Test]
    public async Task Opens_a_sealed_listing()
    {
        await GivenNoEventsFor<SealedListing>(WildwoodBox);

        await WhenInvoked(Stock(Games.Thicket, 110.00m, 2));

        ThenEvents(Stocked(110.00m, 2));
        await ThenAggregate<SealedListing>(WildwoodBox, WithOnHand(2));
    }

    [Test]
    public async Task Adds_to_a_sealed_listing()
    {
        await GivenEvents<SealedListing>(WildwoodBox, Stocked(110.00m, 2));

        await WhenInvoked(Stock(Games.Thicket, 110.00m, 1));

        ThenEvents(Stocked(110.00m, 1));
        await ThenAggregate<SealedListing>(WildwoodBox, WithOnHand(3));
    }

    [Test]
    public async Task Refuses_a_price_of_zero_or_less()
    {
        await GivenNoEventsFor<SealedListing>(WildwoodBox);

        await WhenInvoked(Stock(Games.Thicket, 0.00m, 2));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_count_under_one()
    {
        await GivenNoEventsFor<SealedListing>(WildwoodBox);

        await WhenInvoked(Stock(Games.Thicket, 110.00m, 0));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_game_the_shop_does_not_sell()
    {
        await WhenInvoked(Stock("Driftmoor", 110.00m, 2));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_restock_at_another_price()
    {
        await GivenEvents<SealedListing>(WildwoodBox, Stocked(110.00m, 2));

        await WhenInvoked(Stock(Games.Thicket, 120.00m, 1));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Answers_over_http()
    {
        await GivenNoEventsFor<SealedListing>(WildwoodBox);

        await WhenPosted(Stock(Games.Thicket, 110.00m, 2), "/stock/sealed");

        ThenResponseIs(204);
        ThenEvents(Stocked(110.00m, 2));
    }

    [Test]
    public async Task Refuses_over_http_with_its_reason()
    {
        await GivenEvents<SealedListing>(WildwoodBox, Stocked(110.00m, 2));

        await WhenPosted(Stock(Games.Thicket, 120.00m, 1), "/stock/sealed");

        ThenResponseIs(400);
        ThenRefusedWith("This sealed listing is priced at 110.00; a restock must be too.");
        ThenNoEvents();
    }
}
````

---

## Appendix F — `tests/CritterCards.Specs/SellSealedSpecs.cs`

````csharp
using Bobcat;
using Bobcat.TUnit;
using CritterCards.Sealed;

namespace CritterCards.Specs;

/// <summary>
/// Sell sealed product runs on the shop's host, in Bobcat's step vocabulary. Each spec sends its command through
/// Wolverine, as a message, and the last three post it to the HTTP endpoint. Over the bus a refused sale records
/// nothing; over HTTP it is a 400 with its reason, the sale that loses the race for a sealed listing's last pack included.
/// </summary>
[BobcatFeature("Sell sealed product"), BobcatScenario]
[BobcatSlice(SliceType = typeof(SellSealed), Chapter = "Sealed product")]
[NotInParallel(SpecStore.NotInParallelKey)]
[ClassDataSource<ShopHost>(Shared = SharedType.PerTestSession)]
public class SellSealedSpecs(ShopHost shop) : ShopSpec(shop)
{
    private static readonly Guid WildwoodPack = SealedListing.IdFor(Games.Thicket, "Wildwood", Kind.BoosterPack);

    private static SealedStocked Stocked(int count) =>
        new(WildwoodPack, Games.Thicket, "Wildwood", Kind.BoosterPack, 4.50m, count);

    private static SealedSold Sold() => new(WildwoodPack, Games.Thicket, Kind.BoosterPack, 4.50m, ShopHost.Now);

    [Test]
    public async Task Sells_one_at_the_listings_price()
    {
        await GivenEvents<SealedListing>(WildwoodPack, Stocked(3));

        await WhenInvoked(new SellSealed(WildwoodPack));

        ThenEvents(Sold());
    }

    [Test]
    public async Task Refuses_when_none_are_left()
    {
        await GivenEvents<SealedListing>(WildwoodPack, Stocked(1), Sold());

        await WhenInvoked(new SellSealed(WildwoodPack));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_sealed_listing_never_stocked()
    {
        await GivenNoEventsFor<SealedListing>(WildwoodPack);

        await WhenInvoked(new SellSealed(WildwoodPack));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Answers_over_http()
    {
        await GivenEvents<SealedListing>(WildwoodPack, Stocked(3));

        await WhenPosted(new SellSealed(WildwoodPack), "/sales/sealed");

        ThenResponseIs(204);
        ThenEvents(Sold());
    }

    [Test]
    public async Task Refuses_over_http_with_its_reason()
    {
        await GivenNoEventsFor<SealedListing>(WildwoodPack);

        await WhenPosted(new SellSealed(WildwoodPack), "/sales/sealed");

        ThenResponseIs(400);
        ThenRefusedWith("That sealed listing was never stocked.");
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_the_sale_that_loses_the_race_for_the_last_pack()
    {
        await GivenEvents<SealedListing>(WildwoodPack, Stocked(1));

        await using (await AnotherClerk.Records<SealedListing>(WildwoodPack, Sold()))
            await WhenPosted(new SellSealed(WildwoodPack), "/sales/sealed");

        ThenResponseIs(400);
        ThenRefusedWith("None are left on that sealed listing.");
        ThenNoEvents();
    }
}
````

---

## Report skeleton

The pass writes `docs/handoffs/box-4-pass-2-report.md` in this form. Plan and Projected spend are committed before the work starts; the rest is written after it.

````markdown
# Box 4 · pass 2 — report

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
