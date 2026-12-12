# Box 4 · pass 1 — chapter 1 on Wolverine, green

*Drafted 2026-12-11 on Erik's PC, after v2's plan merged (pull request 30) and the pins moved to JasperFx's releases (pull request 29), with two cards put to Erik while it was drafted. Frozen when it merges to `main` on Erik's yes. Not edited after that; a revised handoff is a new file. Branch: `box-4/pass-1-chapter-1-on-wolverine`. Base: `main` at the commit that adds this file. What `AGENTS.md` and `docs/rulings.md` say stands; this handoff names only how its pass differs.*

## Task

Move chapter 1's two slices that run on Marten alone onto Wolverine, and fix the race for the last copy and for store credit.
- Stock singles and sell a single become Wolverine handlers in the aggregate handler workflow, each a message handler and an endpoint: `POST /stock/singles` and `POST /sales/single`.
- `Listing` is folded with one `Evolve`.
- Chapter 3's two sales for store credit move to the same workflow, as Erik's card on the idioms has it.
- Every sale fetches what it decides on with an exclusive fetch, so a sale that loses the race for a listing's last copy, or for a customer's store credit, is refused with its reason: a 400 over HTTP, and nothing recorded as a message.
- The specs of the three slices are written in Bobcat's step vocabulary, on a new shared base, `ShopSpec`, with one spec for each race.
- WolverineFx.Bobcat.Http is pinned and referenced from the spec project, and TUnit moves to 1.91.2.

When the pass is done:
- The 27 specs of the three slices pass: the 18 there were, rewritten, and 9 more.
- The 44 other specs that passed before stay green, 71 in all.
- No spec is skipped.
- Stock singles, Sell a single and Sell for store credit move to Green with the state-page rewrite.

This pass is mechanical. Every file it writes is given below, word for word, and every check below was run on these exact files before the freeze.

**First:** commit `docs/handoffs/box-4-pass-1-report.md` holding only `## Plan` and `## Projected spend` (the seven currencies that the glossary's "Spend" names). Box 3, pass 2 built three slices the same way; project from its report.

**Then check Docker.** This pass runs in a Remote Control session on Erik's PC, in `C:\Code\CritterCards`. Every command in this handoff runs there in Git Bash, at the repo root. The specs need a running Docker engine, because Testcontainers starts PostgreSQL in it; Docker Desktop provides it on Erik's PC. Run:

```sh
docker info --format '{{.ServerVersion}}'
```

It prints a version number. If it prints an error, ask Erik in the thread to start Docker Desktop, and go on once it runs. That is not a stop. Do not install or reconfigure Docker.

**Then place the files.** Each appendix holds one file's full text, between a line of four backticks with a language tag and the next line of four backticks. Run the command below at the repo root, as a shell command at the prompt, once for each appendix, with `X` the appendix letter and `FILE` the file's path. Appendices G and H are new files; every other appendix replaces a file already there. Run no `dotnet new`, `dotnet add` or `dotnet sln` command, and write no script file.

```sh
awk -v h="## Appendix X " 'index($0,h)==1{f=1;next} f&&/^````/{if(o)exit;o=1;next} f&&o{print}' docs/handoffs/box-4-pass-1.md > FILE
```

| Appendix | File | Change |
|---|---|---|
| A | `Directory.Packages.props` | Pins WolverineFx.Bobcat.Http at 7.0.1, and moves TUnit from 1.91.1 to 1.91.2 |
| B | `tests/CritterCards.Specs/CritterCards.Specs.csproj` | References WolverineFx.Bobcat.Http |
| C | `src/CritterCards/Singles/Listing.cs` | One `Evolve` in place of `Create` and `Apply` |
| D | `src/CritterCards/Singles/StockSingles.cs` | `StockSinglesHandler` in the aggregate handler workflow, and the endpoint `POST /stock/singles` |
| E | `src/CritterCards/Singles/SellSingle.cs` | `SellSingleHandler` in the aggregate handler workflow, with an exclusive fetch, and the endpoint `POST /sales/single` |
| F | `src/CritterCards/Credit/SellForCredit.cs` | Both sales for store credit in the aggregate handler workflow, each with two exclusive fetches |
| G | `tests/CritterCards.Specs/ShopSpec.cs` | New: the shared base of the three spec classes below |
| H | `tests/CritterCards.Specs/AnotherClerk.cs` | New: a second clerk's sale, for the race specs |
| I | `tests/CritterCards.Specs/StockSinglesSpecs.cs` | Eight specs in Bobcat's step vocabulary, two of them HTTP |
| J | `tests/CritterCards.Specs/SellSingleSpecs.cs` | Six specs in Bobcat's step vocabulary, three of them HTTP, one of them the race |
| K | `tests/CritterCards.Specs/SellForCreditSpecs.cs` | Thirteen specs in Bobcat's step vocabulary, six of them HTTP, two of them races |

**Then update the state page.** Run these three commands at the repo root. They are the state-page rewrite: each changes one row of the slice stages from Handed off to Green. The state page has no appendix; check 2's hash says whether the commands wrote what the freeze expects.

```sh
DOTNET_NOLOGO=1 DOTNET_CLI_TELEMETRY_OPTOUT=1 dotnet run scripts/state-page.cs -- stage "Stock singles" Green
DOTNET_NOLOGO=1 DOTNET_CLI_TELEMETRY_OPTOUT=1 dotnet run scripts/state-page.cs -- stage "Sell a single" Green
DOTNET_NOLOGO=1 DOTNET_CLI_TELEMETRY_OPTOUT=1 dotnet run scripts/state-page.cs -- stage "Sell for store credit" Green
```

Commit the twelve files, in one or more commits, staging by path.

**Then run the skills.** Once the files are placed and checks 1 to 7 have come out as below, run each of the five JasperFx AI skills that Constraints names over the files it names there, as a review. Log each run in the report, and report what each finds under Context. A finding changes no file.

**Done when.** Checks that are commands go into the report's Verified, each as the command and its full output, as the charter's Oracle requires. The rest are for the look-over to judge.
- Run every `dotnet` command with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set, so its output holds no first-run banner.
- Where a check names an exit code, show it as `$ echo $?` and its output, run in the same shell straight after the command.
- `BASE` is the hash of the base commit: the commit on `main` that adds this handoff. Use the hash itself, never a local `main`, which may be behind, and name it in the report.
- Where a check gives the lines a command must print, compare them with `diff --strip-trailing-cr`, so Windows line endings are not a difference.
- Checks 1 to 7 are commands, run at the repo root after the files are committed. Checks 8 to 10 are for the look-over.

1. `git diff --name-only BASE...HEAD` prints exactly these 13 paths, and nothing else: `Directory.Packages.props`, `docs/handoffs/box-4-pass-1-report.md`, `docs/state.md`, `src/CritterCards/Credit/SellForCredit.cs`, `src/CritterCards/Singles/Listing.cs`, `src/CritterCards/Singles/SellSingle.cs`, `src/CritterCards/Singles/StockSingles.cs`, `tests/CritterCards.Specs/AnotherClerk.cs`, `tests/CritterCards.Specs/CritterCards.Specs.csproj`, `tests/CritterCards.Specs/SellForCreditSpecs.cs`, `tests/CritterCards.Specs/SellSingleSpecs.cs`, `tests/CritterCards.Specs/ShopSpec.cs`, `tests/CritterCards.Specs/StockSinglesSpecs.cs`.
2. The command below prints exactly the hashes below it. `-t` makes Git Bash print two spaces before each path, as Linux does. A mismatch means a file is not its appendix, or the state page is not what the commands write. It is a stop, not a fix by hand.

```sh
sha256sum -t Directory.Packages.props tests/CritterCards.Specs/CritterCards.Specs.csproj src/CritterCards/Singles/Listing.cs src/CritterCards/Singles/StockSingles.cs src/CritterCards/Singles/SellSingle.cs src/CritterCards/Credit/SellForCredit.cs tests/CritterCards.Specs/ShopSpec.cs tests/CritterCards.Specs/AnotherClerk.cs tests/CritterCards.Specs/StockSinglesSpecs.cs tests/CritterCards.Specs/SellSingleSpecs.cs tests/CritterCards.Specs/SellForCreditSpecs.cs docs/state.md
```

```text
c826fe92e6c4882b20965bdab178798f1505fd4da50e8d965fb111cc2e8ecdfa  Directory.Packages.props
d666669fc3ffe0e7daff550a267f7b7fbbd457f40ecfb49b3557556b1675307a  tests/CritterCards.Specs/CritterCards.Specs.csproj
1720da9bfbfac9a63c1f66764565cef245d03de9c0efc8049827be67690c5a10  src/CritterCards/Singles/Listing.cs
885641f50375121940b2a6918786acb55a74d66c5f60b92a6cc65dc869dc30be  src/CritterCards/Singles/StockSingles.cs
bab517fc42649cf2c3f518ee911504b1e6aef63bc30bd8c9451f9022b078c742  src/CritterCards/Singles/SellSingle.cs
68e21a1aae547ddff2831e0f657de03d481ff30b374ab095e599f5c1bb83483f  src/CritterCards/Credit/SellForCredit.cs
d088e9627ac185c010543e0f3397135361138147e5e3e50b668667f44f291dfa  tests/CritterCards.Specs/ShopSpec.cs
682d5d3e824ee7e119e765df47111f9b30cbc0197a2555864fdf2a39c2996d8f  tests/CritterCards.Specs/AnotherClerk.cs
5cf6a309b1a2242a489fe883e0285afe5cc927c8ab16c63715ecc6f29247c98d  tests/CritterCards.Specs/StockSinglesSpecs.cs
6ed30e8ee7c9a5cb94ce660cd27206647d54fb15ee29586d16f6b7bad1938eb3  tests/CritterCards.Specs/SellSingleSpecs.cs
6ed815a42fe74456f9db457da7857ab97b71c75224a5068a97e6fdf0dd2350b6  tests/CritterCards.Specs/SellForCreditSpecs.cs
252c5cbbbf8c4de87362109b554769e19de18d626f3dd7de434a825e302b9eed  docs/state.md
```

3. `git diff -U0 BASE...HEAD -- docs/state.md | grep '^[-+]|'` prints exactly these six lines, in this order: the state page changed in the rows of the three slices, and nowhere else. The rows are not next to each other on the page, so `git diff` prints each row's old line and then its new one, row by row.

```text
-| Stock singles | `StockSinglesSpecs` | Handed off |
+| Stock singles | `StockSinglesSpecs` | Green |
-| Sell a single | `SellSingleSpecs` | Handed off |
+| Sell a single | `SellSingleSpecs` | Green |
-| Sell for store credit | `SellForCreditSpecs` | Handed off |
+| Sell for store credit | `SellForCreditSpecs` | Green |
```

4. `dotnet build CritterCards.slnx` exits 0, and its last lines say `0 Warning(s)` and `0 Error(s)`.
5. `dotnet test --solution CritterCards.slnx` exits 0, and its summary says `total: 71`, `failed: 0`, `succeeded: 71` and `skipped: 0`.
6. `dotnet test --solution CritterCards.slnx --output Detailed | grep -E '^(passed|skipped|failed) ' | sed 's/ (.*//' | sort` prints the 71 lines below. All pass. A name shows more than once where specs of different slices share it.

```text
passed Adds_to_a_listing
passed Adds_to_a_listing
passed Adds_to_a_sealed_listing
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
passed Refuses_sealed_product_over_http_with_its_reason
passed Refuses_sealed_product_when_none_are_left
passed Refuses_sealed_product_when_the_credit_is_short
passed Refuses_the_sale_that_loses_the_race_for_the_customers_credit
passed Refuses_the_sale_that_loses_the_race_for_the_last_copy
passed Refuses_the_sale_that_loses_the_race_for_the_last_copy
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

8. The CI workflow ran on the pull request, and its check passed. The report names the run at the last commit pushed before its Summary was written, since a report cannot name the run that its own commit starts. The look-over names the run at the pull request's head.
9. The report is complete. After `## Projected spend` come this handoff's four headings (Task, Role, Context, Constraints), with what was done under each, and the skills log under Constraints. Then comes `## Summary`, with exactly `### Verified`, `### Deviations` and `### Spent against projected`. Verified holds every check that is a command, each as its command and output. Formatting this handoff does not specify (blank lines, commit messages, the pull request's title) is not a deviation.
10. A pull request is open from the branch to `main`. Its body is the report's Summary.

## Role

You are placing code and records for an owner who ruled every choice in them on cards, and whose yes on this handoff's pull request froze this code. Every word is given. Place it, check it, review it with the named skills, and report anything that did not go as written. Do not reword, reorder or improve anything in the appendices, and do not write behaviour beyond them: no other record, handler, endpoint, projection, setting or spec changes. A skill's finding is reported, not acted on. If a line looks wrong, place it as written and say so in a numbered deviation.

## Context

**Why this pass.** It reaches box 4's second good state on `docs/state.md`: stock singles and sell a single on Wolverine, each with an HTTP endpoint, in the aggregate handler workflow, and their specs green, with a sale that loses the race for a listing's last copy, or for a customer's store credit, refused with its reason, for sell a single and for chapter 3's two sales for store credit.

**Decided before this pass.** All of these are in `docs/rulings.md` at the commit that adds this handoff.
- V2's plan: every slice on Wolverine, each command with an HTTP endpoint; chapter 1's two slices move first, in one pass, and take up the JasperFx AI skills' newer idioms as they move.
- Erik's ruling that handlers use Wolverine's aggregate handler workflow, also called the decider pattern, wherever a slice's shape fits it, and the Critter Stack's own idioms and features in general.
- The ruling on the race: a sale that loses it is refused with its reason as a 400, not shown the event store's own exception; this pass makes the fix, and its handoff picks the Wolverine mechanism, checked with the skills.
- TUnit moves from 1.91.1 to 1.91.2 in this pass.
- Earlier rulings that still shape the code: the endpoints answer an accepted command with a 204 and no body; a refused command is a 400 with problem details over HTTP and records nothing as a message; the specs' host, `ShopHost`, runs Wolverine as a mediator only.
- Two cards put to Erik while this handoff was drafted:
  - Chapter 3's two sales for store credit take the newer idioms in this pass, and trade in for store credit and see store credit stay as they are, with the cut list's row on the idioms. It is in `docs/rulings.md` as the option Claude recommended. If Erik picks another, this handoff is revised before it is frozen.
  - Whether the decider ruling keeps its gloss, "in preference to hand-written code". Whatever Erik picks changes the ruling's words only, and no file of this pass.
- The rulings this handoff proposes, which its freeze rules: the exclusive fetch, how the two slices are built, the specs' base and races, the new pin, and the stages, as below.

The pull request that adds this handoff also set Stock singles, Sell a single and Sell for store credit to Handed off. Those three rows read Handed off when this pass starts.

**How stock singles is built.** `StockSinglesHandler` is a Wolverine handler in the aggregate handler workflow, a message handler and the endpoint `POST /stock/singles`.
1. Wolverine fetches the listing for writing by `ListingIdOf`, the id the command's game, card, set, finish and condition give, through `[WriteAggregate]`'s `FromMethod`. A listing not yet stocked is fetched as none (`Required = false`).
2. `Validate` refuses, in this order: a game the shop does not sell, a price of zero or less, a count under one, and a restock at another price than the listing's. It returns problem details with the reason, and Wolverine stops there.
3. `Handle` returns one `SinglesStocked`, which Wolverine appends to the listing's stream before it saves.

Stock singles keeps an optimistic fetch: two clerks stocking the same listing at once meet the version check, as before. No ruling covers that race, and no spec does.

**How sell a single is built.** `SellSingleHandler` is a Wolverine handler in the aggregate handler workflow, a message handler and the endpoint `POST /sales/single`.
1. Wolverine fetches the listing by the command's `ListingId` with an exclusive fetch (`LoadStyle = ConcurrencyStyle.Exclusive`). A listing never stocked is refused with "That listing was never stocked." (`OnMissing.ProblemDetailsWith400`).
2. `Validate` refuses a listing with none left, "None are left on that listing.".
3. `Handle` returns one `SingleSold` at the listing's price and the clock's time.

**How the sales for store credit are built.** `SellSingleForCreditHandler` and `SellSealedForCreditHandler` keep their endpoints, `POST /sales/single-for-credit` and `POST /sales/sealed-for-credit`, and move to the aggregate handler workflow.
1. Wolverine fetches the listing or sealed listing by the command's id, then the customer's store credit by `CustomerIdOf`, the customer id the command's phone gives, each as an `IEventStream` with an exclusive fetch. A listing never stocked is refused with the counter sale's own reason. A customer with no store credit is fetched as none, which has $0.00.
2. `Validate` refuses a listing with none left, then a sale the credit does not cover.
3. `Handle` appends the same `SingleSold` or `SealedSold` as a counter sale, and `StoreCreditSpent` to the credit stream, and Wolverine saves both at once.

`CreditSale` keeps `ShortfallOf` and `Refuse`, now over the `StoreCredit` document, and gains `CustomerIdOf`. The two records that bundled a sale's streams, `SingleForCredit` and `SealedForCredit`, are gone. `ConcurrencyStyle` is named by an alias in the file, since `JasperFx.Events`, which `IEventStream` needs, has a type of the same name.

**How the race is fixed.** An exclusive fetch locks the stream until the sale's save. A second sale of the same stream waits on the lock, then fetches what the first sale recorded, and its own `Validate` refuses it with its reason. Every sale fetches its listing first and the customer's store credit second, so two sales can never each wait on the other. The mechanism was picked with the skills, as the race ruling asks:
- `marten-aggregate-handler-workflow` and `critterstack-troubleshooting-concurrency` name three ways. Mapping the event store's exception to a 409 keeps the race a failure, not a refusal with its reason. A retry policy on the version check is for messages; the skills give none for an HTTP endpoint. An exclusive fetch makes the loser decide again on fresh state, on both surfaces.
- `FetchManyForWriting` has no exclusive form, so the two streams of a sale for store credit are fetched one by one, in a fixed order.

With the listing fetched optimistically, the race spec of sell a single fails: the loser is a 409 with the event store's message as its detail. It is a 409, not the 500 the cut list's row said, on WolverineFx 7.0.1 with no mapping configured.

How a refusal shows, for every command in this pass:
- Over HTTP, a refused command is a 400 whose problem details give the reason as their detail, and an accepted one is a 204 with no body.
- Sent as a message, a refused command records nothing and raises no exception.

**How `Listing` is folded.** `Listing` loses its two `Create` and three `Apply` methods for one instance `Evolve(IEvent)`, which Marten's source generator folds the listing's stream with, from an empty listing. The event that opens a listing sets its id, game and price, through `OpenedBy`, and no later one does; a restock or trade-in adds its count, and a sale takes one off. Each case binds its event and reads its fields, never the envelope's. A static `Evolve(Listing?, IEvent)`, the form `marten-projections-single-stream` shows, did not build: the generator calls `Evolve` on an instance, error CS7036. Trade-ins still fetch `Listing` with `TradeIn.Fetch`, unchanged.

**How the specs run.** `StockSinglesSpecs`, `SellSingleSpecs` and `SellForCreditSpecs` each derive from `ShopSpec`, take `ShopHost`, and carry `[NotInParallel(SpecStore.NotInParallelKey)]`, as before.
- `ShopSpec` derives from WolverineFx.Bobcat.Http's `WolverineHttpSpec`, on `ShopHost`'s Alba host. It empties the store before each spec with Bobcat's `ResetAsync`.
- A spec is written in Bobcat's step vocabulary: Givens as events (`GivenEvents`, `GivenEventsOn`, `GivenNoEventsFor`), one act, and Thens (`ThenEvents`, `ThenEventsOn`, `ThenNoEvents`, `ThenCommandRefused`, `ThenResponseIs`, `ThenRefusedWith`). The steps replace the comments and the TUnit asserts on `SpecStore`.
- A message spec acts with `ShopSpec.WhenInvoked`: Wolverine handles the command in process, inside a tracked session. Bobcat's own `WhenReceived` sends the command, which a mediator-only host refuses: "This operation is not allowed with Wolverine is bootstrapped in MediatorOnly mode". `WhenInvoked` carries Bobcat's attributes for a command and a message trigger, so the Event Model still sees the command.
- An HTTP spec acts with `WhenPosted`. Each endpoint has one spec that it answers and one that it refuses with its reason; sell for store credit has them for both endpoints.
- `ShopSpec` fails a spec whose steps found a wrong, in an `[After(Test)]` hook. Bobcat.TUnit 1.3.7 does not: TUnit reports such a spec as passed, with Bobcat's "FAILED" only in its output. This was seen on TUnit 1.91.2, 1.91.1 and 1.74.0, the version Bobcat.TUnit 1.3.7 is built against.
- A race spec holds a second clerk's sale open, with `AnotherClerk`: it fetches the stream exclusively on `SpecStore`'s store, appends its events, and saves only once PostgreSQL shows a lock waiting, so the spec's own sale is sure to lose. The races are "Refuses the sale that loses the race for the last copy", for sell a single and for a single for store credit, and "Refuses the sale that loses the race for the customers credit", for sealed product for store credit.

The specs added: two HTTP specs for stock singles; two HTTP specs and the race for sell a single; and, for sell for store credit, a refusal over HTTP for each endpoint and its two races. Sell for store credit's two "Answers over http" specs no longer post a refused sale after the accepted one, since each spec acts once; the refusals are specs of their own.

**Not in this pass.**
- No change to `global.json`, `src/CritterCards/CritterCards.csproj`, `CritterCards.slnx`, `Program.cs`, `EventStore.cs` or the CI workflow. No pin moves but the two in Appendix A.
- None of these is touched: `Shop.cs`, `Refused.cs`, which sealed product's handlers still throw, `ShelfListing.cs`, `TodaysSales.cs`, everything under `src/CritterCards/Sealed/` and `src/CritterCards/TradeIns/`, `Customer.cs`, `StoreCredit.cs`, `ShopHost.cs`, `SpecStore.cs`, and every spec class but the three of this pass.
- `StoreCreditProjection` keeps its workaround for JasperFx/marten#6275.
- The ledger on the state page is not touched; the coordinator adds box 4's sessions as Erik counts them.
- No change to `README.md`, `AGENTS.md`, `docs/charter.md`, `docs/constraints.md`, `docs/cut-list.md`, `docs/glossary.md`, `docs/rulings.md`, `docs/tooling-triggers.md` or `docs/handoffs/template.md`. The pull request that adds this handoff wrote this pass's rulings and terms.
- The canvas is not touched here. When the slices go Green, the retrospective's thread brings chapters 1 and 3 in line, with the specs as named here.
- The open items on `docs/state.md` stay open.

**Checked before the freeze**, on 2026-12-12 UTC on Erik's PC, on SDK 11.0.101 with Docker 29.10.1. In a scratch clone of the branch that adds this handoff, these exact files were placed with the command above and the state-page commands run as above. They gave every output above: the build had no warnings, and `dotnet test` reported 71 specs, all passing. `ShopSpec` is a new base the specs share, so the full suite then ran 20 more times in a row in that clone, 71 passing each time, with no Bobcat step failing in any run; before that it had run 20 times in a row on the scratch copy these files were drafted in, with the same result.

Each of seven changes made by hand, then undone, failed the specs that should catch it, so the specs can fail:
- Sell a single's listing fetched optimistically failed its race spec: a 409 where a 400 was expected.
- A single for store credit's listing fetched optimistically failed its race for the last copy.
- Sealed product for store credit's credit fetched optimistically failed its race for the customer's credit.
- `CreditSale.ShortfallOf` never short failed both refusals of a short credit, both refusals over HTTP, and the race for the customer's credit.
- `SellSingleForCreditHandler.Validate` without its check for none left failed "Refuses when none are left" and the race for the last copy.
- `StockSinglesHandler.Validate` without its check of a restock's price failed "Refuses a restock at another price" and "Refuses over http with its reason".
- `SellSingleHandler.Validate` without its check for none left failed "Refuses when none are left" and the race for the last copy.

**Findings while drafting**, none of which changes this pass:
- Bobcat.TUnit 1.3.7 reports a spec as passed when its steps gathered wrongs, as **How the specs run** says. It is a false green in Bobcat's TUnit adapter, for Erik as a JasperFx core team member. `ShopSpec`'s hook is the workaround.
- `WolverineSpec.WhenReceived` cannot act on a host run as a mediator only, since it sends the message. Bobcat has no act that invokes in process; `WhenTracked` with `InvokeAsync`, the shape the Bobcat skill's own example of a hand-written act uses, works.
- A static `Evolve(T?, IEvent)` on a self-aggregating record, as `marten-projections-single-stream` shows it, does not build on Marten 10.0.1: the source generator needs the instance form.
- The loser of an optimistic race is a 409 on WolverineFx 7.0.1 with no mapping configured, not the 500 the cut list's row said.
- `UseIdentityMapForAggregates`, one of the idioms the cut list named, is not taken here: `Listing` is not stored but built live by each fetch, and the setting is the whole store's. It stays on the idioms row, with chapter 3's store credit view.
- The specs' output still carries Marten's line that the async daemon is disabled, from `SpecStore`'s own store. It is not a warning of the build.

**Skills run while drafting.** The JasperFx AI skills on Erik's PC, run by the thread that wrote this handoff. None was copied or committed.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 01:04:43 | `marten-aggregate-handler-workflow` | `StockSingles.cs`, `SellSingle.cs`, `SellForCredit.cs` | Nothing | `[WriteAggregate]` is preferred to `[AggregateHandler]` and to a hand-written `FetchForWriting`. `OnMissing.ProblemDetailsWith400` with `MissingMessage` refuses a missing aggregate with its reason; `Required = false` lets a handler see none. `FetchManyForWriting` has no exclusive form, so exclusive fetches go one at a time. A `Validate` method receives the loaded aggregate. |
| 01:04:47 | `critterstack-troubleshooting-concurrency` | The race for the last copy and for store credit | Nothing | The concurrency exceptions, which policy catches which, `MapMartenConcurrencyFailuresToConflict` for a 409, and retry policies for messages, with no retry for an HTTP endpoint. An exclusive fetch's failure is `StreamLockedException`, which a `ConcurrencyException` policy does not catch. |
| 01:05:11 | `critterstack-sdd-bobcat-authoring` | `StockSinglesSpecs`, `SellSingleSpecs`, `SellForCreditSpecs` | Nothing | `WolverineHttpSpec` needs WolverineFx.Bobcat.Http. `WhileActing` races on a new stream only, so it cannot hold an existing stream; `AnotherClerk` does. A refusal pairs with `ThenNoEvents`, and a hand-written act carries Bobcat's attributes for its command and trigger. |
| 01:07:52 | `marten-projections-single-stream` | `Listing.cs` | Nothing | The skill prefers one `Evolve` for new code, and warns that it reads the envelope's fields unless each case binds its event. Its static example did not build with Marten 10.0.1's source generator; the instance form did. |
| 01:20:12 | `wolverine-testing-with-tunit` | `ShopSpec.cs` | Nothing | `[ClassDataSource<ShopHost>(Shared = SharedType.PerTestSession)]` with `[NotInParallel(key)]`, and `[Before(Test)]` and `[After(Test)]` on a base class, are TUnit's own shapes. `AnotherClerk` waits on a condition, a lock in PostgreSQL, not on a duration. |
| 01:20:18 | `wolverine-http-marten-integration` | The four sale and stock endpoints | Nothing | `[WriteAggregate]` serves a handler that is both a message handler and an endpoint; `[Aggregate]` is its HTTP-only form. `FromMethod` takes an id from a static method on the handler. The skill says `IEventStream<T>` is in `Marten.Events`; on Marten 10.0.1 it is in `JasperFx.Events`. |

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
  - No behaviour beyond the appendices, and no change to any spec, the specs' host or `SpecStore` beyond Appendices G to K.
  - No package reference or pin beyond Appendices A and B, no change to the CI workflow, no skill file and no `.claude/` folder.
  - No change to `README.md`, `AGENTS.md`, `docs/charter.md`, `docs/constraints.md`, `docs/cut-list.md`, `docs/glossary.md`, `docs/rulings.md`, `docs/tooling-triggers.md` or `docs/handoffs/template.md`.
  - The three state-page commands are run once each, as above, and the state page is changed in no other way.
- Use the JasperFx AI skills this handoff names, only to review the frozen code once it is placed and checks 1 to 7 have come out as above:
  - `marten-aggregate-handler-workflow`, over `StockSingles.cs`, `SellSingle.cs` and `SellForCredit.cs`;
  - `critterstack-troubleshooting-concurrency`, over `SellSingle.cs`, `SellForCredit.cs` and `AnotherClerk.cs`;
  - `wolverine-http-marten-integration`, over `StockSingles.cs`, `SellSingle.cs` and `SellForCredit.cs`;
  - `marten-projections-single-stream`, over `Listing.cs`;
  - `critterstack-sdd-bobcat-authoring`, over `ShopSpec.cs` and the three spec classes.

  Log each run in the report's skills log, under Constraints. A skill's finding is reported under Context; it changes no file. Never copy, upload or commit the skills.
- Do not edit this file. Do not merge. Commit messages and the pull request body carry no AI attribution.
- Every departure from this handoff, and every choice it left open, is one numbered deviation in the report.
- **Stop clause.** Stop if:
  - a check cannot run at all (no SDK, or Docker still not running once Erik has been asked);
  - a hash does not match after placing a file with the command above, or after running the state-page commands;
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
    <PackageVersion Include="CritterWatch" Version="2.0.0" />
    <PackageVersion Include="Wolverine.CritterWatch" Version="2.0.0" />
    <PackageVersion Include="WolverineFx" Version="7.0.1" />
    <PackageVersion Include="WolverineFx.Bobcat" Version="7.0.1" />
    <PackageVersion Include="WolverineFx.Bobcat.Http" Version="7.0.1" />
    <PackageVersion Include="WolverineFx.Http.Marten" Version="7.0.1" />
    <PackageVersion Include="WolverineFx.RuntimeCompilation" Version="7.0.1" />
    <PackageVersion Include="Microsoft.Bcl.Cryptography" Version="11.0.1" />
    <PackageVersion Include="Marten" Version="10.0.1" />
    <PackageVersion Include="Bobcat" Version="1.3.7" />
    <PackageVersion Include="Bobcat.Generators" Version="1.3.7" />
    <PackageVersion Include="Bobcat.TUnit" Version="1.3.7" />
    <PackageVersion Include="Alba" Version="9.0.0" />
    <PackageVersion Include="TUnit" Version="1.91.2" />
    <PackageVersion Include="Testcontainers.PostgreSql" Version="4.17.0" />
  </ItemGroup>
</Project>
````

---

## Appendix B — `tests/CritterCards.Specs/CritterCards.Specs.csproj`

````xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net11.0</TargetFramework>
    <OutputType>Exe</OutputType>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="TUnit" />
    <PackageReference Include="Bobcat.TUnit" />
    <PackageReference Include="Bobcat.Generators" PrivateAssets="all" />
    <PackageReference Include="Testcontainers.PostgreSql" />
    <PackageReference Include="Alba" />
    <PackageReference Include="WolverineFx.Bobcat.Http" />
    <PackageReference Include="Microsoft.Bcl.Cryptography" />
  </ItemGroup>

  <ItemGroup>
    <ProjectReference Include="../../src/CritterCards/CritterCards.csproj" />
  </ItemGroup>

</Project>
````

---

## Appendix C — `src/CritterCards/Singles/Listing.cs`

````csharp
using CritterCards.TradeIns;
using JasperFx.Events;

namespace CritterCards.Singles;

/// <summary>
/// A listing as stocking, selling and trade-ins decide on it: its game and price, set by the SinglesStocked or
/// SinglesTradedIn that opened it, and how many are on hand. A restock or a trade-in adds its count, and a sale
/// takes one off.
/// </summary>
public sealed record Listing(Guid Id, string Game, decimal Price, int OnHand)
{
    /// <summary>
    /// The listing after one more of its events. Marten folds a listing's stream with it, event by event, starting
    /// from an empty listing, so the event that opens a listing sets its id, game and price, and no later one does.
    /// </summary>
    public Listing Evolve(IEvent e) => e.Data switch
    {
        SinglesStocked stocked =>
            OpenedBy(stocked.ListingId, stocked.Game, stocked.Price) with { OnHand = OnHand + stocked.Count },
        SinglesTradedIn tradedIn =>
            OpenedBy(tradedIn.ListingId, tradedIn.Game, tradedIn.Price) with { OnHand = OnHand + tradedIn.Count },
        SingleSold => this with { OnHand = OnHand - 1 },
        _ => this,
    };

    /// <summary>This listing, opened with an id, a game and a price if no event has opened it yet.</summary>
    private Listing OpenedBy(Guid id, string game, decimal price) =>
        Game is null ? this with { Id = id, Game = game, Price = price } : this;

    /// <summary>
    /// A listing's id, derived from its game, card, set, finish and condition, so the same five
    /// always give the same id: a name-based UUID, version 5 of RFC 9562.
    /// </summary>
    public static Guid IdFor(string game, string card, string set, Finish finish, Condition condition) =>
        NameBasedId.For(Namespace, $"{game}\n{card}\n{set}\n{finish}\n{condition}");

    /// <summary>The namespace for listing ids. Fixed for good: changing it changes every listing's id.</summary>
    private static readonly Guid Namespace = new("6f1c2d8e-4b7a-4e0b-9c3d-2a5e8f1b7c40");
}
````

---

## Appendix D — `src/CritterCards/Singles/StockSingles.cs`

````csharp
using Microsoft.AspNetCore.Mvc;
using Wolverine.Http;
using Wolverine.Marten;

namespace CritterCards.Singles;

/// <summary>Slice 1: the clerk stocks singles, opening a listing or adding to its count.</summary>
public sealed record StockSingles(
    string Game,
    string Card,
    string Set,
    Finish Finish,
    Condition Condition,
    decimal Price,
    int Count);

public sealed record SinglesStocked(
    Guid ListingId,
    string Game,
    string Card,
    string Set,
    Finish Finish,
    Condition Condition,
    decimal Price,
    int Count);

/// <summary>
/// Handles StockSingles as a Wolverine message and as an HTTP endpoint, POST /stock/singles, in Wolverine's aggregate
/// handler workflow. Wolverine fetches the listing for writing, by the id its game, card, set, finish and condition
/// give, runs Validate, then Handle, appends the event Handle returns, and saves. A listing not yet stocked is
/// fetched as none, and the event opens it.
/// </summary>
public static class StockSinglesHandler
{
    /// <summary>The listing's id, derived from the command: Wolverine fetches the listing by it.</summary>
    public static Guid ListingIdOf(StockSingles command) =>
        Listing.IdFor(command.Game, command.Card, command.Set, command.Finish, command.Condition);

    /// <summary>Refuses with problem details, a 400 over HTTP with the reason as its detail, or lets the stock go on.</summary>
    public static ProblemDetails Validate(StockSingles command, Listing? listing)
    {
        var reason = command switch
        {
            _ when !Games.All.Contains(command.Game) => $"The shop does not sell {command.Game}.",
            { Price: <= 0m } => "A price must be more than zero.",
            { Count: < 1 } => "A count must be at least one.",
            _ when listing is not null && listing.Price != command.Price =>
                $"This listing is priced at {listing.Price}; a restock must be too.",
            _ => null,
        };

        return reason is not null ? new ProblemDetails { Detail = reason, Status = 400 } : WolverineContinue.NoProblems;
    }

    [WolverinePost("/stock/singles"), EmptyResponse]
    public static SinglesStocked Handle(
        StockSingles command,
        [WriteAggregate(Required = false, FromMethod = nameof(ListingIdOf))] Listing? listing) =>
        new(ListingIdOf(command), command.Game, command.Card, command.Set, command.Finish, command.Condition,
            command.Price, command.Count);
}
````

---

## Appendix E — `src/CritterCards/Singles/SellSingle.cs`

````csharp
using Microsoft.AspNetCore.Mvc;
using Wolverine.Http;
using Wolverine.Marten;
using Wolverine.Persistence;

namespace CritterCards.Singles;

/// <summary>Slice 3: the clerk sells one copy from a listing, at the listing's price.</summary>
public sealed record SellSingle(Guid ListingId);

public sealed record SingleSold(
    Guid ListingId,
    string Game,
    decimal Price,
    DateTimeOffset SoldAt);

/// <summary>
/// Handles SellSingle as a Wolverine message and as an HTTP endpoint, POST /sales/single, in Wolverine's aggregate
/// handler workflow. Wolverine fetches the listing for writing and holds it until the sale is saved, refuses a listing
/// never stocked, runs Validate, then Handle, appends the event Handle returns, and saves. A second sale of the same
/// listing waits for the first, then sees what the first left.
/// </summary>
public static class SellSingleHandler
{
    public const string NeverStocked = "That listing was never stocked.";

    public const string NoneLeft = "None are left on that listing.";

    /// <summary>Refuses with problem details, a 400 over HTTP with the reason as its detail, or lets the sale go on.</summary>
    public static ProblemDetails Validate(Listing listing) =>
        listing.OnHand < 1
            ? new ProblemDetails { Detail = NoneLeft, Status = 400 }
            : WolverineContinue.NoProblems;

    [WolverinePost("/sales/single"), EmptyResponse]
    public static SingleSold Handle(
        SellSingle command,
        [WriteAggregate(LoadStyle = ConcurrencyStyle.Exclusive, OnMissing = OnMissing.ProblemDetailsWith400, MissingMessage = NeverStocked)] Listing listing,
        TimeProvider clock) =>
        new(listing.Id, listing.Game, listing.Price, clock.GetUtcNow());
}
````

---

## Appendix F — `src/CritterCards/Credit/SellForCredit.cs`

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
    public const string NeverStocked = "That sealed listing was never stocked.";

    public static Guid CustomerIdOf(SellSealedForCredit command) => CreditSale.CustomerIdOf(command.Phone);

    public static ProblemDetails Validate(SealedListing listing, StoreCredit? credit) =>
        CreditSale.Refuse(listing.OnHand < 1
            ? "None are left on that sealed listing."
            : CreditSale.ShortfallOf(credit, listing.Price));

    [WolverinePost("/sales/sealed-for-credit"), EmptyResponse]
    public static void Handle(
        SellSealedForCredit command,
        [WriteAggregate(LoadStyle = ConcurrencyStyle.Exclusive,
            OnMissing = OnMissing.ProblemDetailsWith400, MissingMessage = NeverStocked)]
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

## Appendix G — `tests/CritterCards.Specs/ShopSpec.cs`

````csharp
using Bobcat;
using Bobcat.Engine;
using Wolverine.Bobcat.Http;

namespace CritterCards.Specs;

/// <summary>
/// A spec in Bobcat's step vocabulary, on the shop's host. It empties the store before each spec, and fails the spec
/// when a step found a wrong, which Bobcat.TUnit 1.3.7 does not do on its own.
/// </summary>
public abstract class ShopSpec(ShopHost shop) : WolverineHttpSpec(shop.Host)
{
    [Before(Test)]
    public Task EmptyTheStore() => ResetAsync();

    /// <summary>
    /// The act: Wolverine handles the command as a message, in this process. Bobcat's own WhenReceived sends it, which
    /// the shop's host, in mediator-only mode, does not allow.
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

---

## Appendix H — `tests/CritterCards.Specs/AnotherClerk.cs`

````csharp
using Marten;
using Npgsql;

namespace CritterCards.Specs;

/// <summary>
/// Another clerk's sale, made at the same moment as a spec's own. It holds the stream it records on, as a sale does,
/// appends its events, and is saved only once a session of the spec's act is waiting on it. So the act is sure to
/// start while the other sale is still open, and to lose the race to it.
/// </summary>
public sealed class AnotherClerk : IAsyncDisposable
{
    private static readonly TimeSpan Patience = TimeSpan.FromSeconds(10);

    private readonly IDocumentSession session;
    private readonly Task saved;

    private AnotherClerk(IDocumentSession session)
    {
        this.session = session;
        saved = SaveOnceTheActWaits();
    }

    /// <summary>Starts another clerk's sale on a stream, holding the stream until the sale is saved.</summary>
    public static async Task<AnotherClerk> Records<TAggregate>(Guid streamId, params object[] events)
        where TAggregate : class
    {
        var session = SpecStore.Store.LightweightSession();
        var stream = await session.Events.FetchForExclusiveWriting<TAggregate>(streamId);
        stream.AppendMany(events);
        return new AnotherClerk(session);
    }

    /// <summary>Waits until the other clerk's sale is saved.</summary>
    public async ValueTask DisposeAsync()
    {
        try
        {
            await saved;
        }
        finally
        {
            await session.DisposeAsync();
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
                throw new TimeoutException($"No session waited on the other clerk's sale within {Patience.TotalSeconds} seconds.");
            await Task.Delay(TimeSpan.FromMilliseconds(20));
        }

        await session.SaveChangesAsync();
    }
}
````

---

## Appendix I — `tests/CritterCards.Specs/StockSinglesSpecs.cs`

````csharp
using Bobcat;
using Bobcat.TUnit;
using CritterCards.Singles;

namespace CritterCards.Specs;

/// <summary>
/// Stock singles runs on the shop's host, in Bobcat's step vocabulary. Each spec sends its command through Wolverine,
/// as a message, and the last two post it to the HTTP endpoint. Over the bus a refused stock records nothing; over
/// HTTP it is a 400 with its reason.
/// </summary>
[BobcatFeature("Stock singles"), BobcatScenario]
[BobcatSlice(SliceType = typeof(StockSingles), Chapter = "Shelf to counter sale")]
[NotInParallel(SpecStore.NotInParallelKey)]
[ClassDataSource<ShopHost>(Shared = SharedType.PerTestSession)]
public class StockSinglesSpecs(ShopHost shop) : ShopSpec(shop)
{
    private static readonly Guid MossbackBadger = Listing.IdFor(
        Games.Thicket, "Mossback Badger", "Wildwood", Finish.NonFoil, Condition.NearMint);

    private static StockSingles Stock(string game, string card, string set, decimal price, int count) =>
        new(game, card, set, Finish.NonFoil, Condition.NearMint, price, count);

    private static SinglesStocked Stocked(decimal price, int count) =>
        new(MossbackBadger, Games.Thicket, "Mossback Badger", "Wildwood", Finish.NonFoil, Condition.NearMint, price, count);

    [Test]
    public async Task Opens_a_listing()
    {
        await GivenNoEventsFor<Listing>(MossbackBadger);

        await WhenInvoked(Stock(Games.Thicket, "Mossback Badger", "Wildwood", 2.50m, 3));

        ThenEvents(Stocked(2.50m, 3));
    }

    [Test]
    public async Task Adds_to_a_listing()
    {
        await GivenEvents<Listing>(MossbackBadger, Stocked(2.50m, 3));

        await WhenInvoked(Stock(Games.Thicket, "Mossback Badger", "Wildwood", 2.50m, 2));

        ThenEvents(Stocked(2.50m, 2));
    }

    [Test]
    public async Task Refuses_a_restock_at_another_price()
    {
        await GivenEvents<Listing>(MossbackBadger, Stocked(2.50m, 3));

        await WhenInvoked(Stock(Games.Thicket, "Mossback Badger", "Wildwood", 3.00m, 2));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_price_of_zero_or_less()
    {
        await GivenNoEventsFor<Listing>(MossbackBadger);

        await WhenInvoked(Stock(Games.Thicket, "Mossback Badger", "Wildwood", 0.00m, 3));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_count_under_one()
    {
        await GivenNoEventsFor<Listing>(MossbackBadger);

        await WhenInvoked(Stock(Games.Thicket, "Mossback Badger", "Wildwood", 2.50m, 0));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_game_the_shop_does_not_sell()
    {
        await WhenInvoked(Stock("Driftmoor", "Salt Heron", "Shoals", 2.50m, 1));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Answers_over_http()
    {
        await GivenNoEventsFor<Listing>(MossbackBadger);

        await WhenPosted(Stock(Games.Thicket, "Mossback Badger", "Wildwood", 2.50m, 3), "/stock/singles");

        ThenResponseIs(204);
        ThenEvents(Stocked(2.50m, 3));
    }

    [Test]
    public async Task Refuses_over_http_with_its_reason()
    {
        await GivenEvents<Listing>(MossbackBadger, Stocked(2.50m, 3));

        await WhenPosted(Stock(Games.Thicket, "Mossback Badger", "Wildwood", 3.00m, 2), "/stock/singles");

        ThenResponseIs(400);
        ThenRefusedWith("This listing is priced at 2.50; a restock must be too.");
        ThenNoEvents();
    }
}
````

---

## Appendix J — `tests/CritterCards.Specs/SellSingleSpecs.cs`

````csharp
using Bobcat;
using Bobcat.TUnit;
using CritterCards.Singles;

namespace CritterCards.Specs;

/// <summary>
/// Sell a single runs on the shop's host, in Bobcat's step vocabulary. Each spec sends its command through Wolverine,
/// as a message, and the last three post it to the HTTP endpoint. Over the bus a refused sale records nothing; over
/// HTTP it is a 400 with its reason, the sale that loses the race for a listing's last copy included.
/// </summary>
[BobcatFeature("Sell a single"), BobcatScenario]
[BobcatSlice(SliceType = typeof(SellSingle), Chapter = "Shelf to counter sale")]
[NotInParallel(SpecStore.NotInParallelKey)]
[ClassDataSource<ShopHost>(Shared = SharedType.PerTestSession)]
public class SellSingleSpecs(ShopHost shop) : ShopSpec(shop)
{
    private static readonly Guid MossbackBadger = Listing.IdFor(
        Games.Thicket, "Mossback Badger", "Wildwood", Finish.NonFoil, Condition.NearMint);

    private static SinglesStocked Stocked(int count) =>
        new(MossbackBadger, Games.Thicket, "Mossback Badger", "Wildwood", Finish.NonFoil, Condition.NearMint, 2.50m, count);

    private static SingleSold Sold() => new(MossbackBadger, Games.Thicket, 2.50m, ShopHost.Now);

    [Test]
    public async Task Sells_one_at_the_listings_price()
    {
        await GivenEvents<Listing>(MossbackBadger, Stocked(3));

        await WhenInvoked(new SellSingle(MossbackBadger));

        ThenEvents(Sold());
    }

    [Test]
    public async Task Refuses_when_none_are_left()
    {
        await GivenEvents<Listing>(MossbackBadger, Stocked(1), Sold());

        await WhenInvoked(new SellSingle(MossbackBadger));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_listing_never_stocked()
    {
        await GivenNoEventsFor<Listing>(MossbackBadger);

        await WhenInvoked(new SellSingle(MossbackBadger));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Answers_over_http()
    {
        await GivenEvents<Listing>(MossbackBadger, Stocked(3));

        await WhenPosted(new SellSingle(MossbackBadger), "/sales/single");

        ThenResponseIs(204);
        ThenEvents(Sold());
    }

    [Test]
    public async Task Refuses_over_http_with_its_reason()
    {
        await GivenNoEventsFor<Listing>(MossbackBadger);

        await WhenPosted(new SellSingle(MossbackBadger), "/sales/single");

        ThenResponseIs(400);
        ThenRefusedWith("That listing was never stocked.");
        ThenNoEvents();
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
}
````

---

## Appendix K — `tests/CritterCards.Specs/SellForCreditSpecs.cs`

````csharp
using Bobcat;
using Bobcat.TUnit;
using CritterCards.Credit;
using CritterCards.Sealed;
using CritterCards.Singles;

namespace CritterCards.Specs;

/// <summary>
/// Slice 11 takes two commands, SellSingleForCredit and SellSealedForCredit; the slice is bound by the first. It runs
/// on the shop's host, in Bobcat's step vocabulary. Each spec sends its command through Wolverine, as a message, and the
/// last four post it to the HTTP endpoints. Over the bus a refused sale records nothing; over HTTP it is a 400 with its
/// reason, the sale that loses a race included.
/// </summary>
[BobcatFeature("Sell for store credit"), BobcatScenario]
[BobcatSlice(SliceType = typeof(SellSingleForCredit), Chapter = "Trade-ins")]
[NotInParallel(SpecStore.NotInParallelKey)]
[ClassDataSource<ShopHost>(Shared = SharedType.PerTestSession)]
public class SellForCreditSpecs(ShopHost shop) : ShopSpec(shop)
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

    [Test]
    public async Task Sells_a_single_for_store_credit()
    {
        await GivenEvents<Listing>(MossbackBadger, MossbackBadgerStocked(3));
        await GivenEventsOn<StoreCredit>(TheCustomer, Issued(5.20m));

        await WhenInvoked(new SellSingleForCredit(MossbackBadger, Phone));

        ThenEventsOn<Listing>(MossbackBadger, MossbackBadgerSold());
        ThenEventsOn<StoreCredit>(TheCustomer, Spent(2.50m));
    }

    [Test]
    public async Task Sells_sealed_product_for_store_credit()
    {
        await GivenEvents<SealedListing>(WildwoodPack, WildwoodPackStocked(3));
        await GivenEventsOn<StoreCredit>(TheCustomer, Issued(5.20m));

        await WhenInvoked(new SellSealedForCredit(WildwoodPack, Phone));

        ThenEventsOn<SealedListing>(WildwoodPack, WildwoodPackSold());
        ThenEventsOn<StoreCredit>(TheCustomer, Spent(4.50m));
    }

    [Test]
    public async Task Refuses_when_the_credit_is_short()
    {
        await GivenEvents<Listing>(MossbackBadger, MossbackBadgerStocked(3));
        await GivenEventsOn<StoreCredit>(TheCustomer, Issued(1.62m));

        await WhenInvoked(new SellSingleForCredit(MossbackBadger, Phone));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_when_none_are_left()
    {
        await GivenEvents<Listing>(MossbackBadger, MossbackBadgerStocked(1), MossbackBadgerSold());
        await GivenEventsOn<StoreCredit>(TheCustomer, Issued(5.20m));

        await WhenInvoked(new SellSingleForCredit(MossbackBadger, Phone));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_listing_never_stocked()
    {
        await GivenNoEventsFor<Listing>(MossbackBadger);
        await GivenEventsOn<StoreCredit>(TheCustomer, Issued(5.20m));

        await WhenInvoked(new SellSingleForCredit(MossbackBadger, Phone));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_sealed_product_when_the_credit_is_short()
    {
        await GivenEvents<SealedListing>(WildwoodPack, WildwoodPackStocked(3));
        await GivenEventsOn<StoreCredit>(TheCustomer, Issued(1.62m));

        await WhenInvoked(new SellSealedForCredit(WildwoodPack, Phone));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_sealed_product_when_none_are_left()
    {
        await GivenEvents<SealedListing>(WildwoodPack, WildwoodPackStocked(1), WildwoodPackSold());
        await GivenEventsOn<StoreCredit>(TheCustomer, Issued(5.20m));

        await WhenInvoked(new SellSealedForCredit(WildwoodPack, Phone));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Answers_over_http_for_a_single()
    {
        await GivenEvents<Listing>(MossbackBadger, MossbackBadgerStocked(3));
        await GivenEventsOn<StoreCredit>(TheCustomer, Issued(5.20m));

        await WhenPosted(new SellSingleForCredit(MossbackBadger, Phone), "/sales/single-for-credit");

        ThenResponseIs(204);
        ThenEventsOn<Listing>(MossbackBadger, MossbackBadgerSold());
        ThenEventsOn<StoreCredit>(TheCustomer, Spent(2.50m));
    }

    [Test]
    public async Task Refuses_a_single_over_http_with_its_reason()
    {
        await GivenEvents<Listing>(MossbackBadger, MossbackBadgerStocked(3));
        await GivenNoEventsFor<StoreCredit>(TheCustomer);

        await WhenPosted(new SellSingleForCredit(MossbackBadger, Phone), "/sales/single-for-credit");

        ThenResponseIs(400);
        ThenRefusedWith("The customer's store credit does not cover the price, 2.50.");
        ThenNoEvents();
    }

    [Test]
    public async Task Answers_over_http_for_sealed_product()
    {
        await GivenEvents<SealedListing>(WildwoodPack, WildwoodPackStocked(3));
        await GivenEventsOn<StoreCredit>(TheCustomer, Issued(5.20m));

        await WhenPosted(new SellSealedForCredit(WildwoodPack, Phone), "/sales/sealed-for-credit");

        ThenResponseIs(204);
        ThenEventsOn<SealedListing>(WildwoodPack, WildwoodPackSold());
        ThenEventsOn<StoreCredit>(TheCustomer, Spent(4.50m));
    }

    [Test]
    public async Task Refuses_sealed_product_over_http_with_its_reason()
    {
        await GivenEvents<SealedListing>(WildwoodPack, WildwoodPackStocked(3));
        await GivenEventsOn<StoreCredit>(TheCustomer, Issued(5.20m), Spent(4.50m));

        await WhenPosted(new SellSealedForCredit(WildwoodPack, Phone), "/sales/sealed-for-credit");

        ThenResponseIs(400);
        ThenRefusedWith("The customer's store credit does not cover the price, 4.50.");
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_the_sale_that_loses_the_race_for_the_last_copy()
    {
        await GivenEvents<Listing>(MossbackBadger, MossbackBadgerStocked(1));
        await GivenEventsOn<StoreCredit>(TheCustomer, Issued(5.20m));

        await using (await AnotherClerk.Records<Listing>(MossbackBadger, MossbackBadgerSold()))
            await WhenPosted(new SellSingleForCredit(MossbackBadger, Phone), "/sales/single-for-credit");

        ThenResponseIs(400);
        ThenRefusedWith("None are left on that listing.");
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_the_sale_that_loses_the_race_for_the_customers_credit()
    {
        await GivenEvents<SealedListing>(WildwoodPack, WildwoodPackStocked(3));
        await GivenEventsOn<StoreCredit>(TheCustomer, Issued(5.20m));

        await using (await AnotherClerk.Records<StoreCredit>(TheCustomer, Spent(2.50m)))
            await WhenPosted(new SellSealedForCredit(WildwoodPack, Phone), "/sales/sealed-for-credit");

        ThenResponseIs(400);
        ThenRefusedWith("The customer's store credit does not cover the price, 4.50.");
        ThenNoEvents();
    }
}
````

---

## Report skeleton

The pass writes `docs/handoffs/box-4-pass-1-report.md` in this form. Plan and Projected spend are committed before the work starts; the rest is written after it.

````markdown
# Box 4 · pass 1 — report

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
