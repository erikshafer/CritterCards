# Box 3 · pass 1 — trade in for cash on Wolverine, green

*Drafted 2026-12-10 after trade-ins were declared (pull request 22) and Erik's cards on Wolverine, its host, its specs and its daemon, and on the declared credit specs. Frozen when it merges to `main` on Erik's yes. Not edited after that; a revised handoff is a new file. Branch: `box-3/pass-1-trade-in-for-cash`. Base: `main` at the commit that adds this file. What `AGENTS.md` and `docs/rulings.md` say stands; this handoff names only how its pass differs.*

## Task

Bring Wolverine into the shop, and build slice 8, trade in for cash, on it, together with slice 2's change for trade-ins:
- `src/CritterCards` becomes the shop's host. It is a web project with a `Program.cs`: Marten integrated with Wolverine, Wolverine.HTTP, and Marten's async daemon run by Wolverine.
- Trade in for cash is one hybrid handler: a Wolverine message handler that is also the endpoint `POST /trade-ins/cash`.
- The singles a trade-in buys go onto their listings, and the shelf counts them.
- The specs start the host once per spec run with Alba, on the PostgreSQL container that Testcontainers starts in Docker.

When the pass is done:
- Trade in for cash's eight specs and its one HTTP spec pass, along with the shelf's two new specs.
- The twenty-nine specs of chapters 1 and 2 stay green.
- The eleven specs of the other three trade-in slices stay pending.
- Trade in for cash and See the shelf move to Green with the state-page rewrite.

This pass is mechanical. Every file it writes is given below, word for word, and every check below was run on these exact files before the freeze.

**First:** commit `docs/handoffs/box-3-pass-1-report.md` holding only `## Plan` and `## Projected spend` (the seven currencies that the glossary's "Spend" names). Box 2's passes 2 to 5 built slices the same way; project from their reports, and allow for the first restore of the Wolverine and Alba packages.

**Then check Docker.** This pass runs in a Remote Control session on Erik's PC, in `C:\Code\CritterCards`. Every command in this handoff runs there in Git Bash, at the repo root. The specs need a running Docker engine, because Testcontainers starts PostgreSQL in it; Docker Desktop provides it on Erik's PC. Run:

```sh
docker info --format '{{.ServerVersion}}'
```

It prints a version number. If it prints an error, Docker cannot run, which is the stop clause's "no Docker". Do not start, install or reconfigure Docker; the stop reaches Erik as a report.

**Then place the files.** Each appendix holds one file's full text, between a line of four backticks with a language tag and the next line of four backticks. Run the command below at the repo root, as a shell command at the prompt, once for each appendix, with `X` the appendix letter and `FILE` the file's path. Appendices C, G and K are new files, and the command creates them; the rest replace files already there. Package references and pins come only from Appendices A, B and I. Run no `dotnet new`, `dotnet add` or `dotnet sln` command, and write no script file.

```sh
awk -v h="## Appendix X " 'index($0,h)==1{f=1;next} f&&/^````/{if(o)exit;o=1;next} f&&o{print}' docs/handoffs/box-3-pass-1.md > FILE
```

| Appendix | File | Change |
|---|---|---|
| A | `Directory.Packages.props` | Pins WolverineFx.Http.Marten and WolverineFx.RuntimeCompilation at 7.0.0-rc.10, and Microsoft.Bcl.Cryptography at 11.0.1 |
| B | `src/CritterCards/CritterCards.csproj` | A web project. References WolverineFx.Http.Marten, and WolverineFx.RuntimeCompilation in Debug builds only |
| C | `src/CritterCards/Program.cs` | New: the shop's host |
| D | `src/CritterCards/EventStore.cs` | `EventStore.Configure`, the store's options, shared by the host and the specs' own store |
| E | `src/CritterCards/Singles/Listing.cs` | `SinglesTradedIn` can open a listing, and a trade-in adds its count |
| F | `src/CritterCards/Singles/ShelfListing.cs` | `ShelfProjection` takes `SinglesTradedIn` as it takes `SinglesStocked` |
| G | `src/CritterCards/TradeIns/TradeIn.cs` | New: `TradeIn.Fetch`, `RefusalOf`, `Buy` and `Pays`, what a trade-in does however it is paid for |
| H | `src/CritterCards/TradeIns/TradeInForCash.cs` | Gains its hybrid handler, `TradeInForCashHandler` |
| I | `tests/CritterCards.Specs/CritterCards.Specs.csproj` | References Alba and Microsoft.Bcl.Cryptography |
| J | `tests/CritterCards.Specs/SpecStore.cs` | Exposes the container's connection string |
| K | `tests/CritterCards.Specs/ShopHost.cs` | New: the host as the specs run it |
| L | `tests/CritterCards.Specs/TradeInForCashSpecs.cs` | The eight specs written, sent through Wolverine, plus one HTTP spec; now regression specs |
| M | `tests/CritterCards.Specs/ShelfListingSpecs.cs` | The two trade-in specs written; all six are regression specs |

**Then update the state page.** Run these two commands at the repo root. They are the state-page rewrite: each changes one row of the slice stages from Handed off to Green. The state page has no appendix; check 2's hash says whether the commands wrote what the freeze expects.

```sh
DOTNET_NOLOGO=1 DOTNET_CLI_TELEMETRY_OPTOUT=1 dotnet run scripts/state-page.cs -- stage "See the shelf" Green
DOTNET_NOLOGO=1 DOTNET_CLI_TELEMETRY_OPTOUT=1 dotnet run scripts/state-page.cs -- stage "Trade in for cash" Green
```

Commit the fourteen files, in one or more commits, staging by path.

**Done when.** Checks that are commands go into the report's Verified, each as the command and its full output, as the charter's Oracle requires. The rest are for the look-over to judge.
- Run every `dotnet` command with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set, so its output holds no first-run banner.
- Where a check names an exit code, show it as `$ echo $?` and its output, run in the same shell straight after the command.
- Checks 1 to 7 are commands, run at the repo root after the files are committed. Checks 8 to 10 are for the look-over.

1. `git diff --name-only main...HEAD` prints exactly these 15 paths, and nothing else: `Directory.Packages.props`, `docs/handoffs/box-3-pass-1-report.md`, `docs/state.md`, `src/CritterCards/CritterCards.csproj`, `src/CritterCards/EventStore.cs`, `src/CritterCards/Program.cs`, `src/CritterCards/Singles/Listing.cs`, `src/CritterCards/Singles/ShelfListing.cs`, `src/CritterCards/TradeIns/TradeIn.cs`, `src/CritterCards/TradeIns/TradeInForCash.cs`, `tests/CritterCards.Specs/CritterCards.Specs.csproj`, `tests/CritterCards.Specs/ShelfListingSpecs.cs`, `tests/CritterCards.Specs/ShopHost.cs`, `tests/CritterCards.Specs/SpecStore.cs`, `tests/CritterCards.Specs/TradeInForCashSpecs.cs`.
2. The command below prints exactly the hashes below it. `-t` makes Git Bash print two spaces before each path, as Linux does. A mismatch means a file is not its appendix, or the state page is not what the commands write. It is a stop, not a fix by hand.

```sh
sha256sum -t Directory.Packages.props src/CritterCards/CritterCards.csproj src/CritterCards/Program.cs src/CritterCards/EventStore.cs src/CritterCards/Singles/Listing.cs src/CritterCards/Singles/ShelfListing.cs src/CritterCards/TradeIns/TradeIn.cs src/CritterCards/TradeIns/TradeInForCash.cs tests/CritterCards.Specs/CritterCards.Specs.csproj tests/CritterCards.Specs/SpecStore.cs tests/CritterCards.Specs/ShopHost.cs tests/CritterCards.Specs/TradeInForCashSpecs.cs tests/CritterCards.Specs/ShelfListingSpecs.cs docs/state.md
```

```text
9be578af8e1c7b4541e590d43a8176746d2174d5e091ce19f58d8f8e234b5237  Directory.Packages.props
f918546024ca75c042ba3f14e7ff67682887ba5861e41b3ce83d11abbe7b139b  src/CritterCards/CritterCards.csproj
6e49230d58d67e3d36a0ea64dcc459095cef315d8d34081bffb5388aa2393565  src/CritterCards/Program.cs
be433056737238d4577a29f3f34393311261b99b37a00ae1474b658d539ed421  src/CritterCards/EventStore.cs
7b1b6f30b9ed13d29e95e37d21978420ca6f520fab2d50b321233ffb9f0ef667  src/CritterCards/Singles/Listing.cs
312c0f6c78423692dd94c43a2426fa7fb7b2ac627907269cf761f1364cc65283  src/CritterCards/Singles/ShelfListing.cs
10ea16e8069fce12a46e787188fdb110673f28513a8d9754264d8b6c8ab3b046  src/CritterCards/TradeIns/TradeIn.cs
ca20a1d1dbf9d74ebf87ab51a599936aa335af00c26638793cadb2cb0c193be6  src/CritterCards/TradeIns/TradeInForCash.cs
259fff08b7563ef378d2f825c70ee88ef42a3b3239f9bb64e11cc9d700474df3  tests/CritterCards.Specs/CritterCards.Specs.csproj
3d2598b78372b02c9e1122d2c68718be5b5587521690b46f5c1765619767f41d  tests/CritterCards.Specs/SpecStore.cs
e19a9416d9a3fc2648252ec489543a8199799194e4d48b70ca1b003020d5bdf9  tests/CritterCards.Specs/ShopHost.cs
6894b08c793eec822cf5eb8b86a41355cfb03e9040b997f961d2ed0e30715021  tests/CritterCards.Specs/TradeInForCashSpecs.cs
024cdde6dfa0ac4c9466a8c6ccc3550179237fa54ae6d9063a9604ed73fe4d78  tests/CritterCards.Specs/ShelfListingSpecs.cs
65a1a8c0d74367b85c3353b419d280e4f859785c158f592527baf3541198663a  docs/state.md
```

3. `git diff -U0 main...HEAD -- docs/state.md | grep '^[-+]|'` prints exactly these four lines: the state page changed in the rows of Trade in for cash and See the shelf, and nowhere else.

```text
-| See the shelf | `ShelfListingSpecs` | Handed off |
-| Trade in for cash | `TradeInForCashSpecs` | Handed off |
+| See the shelf | `ShelfListingSpecs` | Green |
+| Trade in for cash | `TradeInForCashSpecs` | Green |
```

4. `dotnet build CritterCards.slnx` exits 0, and its last lines say `0 Warning(s)` and `0 Error(s)`.
5. `dotnet test --solution CritterCards.slnx` exits 0, and its summary says `total: 51`, `failed: 0`, `succeeded: 40` and `skipped: 11`.
6. `dotnet test --solution CritterCards.slnx --output Detailed | grep -E '^(passed|skipped) ' | sed 's/ (.*//' | sort` prints the 51 lines below.
   - Forty pass: chapters 1 and 2, trade in for cash with its HTTP spec, and the shelf's change.
   - Eleven are skipped. They are the pending specs of trade in for store credit, see store credit and sell for store credit: acceptance specs that fail until their slices are built.
   - A name shows more than once where specs of different slices share it.

```text
passed Adds_to_a_listing
passed Adds_to_a_listing
passed Adds_to_a_sealed_listing
passed Answers_over_http
passed Buys_a_stack_for_cash
passed Counts_down_on_a_sale
passed Counts_down_on_a_sale
passed Counts_sealed_product_too
passed Counts_todays_sales_only
passed Counts_traded_in_copies
passed Drops_a_listing_at_zero
passed Drops_a_sealed_listing_at_zero
passed Keeps_a_listing_with_one_left
passed Keeps_a_sealed_listing_with_one_left
passed Lists_each_listing_under_its_game
passed Lists_each_sealed_listing_under_its_game
passed Opens_a_listing
passed Opens_a_sealed_listing
passed Refuses_a_count_under_one
passed Refuses_a_count_under_one
passed Refuses_a_count_under_one
passed Refuses_a_game_the_shop_does_not_sell
passed Refuses_a_game_the_shop_does_not_sell
passed Refuses_a_game_the_shop_does_not_sell
passed Refuses_a_listing_never_stocked
passed Refuses_a_price_of_zero_or_less
passed Refuses_a_price_of_zero_or_less
passed Refuses_a_price_of_zero_or_less
passed Refuses_a_price_that_is_not_its_listings
passed Refuses_a_restock_at_another_price
passed Refuses_a_restock_at_another_price
passed Refuses_a_sealed_listing_never_stocked
passed Refuses_an_empty_stack
passed Refuses_when_none_are_left
passed Refuses_when_none_are_left
passed Rounds_each_card_down_to_the_cent
passed Sells_one_at_the_listings_price
passed Sells_one_at_the_listings_price
passed Shows_a_listing_a_trade_in_opened
passed Shows_none_sold_on_a_quiet_day
skipped Buys_a_stack_for_store_credit
skipped Refuses_a_bad_line_as_a_trade_in_for_cash_does
skipped Refuses_a_listing_never_stocked
skipped Refuses_a_trade_in_with_no_customers_phone
skipped Refuses_when_none_are_left
skipped Refuses_when_the_credit_is_short
skipped Rounds_each_card_down_to_the_cent
skipped Sells_a_single_for_store_credit
skipped Sells_sealed_product_for_store_credit
skipped Shows_a_customers_balance
skipped Shows_none_for_a_customer_with_none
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
9. The report is complete. After `## Projected spend` come this handoff's four headings (Task, Role, Context, Constraints), with what was done under each. Then comes `## Summary`, with exactly `### Verified`, `### Deviations` and `### Spent against projected`. Verified holds every check that is a command, each as its command and output. Formatting this handoff does not specify (blank lines, commit messages, the pull request's title) is not a deviation.
10. A pull request is open from the branch to `main`. Its body is the report's Summary.

## Role

You are placing code and records for an owner who ruled every choice in them on cards, and whose yes on this handoff's pull request froze this code. Every word is given. Place it, check it, and report anything that did not go as written. Do not reword, reorder or improve anything in the appendices, and do not write behaviour beyond them: no other record, handler, endpoint, projection, setting or spec changes. If a line looks wrong, place it as written and say so in a numbered deviation.

## Context

**Why this pass.** It reaches box 3's fourth good state on `docs/state.md`: a trade-in for cash built, with the singles bought going onto the shelf, and its specs green. It is also the pass that brings Wolverine in, which Erik ruled.

**Decided before this pass.** All of these are in `docs/rulings.md` at the commit that adds this handoff.
- Chapter 1's rulings, which trade-ins follow where nothing else is said:
  - a listing's id is a name-based UUID;
  - a handler's time comes from a clock it is given;
  - the shelf is kept by an inline projection;
  - a restock at another price is refused;
  - every slice's handoff gives its code word for word.
- The trade-ins modelling rulings:
  - chapter 3's four slices and the shelf's change;
  - a trade-in is a stack of singles, bought together or refused together, whose copies go onto their listings, opening any listing not yet stocked;
  - the shop pays 50% of a line's price in cash for each card, rounded down to the cent, written once in `src/CritterCards/Shop.cs`;
  - a line whose price is not its listing's is refused.
- A built slice that a later chapter changes goes back to Handed off when the handoff for the change is frozen.
- Threads that write handoffs or build Critter Stack code run on Erik's PC.
- The rulings the pull request adding this handoff wrote in:
  - Erik's ruling to bring Wolverine in now;
  - his cards on the host, the four built slices, the trade-in specs and the daemon;
  - the pins;
  - how a trade-in is bought;
  - his cards on the declared credit specs.

That pull request also set Trade in for cash, and See the shelf for its change, to Handed off. Those two rows read Handed off when this pass starts.

**The host.** `src/CritterCards` becomes a web project. Its `Program.cs` sets up the shop:
- It registers the system clock, `TimeProvider.System`, unless a clock is registered already.
- It adds Marten with the options `EventStore.Configure` gives, using lightweight sessions, from the connection string `ConnectionStrings:Marten`.
- It integrates Marten with Wolverine, with Marten's async daemon managed by Wolverine.
- It uses Wolverine, with transactions applied to every handler that uses a Marten session, and with Wolverine.HTTP.
- It maps Wolverine's endpoints and runs through JasperFx's command line.
- `public partial class Program` lets the specs start it.

`EventStore.Configure` holds the store's options that `EventStore.For` held before, and `EventStore.For` now calls it, so the host and the specs' own store are set up alike. No appsettings file is added: nothing runs the host outside the specs yet.

Wolverine writes each handler's code when the host starts. WolverineFx.RuntimeCompilation lets it compile that code, and it is referenced in Debug builds only, as JasperFx advises; the specs and CI build in Debug.

**How the slice is built.** `TradeInForCashHandler` is a hybrid handler: a message handler, and the endpoint `POST /trade-ins/cash`. Wolverine runs its three steps in order, then saves once, so the stack and its payment are recorded together or not at all:
1. `LoadAsync` fetches every listing the stack names in one round trip, with `TradeIn.Fetch`.
2. `Validate` returns problem details with the reason when `TradeIn.RefusalOf` gives one, and Wolverine stops there.
3. `Handle` appends the stack with `TradeIn.Buy`, and starts the trade-in's stream with `TradeInPaidInCash`, at the time its clock gives. It returns the new stream as `MartenOps.StartStream`, and Wolverine starts it before it saves.

`TradeIn` holds what a trade-in does however it is paid for, so that the trade in for store credit pass can use it too.
- `Fetch` uses Marten's `FetchManyForWriting`, one handle per listing, so two lines for the same listing share its stream.
- `RefusalOf` refuses the whole stack for any of these: a stack with no lines, a game the shop does not sell, a price of zero or less, a count under one, or a line whose price is not its listing's. A listing's price is its own or, for a listing the stack opens, its first line's.
- `Buy` appends one `SinglesTradedIn` for each line to its listing's stream, and saves nothing.
- `Pays` works out, for each card, the rate's share of its line's price, rounded down to the cent, and adds them up.

How a refusal shows:
- Over HTTP, a refused trade-in is a 400 whose problem details give the reason as their detail, and an accepted one is a 204 with no body.
- Sent as a message, a refused trade-in records nothing and raises no exception.

The trade-in's stream is started, not appended to. So a trade-in id used before fails the save, with Marten's `ExistingStreamIdCollisionException`, and nothing of that trade-in is recorded; no spec covers it.

`Listing` and `ShelfProjection` each gain a `Create` and an `Apply` for `SinglesTradedIn`, written as theirs for `SinglesStocked` are. A sale of the last copy still takes a listing off the shelf until it is restocked or traded in.

The handlers of chapters 1 and 2 stay as they are: static methods given an `IDocumentSession`, not run by Wolverine.

**How the specs run.**
- `ShopHost` starts the host once per spec run with Alba, as a TUnit class data source shared for the whole test session. It sets these:
  - the connection string of the PostgreSQL container `SpecStore` starts;
  - a clock stopped at 4 PM UTC on 10 December 2026;
  - Wolverine in solo mode, with external transports turned off.
- `TradeInForCashSpecs` takes `ShopHost`, carries `[NotInParallel(SpecStore.NotInParallelKey)]`, empties the store before each spec, and loses `Lifecycle = Lifecycle.Acceptance`. Its specs are regression specs now: a failure fails the build.
- Each of its eight declared specs sends `TradeInForCash` through Wolverine with `InvokeMessageAndWaitAsync`, then asserts with TUnit on the event store, as the other specs do. A refusal is asserted as no event appended.
- A ninth spec, "Answers over http", posts the command to `POST /trade-ins/cash` with Alba. It checks a 204 and the payment for an accepted stack, then a 400 with the reason, and no event appended, for an empty one.
- The shelf's two trade-in specs lose their own `BobcatScenario(Lifecycle = Lifecycle.Acceptance)` for the same reason. They stay on `SpecStore`, as every spec of chapters 1 and 2 does.
- Every spec keeps its Given, When and Then comments as they were declared, with the code for each step under its comment. Where a declared step is "Given nothing", its code checks that the store holds no event.
- Every trade-in in the specs but the HTTP spec's second uses one fixed trade-in id.

The host's async daemon runs during the spec run, on the same database as the specs. Today's sales' specs still run their own daemon until it has caught up, as before. Before the freeze they ran green four times with the host already started.

**CI.** The CI workflow does not change. GitHub's `ubuntu-latest` runners have Docker running, so Testcontainers starts PostgreSQL there as it does on Erik's PC.

**Not in this pass.**
- No change to `global.json`, `CritterCards.slnx` or the CI workflow.
- No pin moved but the three in Appendix A.
- No other handler moves under Wolverine.
- None of these is touched:
  - `Shop.cs`, `Refused.cs`, `TradeInLine.cs`, `SinglesTradedIn.cs` and `TradeInForCredit.cs`;
  - everything under `src/CritterCards/Credit/`;
  - `TradeInForCreditSpecs.cs`, `StoreCreditSpecs.cs` and `SellForCreditSpecs.cs`;
  - every spec class of chapters 1 and 2 but `ShelfListingSpecs.cs`.
- The ledger on the state page is not touched; the coordinator adds box 3's sessions as Erik counts them.
- No change to `README.md`, `AGENTS.md`, `docs/charter.md`, `docs/constraints.md`, `docs/cut-list.md`, `docs/glossary.md`, `docs/rulings.md`, `docs/tooling-triggers.md` or `docs/handoffs/template.md`. The pull request that adds this handoff wrote this pass's rulings and terms.
- The open items on `docs/state.md` stay open.

**Checked before the freeze**, on 2026-12-10 on Erik's PC, on SDK 11.0.101 with Docker 29.10.1. In a scratch copy of the branch that adds this handoff, these exact files were placed with the command above and the state-page commands run as above. They gave every output above: the build had no warnings, and `dotnet test` reported 51 specs, 40 passing and 11 skipped.

Each of four changes made by hand, then undone, failed the run with exit 2, each failing one spec, so the specs can fail:
- `TradeIn.Pays` rounding each card to the nearest cent instead of down failed "Rounds each card down to the cent", and nothing else.
- `ShelfProjection` without its `Create` for `SinglesTradedIn` failed "Shows a listing a trade-in opened".
- `TradeIn.RefusalOf` without its check of a line's price against its listing failed "Refuses a price that is not its listing's".
- The refusal's problem details with status 422 instead of 400 failed "Answers over http".

Runs with a spec file written for them, then deleted, showed behaviour no spec covers:
- Sent as a message, a refused trade-in raised no exception and recorded nothing.
- The host's daemon ran today's sales' projection up to the last event.
- On the plain-Marten draft this handoff replaces, three more findings:
  - two lines for one listing in one stack add both counts to it;
  - two lines for one listing the stack opens, at different prices, are refused with nothing recorded;
  - a trade-in id used before fails the save with `ExistingStreamIdCollisionException`, and records nothing of the second trade-in. It leaves the event store a placeholder event of Marten's own, which Marten writes for a save that fails.

Without Appendix A's pin on Microsoft.Bcl.Cryptography, the build gave two NU1903 warnings. Alba 9.0.0 brings in version 10.0.2 of that package, through Microsoft.AspNetCore.Authentication.JwtBearer and Microsoft.IdentityModel, and it has a known vulnerability. The NuGet check gave the lines in check 7: every pin is the newest on NuGet.

**From earlier reports**, still true where they apply on Erik's PC. None of these is a deviation, and none is to be worked around:
- A GitHub tool may append a footer to a pull request body it writes, and the platform may put an attribution header on top of it. The look-over thread keeps any header and footer out of the squash commit, and the squash merge carries Erik's name.
- The session may name its own working branch, `claude/project-thread-…`; the pass uses the branch this handoff names.
- CI runs only on a pull request, so the pass may open its pull request with a placeholder body and then set the body to the report's Summary.
- Any version NuGet gained since the freeze is a finding, not a deviation, when the NuGet check exits 0 and every floor is met.
- A `dotnet` command may log that it could not reach Microsoft's telemetry hosts. The environment variables above turn that off; if it shows anyway, it is not a deviation.
- Typing the placement command once inside a shell function, with `X` and `FILE` as its two arguments, is fine.
- Running `sha256sum -c` against the hashes above before check 2 is fine.
- To show an exit code, capture it straight after the command, before anything else prints.

The first restore downloads the Wolverine and Alba packages, and the host's first start in a spec run takes some seconds longer than `SpecStore`'s. Neither is a deviation.

## Constraints

- Touch nothing this handoff does not name.
  - No behaviour beyond the appendices, and no change to any spec beyond Appendices L and M.
  - No package reference or pin but those in Appendices A, B and I.
  - No change to the CI workflow, no skill and no `.claude/` folder.
  - No change to `README.md`, `AGENTS.md`, `docs/charter.md`, `docs/constraints.md`, `docs/cut-list.md`, `docs/glossary.md`, `docs/rulings.md`, `docs/tooling-triggers.md` or `docs/handoffs/template.md`.
  - The two state-page commands are run once each, as above, and the state page is changed in no other way.
- Use no skill. The JasperFx AI skills on Erik's PC were used to draft this handoff. The pass needs none, since every word is given, and it does not quote, copy or commit them.
- Do not edit this file. Do not merge. Commit messages and the pull request body carry no AI attribution.
- Every departure from this handoff, and every choice it left open, is one numbered deviation in the report.
- **Stop clause.** Stop if:
  - a check cannot run at all (no SDK, no Docker);
  - a hash does not match after placing a file with the command above, or after running the state-page commands;
  - the build or the specs do not come out as checks 4 to 6 say.

  To stop, finish the report's Summary with what you found, push the branch and open the pull request, so the stop arrives as a report. A failing CI check is reported, not fixed. A NuGet check that differs from check 7 is a finding, not a stop.

---

## Appendix A — `Directory.Packages.props`

````xml
<Project>
  <PropertyGroup>
    <ManagePackageVersionsCentrally>true</ManagePackageVersionsCentrally>
  </PropertyGroup>
  <ItemGroup>
    <PackageVersion Include="CritterWatch" Version="2.0.0-alpha.1" />
    <PackageVersion Include="Wolverine.CritterWatch" Version="2.0.0-alpha.1" />
    <PackageVersion Include="WolverineFx" Version="7.0.0-rc.10" />
    <PackageVersion Include="WolverineFx.Bobcat" Version="7.0.0-rc.10" />
    <PackageVersion Include="WolverineFx.Http.Marten" Version="7.0.0-rc.10" />
    <PackageVersion Include="WolverineFx.RuntimeCompilation" Version="7.0.0-rc.10" />
    <PackageVersion Include="Microsoft.Bcl.Cryptography" Version="11.0.1" />
    <PackageVersion Include="Marten" Version="10.0.0" />
    <PackageVersion Include="Bobcat" Version="1.3.5" />
    <PackageVersion Include="Bobcat.Generators" Version="1.3.5" />
    <PackageVersion Include="Bobcat.TUnit" Version="1.3.5" />
    <PackageVersion Include="Alba" Version="9.0.0" />
    <PackageVersion Include="TUnit" Version="1.91.0" />
    <PackageVersion Include="Testcontainers.PostgreSql" Version="4.17.0" />
  </ItemGroup>
</Project>
````

## Appendix B — `src/CritterCards/CritterCards.csproj`

````xml
<Project Sdk="Microsoft.NET.Sdk.Web">

  <PropertyGroup>
    <TargetFramework>net11.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="Marten" />
    <PackageReference Include="WolverineFx.Http.Marten" />
  </ItemGroup>

  <ItemGroup Condition="'$(Configuration)' == 'Debug'">
    <PackageReference Include="WolverineFx.RuntimeCompilation" />
  </ItemGroup>

</Project>
````

## Appendix C — `src/CritterCards/Program.cs`

````csharp
using CritterCards;
using JasperFx;
using Marten;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Wolverine;
using Wolverine.Http;
using Wolverine.Marten;

// The shop's host: Marten on PostgreSQL, integrated with Wolverine, which handles commands as messages and as
// HTTP endpoints, and runs Marten's async daemon. The connection string is ConnectionStrings:Marten.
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

builder.Host.UseWolverine(options => options.Policies.AutoApplyTransactions());
builder.Services.AddWolverineHttp();

var app = builder.Build();

app.MapWolverineEndpoints();

return await app.RunJasperFxCommands(args);

/// <summary>The shop's entry point, public so the specs can start the host with Alba.</summary>
public partial class Program;
````

## Appendix D — `src/CritterCards/EventStore.cs`

````csharp
using CritterCards.Sealed;
using CritterCards.Singles;
using JasperFx.Events.Projections;
using Marten;

namespace CritterCards;

/// <summary>
/// How the shop's event store is set up: Marten on PostgreSQL, in its own schema. The shelf and the sealed shelf
/// are kept by inline projections, so each is up to date as soon as a save returns. The sales of each day are kept
/// by an async projection, which Marten's async daemon runs after the save.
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
    }

    public static DocumentStore For(string connectionString) =>
        DocumentStore.For(options => Configure(options, connectionString));
}
````

## Appendix E — `src/CritterCards/Singles/Listing.cs`

````csharp
using CritterCards.TradeIns;

namespace CritterCards.Singles;

/// <summary>
/// A listing as stocking, selling and trade-ins decide on it: its game and price, set by the SinglesStocked or
/// SinglesTradedIn that opened it, and how many are on hand. A restock or a trade-in adds its count, and a sale
/// takes one off.
/// </summary>
public sealed record Listing(Guid Id, string Game, decimal Price, int OnHand)
{
    public static Listing Create(SinglesStocked stocked) =>
        new(stocked.ListingId, stocked.Game, stocked.Price, stocked.Count);

    public static Listing Create(SinglesTradedIn tradedIn) =>
        new(tradedIn.ListingId, tradedIn.Game, tradedIn.Price, tradedIn.Count);

    public Listing Apply(SinglesStocked stocked) => this with { OnHand = OnHand + stocked.Count };

    public Listing Apply(SinglesTradedIn tradedIn) => this with { OnHand = OnHand + tradedIn.Count };

    public Listing Apply(SingleSold sold) => this with { OnHand = OnHand - 1 };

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

## Appendix F — `src/CritterCards/Singles/ShelfListing.cs`

````csharp
using CritterCards.TradeIns;
using Marten;
using Marten.Events.Aggregation;

namespace CritterCards.Singles;

/// <summary>Slice 2: one listing on the shelf with any left, built from SinglesStocked, SinglesTradedIn and SingleSold.</summary>
public sealed record ShelfListing(
    Guid ListingId,
    string Game,
    string Card,
    string Set,
    Finish Finish,
    Condition Condition,
    decimal Price,
    int OnHand);

/// <summary>
/// Keeps the shelf: one ShelfListing for each listing with any left, updated inline, in the same save
/// as the event that changes it. A restock or a trade-in adds its count, a sale takes one off, and the
/// sale of the last copy takes the listing off the shelf until it is restocked or traded in.
/// </summary>
public sealed class ShelfProjection : SingleStreamProjection<ShelfListing, Guid>
{
    public static ShelfListing Create(SinglesStocked stocked) =>
        new(stocked.ListingId, stocked.Game, stocked.Card, stocked.Set, stocked.Finish, stocked.Condition, stocked.Price, stocked.Count);

    public static ShelfListing Create(SinglesTradedIn tradedIn) =>
        new(tradedIn.ListingId, tradedIn.Game, tradedIn.Card, tradedIn.Set, tradedIn.Finish, tradedIn.Condition, tradedIn.Price, tradedIn.Count);

    public static ShelfListing Apply(SinglesStocked stocked, ShelfListing listing) =>
        listing with { OnHand = listing.OnHand + stocked.Count };

    public static ShelfListing Apply(SinglesTradedIn tradedIn, ShelfListing listing) =>
        listing with { OnHand = listing.OnHand + tradedIn.Count };

    public static ShelfListing Apply(SingleSold sold, ShelfListing listing) =>
        listing with { OnHand = listing.OnHand - 1 };

    public static bool ShouldDelete(SingleSold sold, ShelfListing listing) => listing.OnHand <= 1;
}

/// <summary>Slice 2's view as a clerk asks for it.</summary>
public static class Shelf
{
    /// <summary>The shelf: each listing with any left, under its game, in order of card.</summary>
    public static async Task<ILookup<string, ShelfListing>> ByGame(
        IQuerySession session, CancellationToken cancellation = default)
    {
        var listings = await session.Query<ShelfListing>()
            .OrderBy(listing => listing.Game)
            .ThenBy(listing => listing.Card)
            .ToListAsync(cancellation);

        return listings.ToLookup(listing => listing.Game);
    }
}
````

## Appendix G — `src/CritterCards/TradeIns/TradeIn.cs`

````csharp
using CritterCards.Singles;
using Marten;
using JasperFx.Events;

namespace CritterCards.TradeIns;

/// <summary>The listings a stack names, each fetched for writing: one stream for each listing, however many lines name it.</summary>
public sealed record StackListings(IReadOnlyDictionary<Guid, IEventStream<Listing>> Streams);

/// <summary>
/// What a trade-in does, however the shop pays for it: it fetches the listings a stack names, says why the stack is
/// refused if it is, takes the stack onto its listings, and works out what the shop pays for it.
/// </summary>
public static class TradeIn
{
    /// <summary>A trade-in line's listing id.</summary>
    public static Guid ListingIdOf(TradeInLine line) =>
        Listing.IdFor(line.Game, line.Card, line.Set, line.Finish, line.Condition);

    /// <summary>Fetches every listing the stack names in one round trip.</summary>
    public static async Task<StackListings> Fetch(
        IReadOnlyList<TradeInLine> lines, IDocumentSession session, CancellationToken cancellation = default)
    {
        var listingIds = lines.Select(ListingIdOf).Distinct().ToList();
        if (listingIds.Count == 0)
            return new StackListings(new Dictionary<Guid, IEventStream<Listing>>());

        var streams = await session.Events.FetchManyForWriting<Listing>(listingIds, cancellation);
        return new StackListings(streams.ToDictionary(stream => stream.Id));
    }

    /// <summary>
    /// Why the stack is refused, or null if it is not. One line that would be refused refuses the whole stack. A
    /// listing's price is its own, or for a listing the stack opens, its first line's.
    /// </summary>
    public static string? RefusalOf(IReadOnlyList<TradeInLine> lines, StackListings listings)
    {
        if (lines.Count == 0)
            return "A trade-in must have at least one line.";

        foreach (var line in lines)
        {
            if (!Games.All.Contains(line.Game))
                return $"The shop does not sell {line.Game}.";
            if (line.Price <= 0m)
                return "A price must be more than zero.";
            if (line.Count < 1)
                return "A count must be at least one.";
        }

        var prices = new Dictionary<Guid, decimal>();
        foreach (var line in lines)
        {
            var listingId = ListingIdOf(line);
            var price = listings.Streams[listingId].Aggregate?.Price ?? prices.GetValueOrDefault(listingId, line.Price);
            if (line.Price != price)
                return $"This listing is priced at {price}; a trade-in line must be too.";
            prices[listingId] = price;
        }

        return null;
    }

    /// <summary>
    /// Appends one SinglesTradedIn for each line to its listing's stream, opening any listing not yet stocked, and
    /// returns how many cards the stack holds. Nothing is saved here.
    /// </summary>
    public static int Buy(Guid tradeInId, IReadOnlyList<TradeInLine> lines, StackListings listings)
    {
        foreach (var line in lines)
        {
            var listingId = ListingIdOf(line);
            listings.Streams[listingId].AppendOne(new SinglesTradedIn(
                listingId,
                line.Game,
                line.Card,
                line.Set,
                line.Finish,
                line.Condition,
                line.Price,
                line.Count,
                tradeInId));
        }

        return lines.Sum(line => line.Count);
    }

    /// <summary>
    /// What the shop pays for a stack at a trade-in rate: for each card, the rate's share of its line's price, rounded
    /// down to the cent.
    /// </summary>
    public static decimal Pays(IReadOnlyList<TradeInLine> lines, decimal rate) =>
        lines.Sum(line => Math.Floor(line.Price * rate * 100m) / 100m * line.Count);
}
````

## Appendix H — `src/CritterCards/TradeIns/TradeInForCash.cs`

````csharp
using Marten;
using Microsoft.AspNetCore.Mvc;
using Wolverine.Http;
using Wolverine.Marten;

namespace CritterCards.TradeIns;

/// <summary>
/// Slice 8: the clerk buys a customer's stack of singles for cash. The stack is bought together or refused together.
/// The trade-in id is minted by whoever sends the command, a new UUID for each trade-in, so the command carries it.
/// </summary>
public sealed record TradeInForCash(
    Guid TradeInId,
    IReadOnlyList<TradeInLine> Lines);

/// <summary>The cash paid for a trade-in, appended to the trade-in's own stream, under its trade-in id.</summary>
public sealed record TradeInPaidInCash(
    Guid TradeInId,
    int Cards,
    decimal CashPaid,
    DateTimeOffset PaidAt);

/// <summary>
/// Handles TradeInForCash as a Wolverine message and as an HTTP endpoint, POST /trade-ins/cash. Wolverine runs Load,
/// then Validate, then Handle, and saves once after Handle, so the stack and its payment are recorded together or
/// not at all.
/// </summary>
public static class TradeInForCashHandler
{
    public static Task<StackListings> LoadAsync(
        TradeInForCash command, IDocumentSession session, CancellationToken cancellation) =>
        TradeIn.Fetch(command.Lines, session, cancellation);

    public static ProblemDetails Validate(TradeInForCash command, StackListings listings) =>
        TradeIn.RefusalOf(command.Lines, listings) is { } reason
            ? new ProblemDetails { Detail = reason, Status = 400 }
            : WolverineContinue.NoProblems;

    [WolverinePost("/trade-ins/cash"), EmptyResponse]
    public static StartStreamWithoutAggregate Handle(TradeInForCash command, StackListings listings, TimeProvider clock)
    {
        var cards = TradeIn.Buy(command.TradeInId, command.Lines, listings);
        var paid = new TradeInPaidInCash(
            command.TradeInId, cards, TradeIn.Pays(command.Lines, Shop.CashTradeInRate), clock.GetUtcNow());

        // A new stream: a trade-in id used before fails the save, and nothing of this trade-in is recorded.
        return MartenOps.StartStream(command.TradeInId, paid);
    }
}
````

## Appendix I — `tests/CritterCards.Specs/CritterCards.Specs.csproj`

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
    <PackageReference Include="Microsoft.Bcl.Cryptography" />
  </ItemGroup>

  <ItemGroup>
    <ProjectReference Include="../../src/CritterCards/CritterCards.csproj" />
  </ItemGroup>

</Project>
````

## Appendix J — `tests/CritterCards.Specs/SpecStore.cs`

````csharp
using Marten;
using Testcontainers.PostgreSql;

namespace CritterCards.Specs;

/// <summary>
/// The event store the specs run against: a PostgreSQL container that Testcontainers starts in
/// Docker once per spec run and removes at its end. Specs that use it run one at a time, and each
/// starts from an empty store: no events, and no documents the projections keep.
/// </summary>
public static class SpecStore
{
    public const string Image = "postgres:19.0";
    public const string NotInParallelKey = "event store";

    private static PostgreSqlContainer? postgres;
    private static DocumentStore? store;

    public static string ConnectionString =>
        postgres?.GetConnectionString() ?? throw new InvalidOperationException("The PostgreSQL container has not started.");

    public static DocumentStore Store =>
        store ?? throw new InvalidOperationException("The PostgreSQL container has not started.");

    [Before(TestSession)]
    public static async Task StartPostgres()
    {
        postgres = new PostgreSqlBuilder(Image).Build();
        await postgres.StartAsync();
        store = EventStore.For(postgres.GetConnectionString());
    }

    [After(TestSession)]
    public static async Task StopPostgres()
    {
        store?.Dispose();
        if (postgres is not null)
            await postgres.DisposeAsync();
    }

    public static async Task Empty()
    {
        await Store.Advanced.Clean.DeleteAllEventDataAsync();
        await Store.Advanced.Clean.DeleteAllDocumentsAsync();
    }

    public static async Task Given(Guid streamId, params object[] events)
    {
        await using var session = Store.LightweightSession();
        session.Events.Append(streamId, events);
        await session.SaveChangesAsync();
    }

    public static async Task<IReadOnlyList<object>> EventsOf(Guid streamId)
    {
        await using var session = Store.QuerySession();
        var events = await session.Events.FetchStreamAsync(streamId);
        return events.Select(e => e.Data).ToList();
    }

    public static async Task<int> EventCount()
    {
        await using var session = Store.QuerySession();
        return await session.Events.QueryAllRawEvents().CountAsync();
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
/// starts, with a clock stopped at Now. Wolverine runs in solo mode with no external transports.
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

## Appendix L — `tests/CritterCards.Specs/TradeInForCashSpecs.cs`

````csharp
using Alba;
using Bobcat;
using Bobcat.TUnit;
using CritterCards.Singles;
using CritterCards.TradeIns;
using Wolverine.Tracking;

namespace CritterCards.Specs;

/// <summary>
/// Trade in for cash runs on the shop's host. Each spec sends its command through Wolverine, as a message, and the
/// last one posts it to the HTTP endpoint with Alba. Over the bus a refused trade-in records nothing; over HTTP it is
/// a 400 with its reason.
/// </summary>
[BobcatFeature("Trade in for cash"), BobcatScenario]
[BobcatSlice(SliceType = typeof(TradeInForCash), Chapter = "Trade-ins")]
[NotInParallel(SpecStore.NotInParallelKey)]
[ClassDataSource<ShopHost>(Shared = SharedType.PerTestSession)]
public class TradeInForCashSpecs(ShopHost shop)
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

    private static SinglesStocked MossbackBadgerStocked(decimal price, int count) =>
        new(MossbackBadger, Games.Thicket, "Mossback Badger", "Wildwood", Finish.NonFoil, Condition.NearMint, price, count);

    private static SinglesTradedIn MossbackBadgerTradedIn(decimal price, int count) =>
        new(MossbackBadger, Games.Thicket, "Mossback Badger", "Wildwood", Finish.NonFoil, Condition.NearMint, price, count, TheTradeIn);

    private static SinglesTradedIn CinderWolfTradedIn(decimal price, int count) =>
        new(CinderWolf, Games.Emberhowl, "Cinder Wolf", "Ashfall", Finish.Foil, Condition.LightlyPlayed, price, count, TheTradeIn);

    private static TradeInPaidInCash Paid(int cards, decimal cash) => new(TheTradeIn, cards, cash, ShopHost.Now);

    /// <summary>Sends TradeInForCash through Wolverine and waits until it is handled.</summary>
    private Task Send(params TradeInLine[] lines) =>
        shop.Host.InvokeMessageAndWaitAsync(new TradeInForCash(TheTradeIn, lines));

    private static async Task<int> OnHand(Guid listingId)
    {
        await using var session = SpecStore.Store.QuerySession();
        var listing = await session.Events.AggregateStreamAsync<Listing>(listingId);
        return listing!.OnHand;
    }

    [Before(Test)]
    public Task EmptyTheStore() => SpecStore.Empty();

    [Test]
    public async Task Buys_a_stack_for_cash()
    {
        // Given nothing
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(0);

        // When TradeInForCash, with two lines:
        //   Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 2
        //   Emberhowl, Cinder Wolf, set Ashfall, foil, lightly played, $4.00, count 1
        await Send(MossbackBadgerLine(2.50m, 2), CinderWolfLine(4.00m, 1));

        // Then SinglesTradedIn for the Mossback Badger listing: $2.50, count 2, for that trade-in
        await Assert.That(await SpecStore.EventsOf(MossbackBadger)).IsEquivalentTo(new object[] { MossbackBadgerTradedIn(2.50m, 2) });

        // And SinglesTradedIn for the Cinder Wolf listing: $4.00, count 1, for that trade-in
        await Assert.That(await SpecStore.EventsOf(CinderWolf)).IsEquivalentTo(new object[] { CinderWolfTradedIn(4.00m, 1) });

        // And TradeInPaidInCash for that trade-in: 3 cards, $4.50
        await Assert.That(await SpecStore.EventsOf(TheTradeIn)).IsEquivalentTo(new object[] { Paid(3, 4.50m) });
    }

    [Test]
    public async Task Adds_to_a_listing()
    {
        // Given SinglesStocked: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 3
        await SpecStore.Given(MossbackBadger, MossbackBadgerStocked(2.50m, 3));

        // When TradeInForCash, with one line: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 2
        await Send(MossbackBadgerLine(2.50m, 2));

        // Then SinglesTradedIn for the same listing, count 2
        await Assert.That(await SpecStore.EventsOf(MossbackBadger)).IsEquivalentTo(
            new object[] { MossbackBadgerStocked(2.50m, 3), MossbackBadgerTradedIn(2.50m, 2) });

        // And that listing has 5 on hand
        await Assert.That(await OnHand(MossbackBadger)).IsEqualTo(5);

        // And TradeInPaidInCash for that trade-in: 2 cards, $2.50
        await Assert.That(await SpecStore.EventsOf(TheTradeIn)).IsEquivalentTo(new object[] { Paid(2, 2.50m) });
    }

    [Test]
    public async Task Rounds_each_card_down_to_the_cent()
    {
        // Given nothing
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(0);

        // When TradeInForCash, with one line: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.99, count 1
        await Send(MossbackBadgerLine(2.99m, 1));

        // Then TradeInPaidInCash for that trade-in: 1 card, $1.49
        await Assert.That(await SpecStore.EventsOf(TheTradeIn)).IsEquivalentTo(new object[] { Paid(1, 1.49m) });
    }

    [Test]
    public async Task Refuses_an_empty_stack()
    {
        // Given nothing
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(0);

        // When TradeInForCash, with no lines
        await Send();

        // Then the command is refused and no event is appended
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(0);
    }

    [Test]
    public async Task Refuses_a_price_of_zero_or_less()
    {
        // Given nothing
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(0);

        // When TradeInForCash, with two lines:
        //   Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 2
        //   Emberhowl, Cinder Wolf, set Ashfall, foil, lightly played, $0.00, count 1
        await Send(MossbackBadgerLine(2.50m, 2), CinderWolfLine(0.00m, 1));

        // Then the command is refused and no event is appended, for either line
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(0);
    }

    [Test]
    public async Task Refuses_a_count_under_one()
    {
        // Given nothing
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(0);

        // When TradeInForCash, with two lines:
        //   Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 2
        //   Emberhowl, Cinder Wolf, set Ashfall, foil, lightly played, $4.00, count 0
        await Send(MossbackBadgerLine(2.50m, 2), CinderWolfLine(4.00m, 0));

        // Then the command is refused and no event is appended, for either line
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(0);
    }

    [Test]
    public async Task Refuses_a_game_the_shop_does_not_sell()
    {
        // Given nothing
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(0);
        await Assert.That(Games.All).DoesNotContain("Driftmoor");

        // When TradeInForCash, with two lines:
        //   Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 2
        //   a game the shop does not sell, a card, a set, foil, lightly played, $4.00, count 1
        await Send(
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

        // When TradeInForCash, with two lines:
        //   Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $3.00, count 2
        //   Emberhowl, Cinder Wolf, set Ashfall, foil, lightly played, $4.00, count 1
        await Send(MossbackBadgerLine(3.00m, 2), CinderWolfLine(4.00m, 1));

        // Then the command is refused and no event is appended, for either line
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(1);
    }

    [Test]
    public async Task Answers_over_http()
    {
        // Given nothing
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(0);

        // When POST /trade-ins/cash, with one line: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 2
        // Then the answer is 204 No Content
        await shop.Host.Scenario(x =>
        {
            x.Post.Json(new TradeInForCash(TheTradeIn, [MossbackBadgerLine(2.50m, 2)])).ToUrl("/trade-ins/cash");
            x.StatusCodeShouldBe(204);
        });

        // And TradeInPaidInCash for that trade-in: 2 cards, $2.50
        await Assert.That(await SpecStore.EventsOf(TheTradeIn)).IsEquivalentTo(new object[] { Paid(2, 2.50m) });

        // When POST /trade-ins/cash for another trade-in, with no lines
        // Then the answer is 400, a problem whose detail gives the reason, and no event is appended
        await shop.Host.Scenario(x =>
        {
            x.Post.Json(new TradeInForCash(Guid.NewGuid(), [])).ToUrl("/trade-ins/cash");
            x.StatusCodeShouldBe(400);
            x.ContentShouldContain("A trade-in must have at least one line.");
        });
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(2);
    }
}
````

## Appendix M — `tests/CritterCards.Specs/ShelfListingSpecs.cs`

````csharp
using Bobcat;
using Bobcat.TUnit;
using CritterCards.Singles;
using CritterCards.TradeIns;

namespace CritterCards.Specs;

[BobcatFeature("See the shelf"), BobcatScenario]
[BobcatSlice(SliceType = typeof(ShelfListing), Chapter = "Shelf to counter sale")]
[NotInParallel(SpecStore.NotInParallelKey)]
public class ShelfListingSpecs
{
    private static readonly Guid MossbackBadger = Listing.IdFor(
        Games.Thicket, "Mossback Badger", "Wildwood", Finish.NonFoil, Condition.NearMint);

    private static readonly Guid CinderWolf = Listing.IdFor(
        Games.Emberhowl, "Cinder Wolf", "Ashfall", Finish.Foil, Condition.LightlyPlayed);

    private static readonly DateTimeOffset Now = new(2026, 12, 9, 15, 30, 0, TimeSpan.Zero);

    private static readonly Guid ATradeIn = new("5b0e7c1a-9d2f-4c6b-8e3a-1f4d7a2c9b60");

    private static SinglesStocked MossbackBadgerStocked(int count) =>
        new(MossbackBadger, Games.Thicket, "Mossback Badger", "Wildwood", Finish.NonFoil, Condition.NearMint, 2.50m, count);

    private static ShelfListing MossbackBadgerOnTheShelf(int onHand) =>
        new(MossbackBadger, Games.Thicket, "Mossback Badger", "Wildwood", Finish.NonFoil, Condition.NearMint, 2.50m, onHand);

    private static SingleSold MossbackBadgerSold() => new(MossbackBadger, Games.Thicket, 2.50m, Now);

    private static async Task<ILookup<string, ShelfListing>> TheShelf()
    {
        await using var session = SpecStore.Store.QuerySession();
        return await Shelf.ByGame(session);
    }

    [Before(Test)]
    public Task EmptyTheStore() => SpecStore.Empty();

    [Test]
    public async Task Lists_each_listing_under_its_game()
    {
        // Given SinglesStocked: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 3
        await SpecStore.Given(MossbackBadger, MossbackBadgerStocked(3));

        // And SinglesStocked: Emberhowl, Cinder Wolf, set Ashfall, foil, lightly played, $6.00, count 1
        await SpecStore.Given(CinderWolf, new SinglesStocked(
            CinderWolf, Games.Emberhowl, "Cinder Wolf", "Ashfall", Finish.Foil, Condition.LightlyPlayed, 6.00m, 1));

        // Then the shelf shows Mossback Badger under Thicket with 3 on hand
        var shelf = await TheShelf();
        await Assert.That(shelf[Games.Thicket]).IsEquivalentTo(new[] { MossbackBadgerOnTheShelf(3) });

        // And the shelf shows Cinder Wolf under Emberhowl with 1 on hand
        await Assert.That(shelf[Games.Emberhowl]).IsEquivalentTo(new[]
        {
            new ShelfListing(CinderWolf, Games.Emberhowl, "Cinder Wolf", "Ashfall", Finish.Foil, Condition.LightlyPlayed, 6.00m, 1)
        });
    }

    [Test]
    public async Task Counts_down_on_a_sale()
    {
        // Given SinglesStocked: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 3
        // And SingleSold for that listing
        await SpecStore.Given(MossbackBadger, MossbackBadgerStocked(3), MossbackBadgerSold());

        // Then the shelf shows Mossback Badger with 2 on hand
        var shelf = await TheShelf();
        await Assert.That(shelf[Games.Thicket]).IsEquivalentTo(new[] { MossbackBadgerOnTheShelf(2) });
    }

    [Test]
    public async Task Keeps_a_listing_with_one_left()
    {
        // Given SinglesStocked: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 2
        // And SingleSold for that listing
        await SpecStore.Given(MossbackBadger, MossbackBadgerStocked(2), MossbackBadgerSold());

        // Then the shelf shows Mossback Badger with 1 on hand
        var shelf = await TheShelf();
        await Assert.That(shelf[Games.Thicket]).IsEquivalentTo(new[] { MossbackBadgerOnTheShelf(1) });
    }

    [Test]
    public async Task Drops_a_listing_at_zero()
    {
        // Given SinglesStocked: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 1
        // And SingleSold for that listing
        await SpecStore.Given(MossbackBadger, MossbackBadgerStocked(1), MossbackBadgerSold());

        // Then the shelf does not show Mossback Badger
        var shelf = await TheShelf();
        await Assert.That(shelf[Games.Thicket]).IsEmpty();
    }

    [Test]
    public async Task Counts_traded_in_copies()
    {
        // Given SinglesStocked: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 3
        // And SinglesTradedIn for that listing: $2.50, count 2
        await SpecStore.Given(MossbackBadger, MossbackBadgerStocked(3), new SinglesTradedIn(
            MossbackBadger, Games.Thicket, "Mossback Badger", "Wildwood", Finish.NonFoil, Condition.NearMint, 2.50m, 2, ATradeIn));

        // Then the shelf shows Mossback Badger with 5 on hand
        var shelf = await TheShelf();
        await Assert.That(shelf[Games.Thicket]).IsEquivalentTo(new[] { MossbackBadgerOnTheShelf(5) });
    }

    [Test]
    public async Task Shows_a_listing_a_trade_in_opened()
    {
        // Given SinglesTradedIn: Emberhowl, Cinder Wolf, set Ashfall, foil, lightly played, $4.00, count 1
        await SpecStore.Given(CinderWolf, new SinglesTradedIn(
            CinderWolf, Games.Emberhowl, "Cinder Wolf", "Ashfall", Finish.Foil, Condition.LightlyPlayed, 4.00m, 1, ATradeIn));

        // Then the shelf shows Cinder Wolf under Emberhowl with 1 on hand
        var shelf = await TheShelf();
        await Assert.That(shelf[Games.Emberhowl]).IsEquivalentTo(new[]
        {
            new ShelfListing(CinderWolf, Games.Emberhowl, "Cinder Wolf", "Ashfall", Finish.Foil, Condition.LightlyPlayed, 4.00m, 1)
        });
    }
}
````

---

## Report skeleton

The pass writes `docs/handoffs/box-3-pass-1-report.md` in this form. Plan and Projected spend are committed before the work starts; the rest is written after it.

````markdown
# Box 3 · pass 1 — report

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
