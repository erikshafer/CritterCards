# Box 4 · pass 3 — the views on Wolverine, green

*Drafted 2026-12-11 (US Central; 2026-12-12 UTC) on Erik's PC, after box 4, pass 2 merged (pull request 35), with three cards put to Erik while it was drafted. Frozen when it merges to `main` on Erik's yes. Not edited after that; a revised handoff is a new file. Branch: `box-4/pass-3-views-on-wolverine`. Base: `main` at the commit that adds this file. What `AGENTS.md` and `docs/rulings.md` say stands; this handoff names only how its pass differs.*

## Task

Give each of the three views a GET endpoint on Wolverine, and read each view in its specs as a clerk does, over that endpoint.
- See the shelf answers `GET /shelf`, and see sealed on the shelf answers `GET /shelf/sealed`. Each streams its listings' JSON straight from the store with `StreamMany`, in order of game, so each game's listings come together.
- See today's sales answers `GET /sales/today`: the shop's day the clock is on, with none sold if no sale has been counted on it.
- Marten writes its JSON in camel case, so the two shelves streamed from the store answer in the same shape as every other endpoint.
- The query helpers the specs used, `Shelf.ByGame`, `SealedShelf.ByGame` and `Sales.Today`, give way to the three endpoints.
- The specs of the three views are written in Bobcat's step vocabulary, on `ShopSpec`. Each arranges events and reads its view with `WhenReading` over its endpoint. Today's sales' specs count the sales first, with an async daemon of their own, as they do now.

When the pass is done:
- The 13 specs of the three views pass, rewritten under the names they have now.
- The 63 other specs that passed before stay green, 76 in all.
- No spec is skipped.
- See the shelf, See today's sales and See sealed on the shelf move to Green with the state-page rewrite.

This pass is mechanical. Every file it writes is given below, word for word, and every check below was run on these exact files before the freeze.

**First:** commit `docs/handoffs/box-4-pass-3-report.md` holding only `## Plan` and `## Projected spend` (the seven currencies that the glossary's "Spend" names). Box 4, pass 2 placed six files and ran two state-page commands the same way; project from its report.

**Then check Docker.** This pass runs in a Remote Control session on Erik's PC, in `C:\Code\CritterCards`. Every command in this handoff runs there in Git Bash, at the repo root. The specs need a running Docker engine, because Testcontainers starts PostgreSQL in it; Docker Desktop provides it on Erik's PC. Run:

```sh
docker info --format '{{.ServerVersion}}'
```

It prints a version number. If it prints an error, ask Erik in the thread to start Docker Desktop, and go on once it runs. That is not a stop. Do not install or reconfigure Docker.

**Then place the files.** Each appendix holds one file's full text, between a line of four backticks with a language tag and the next line of four backticks. Run the command below at the repo root, as a shell command at the prompt, once for each appendix, with `X` the appendix letter and `FILE` the file's path. Every appendix replaces a file already there. Run no `dotnet new`, `dotnet add` or `dotnet sln` command, and write no script file.

```sh
awk -v h="## Appendix X " 'index($0,h)==1{f=1;next} f&&/^````/{if(o)exit;o=1;next} f&&o{print}' docs/handoffs/box-4-pass-3.md > FILE
```

| Appendix | File | Change |
|---|---|---|
| A | `src/CritterCards/EventStore.cs` | Marten writes its JSON in camel case |
| B | `src/CritterCards/Singles/ShelfListing.cs` | `ShelfEndpoint`, the endpoint `GET /shelf`, in place of `Shelf` |
| C | `src/CritterCards/Sealed/SealedShelfListing.cs` | `SealedShelfEndpoint`, the endpoint `GET /shelf/sealed`, in place of `SealedShelf` |
| D | `src/CritterCards/Singles/TodaysSales.cs` | `TodaysSalesEndpoint`, the endpoint `GET /sales/today`, in place of `Sales` |
| E | `tests/CritterCards.Specs/ShelfListingSpecs.cs` | Six specs in Bobcat's step vocabulary, each reading `GET /shelf` |
| F | `tests/CritterCards.Specs/SealedShelfSpecs.cs` | Four specs in Bobcat's step vocabulary, each reading `GET /shelf/sealed` |
| G | `tests/CritterCards.Specs/TodaysSalesSpecs.cs` | Three specs in Bobcat's step vocabulary, each counting the sales and reading `GET /sales/today` |

**Then update the state page.** Run these three commands at the repo root. They are the state-page rewrite: each changes one row of the slice stages from Handed off to Green. The state page has no appendix; check 2's hash says whether the commands wrote what the freeze expects.

```sh
DOTNET_NOLOGO=1 DOTNET_CLI_TELEMETRY_OPTOUT=1 dotnet run scripts/state-page.cs -- stage "See the shelf" Green
DOTNET_NOLOGO=1 DOTNET_CLI_TELEMETRY_OPTOUT=1 dotnet run scripts/state-page.cs -- stage "See today's sales" Green
DOTNET_NOLOGO=1 DOTNET_CLI_TELEMETRY_OPTOUT=1 dotnet run scripts/state-page.cs -- stage "See sealed on the shelf" Green
```

Commit the seven files and the state page, in one or more commits, staging by path.

**Then run the skills.** Once the files are placed and checks 1 to 8 have come out as below, run each of the five JasperFx AI skills that Constraints names over the files it names there, as a review. Log each run in the report, and report what each finds under Context. A finding changes no file.

**Done when.** Checks that are commands go into the report's Verified, each as the command and its full output, as the charter's Oracle requires. The rest are for the look-over to judge.
- Run every `dotnet` command with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set, so its output holds no first-run banner.
- Where a check names an exit code, show it as `$ echo $?` and its output, run in the same shell straight after the command.
- `BASE` is the hash of the base commit: the commit on `main` that adds this handoff. Use the hash itself, never a local `main`, which may be behind, and name it in the report.
- Where a check gives the lines a command must print, compare them with `diff --strip-trailing-cr`, so Windows line endings are not a difference.
- Checks 1 to 8 are commands, run at the repo root after the files are committed. Checks 9 to 11 are for the look-over.

1. `git diff --name-only BASE...HEAD` prints exactly these 9 paths, and nothing else: `docs/handoffs/box-4-pass-3-report.md`, `docs/state.md`, `src/CritterCards/EventStore.cs`, `src/CritterCards/Sealed/SealedShelfListing.cs`, `src/CritterCards/Singles/ShelfListing.cs`, `src/CritterCards/Singles/TodaysSales.cs`, `tests/CritterCards.Specs/SealedShelfSpecs.cs`, `tests/CritterCards.Specs/ShelfListingSpecs.cs`, `tests/CritterCards.Specs/TodaysSalesSpecs.cs`.
2. The command below prints exactly the hashes below it. `-t` makes Git Bash print two spaces before each path, as Linux does. A mismatch means a file is not its appendix, or the state page is not what the commands write. It is a stop, not a fix by hand.

```sh
sha256sum -t src/CritterCards/EventStore.cs src/CritterCards/Singles/ShelfListing.cs src/CritterCards/Sealed/SealedShelfListing.cs src/CritterCards/Singles/TodaysSales.cs tests/CritterCards.Specs/ShelfListingSpecs.cs tests/CritterCards.Specs/SealedShelfSpecs.cs tests/CritterCards.Specs/TodaysSalesSpecs.cs docs/state.md
```

```text
0c8ea6669e7b2ebb05fde2fe8c7600bf30303954950a3c7d1de02df86cd8d1fa  src/CritterCards/EventStore.cs
62430244c85a290be941b793ca6d072b172a4eb1007b0ef1551a55b167c99e83  src/CritterCards/Singles/ShelfListing.cs
c794810d77571faafc1dc0422e82ad1647bb35325b42cbe9cadc3eb7d3c0365c  src/CritterCards/Sealed/SealedShelfListing.cs
3db07700b22ffca229e3f121c3036ff044d21602e0601ef85633c05dcbbe8884  src/CritterCards/Singles/TodaysSales.cs
d2f409d662e2012931befd550e98871ee000ff4b9f74c899695e8db17b70ca4b  tests/CritterCards.Specs/ShelfListingSpecs.cs
a4c4d94ae7a6e374907247c983eb85ccf6103b2052230ea61b1ad46e5b16733a  tests/CritterCards.Specs/SealedShelfSpecs.cs
d386923f95dad7a4c41cf61b5c628518b1c2e9b6310d595dbdd832b36c5c9a39  tests/CritterCards.Specs/TodaysSalesSpecs.cs
1074f36545c36a58d8234b1630776afeab1f4f1aa937bb989e78f83b0a258d1f  docs/state.md
```

3. `git grep -nE '\b(Shelf|SealedShelf)\.ByGame\b|\bSales\.Today\b' -- src tests` prints nothing and exits 1: no tracked file under `src` or `tests` names a query helper that the endpoints replace.
4. `git diff -U0 BASE...HEAD -- docs/state.md | grep '^[-+]|'` prints exactly these six lines, in this order: the state page changed in the rows of the three views, and nowhere else.

```text
-| See the shelf | `ShelfListingSpecs` | Handed off |
+| See the shelf | `ShelfListingSpecs` | Green |
-| See today's sales | `TodaysSalesSpecs` | Handed off |
+| See today's sales | `TodaysSalesSpecs` | Green |
-| See sealed on the shelf | `SealedShelfSpecs` | Handed off |
+| See sealed on the shelf | `SealedShelfSpecs` | Green |
```

5. `dotnet build CritterCards.slnx` exits 0, and its last lines say `0 Warning(s)` and `0 Error(s)`.
6. `dotnet test --solution CritterCards.slnx` exits 0, and its summary says `total: 76`, `failed: 0`, `succeeded: 76` and `skipped: 0`.
7. `dotnet test --solution CritterCards.slnx --output Detailed | grep -E '^(passed|skipped|failed) ' | sed 's/ (.*//' | sort` prints the 76 lines below. All pass. A name shows more than once where specs of different slices share it. The list is the one box 4, pass 2 froze: no spec is renamed, added or removed.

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

**Why this pass.** It reaches box 4's fifth good state on `docs/state.md`: see the shelf, see sealed on the shelf and see today's sales each answer a GET endpoint on Wolverine, with their specs in Bobcat's step vocabulary and green. With it, every slice of chapters 1 and 2 runs on Wolverine with an HTTP endpoint.

**Decided before this pass.** All of these are in `docs/rulings.md` at the commit that adds this handoff.
- Erik's pick, on a card while box 4, pass 2's handoff was drafted: none of the three views got an HTTP endpoint in that pass, and a box 4, pass 3 gives all three GET endpoints, with their specs in Bobcat's step vocabulary; today's sales is an async projection, so its HTTP spec needs the daemon caught up.
- Erik's ruling that handlers use Wolverine's aggregate handler workflow wherever a slice's shape fits it, and the Critter Stack's own idioms and features in general. A view has no command, so nothing here is in the aggregate handler workflow; the shelves use Marten's own `StreamMany`, which Wolverine.HTTP runs as an endpoint's answer.
- Box 4, pass 1's rulings on `ShopSpec` and Bobcat's step vocabulary, and the box 3 ruling that the specs' host, `ShopHost`, runs Wolverine as a mediator only, so it starts no async daemon.
- The rulings on today's sales: a view kept by an async projection, one document for each of the shop's days, in the shop's time zone, US Central; a quiet day shows none sold.
- Three cards put to Erik while this handoff was drafted, each named below where it applies: Marten's JSON in camel case, the view specs reading over their endpoints, and this pass's good state as box 4's fifth, cut first.
- The rulings this handoff proposes, which its freeze rules: how the three endpoints are built, the specs, and the stages, as below.

The pull request that adds this handoff also set See the shelf, See today's sales and See sealed on the shelf to Handed off. Those three rows read Handed off when this pass starts.

**How the shelves are built.** `ShelfEndpoint.Get` is the endpoint `GET /shelf`. It takes an `IQuerySession` and returns a `StreamMany<ShelfListing>` over the shelf's listings, in order of game, then card. Marten writes the listings' JSON array straight from the store to the response, with no round trip through .NET objects, and answers 200, with `[]` for an empty shelf. `SealedShelfEndpoint.Get` is `GET /shelf/sealed`, the same over the sealed shelf, in order of game, then set, then kind. Kind orders as it is declared: booster pack, booster box, starter deck.

The shelves answer one flat list each, not a list per game: each listing carries its game, and the order brings each game's listings together, as `Shelf.ByGame` and `SealedShelf.ByGame` did with a lookup. Neither endpoint injects an `IDocumentSession`, so no transaction wraps a read.

**How today's sales is built.** `TodaysSalesEndpoint.Get` is `GET /sales/today`. It loads the `TodaysSales` of the shop's day the clock is on, and answers it, or none sold, 0 singles, 0 sealed and $0.00, if no sale has been counted on that day. It is the body of `Sales.Today`, moved, and answers through Wolverine's own JSON. Marten's `StreamOne` would answer 404 on a quiet day, against the ruling that a quiet day shows none sold, so today's sales does not stream.

**How Marten writes JSON.** `EventStore.Configure` sets Marten's serializer to System.Text.Json with camel case: `UseSystemTextJsonForSerialization(casing: Casing.CamelCase)`. Marten's default writes members as they are named in C#, so the shelves streamed from the store would answer `"OnHand"` where `GET /store-credit/{phone}` and `GET /sales/today` answer through ASP.NET Core's JSON options with `"onHand"`. Enums stay numbers in both. Camel case went to Erik on a card while this handoff was drafted.

This changes how every event and document is stored, not only the views. No data is kept outside the specs: the shop has never been deployed, and each spec starts from an empty store. The specs' own store, `SpecStore.Store`, is built by the same `EventStore.Configure`, so it reads and writes what the host does.

**How the specs run.** `ShelfListingSpecs`, `SealedShelfSpecs` and `TodaysSalesSpecs` each derive from `ShopSpec`, take `ShopHost` through `[ClassDataSource<ShopHost>(Shared = SharedType.PerTestSession)]`, and carry `[NotInParallel(SpecStore.NotInParallelKey)]`, as the six spec classes on `ShopSpec` do. `ShopSpec`, `ShopHost`, `SpecStore` and `AnotherClerk` do not change.
- Givens are events (`GivenEvents`), the one act is `WhenReading`, a GET of the view's endpoint that returns its body, and the Thens are `ThenResponseIs` and `ThenMatches`, with two steps of the classes' own, below. `ThenMatches` judges a list as a set, in any order.
- Each spec keeps its name. The "Lists each … under its game" spec of each shelf stocks three listings, in an order other than the shelf's, and claims both what the shelf lists and its order, with a step of its own written with Bobcat's `SpecAssert`: "the shelf lists, in this order, …" and "the sealed shelf lists, in this order, …". The shelf's spec also claims the answer's field names are in camel case.
- Today's sales' specs keep the host's clock, 4 PM UTC on 10 December 2026, 10 AM at the shop, and so move their sales to that day: yesterday evening at the shop is still 8:30 PM on 9 December there, though already 10 December in UTC. Each counts the sales with its own step, "the sales are counted": an async daemon built on `SpecStore.Store` and run until it has caught up, as the specs count them now, then disposed. The host runs no daemon, so it is the only one on the store, and the race the box 3 ruling closed cannot come back.
- The step helpers are `internal`: Bobcat needs them `public` or `internal` to record them, and TUnit warns of a `public` method with no `[Test]`.

That every view spec reads over its endpoint went to Erik on a card while this handoff was drafted. Bobcat's own `ThenReadModel` waits for every async projection to catch up before it reads, and on the specs' host none runs, so a read of the shelf waited 20 seconds for today's sales and failed: "Behind: 'TodaysSales:All' at 0 of 2".

**Not in this pass.**
- No change to `global.json`, `Directory.Packages.props`, either `.csproj`, `CritterCards.slnx`, `Program.cs` or the CI workflow. No pin moves. `StreamMany` comes from Marten.AspNetCore, which WolverineFx.Http.Marten 7.0.1 already brings in at 10.0.1.
- None of these is touched: the projections in `ShelfListing.cs`, `SealedShelfListing.cs` and `TodaysSales.cs`, which keep their `Create` and `Apply` methods; `Shop.cs`, `Kind.cs`, `Listing.cs`, `SealedListing.cs`, every command slice, everything under `src/CritterCards/Credit/` and `src/CritterCards/TradeIns/`, `ShopHost.cs`, `ShopSpec.cs`, `SpecStore.cs`, `AnotherClerk.cs`, and every spec class but the three of this pass.
- `StoreCreditSpecs` keeps its comments and TUnit asserts; the cut list's row on chapter 3's idioms holds it.
- No spec of the gaps that box 4, pass 2's look-over found, a sale that cannot take its lock at all and the message path's missing error policy: Erik parked both on the cut list, in the pull request that adds this handoff.
- The ledger on the state page is not touched; the coordinator adds box 4's sessions as Erik counts them.
- No change to `README.md`, `AGENTS.md`, `docs/charter.md`, `docs/constraints.md`, `docs/cut-list.md`, `docs/glossary.md`, `docs/rulings.md`, `docs/tooling-triggers.md` or `docs/handoffs/template.md`. The pull request that adds this handoff wrote this pass's rulings and its cut-list row.
- The canvas is not touched here. When the views go Green, the retrospective's thread brings them in line, with the endpoints as named here.
- The open items on `docs/state.md` stay open.

**Checked before the freeze**, on 2026-12-12 UTC on Erik's PC, on SDK 11.0.101 with Docker 29.10.1. In a scratch clone of the branch that adds this handoff, these exact files were placed with the command above and the state-page commands run as above. They gave every output above: the build had no warnings, and `dotnet test` reported 76 specs, all passing. The full suite then ran 20 more times in a row in that scratch clone, 76 passing each time.

Each of six changes made by hand, then undone, failed the specs that should catch it, so the specs can fail:
- Marten's serializer left at its default failed "Lists each listing under its game", at its camel case step: the answer named a listing's count on hand `"OnHand"`.
- The shelf ordered by game only, without `ThenBy` on the card, failed "Lists each listing under its game": "Pyre Fox, Mossback Badger, Fernback Toad" where "Pyre Fox, Fernback Toad, Mossback Badger" was expected.
- The sealed shelf ordered without `ThenBy` on the kind failed "Lists each sealed listing under its game", with the Wildwood booster box before its booster pack.
- `ShelfProjection.ShouldDelete` returning false failed "Drops a listing at zero": a listing the spec did not expect.
- "The sales are counted" with its `CatchUpAsync` taken out failed "Counts todays sales only" and "Counts sealed product too": 0 sold where 2 singles, and 1 single and 1 sealed product, were expected.
- `SalesByDayProjection` keying each sale by its UTC day, not the shop's, failed all three of today's sales' specs: yesterday evening's sale at the shop was counted today.

**Findings while drafting**, none of which changes this pass:
- `StreamMany` writes the documents as Marten stores them. With Marten's default serializer the shelf answered `{"ListingId": …, "OnHand": 2, "Finish": 0}`, while every other endpoint answers camel case through ASP.NET Core's JSON options. Wolverine's `WhenReading` read both, since it reads JSON without regard to case, so only a claim on the answer's text tells them apart.
- Bobcat's `ThenReadModel` and the other steps that read a projection wait for every async projection in the store, not only the one that builds what they read. On a host that runs no daemon, a read of an inline view waits its 20 seconds for an async one and fails with "This is the environment (a daemon behind, stopped or not running), not evidence about the ShelfListing itself".
- Bobcat's `ThenMatches` judges a list as a set: a shelf in the wrong order passed it. `Expect.Exactly` is for a collection member of an object, not a list on its own, and `SpecAssert.Check` cannot compare a list of records. The order is claimed with a step of the class's own over the cards' names.
- A step helper on a TUnit spec class must be `internal`: Bobcat needs `public` or `internal` (BOBCAT039), and TUnit warns of a `public` method without `[Test]` (TUnit0014), which a build with no warnings does not allow.
- The code Wolverine generates for `GET /shelf` and `GET /sales/today` opens a Marten session through its outbox factory and hands it to the endpoint as an `IQuerySession`; it never saves, so no transaction wraps a read. `GET /sales/today` writes its answer with a 404 for a null, which `TodaysSalesEndpoint.Get` never returns.
- Box 4, pass 2's rulings are dated 2026-12-12, the UTC date, where box 4, pass 1's used the date in US Central. This handoff's rulings use the date in US Central, 2026-12-11, as pass 1's did. The earlier entries are not changed.

**Skills run while drafting.** The JasperFx AI skills on Erik's PC, run by the thread that wrote this handoff. None was copied or committed.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 04:23:17 | `wolverine-http-marten-integration` | The three endpoints as drafted | Nothing | `StreamMany<T>` over an `IQueryable` streams a JSON array straight from the store, and `StreamOne<T>` answers 404 when nothing matches, so it does not fit today's sales, which answers none sold. Concrete return types and no `IResult`, as the skill prefers. |
| 04:23:20 | `critterstack-sdd-bobcat-authoring` | The three spec classes as drafted | Nothing | `WhenReading<T>` is the read act on `WolverineHttpSpec`; `ThenReadModel` waits for the async daemons first; `ThenMatches` judges structurally, a list as a set; a step helper must be `public` or `internal`, and `SpecAssert` reports a step of the class's own. |
| 04:31:32 | `marten-advanced-async-daemon-deep-dive` | `TodaysSalesSpecs.cs`, `Program.cs` | Nothing | A daemon built with `BuildProjectionDaemonAsync` and run with `CatchUpAsync` fits specs whose host runs none; two daemons on one store race on its progress, which the box 3 ruling closed. The shop's host keeps Wolverine-managed distribution, the skill's choice for production. |
| 04:31:36 | `wolverine-http-fundamentals` | The three endpoints, and the code Wolverine generates for `GET /shelf` and `GET /sales/today` | Nothing | A GET that takes an `IQuerySession` gets no transactional middleware under `AutoApplyTransactions`. Wolverine.HTTP answers through ASP.NET Core's JSON options, camel case, which is why Marten's own JSON is set to match. |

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
  - No behaviour beyond the appendices, and no change to any spec, the specs' host, `ShopSpec`, `SpecStore` or `AnotherClerk` beyond Appendices E, F and G.
  - No package reference or pin, no change to the CI workflow, no skill file and no `.claude/` folder.
  - No change to `README.md`, `AGENTS.md`, `docs/charter.md`, `docs/constraints.md`, `docs/cut-list.md`, `docs/glossary.md`, `docs/rulings.md`, `docs/tooling-triggers.md` or `docs/handoffs/template.md`.
  - The three state-page commands are run once each, as above, and the state page is changed in no other way.
- Use the JasperFx AI skills this handoff names, only to review the frozen code once it is placed and checks 1 to 8 have come out as above:
  - `wolverine-http-marten-integration`, over `ShelfListing.cs`, `SealedShelfListing.cs` and `TodaysSales.cs`;
  - `wolverine-http-fundamentals`, over `ShelfListing.cs`, `SealedShelfListing.cs` and `TodaysSales.cs`;
  - `marten-advanced-async-daemon-deep-dive`, over `TodaysSales.cs` and `TodaysSalesSpecs.cs`;
  - `marten-projections-single-stream`, over `EventStore.cs`, `ShelfListing.cs` and `SealedShelfListing.cs`;
  - `critterstack-sdd-bobcat-authoring`, over `ShelfListingSpecs.cs`, `SealedShelfSpecs.cs` and `TodaysSalesSpecs.cs`.

  Log each run in the report's skills log, under Constraints. A skill's finding is reported under Context; it changes no file. Never copy, upload or commit the skills.
- Do not edit this file. Do not merge. Commit messages and the pull request body carry no AI attribution.
- Every departure from this handoff, and every choice it left open, is one numbered deviation in the report.
- **Stop clause.** Stop if:
  - a check cannot run at all (no SDK, or Docker still not running once Erik has been asked);
  - a hash does not match after placing a file with the command above, or after running the state-page commands;
  - a query helper the endpoints replace is still named, as check 3 says;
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
/// has the same shape as every other answer.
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

---

## Appendix B — `src/CritterCards/Singles/ShelfListing.cs`

````csharp
using CritterCards.TradeIns;
using Marten;
using Marten.AspNetCore;
using Marten.Events.Aggregation;
using Wolverine.Http;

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

/// <summary>Slice 2's view as a clerk asks for it, and as the endpoint GET /shelf answers it.</summary>
public static class ShelfEndpoint
{
    /// <summary>
    /// The shelf: each listing with any left, in order of game, then card, so each game's listings come together.
    /// Marten streams the listings' JSON straight from the store to the response.
    /// </summary>
    [WolverineGet("/shelf")]
    public static StreamMany<ShelfListing> Get(IQuerySession session) =>
        new(session.Query<ShelfListing>()
            .OrderBy(listing => listing.Game)
            .ThenBy(listing => listing.Card));
}
````

---

## Appendix C — `src/CritterCards/Sealed/SealedShelfListing.cs`

````csharp
using Marten;
using Marten.AspNetCore;
using Marten.Events.Aggregation;
using Wolverine.Http;

namespace CritterCards.Sealed;

/// <summary>Slice 6: one sealed listing on the shelf with any left, built from SealedStocked and SealedSold.</summary>
public sealed record SealedShelfListing(
    Guid SealedListingId,
    string Game,
    string Set,
    Kind Kind,
    decimal Price,
    int OnHand);

/// <summary>
/// Keeps the sealed shelf: one SealedShelfListing for each sealed listing with any left, updated inline, in the
/// same save as the event that changes it. A restock adds its count, a sale takes one off, and the sale of the
/// last one takes the sealed listing off the shelf until it is restocked.
/// </summary>
public sealed class SealedShelfProjection : SingleStreamProjection<SealedShelfListing, Guid>
{
    public static SealedShelfListing Create(SealedStocked stocked) =>
        new(stocked.SealedListingId, stocked.Game, stocked.Set, stocked.Kind, stocked.Price, stocked.Count);

    public static SealedShelfListing Apply(SealedStocked stocked, SealedShelfListing listing) =>
        listing with { OnHand = listing.OnHand + stocked.Count };

    public static SealedShelfListing Apply(SealedSold sold, SealedShelfListing listing) =>
        listing with { OnHand = listing.OnHand - 1 };

    public static bool ShouldDelete(SealedSold sold, SealedShelfListing listing) => listing.OnHand <= 1;
}

/// <summary>Slice 6's view as a clerk asks for it, and as the endpoint GET /shelf/sealed answers it.</summary>
public static class SealedShelfEndpoint
{
    /// <summary>
    /// The sealed shelf: each sealed listing with any left, in order of game, then set, then kind, so each game's
    /// sealed listings come together. Marten streams the sealed listings' JSON straight from the store to the response.
    /// </summary>
    [WolverineGet("/shelf/sealed")]
    public static StreamMany<SealedShelfListing> Get(IQuerySession session) =>
        new(session.Query<SealedShelfListing>()
            .OrderBy(listing => listing.Game)
            .ThenBy(listing => listing.Set)
            .ThenBy(listing => listing.Kind));
}
````

---

## Appendix D — `src/CritterCards/Singles/TodaysSales.cs`

````csharp
using System.Globalization;
using CritterCards.Sealed;
using Marten;
using Marten.Events.Projections;
using Wolverine.Http;

namespace CritterCards.Singles;

/// <summary>
/// Slice 4: the count of singles and the count of sealed product sold on one of the shop's days, and their total,
/// built from SingleSold and SealedSold.
/// </summary>
public sealed record TodaysSales(
    DateOnly Day,
    int Singles,
    int Sealed,
    decimal Total)
{
    /// <summary>The document's id: its day, written as yyyy-MM-dd, since Marten cannot key a document by a DateOnly.</summary>
    public string Id => IdFor(Day);

    public static string IdFor(DateOnly day) => day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
}

/// <summary>
/// Keeps one TodaysSales for each of the shop's days, from the SingleSold of every listing and the SealedSold of
/// every sealed listing: a sale adds one item and its price to the day it was sold on, in the shop's time zone.
/// Marten's async daemon runs it after the save that appends the sale, so it can be a moment behind the till.
/// </summary>
public sealed class SalesByDayProjection : MultiStreamProjection<TodaysSales, string>
{
    public SalesByDayProjection()
    {
        Identity<SingleSold>(sold => TodaysSales.IdFor(Shop.DayOf(sold.SoldAt)));
        Identity<SealedSold>(sold => TodaysSales.IdFor(Shop.DayOf(sold.SoldAt)));
    }

    public static TodaysSales Create(SingleSold sold) => new(Shop.DayOf(sold.SoldAt), 1, 0, sold.Price);

    public static TodaysSales Create(SealedSold sold) => new(Shop.DayOf(sold.SoldAt), 0, 1, sold.Price);

    public static TodaysSales Apply(SingleSold sold, TodaysSales sales) =>
        sales with { Singles = sales.Singles + 1, Total = sales.Total + sold.Price };

    public static TodaysSales Apply(SealedSold sold, TodaysSales sales) =>
        sales with { Sealed = sales.Sealed + 1, Total = sales.Total + sold.Price };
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
            ?? new TodaysSales(today, 0, 0, 0m);
    }
}
````

---

## Appendix E — `tests/CritterCards.Specs/ShelfListingSpecs.cs`

````csharp
using Bobcat;
using Bobcat.TUnit;
using CritterCards.Singles;
using CritterCards.TradeIns;

namespace CritterCards.Specs;

/// <summary>
/// See the shelf runs on the shop's host, in Bobcat's step vocabulary. Each spec arranges a listing's events and reads
/// the shelf as a clerk does, from the endpoint GET /shelf. The shelf is kept by an inline projection, so it is up to
/// date as soon as the events are saved.
/// </summary>
[BobcatFeature("See the shelf"), BobcatScenario]
[BobcatSlice(SliceType = typeof(ShelfListing), Chapter = "Shelf to counter sale")]
[NotInParallel(SpecStore.NotInParallelKey)]
[ClassDataSource<ShopHost>(Shared = SharedType.PerTestSession)]
public class ShelfListingSpecs(ShopHost shop) : ShopSpec(shop)
{
    private static readonly Guid MossbackBadger = Listing.IdFor(
        Games.Thicket, "Mossback Badger", "Wildwood", Finish.NonFoil, Condition.NearMint);

    private static readonly Guid FernbackToad = Listing.IdFor(
        Games.Thicket, "Fernback Toad", "Wildwood", Finish.NonFoil, Condition.NearMint);

    private static readonly Guid PyreFox = Listing.IdFor(
        Games.Emberhowl, "Pyre Fox", "Ashfall", Finish.Foil, Condition.LightlyPlayed);

    private static readonly Guid CinderWolf = Listing.IdFor(
        Games.Emberhowl, "Cinder Wolf", "Ashfall", Finish.Foil, Condition.LightlyPlayed);

    private static readonly Guid ATradeIn = new("5b0e7c1a-9d2f-4c6b-8e3a-1f4d7a2c9b60");

    private static SinglesStocked MossbackBadgerStocked(int count) =>
        new(MossbackBadger, Games.Thicket, "Mossback Badger", "Wildwood", Finish.NonFoil, Condition.NearMint, 2.50m, count);

    private static ShelfListing MossbackBadgerOnTheShelf(int onHand) =>
        new(MossbackBadger, Games.Thicket, "Mossback Badger", "Wildwood", Finish.NonFoil, Condition.NearMint, 2.50m, onHand);

    private static SingleSold MossbackBadgerSold() => new(MossbackBadger, Games.Thicket, 2.50m, ShopHost.Now);

    /// <summary>The shelf lists these cards, in this order, and no others.</summary>
    [Then("the shelf lists, in this order, {cards}")]
    internal void ThenTheShelfListsInOrder(ShelfListing[]? shelf, params string[] cards) =>
        SpecAssert.Check(
            "the cards, in order",
            string.Join(", ", (shelf ?? []).Select(listing => listing.Card)),
            string.Join(", ", cards));

    /// <summary>The answer names its fields in camel case, as the shop's other answers do.</summary>
    [Then("the answer names its fields in camel case")]
    internal async Task ThenTheAnswerNamesItsFieldsInCamelCase() =>
        SpecAssert.Fact(
            (await LastResponse!.ReadAsTextAsync()).Contains("\"onHand\""),
            "the answer names a listing's count on hand \"onHand\"");

    [Test]
    public async Task Lists_each_listing_under_its_game()
    {
        await GivenEvents<Listing>(MossbackBadger, MossbackBadgerStocked(3));
        await GivenEvents<Listing>(PyreFox, new SinglesStocked(
            PyreFox, Games.Emberhowl, "Pyre Fox", "Ashfall", Finish.Foil, Condition.LightlyPlayed, 6.00m, 1));
        await GivenEvents<Listing>(FernbackToad, new SinglesStocked(
            FernbackToad, Games.Thicket, "Fernback Toad", "Wildwood", Finish.NonFoil, Condition.NearMint, 3.00m, 2));

        var shelf = await WhenReading<ShelfListing[]>("/shelf");

        ThenResponseIs(200);
        ThenMatches(shelf, new[]
        {
            new ShelfListing(PyreFox, Games.Emberhowl, "Pyre Fox", "Ashfall", Finish.Foil, Condition.LightlyPlayed, 6.00m, 1),
            new ShelfListing(FernbackToad, Games.Thicket, "Fernback Toad", "Wildwood", Finish.NonFoil, Condition.NearMint, 3.00m, 2),
            MossbackBadgerOnTheShelf(3),
        });
        ThenTheShelfListsInOrder(shelf, "Pyre Fox", "Fernback Toad", "Mossback Badger");
        await ThenTheAnswerNamesItsFieldsInCamelCase();
    }

    [Test]
    public async Task Counts_down_on_a_sale()
    {
        await GivenEvents<Listing>(MossbackBadger, MossbackBadgerStocked(3), MossbackBadgerSold());

        var shelf = await WhenReading<ShelfListing[]>("/shelf");

        ThenMatches(shelf, new[] { MossbackBadgerOnTheShelf(2) });
    }

    [Test]
    public async Task Keeps_a_listing_with_one_left()
    {
        await GivenEvents<Listing>(MossbackBadger, MossbackBadgerStocked(2), MossbackBadgerSold());

        var shelf = await WhenReading<ShelfListing[]>("/shelf");

        ThenMatches(shelf, new[] { MossbackBadgerOnTheShelf(1) });
    }

    [Test]
    public async Task Drops_a_listing_at_zero()
    {
        await GivenEvents<Listing>(MossbackBadger, MossbackBadgerStocked(1), MossbackBadgerSold());

        var shelf = await WhenReading<ShelfListing[]>("/shelf");

        ThenMatches(shelf, Array.Empty<ShelfListing>());
    }

    [Test]
    public async Task Counts_traded_in_copies()
    {
        await GivenEvents<Listing>(MossbackBadger, MossbackBadgerStocked(3), new SinglesTradedIn(
            MossbackBadger, Games.Thicket, "Mossback Badger", "Wildwood", Finish.NonFoil, Condition.NearMint, 2.50m, 2, ATradeIn));

        var shelf = await WhenReading<ShelfListing[]>("/shelf");

        ThenMatches(shelf, new[] { MossbackBadgerOnTheShelf(5) });
    }

    [Test]
    public async Task Shows_a_listing_a_trade_in_opened()
    {
        await GivenEvents<Listing>(CinderWolf, new SinglesTradedIn(
            CinderWolf, Games.Emberhowl, "Cinder Wolf", "Ashfall", Finish.Foil, Condition.LightlyPlayed, 4.00m, 1, ATradeIn));

        var shelf = await WhenReading<ShelfListing[]>("/shelf");

        ThenMatches(shelf, new[]
        {
            new ShelfListing(CinderWolf, Games.Emberhowl, "Cinder Wolf", "Ashfall", Finish.Foil, Condition.LightlyPlayed, 4.00m, 1)
        });
    }
}
````

---

## Appendix F — `tests/CritterCards.Specs/SealedShelfSpecs.cs`

````csharp
using Bobcat;
using Bobcat.TUnit;
using CritterCards.Sealed;

namespace CritterCards.Specs;

/// <summary>
/// See sealed on the shelf runs on the shop's host, in Bobcat's step vocabulary. Each spec arranges a sealed listing's
/// events and reads the sealed shelf as a clerk does, from the endpoint GET /shelf/sealed. The sealed shelf is kept by
/// an inline projection, so it is up to date as soon as the events are saved.
/// </summary>
[BobcatFeature("See sealed on the shelf"), BobcatScenario]
[BobcatSlice(SliceType = typeof(SealedShelfListing), Chapter = "Sealed product")]
[NotInParallel(SpecStore.NotInParallelKey)]
[ClassDataSource<ShopHost>(Shared = SharedType.PerTestSession)]
public class SealedShelfSpecs(ShopHost shop) : ShopSpec(shop)
{
    private static readonly Guid WildwoodBox = SealedListing.IdFor(Games.Thicket, "Wildwood", Kind.BoosterBox);

    private static readonly Guid WildwoodPack = SealedListing.IdFor(Games.Thicket, "Wildwood", Kind.BoosterPack);

    private static readonly Guid AshfallDeck = SealedListing.IdFor(Games.Emberhowl, "Ashfall", Kind.StarterDeck);

    private static SealedStocked WildwoodPackStocked(int count) =>
        new(WildwoodPack, Games.Thicket, "Wildwood", Kind.BoosterPack, 4.50m, count);

    private static SealedShelfListing WildwoodPackOnTheShelf(int onHand) =>
        new(WildwoodPack, Games.Thicket, "Wildwood", Kind.BoosterPack, 4.50m, onHand);

    private static SealedSold WildwoodPackSold() => new(WildwoodPack, Games.Thicket, Kind.BoosterPack, 4.50m, ShopHost.Now);

    /// <summary>The sealed shelf lists these sealed listings, each as its set and kind, in this order, and no others.</summary>
    [Then("the sealed shelf lists, in this order, {products}")]
    internal void ThenTheSealedShelfListsInOrder(SealedShelfListing[]? shelf, params string[] products) =>
        SpecAssert.Check(
            "the sealed listings, in order",
            string.Join(", ", (shelf ?? []).Select(listing => $"{listing.Set} {listing.Kind}")),
            string.Join(", ", products));

    [Test]
    public async Task Lists_each_sealed_listing_under_its_game()
    {
        await GivenEvents<SealedListing>(WildwoodBox, new SealedStocked(WildwoodBox, Games.Thicket, "Wildwood", Kind.BoosterBox, 110.00m, 2));
        await GivenEvents<SealedListing>(AshfallDeck, new SealedStocked(AshfallDeck, Games.Emberhowl, "Ashfall", Kind.StarterDeck, 15.00m, 4));
        await GivenEvents<SealedListing>(WildwoodPack, WildwoodPackStocked(36));

        var shelf = await WhenReading<SealedShelfListing[]>("/shelf/sealed");

        ThenResponseIs(200);
        ThenMatches(shelf, new[]
        {
            new SealedShelfListing(AshfallDeck, Games.Emberhowl, "Ashfall", Kind.StarterDeck, 15.00m, 4),
            WildwoodPackOnTheShelf(36),
            new SealedShelfListing(WildwoodBox, Games.Thicket, "Wildwood", Kind.BoosterBox, 110.00m, 2),
        });
        ThenTheSealedShelfListsInOrder(shelf, "Ashfall StarterDeck", "Wildwood BoosterPack", "Wildwood BoosterBox");
    }

    [Test]
    public async Task Counts_down_on_a_sale()
    {
        await GivenEvents<SealedListing>(WildwoodPack, WildwoodPackStocked(3), WildwoodPackSold());

        var shelf = await WhenReading<SealedShelfListing[]>("/shelf/sealed");

        ThenMatches(shelf, new[] { WildwoodPackOnTheShelf(2) });
    }

    [Test]
    public async Task Keeps_a_sealed_listing_with_one_left()
    {
        await GivenEvents<SealedListing>(WildwoodPack, WildwoodPackStocked(2), WildwoodPackSold());

        var shelf = await WhenReading<SealedShelfListing[]>("/shelf/sealed");

        ThenMatches(shelf, new[] { WildwoodPackOnTheShelf(1) });
    }

    [Test]
    public async Task Drops_a_sealed_listing_at_zero()
    {
        await GivenEvents<SealedListing>(WildwoodPack, WildwoodPackStocked(1), WildwoodPackSold());

        var shelf = await WhenReading<SealedShelfListing[]>("/shelf/sealed");

        ThenMatches(shelf, Array.Empty<SealedShelfListing>());
    }
}
````

---

## Appendix G — `tests/CritterCards.Specs/TodaysSalesSpecs.cs`

````csharp
using Bobcat;
using Bobcat.TUnit;
using CritterCards.Sealed;
using CritterCards.Singles;
using Marten;

namespace CritterCards.Specs;

/// <summary>
/// See today's sales runs on the shop's host, in Bobcat's step vocabulary. Each spec arranges sales, counts them, and
/// reads today's sales as a clerk does, from the endpoint GET /sales/today, on the host's clock: 10 AM on
/// 10 December 2026 at the shop. Today's sales are kept by an async projection. The host runs no async daemon, so each
/// spec counts the sales with a daemon of its own, run until it has caught up, as the only daemon on the store.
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

    /// <summary>The async daemon has counted every sale: a daemon of the spec's own, run until it has caught up.</summary>
    [Given("the sales are counted")]
    internal async Task GivenTheSalesAreCounted()
    {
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
        ThenMatches(sales, new TodaysSales(Today, 2, 0, 6.50m));
    }

    [Test]
    public async Task Shows_none_sold_on_a_quiet_day()
    {
        await GivenEvents<Listing>(ListingOf(Games.Thicket, "Fernback Toad", "Wildwood"),
            Sold(Games.Thicket, "Fernback Toad", "Wildwood", 3.00m, YesterdayEvening));
        await GivenTheSalesAreCounted();

        var sales = await WhenReading<TodaysSales>("/sales/today");

        ThenMatches(sales, new TodaysSales(Today, 0, 0, 0m));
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

        ThenMatches(sales, new TodaysSales(Today, 1, 1, 112.50m));
    }
}
````

---

## Report skeleton

The pass writes `docs/handoffs/box-4-pass-3-report.md` in this form. Plan and Projected spend are committed before the work starts; the rest is written after it.

````markdown
# Box 4 · pass 3 — report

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
