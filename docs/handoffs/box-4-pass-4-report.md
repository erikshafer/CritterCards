# Box 4 · pass 4 — report

## Plan

1. Commit this file with only `## Plan` and `## Projected spend`, on the handoff's branch, `box-4/pass-4-trade-ins-on-the-newer-idioms`, cut at `9c6069e35323ef37174c0c017924e7066083d482` (BASE), the commit on `main` that adds the handoff.
2. Check Docker with the handoff's `docker info` command. If it errors, ask Erik in the thread to start Docker Desktop, and go on once it runs.
3. Place the six files, one per appendix (A to F), each with the handoff's `awk` command run at the repo root at the Git Bash prompt, typed once inside a shell function as the handoff allows. Every appendix replaces a file already there. No script file, and no `dotnet new`, `dotnet add` or `dotnet sln`.
4. Run the three state-page commands once each, as the handoff gives them.
5. Run `sha256sum -c` against the handoff's seven hashes. A mismatch is a stop.
6. Commit the six files and the state page, staging by path.
7. Run checks 1 to 8 at the repo root as the handoff gives them, with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set for every `dotnet` command, BASE as the hash itself, and each exit code shown as `$ echo $?`, captured straight after its command.
8. Run the five JasperFx AI skills the Constraints name, over the files they name, as a review of the placed code, reading Wolverine's generated code with `codegen-preview` as the handoff allows. Log each run; change no file.
9. Push the branch and open a pull request to `main` with a placeholder body, so the CI workflow runs on it (check 9).
10. Finish this report with the CI run at the last pushed commit named, and set the pull request's body to the Summary. Do not merge.

## Projected spend

- **Wall-clock:** about 8 to 15 minutes: a build, two spec runs for checks 6 and 7, three state-page runs, the NuGet check, five skill reviews with a code preview, and the CI run. Box 4, pass 3 placed seven files and ran three state-page commands the same way in about 6 minutes of work; this pass has one file fewer but a larger suite (174 specs against 76) and one more spec class touching the store's setup.
- **Compute:** Erik's PC, in a Remote Control session; Docker Desktop running PostgreSQL and the Testcontainers reaper for each spec run; one build from the local package cache, two spec runs of about 10 to 25 seconds each, three runs of the state-page rewrite, one of the NuGet check and a code preview; one GitHub Actions run on `ubuntu-latest` per push.
- **Erik's attention:** one look-over verdict and one yes naming the pull request. No question is expected unless Docker Desktop is not running.
- **Context and tokens:** moderate. The handoff is read once; the appendices are placed by command, not retyped. Five skills are loaded for the review.
- **The record:** eight paths on one branch (the six in the handoff's table, `docs/state.md` and this report); three commits (this plan, the files with the state page, then the finished report); one pull request.
- **Scope:** exactly the handoff's eight paths.
- **Account usage:** one thread's run on the Claude plan, and a few minutes of GitHub Actions time.

## Task

- **Report opening.** Committed this file with only `## Plan` and `## Projected spend` (commit `d651acb`), on the handoff's branch, `box-4/pass-4-trade-ins-on-the-newer-idioms`, cut at BASE, `9c6069e35323ef37174c0c017924e7066083d482`, the commit on `main` that adds the handoff. `main` was pulled first, and `origin/main` was at BASE when the branch was cut.
- **Docker.** At 02:47:15 UTC `docker info --format '{{.ServerVersion}}'` printed `29.10.1` and exited 0. Docker Desktop was already running; nothing was asked of Erik.
- **Files placed.** At 02:47:29 UTC placed the six files with the handoff's `awk` command, run at the repo root at the Git Bash prompt, one per appendix, A to F, in the table's order, typed once inside a shell function `place X FILE` as the handoff allows. Each replaced a file already there. No script file was written, and no `dotnet new`, `dotnet add` or `dotnet sln` command was run.
- **State page.** Ran the three state-page commands once each, as the handoff gives them, in its order, 02:47:29 to 02:47:32 UTC. Each exited 0 and printed the slice stages table with its row moved to Green.
- **Hashes.** Ran `sha256sum -c` against the handoff's seven hash lines, from a list kept outside the repo, straight after: all seven `OK`.
- **What changed,** read from `git diff --stat HEAD` before the commit: `docs/state.md` 6 lines, `StoreCredit.cs` 33, `EventStore.cs` 6, `TradeInForCredit.cs` 31, `StoreCreditSpecs.cs` 68, `TradeInForCashSpecs.cs` 178 and `TradeInForCreditSpecs.cs` 189; 223 insertions and 288 deletions. Each matches the handoff's table. The six files and the state page were staged by path and committed together (commit `1bda9b9`).
- **Checks 1 to 8** were run after that commit, 02:47:47 to 02:48:18 UTC, at the repo root, with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` exported and BASE given as the hash itself. Each command's output went to a file outside the repo, with its exit code captured straight after it, and both were shown afterwards. All eight came out as the handoff gives them: checks 1, 2, 4, 7 and 8 were compared with `diff --strip-trailing-cr` against the handoff's lines and are identical. `git status --short` was empty after the runs.
- **Skills.** At 02:48:39 to 02:48:55 UTC I read the code Wolverine generates for `POST /trade-ins/credit`, `POST /trade-ins/cash`, `GET /store-credit/{phone}` and the two trade-in message handlers with `codegen-preview` and a placeholder connection string, writing the previews outside the repo, as the handoff allows. (A first `codegen-preview` call at 02:48:33, before the placeholder was set, stopped on the missing connection string, as the handoff's note expects.) The five skills the Constraints name were then run over the files they name, 02:49:34 to 02:50:40 UTC, as a review; during the second I also ran `codegen test`, which generates and compiles every chain in memory (deviation 2). They changed no file. The log is under Constraints, and what they found is under Context.
- **Pull request.** The branch was pushed and [pull request 41](https://github.com/erikshafer/CritterCards/pull/41) opened to `main` at 02:51:25 UTC with a placeholder body, as the handoff allows, so the CI workflow ran on it (check 9). Erik is assigned, and his review was requested. This report was then finished and committed, and the pull request's body set to its Summary, with check 6's output shortened there (deviation 1). Nothing was merged.

## Role

- Every word placed came from the appendices, by command, and the state page from the handoff's three commands. Nothing was reworded, reordered or added. `global.json`, `Directory.Packages.props`, both `.csproj` files, `CritterCards.slnx`, `Program.cs`, the CI workflow, `TradeInForCash.cs`, `TradeIn.cs`, `TradeInLine.cs`, `SinglesTradedIn.cs`, `Customer.cs`, `SellForCredit.cs`, `Shop.cs`, everything under `src/CritterCards/Singles/`, `src/CritterCards/Sealed/` and `src/CritterCards/Tournaments/`, `ShopHost.cs`, `ShopSpec.cs`, `SpecStore.cs`, `AnotherClerk.cs`, every other spec class and every doc the handoff names as untouched were not touched (check 1).
- One line placed as written reads true for one path only: see the first finding under Context. It is not wrong code, and it was placed word for word.

## Context

- The context held for the build and the specs. The SDK here was 11.0.101, as `global.json` pins, and Docker 29.10.1, as at the freeze. `dotnet test` reported 174 specs: 79 passing, 95 skipped as acceptance specs not yet passing, none failed. The NuGet check matched the freeze line for line, so no version has moved since.
- **The generated code is what the handoff says, over HTTP.** `POST /trade-ins/credit` calls `CustomerIdOf`, fetches the customer's `StoreCredit` with `FetchForWriting` (no lock), then runs `LoadAsync`, `Validate` and `Handle`, and saves once, as Context's "Checked before the freeze" says. Three things beyond it:
  - **On the bus the order differs.** The message handler for `TradeInForCredit` runs `LoadAsync` and `Validate` first and fetches the customer's credit only after `Validate` lets it through, just before `Handle`. So the summary on `TradeInForCreditHandler`, "Wolverine fetches the customer's store credit for writing … then runs Load", and the Context sentence "Wolverine fetches it for writing, with no lock, before `LoadAsync`" hold for `POST /trade-ins/credit` and not for the message. Nothing behaves differently because of it: a refused trade-in on the bus simply never reads the credit, and the save still checks both the credit's and the listings' versions. It is the reason the credit issued is saved ahead of the listings' events on one path and not on the other, which the handoff gives for `ThenEventsInAnyOrder`.
  - **Over HTTP Wolverine adds a guard for a missing identity** (GH-5947): an id of `Guid.Empty` from `CustomerIdOf` would answer 400 before the fetch. It cannot trip: `Customer.IdFor` is name-based, so an empty phone still gives a non-empty id, and the phone's refusal comes from `Validate` with its own reason, as `Refuses_over_http_with_its_reason` claims.
  - **Both trade-in routes answer 409 on their own.** Each chain catches `ConcurrencyException` (which covers `EventStreamUnexpectedMaxEventIdException`), `StreamLockedException`, `ExistingStreamIdCollisionException`, `DuplicateNaturalKeyException` and an `AggregateException` holding one, and writes a 409 through `ConcurrencyExceptionMiddleware`; `Program.cs` calls no `MapMartenConcurrencyFailuresToConflict`. So a trade-in id used twice for cash is a 409, as box 3, pass 1 ruled.
- **What the skills found.** None is a defect against the rulings, and none changed a file.
  - `marten-projections-single-stream`: the `Evolve(StoreCredit?, Guid, IEvent)` override is the skill's signature; each case binds its payload (`issued.Credit`, `spent.Amount`) and reads no envelope field, the trap the skill warns of; both folded events are named with `IncludeType`, which the skill says an `Evolve` needs; no `Create` or `Apply` is left beside it, as it asks. `UseIdentityMapForAggregates` is safe by the skill's own test, since `StoreCredit` is an immutable record and `Evolve` returns a new one. Two things to know, neither for this pass: the skill's `RebuildSingleStreamAsync` would heal a `StoreCredit` the old race stored wrong, and nothing needs healing because the shop has never been deployed; its caution about a test whose timestamps all come from "now" has nothing to bite on here, since `StoreCredit` folds no time.
  - `marten-aggregate-handler-workflow`: `[WriteAggregate]` on an `IEventStream<StoreCredit>` with a `void` return is the skill's direct-stream form; `FromMethod` resolves the id, as the generated code shows. `TradeIn.Fetch` is the skill's `FetchManyForWriting` case for a variable set of streams, and its `Distinct()` keeps the repeated id the skill says would throw out of the call; `Listing` is aggregated live, so the fetch is one round trip. Trade in for cash returns `MartenOps.StartStream(id, paid)` with no aggregate type, where the skill shows `StartStream<T>`; the trade-in's stream has no aggregate to name, so that is the fitting form. The sales for credit take two exclusive fetches one at a time, listing then credit; the skill says Marten has no exclusive many-stream fetch because of lock order, which matches. `codegen test` reported `Success!`: every chain generates and compiles.
  - `critterstack-troubleshooting-concurrency`: the race the new spec covers is the skill's "no version on the command" case: a `ConcurrencyException` family member at the save, which Marten's write pipeline does not retry, mapped to a 409 over HTTP (above). Two things not this pass's to change: on the bus, `Program.cs` sets no `OnException` policy, so a trade-in that loses a race there gets Wolverine's default handling; the skill recommends a short `RetryWithCooldown` for this family, and since a trade-in carries no expected version a retry from a fresh fetch could succeed. And one narrow window the specs do not cover and I did not measure: the trade-in's save updates the credit stream and its listings without having locked them, while a sale for credit locks its listing, then the credit. If the trade-in's save has taken the credit row and then waits on a listing a sale holds while that sale waits on the credit, PostgreSQL breaks the deadlock; the skill says Marten's write pipeline retries a `40P01` on the save side, and either way the loser should end in a 409. The handoff measured no deadlock for the race on a listing alone.
  - `wolverine-http-marten-integration`: concrete returns, `Validate` returning `ProblemDetails`, and `[EmptyResponse]` for the 204 are the skill's style. `GET /store-credit/{phone}` keeps its hand-written load: `[ReadAggregate]` and `StreamOne<T>` would answer 404 for a customer with none, where the ruling answers $0.00; the generated `WriteJsonAsync(…, 404)` is for a null that `Get` never returns. The skill's note that `IEventStream<T>` lives in `Marten.Events` is older than Marten 10, where it is `JasperFx.Events`, as Appendix C has it; the build is clean.
  - `critterstack-sdd-bobcat-authoring`: the TUnit binding, `[BobcatFeature]` with `[BobcatScenario]` and `[BobcatSlice(SliceType = …)]`, is the skill's form, and `[BobcatScenario(Lifecycle = Lifecycle.Acceptance)]` is how TUnit marks an acceptance spec, which reports skipped with "acceptance spec, not yet passing", as the two pending store credit specs did. Each spec arranges with events, acts once and claims; the build has no BOBCAT043, so every `Task` step (`ThenAggregate`) is awaited. Refusals on the bus with one HTTP spec that answers and one that refuses is the skill's layering. Two things to know: `BOBCAT_LIFECYCLE=strict` would turn the 95 acceptance specs into failures, and the CI workflow does not set it; the skill describes Bobcat 1.0.0 and WolverineFx.Bobcat 6.56.0, older than the pins (1.3.7 and 7.0.1), and `ShopSpec`'s `FailOnAWrongStep` is still the ruled workaround on Bobcat.TUnit 1.3.7.
- As expected and not deviations: the environment's own working branch was `claude/project-thread-lii7t4`, and the pass used the handoff's branch; the pull request body carries the platform's attribution header.

## Constraints

- **Touch nothing not named.** The branch changes exactly the eight paths of check 1. No package reference or pin, no CI workflow, no skill file and no `.claude/` folder. The three state-page commands ran once each, and the state page changed in no other way (check 4).
- **Skills.** The five named skills were run only after the files were placed and checks 1 to 8 came out as given, each over the files the Constraints name, as a review. They changed no file. What they found is under Context. The skills stay on Erik's PC: none was copied, uploaded or committed.
- **Handoff, merge and attribution.** The handoff was not edited. Nothing was merged. The commit messages carry no AI attribution; the pull request body carries only the platform's header, which the look-over keeps out of the squash commit.
- **Deviations.** Two, both numbered under Summary.
- **Stop clause.** No stop arose: the SDK and Docker were there, every hash matched, check 3 printed nothing and exited 1, and the build and specs came out as checks 5 to 7 say.
- **Docker.** It was running at the start; nothing was asked of Erik.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 02:49:34 | `marten-projections-single-stream` | `StoreCredit.cs`, `EventStore.cs` | Nothing | The `Evolve` signature, payload bound in each case, `IncludeType` for both events and no `Create`/`Apply` beside it are the skill's rules; the identity map is safe for an immutable record only appended to. `RebuildSingleStreamAsync` would heal a balance the old race stored wrong; nothing is deployed to heal. |
| 02:49:43 | `marten-aggregate-handler-workflow` | `TradeInForCash.cs`, `TradeInForCredit.cs`, `TradeIn.cs`, `SellForCredit.cs`, and the generated code | Nothing | `[WriteAggregate]` `IEventStream<T>` with `void`, `FromMethod`, `FetchManyForWriting` with distinct ids, and `StartStream` with no aggregate type each fit the skill. On the bus the credit is fetched after `Validate`, not before `LoadAsync` as over HTTP. `codegen test`: `Success!`. |
| 02:50:03 | `critterstack-troubleshooting-concurrency` | `TradeInForCredit.cs`, `SellForCredit.cs`, `EventStore.cs`, `Program.cs` for the policies | Nothing | The lost race is the "no version on the command" case, answered 409 by WolverineFx 7.0.1's own catch. No bus `OnException` policy; a retry could succeed there. An unmeasured deadlock window between the trade-in's save and a sale's locks should still end in a 409. |
| 02:50:22 | `wolverine-http-marten-integration` | `StoreCredit.cs`, `TradeInForCash.cs`, `TradeInForCredit.cs`, and the generated code | Nothing | Concrete returns, `Validate` and `[EmptyResponse]` are the skill's style; `[ReadAggregate]` or `StreamOne` would 404 where the ruling answers $0.00. The skill's `Marten.Events` namespace for `IEventStream<T>` predates Marten 10. |
| 02:50:40 | `critterstack-sdd-bobcat-authoring` | `TradeInForCashSpecs.cs`, `TradeInForCreditSpecs.cs`, `StoreCreditSpecs.cs` | Nothing | The TUnit binding and Acceptance marker are the skill's forms; no BOBCAT043; bus refusals plus one HTTP answer and one HTTP refusal is its layering. `BOBCAT_LIFECYCLE=strict` would fail the 95 pending specs; CI does not set it. |

## Summary

### Verified

1. **Changed paths.** Exactly the 8 paths the handoff lists, compared with `diff --strip-trailing-cr` against its list: identical.

```text
$ git diff --name-only 9c6069e35323ef37174c0c017924e7066083d482...HEAD
docs/handoffs/box-4-pass-4-report.md
docs/state.md
src/CritterCards/Credit/StoreCredit.cs
src/CritterCards/EventStore.cs
src/CritterCards/TradeIns/TradeInForCredit.cs
tests/CritterCards.Specs/StoreCreditSpecs.cs
tests/CritterCards.Specs/TradeInForCashSpecs.cs
tests/CritterCards.Specs/TradeInForCreditSpecs.cs
```

2. **Hashes.** All seven match the handoff; the output compared with `diff --strip-trailing-cr` against its seven lines is identical.

```text
$ sha256sum -t src/CritterCards/EventStore.cs src/CritterCards/Credit/StoreCredit.cs src/CritterCards/TradeIns/TradeInForCredit.cs tests/CritterCards.Specs/TradeInForCashSpecs.cs tests/CritterCards.Specs/TradeInForCreditSpecs.cs tests/CritterCards.Specs/StoreCreditSpecs.cs docs/state.md
efdfac427dc00b2a0385a6e0fbcc096d771b000917bb756c09b3c7dc91cd5231  src/CritterCards/EventStore.cs
7d02686398e97ffd498a790b0d7bae438163ae6128af1a6259284c5be5c47c04  src/CritterCards/Credit/StoreCredit.cs
d20c91c8546b6d9d68b086df5bd4f3c84a428ee6a80adda8f291b8b9f6832120  src/CritterCards/TradeIns/TradeInForCredit.cs
6e62f13c333ce0b9fabee2614bb600f319a41f1bfe93adfeb225290e348d9149  tests/CritterCards.Specs/TradeInForCashSpecs.cs
e0e93510a4d38663dfbfd7504dcbcf2f1fcdb35a00bf5a5c438751953e369fd0  tests/CritterCards.Specs/TradeInForCreditSpecs.cs
f69e39cc66846d560859d3d9d9af68e8a02af6e7dc525365d14ec0dc58efcac0  tests/CritterCards.Specs/StoreCreditSpecs.cs
ebdd2a42143d631f32bab44b3df06f2cff2d70250f1ccf80bfee30ae355828ef  docs/state.md
```

3. **No TUnit assert, `SpecStore` helper, `MartenOps`, `Create` or `Apply`.** `git grep` prints nothing and exits 1.

```text
$ git grep -nE 'Assert\.That|SpecStore\.(Given|EventsOf|EventCount)|MartenOps|\b(Create|Apply)\(' -- tests/CritterCards.Specs/TradeInForCashSpecs.cs tests/CritterCards.Specs/TradeInForCreditSpecs.cs tests/CritterCards.Specs/StoreCreditSpecs.cs src/CritterCards/Credit/StoreCredit.cs src/CritterCards/TradeIns/TradeInForCredit.cs
$ echo $?
1
```

4. **State page.** Only the three rows changed, Handed off to Green, in the handoff's order; compared with `diff --strip-trailing-cr`: identical.

```text
$ git diff -U0 9c6069e35323ef37174c0c017924e7066083d482...HEAD -- docs/state.md | grep '^[-+]|'
-| Trade in for cash | `TradeInForCashSpecs` | Handed off |
-| Trade in for store credit | `TradeInForCreditSpecs` | Handed off |
-| See store credit | `StoreCreditSpecs` | Handed off |
+| Trade in for cash | `TradeInForCashSpecs` | Green |
+| Trade in for store credit | `TradeInForCreditSpecs` | Green |
+| See store credit | `StoreCreditSpecs` | Green |
```

5. **Build.** Exits 0 with no warnings and no errors.

```text
$ dotnet build CritterCards.slnx
  Determining projects to restore...
  All projects are up-to-date for restore.
  CritterCards -> C:\Code\CritterCards\src\CritterCards\bin\Debug\net11.0\CritterCards.dll
  CritterCards.Specs -> C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:04.56
$ echo $?
0
```

6. **Specs.** 174 in all: 79 passing, 95 skipped, none failed; exits 0. Each skipped spec is an acceptance spec of chapter 4 or of slices 4's and 10's changes for tournaments, reported `acceptance spec, not yet passing` with its rendered steps; no other spec is skipped (check 7).

```text
$ dotnet test --solution CritterCards.slnx
Running tests from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
skipped Refuses_a_player_not_registered
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Drop a player
    ═══════════════════════
    
      Refuses a player not registered ACCEPTANCE: FAILING
      ─────────────────────────────────────────
        · Given Friday Thicket with round 1 paired and reported — declared
        · When  DropPlayer: Friday Thicket, phone 555-0199, whom nobody registered — declared
        · Then  the command is refused, and nothing is recorded — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
      Duration: 16ms (steps 0ms)
    
  Error output
skipped Awards_no_credit_for_a_buy_in_tournament
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Finish a tournament
    ═════════════════════════════
    
      Awards no credit for a buy in tournament ACCEPTANCE: FAILING
      ──────────────────────────────────────────────────
        · Given Wildwood Draft with a buy-in of 3 Wildwood booster packs, 4 players, both rounds reported — declared
        · When  FinishTournament: Wildwood Draft — declared
        · Then  TournamentFinished for Wildwood Draft: a prize pool of $0.00 — declared
        · And   no PrizeAwarded — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
      Duration: 16ms (steps 0ms)
    
  Error output
skipped Registers_a_player
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Register for a tournament
    ═══════════════════════════════════
    
      Registers a player ACCEPTANCE: FAILING
      ────────────────────────────
        · Given TournamentScheduled: Friday Thicket, 16 seats, a $10.00 cash fee — declared
        · When  RegisterForTournament: Friday Thicket, phone 555-0142, Robin — declared
        · Then  PlayerRegistered for Friday Thicket: the customer with phone 555-0142, Robin, a $10.00 cash fee paid — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
      Duration: 16ms (steps 0ms)
    
  Error output
skipped Keeps_a_dropped_player_in_the_standings
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    [testcontainers.org 00:00:00.11] Connected to Docker:
      Host: npipe://./pipe/docker_engine
      Server Version: 29.10.1
      Kernel Version: 6.6.87.2-microsoft-standard-WSL2
      API Version: 1.57
      Operating System: Docker Desktop
      Total Memory: 30.18 GB
      Labels: 
        com.docker.desktop.address=npipe://\\.\pipe\docker_cli
    [testcontainers.org 00:00:00.31] Docker container 9f934d09ba9f created
    [testcontainers.org 00:00:00.34] Start Docker container 9f934d09ba9f
    [testcontainers.org 00:00:00.56] Wait for Docker container 9f934d09ba9f to complete readiness checks
    [testcontainers.org 00:00:01.60] Docker container 9f934d09ba9f ready
    [testcontainers.org 00:00:01.75] Docker container b8621af9ebb1 created
    [testcontainers.org 00:00:01.76] Start Docker container b8621af9ebb1
    [testcontainers.org 00:00:01.95] Wait for Docker container b8621af9ebb1 to complete readiness checks
    [testcontainers.org 00:00:01.96] Execute "pg_isready --host localhost --dbname postgres --username postgres" at Docker container b8621af9ebb1
    [testcontainers.org 00:00:03.07] Execute "pg_isready --host localhost --dbname postgres --username postgres" at Docker container b8621af9ebb1
    [testcontainers.org 00:00:03.12] Docker container b8621af9ebb1 ready
    Warning: The async daemon is disabled.
    Projections CritterCards.Singles.SalesByDayProjection will not be executed without the async daemon enabled
    
    Feature: Drop a player
    ═══════════════════════
    
      Keeps a dropped player in the standings ACCEPTANCE: FAILING
      ─────────────────────────────────────────────────
        · Given Friday Thicket with Robin, Sam, Alex and Jordan registered and registration closed — declared
        · And   round 1 reported: Robin beat Sam 2-0, Alex beat Jordan 2-1 — declared
        · And   PlayerDropped: Robin, after round 1 — declared
        · When  GET /tournaments/{id}/standings for Friday Thicket — declared
        · Then  Robin is listed with 3 match points, a record of 1-0-0, dropped — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
      Duration: 16ms (steps 0ms)
    
  Error output
skipped Refuses_a_score_no_best_of_three_match_ends_on
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Report a match
    ════════════════════════
    
      Refuses a score no best of three match ends on ACCEPTANCE: FAILING
      ────────────────────────────────────────────────────────
        · Given Friday Thicket with round 1 paired, table 1 Robin and Sam — declared
        · When  ReportMatch: Friday Thicket, round 1, table 1, 3-0 — declared
        · Then  the command is refused, and nothing is recorded — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
      Duration: 16ms (steps 0ms)
    
  Error output
skipped Closes_registration_at_the_start
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Close registration
    ════════════════════════════
    
      Closes registration at the start ACCEPTANCE: FAILING
      ──────────────────────────────────────────
        · Given TournamentScheduled: Friday Thicket, a minimum of 4 to fire — declared
        · And   PlayerRegistered for Friday Thicket 5 times — declared
        · When  CloseRegistration for Friday Thicket arrives — declared
        · Then  RegistrationClosed for Friday Thicket: 5 players — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
      Duration: 16ms (steps 0ms)
    
  Error output
skipped Pays_a_player_who_dropped
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Finish a tournament
    ═════════════════════════════
    
      Pays a player who dropped ACCEPTANCE: FAILING
      ───────────────────────────────────
        · Given Friday Thicket, 8 players at $10.00, three rounds reported, with one player who dropped after round 2 on 3 match points — declared
        · When  FinishTournament: Friday Thicket — declared
        · Then  the player who dropped is awarded their share of the pool for their 3 match points, as the others are for theirs — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
      Duration: 16ms (steps 0ms)
    
  Error output
skipped Refuses_a_table_whose_next_round_is_already_paired
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Report a match
    ════════════════════════
    
      Refuses a table whose next round is already paired ACCEPTANCE: FAILING
      ────────────────────────────────────────────────────────────
        · Given Friday Thicket with round 1 paired and reported — declared
        · And   RoundPaired: round 2 — declared
        · When  ReportMatch: Friday Thicket, round 1, table 1, 0-2 — declared
        · Then  the command is refused, and nothing is recorded — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
      Duration: 16ms (steps 0ms)
    
  Error output
skipped Refuses_a_drop_before_round_1_is_paired
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Drop a player
    ═══════════════════════
    
      Refuses a drop before round 1 is paired ACCEPTANCE: FAILING
      ─────────────────────────────────────────────────
        · Given Friday Thicket with Robin, Sam, Alex and Jordan registered and registration closed — declared
        · When  DropPlayer: Friday Thicket, phone 555-0142 — declared
        · Then  the command is refused, and nothing is recorded — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
      Duration: 16ms (steps 0ms)
    
  Error output
skipped Leaves_a_dropped_player_out_of_later_rounds
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Drop a player
    ═══════════════════════
    
      Leaves a dropped player out of later rounds ACCEPTANCE: FAILING
      ─────────────────────────────────────────────────────
        · Given Friday Thicket with Robin, Sam, Alex and Jordan registered and registration closed — declared
        · And   round 1 paired and reported — declared
        · And   PlayerDropped: Robin, after round 1 — declared
        · When  PairRound: Friday Thicket, round 2 — declared
        · Then  RoundPaired: round 2, one table and a bye, with Robin at neither — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
      Duration: 16ms (steps 0ms)
    
  Error output
skipped Refuses_a_round_with_fewer_than_two_players
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Pair a round
    ══════════════════════
    
      Refuses a round with fewer than two players ACCEPTANCE: FAILING
      ─────────────────────────────────────────────────────
        · Given Friday Thicket with Robin and Sam registered and registration closed — declared
        · And   round 1 reported: Robin beat Sam — declared
        · And   PlayerDropped: Sam, after round 1 — declared
        · When  PairRound: Friday Thicket, round 2 — declared
        · Then  the command is refused, and nothing is recorded — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
      Duration: 16ms (steps 0ms)
    
  Error output
skipped Refuses_when_no_seats_are_left
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Register for a tournament
    ═══════════════════════════════════
    
      Refuses when no seats are left ACCEPTANCE: FAILING
      ────────────────────────────────────────
        · Given TournamentScheduled: Friday Thicket, 2 seats, a minimum of 2 — declared
        · And   PlayerRegistered for Friday Thicket twice — declared
        · When  RegisterForTournament: Friday Thicket, phone 555-0142, Robin — declared
        · Then  the command is refused, and nothing is recorded — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
      Duration: 16ms (steps 0ms)
    
  Error output
skipped Answers_over_http
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Drop a player
    ═══════════════════════
    
      Answers over http ACCEPTANCE: FAILING
      ───────────────────────────
        · Given Friday Thicket with round 1 paired and reported — declared
        · When  POST /tournaments/drops with DropPlayer: Friday Thicket, phone 555-0142 — declared
        · Then  the answer is 204 No Content, and PlayerDropped is recorded — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
      Duration: 16ms (steps 0ms)
    
  Error output
skipped Pairs_later_rounds_by_match_points
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Pair a round
    ══════════════════════
    
      Pairs later rounds by match points ACCEPTANCE: FAILING
      ────────────────────────────────────────────
        · Given Friday Thicket with Robin, Sam, Alex and Jordan registered and registration closed — declared
        · And   RoundPaired: round 1, table 1 Robin and Sam, table 2 Alex and Jordan — declared
        · And   MatchReported: round 1, table 1, Robin wins 2-0 — declared
        · And   MatchReported: round 1, table 2, Alex wins 2-1 — declared
        · When  PairRound: Friday Thicket, round 2 — declared
        · Then  RoundPaired: round 2, Robin plays Alex, and Sam plays Jordan — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
      Duration: 16ms (steps 0ms)
    
  Error output
skipped Refuses_a_round_already_paired
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Pair a round
    ══════════════════════
    
      Refuses a round already paired ACCEPTANCE: FAILING
      ────────────────────────────────────────
        · Given Friday Thicket with Robin, Sam, Alex and Jordan registered and registration closed — declared
        · And   RoundPaired: round 1 — declared
        · When  PairRound: Friday Thicket, round 1 — declared
        · Then  the command is refused, and nothing is recorded — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
      Duration: 16ms (steps 0ms)
    
  Error output
skipped Answers_over_http
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Register for a tournament
    ═══════════════════════════════════
    
      Answers over http ACCEPTANCE: FAILING
      ───────────────────────────
        · Given TournamentScheduled: Friday Thicket — declared
        · When  POST /tournaments/registrations with RegisterForTournament: Friday Thicket, phone 555-0142, Robin — declared
        · Then  the answer is 204 No Content, and PlayerRegistered is recorded — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
      Duration: 16ms (steps 0ms)
    
  Error output
skipped Refuses_a_drop_with_no_phone
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Drop a player
    ═══════════════════════
    
      Refuses a drop with no phone ACCEPTANCE: FAILING
      ──────────────────────────────────────
        · Given Friday Thicket with round 1 paired and reported — declared
        · When  DropPlayer: Friday Thicket, no phone — declared
        · Then  the command is refused, and nothing is recorded — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
      Duration: 16ms (steps 0ms)
    
  Error output
skipped Refuses_a_tournament_already_finished
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Pair a round
    ══════════════════════
    
      Refuses a tournament already finished ACCEPTANCE: FAILING
      ───────────────────────────────────────────────
        · Given Friday Thicket with 4 players, both rounds paired and reported — declared
        · And   TournamentFinished for Friday Thicket — declared
        · When  PairRound: Friday Thicket, round 3 — declared
        · Then  the command is refused, and nothing is recorded — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
      Duration: 16ms (steps 0ms)
    
  Error output
skipped Refuses_a_round_while_a_match_of_the_round_before_is_unreported
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Pair a round
    ══════════════════════
    
      Refuses a round while a match of the round before is unreported ACCEPTANCE: FAILING
      ────────────────────────────────────────────────────────────
        · Given Friday Thicket with Robin, Sam, Alex and Jordan registered and registration closed — declared
        · And   RoundPaired: round 1, table 1 Robin and Sam, table 2 Alex and Jordan — declared
        · And   MatchReported: round 1, table 1, Robin wins 2-0 — declared
        · When  PairRound: Friday Thicket, round 2 — declared
        · Then  the command is refused, and nothing is recorded — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
      Duration: 16ms (steps 0ms)
    
  Error output
skipped Refuses_a_round_past_the_last
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Pair a round
    ══════════════════════
    
      Refuses a round past the last ACCEPTANCE: FAILING
      ───────────────────────────────────────
        · Given Friday Thicket with Robin, Sam, Alex and Jordan registered and registration closed, so it has 2 rounds — declared
        · And   rounds 1 and 2 paired and reported — declared
        · When  PairRound: Friday Thicket, round 3 — declared
        · Then  the command is refused, and nothing is recorded — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
      Duration: 16ms (steps 0ms)
    
  Error output
skipped Refuses_a_registration_with_no_phone
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Register for a tournament
    ═══════════════════════════════════
    
      Refuses a registration with no phone ACCEPTANCE: FAILING
      ──────────────────────────────────────────────
        · Given TournamentScheduled: Friday Thicket — declared
        · When  RegisterForTournament: Friday Thicket, no phone, Robin — declared
        · Then  the command is refused, and nothing is recorded — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
      Duration: 16ms (steps 0ms)
    
  Error output
skipped Does_nothing_the_second_time
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Close registration
    ════════════════════════════
    
      Does nothing the second time ACCEPTANCE: FAILING
      ──────────────────────────────────────
        · Given TournamentScheduled: Friday Thicket — declared
        · And   PlayerRegistered for Friday Thicket 5 times — declared
        · And   RegistrationClosed for Friday Thicket: 5 players — declared
        · When  CloseRegistration for Friday Thicket arrives again — declared
        · Then  nothing is recorded — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
      Duration: 16ms (steps 0ms)
    
  Error output
skipped Refuses_a_table_not_in_the_round
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Report a match
    ════════════════════════
    
      Refuses a table not in the round ACCEPTANCE: FAILING
      ──────────────────────────────────────────
        · Given Friday Thicket with round 1 paired, two tables — declared
        · When  ReportMatch: Friday Thicket, round 1, table 3, 2-0 — declared
        · Then  the command is refused, and nothing is recorded — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
      Duration: 16ms (steps 0ms)
    
  Error output
skipped Refuses_a_tournament_that_did_not_fire
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Finish a tournament
    ═════════════════════════════
    
      Refuses a tournament that did not fire ACCEPTANCE: FAILING
      ────────────────────────────────────────────────
        · Given Friday Thicket with 3 players registered, short of its minimum of 4 — declared
        · And   TournamentDidNotFire for Friday Thicket — declared
        · When  FinishTournament: Friday Thicket — declared
        · Then  the command is refused, and nothing is recorded — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
      Duration: 16ms (steps 0ms)
    
  Error output
skipped Calls_off_a_tournament_short_of_its_minimum
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Close registration
    ════════════════════════════
    
      Calls off a tournament short of its minimum ACCEPTANCE: FAILING
      ─────────────────────────────────────────────────────
        · Given TournamentScheduled: Friday Thicket, a minimum of 4 to fire, a $10.00 cash fee — declared
        · And   PlayerRegistered for Friday Thicket 3 times, each with a $10.00 cash fee paid — declared
        · When  CloseRegistration for Friday Thicket arrives — declared
        · Then  TournamentDidNotFire for Friday Thicket: 3 players, $30.00 in cash fees refunded — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
      Duration: 16ms (steps 0ms)
    
  Error output
skipped Sells_the_buy_in
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Register for a tournament
    ═══════════════════════════════════
    
      Sells the buy in ACCEPTANCE: FAILING
      ──────────────────────────
        · Given SealedStocked: Thicket, set Wildwood, booster pack, $5.00, count 5 — declared
        · And   TournamentScheduled: Wildwood Draft, 8 seats, a buy-in of 3 of those booster packs — declared
        · When  RegisterForTournament: Wildwood Draft, phone 555-0142, Robin — declared
        · Then  PlayerRegistered for Wildwood Draft: that customer, Robin, a buy-in of 3 Wildwood booster packs paid — declared
        · And   SealedSold 3 times on the Wildwood booster pack listing, each at $5.00 — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
      Duration: 16ms (steps 0ms)
    
  Error output
skipped Refuses_over_http_with_its_reason
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Pair a round
    ══════════════════════
    
      Refuses over http with its reason ACCEPTANCE: FAILING
      ───────────────────────────────────────────
        · Given TournamentScheduled: Friday Thicket, with registration still open — declared
        · When  POST /tournaments/rounds with PairRound: Friday Thicket, round 1 — declared
        · Then  the answer is 400, with the reason as its detail, and nothing is recorded — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
      Duration: 16ms (steps 0ms)
    
  Error output
skipped Refuses_once_registration_has_closed
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Register for a tournament
    ═══════════════════════════════════
    
      Refuses once registration has closed ACCEPTANCE: FAILING
      ──────────────────────────────────────────────
        · Given TournamentScheduled: Friday Thicket — declared
        · And   RegistrationClosed for Friday Thicket — declared
        · When  RegisterForTournament: Friday Thicket, phone 555-0142, Robin — declared
        · Then  the command is refused, and nothing is recorded — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
      Duration: 16ms (steps 0ms)
    
  Error output
skipped Refuses_over_http_with_its_reason
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Finish a tournament
    ═════════════════════════════
    
      Refuses over http with its reason ACCEPTANCE: FAILING
      ───────────────────────────────────────────
        · Given Friday Thicket with 8 players, rounds 1 and 2 reported, round 3 not paired — declared
        · When  POST /tournaments/finish with FinishTournament: Friday Thicket — declared
        · Then  the answer is 400, with the reason as its detail, and nothing is recorded — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
      Duration: 16ms (steps 0ms)
    
  Error output
skipped Gives_the_last_seat_to_one_of_two_clerks
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Register for a tournament
    ═══════════════════════════════════
    
      Gives the last seat to one of two clerks ACCEPTANCE: FAILING
      ──────────────────────────────────────────────────
        · Given TournamentScheduled: Friday Thicket, 2 seats, a minimum of 2 — declared
        · And   PlayerRegistered for Friday Thicket once — declared
        · And   another clerk registering phone 555-0177, Sam, for the last seat, holding the tournament until saved — declared
        · When  RegisterForTournament: Friday Thicket, phone 555-0142, Robin, while the other clerk's is open — declared
        · Then  it waits for the other clerk's, then is refused with its reason, and only Sam's PlayerRegistered is recorded — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
      Duration: 16ms (steps 0ms)
    
  Error output
skipped Refuses_a_tournament_never_scheduled
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Finish a tournament
    ═════════════════════════════
    
      Refuses a tournament never scheduled ACCEPTANCE: FAILING
      ──────────────────────────────────────────────
        · Given nothing — declared
        · When  FinishTournament for a tournament never scheduled — declared
        · Then  the command is refused, and nothing is recorded — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
      Duration: 16ms (steps 0ms)
    
  Error output
skipped Never_pairs_two_players_a_second_time
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Pair a round
    ══════════════════════
    
      Never pairs two players a second time ACCEPTANCE: FAILING
      ───────────────────────────────────────────────
        · Given Friday Thicket with Robin, Sam, Alex, Jordan, Casey and Morgan registered and registration closed — declared
        · And   round 1 reported: Robin beat Sam, Alex beat Jordan, Casey beat Morgan — declared
        · And   round 2 reported: Robin beat Alex, Casey beat Sam, Jordan beat Morgan — declared
        · When  PairRound: Friday Thicket, round 3 — declared
        · Then  RoundPaired: round 3, Robin plays Casey, Alex plays Morgan, and Jordan plays Sam, so no two players meet again — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
      Duration: 16ms (steps 0ms)
    
  Error output
skipped Refuses_a_registration_with_no_name
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Register for a tournament
    ═══════════════════════════════════
    
      Refuses a registration with no name ACCEPTANCE: FAILING
      ─────────────────────────────────────────────
        · Given TournamentScheduled: Friday Thicket — declared
        · When  RegisterForTournament: Friday Thicket, phone 555-0142, no name — declared
        · Then  the command is refused, and nothing is recorded — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
      Duration: 16ms (steps 0ms)
    
  Error output
skipped Refuses_a_player_already_registered_however_their_phone_is_written
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Register for a tournament
    ═══════════════════════════════════
    
      Refuses a player already registered however their phone is written ACCEPTANCE: FAILING
      ────────────────────────────────────────────────────────────
        · Given TournamentScheduled: Friday Thicket — declared
        · And   PlayerRegistered for Friday Thicket: the customer with phone 555-0142, Robin — declared
        · When  RegisterForTournament: Friday Thicket, phone (555) 0142, Robin — declared
        · Then  the command is refused, and nothing is recorded — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
      Duration: 16ms (steps 0ms)
    
  Error output
skipped Answers_over_http
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Finish a tournament
    ═════════════════════════════
    
      Answers over http ACCEPTANCE: FAILING
      ───────────────────────────
        · Given the night: Friday Thicket, three rounds reported — declared
        · When  POST /tournaments/finish with FinishTournament: Friday Thicket — declared
        · Then  the answer is 204 No Content, and TournamentFinished is recorded — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
      Duration: 16ms (steps 0ms)
    
  Error output
skipped Refuses_a_tournament_already_finished
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Finish a tournament
    ═════════════════════════════
    
      Refuses a tournament already finished ACCEPTANCE: FAILING
      ───────────────────────────────────────────────
        · Given the night: Friday Thicket, three rounds reported — declared
        · And   TournamentFinished for Friday Thicket — declared
        · When  FinishTournament: Friday Thicket — declared
        · Then  the command is refused, and nothing is recorded — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
      Duration: 16ms (steps 0ms)
    
  Error output
skipped Awards_no_credit_for_a_free_tournament
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Finish a tournament
    ═════════════════════════════
    
      Awards no credit for a free tournament ACCEPTANCE: FAILING
      ────────────────────────────────────────────────
        · Given Friday Thicket with a $0.00 cash fee, 4 players, both rounds reported — declared
        · When  FinishTournament: Friday Thicket — declared
        · Then  TournamentFinished for Friday Thicket: a prize pool of $0.00 — declared
        · And   no PrizeAwarded — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
      Duration: 16ms (steps 0ms)
    
  Error output
skipped Answers_over_http
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Report a match
    ════════════════════════
    
      Answers over http ACCEPTANCE: FAILING
      ───────────────────────────
        · Given Friday Thicket with round 1 paired, table 1 Robin and Sam — declared
        · When  POST /tournaments/matches with ReportMatch: Friday Thicket, round 1, table 1, 2-1 — declared
        · Then  the answer is 204 No Content, and MatchReported is recorded — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
      Duration: 16ms (steps 0ms)
    
  Error output
skipped Shares_the_pool_by_match_points
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Finish a tournament
    ═════════════════════════════
    
      Shares the pool by match points ACCEPTANCE: FAILING
      ─────────────────────────────────────────
        · Given the night: Friday Thicket, 8 players at $10.00, three rounds reported — declared
        · When  FinishTournament: Friday Thicket — declared
        · Then  TournamentFinished for Friday Thicket: a prize pool of $80.00 — declared
        · And   PrizeAwarded: 9 match points, $20.00 to the 3-0 — declared
        · And   PrizeAwarded: 6 match points, $13.33 to each 2-1 — declared
        · And   PrizeAwarded: 3 match points, $6.66 to each 1-2 — declared
        · And   no PrizeAwarded to the 0-3 — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
      Duration: 16ms (steps 0ms)
    
  Error output
skipped Refuses_a_tournament_already_finished
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Drop a player
    ═══════════════════════
    
      Refuses a tournament already finished ACCEPTANCE: FAILING
      ───────────────────────────────────────────────
        · Given Friday Thicket with 4 players, both rounds paired and reported — declared
        · And   TournamentFinished for Friday Thicket — declared
        · When  DropPlayer: Friday Thicket, phone 555-0142 — declared
        · Then  the command is refused, and nothing is recorded — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
      Duration: 16ms (steps 0ms)
    
  Error output
skipped Pairs_round_1_at_random
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Pair a round
    ══════════════════════
    
      Pairs round 1 at random ACCEPTANCE: FAILING
      ─────────────────────────────────
        · Given TournamentScheduled: Friday Thicket — declared
        · And   PlayerRegistered for Robin, Sam, Alex and Jordan — declared
        · And   RegistrationClosed for Friday Thicket: 4 players — declared
        · When  PairRound: Friday Thicket, round 1 — declared
        · Then  RoundPaired: round 1, two tables, each of the 4 players at one of them, and no bye — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
      Duration: 16ms (steps 0ms)
    
  Error output
skipped Corrects_a_result_before_the_next_round
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Report a match
    ════════════════════════
    
      Corrects a result before the next round ACCEPTANCE: FAILING
      ─────────────────────────────────────────────────
        · Given Friday Thicket with round 1 paired, table 1 Robin and Sam — declared
        · And   MatchReported: round 1, table 1, 2-1, so Robin wins — declared
        · When  ReportMatch: Friday Thicket, round 1, table 1, 1-2 — declared
        · Then  MatchCorrected: round 1, table 1, 1-2, so Sam wins — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
      Duration: 16ms (steps 0ms)
    
  Error output
skipped Rounds_each_prize_down_to_the_cent
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Finish a tournament
    ═════════════════════════════
    
      Rounds each prize down to the cent ACCEPTANCE: FAILING
      ────────────────────────────────────────────
        · Given the night: Friday Thicket, 8 players at $10.00, three rounds reported — declared
        · When  FinishTournament: Friday Thicket — declared
        · Then  the PrizeAwarded credit adds up to $79.97 of the $80.00 pool; the $0.03 left stays with the shop — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
      Duration: 16ms (steps 0ms)
    
  Error output
skipped Refuses_a_player_already_dropped
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Drop a player
    ═══════════════════════
    
      Refuses a player already dropped ACCEPTANCE: FAILING
      ──────────────────────────────────────────
        · Given Friday Thicket with round 1 paired and reported — declared
        · And   PlayerDropped: Robin, after round 1 — declared
        · When  DropPlayer: Friday Thicket, phone 555-0142 — declared
        · Then  the command is refused, and nothing is recorded — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
      Duration: 16ms (steps 0ms)
    
  Error output
skipped Refuses_a_tournament_already_finished
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Report a match
    ════════════════════════
    
      Refuses a tournament already finished ACCEPTANCE: FAILING
      ───────────────────────────────────────────────
        · Given Friday Thicket with 4 players, both rounds paired and reported — declared
        · And   TournamentFinished for Friday Thicket — declared
        · When  ReportMatch: Friday Thicket, round 2, table 1, 2-0 — declared
        · Then  the command is refused, and nothing is recorded — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
      Duration: 16ms (steps 0ms)
    
  Error output
skipped Refuses_over_http_with_its_reason
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Register for a tournament
    ═══════════════════════════════════
    
      Refuses over http with its reason ACCEPTANCE: FAILING
      ───────────────────────────────────────────
        · Given TournamentScheduled: Friday Thicket — declared
        · When  POST /tournaments/registrations with RegisterForTournament: Friday Thicket, no phone, Robin — declared
        · Then  the answer is 400, with the reason as its detail, and nothing is recorded — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
      Duration: 16ms (steps 0ms)
    
  Error output
skipped Refuses_a_round_while_registration_is_still_open
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Pair a round
    ══════════════════════
    
      Refuses a round while registration is still open ACCEPTANCE: FAILING
      ──────────────────────────────────────────────────────────
        · Given TournamentScheduled: Friday Thicket — declared
        · And   PlayerRegistered for Robin, Sam, Alex and Jordan — declared
        · When  PairRound: Friday Thicket, round 1 — declared
        · Then  the command is refused, and nothing is recorded — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
      Duration: 16ms (steps 0ms)
    
  Error output
skipped Refuses_a_drop_while_a_round_is_paired_but_not_all_reported
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Drop a player
    ═══════════════════════
    
      Refuses a drop while a round is paired but not all reported ACCEPTANCE: FAILING
      ────────────────────────────────────────────────────────────
        · Given Friday Thicket with round 1 paired, and only table 2 reported — declared
        · When  DropPlayer: Friday Thicket, phone 555-0142 — declared
        · Then  the command is refused, and nothing is recorded — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
      Duration: 16ms (steps 0ms)
    
  Error output
skipped Refuses_a_round_not_paired
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Report a match
    ════════════════════════
    
      Refuses a round not paired ACCEPTANCE: FAILING
      ────────────────────────────────────
        · Given Friday Thicket with 4 players registered and registration closed, no round paired — declared
        · When  ReportMatch: Friday Thicket, round 1, table 1, 2-0 — declared
        · Then  the command is refused, and nothing is recorded — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
      Duration: 16ms (steps 0ms)
    
  Error output
skipped Drops_a_player_between_rounds
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Drop a player
    ═══════════════════════
    
      Drops a player between rounds ACCEPTANCE: FAILING
      ───────────────────────────────────────
        · Given Friday Thicket with Robin, Sam, Alex and Jordan registered and registration closed — declared
        · And   round 1 paired and reported — declared
        · When  DropPlayer: Friday Thicket, phone 555-0142 — declared
        · Then  PlayerDropped: Robin, after round 1 — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
      Duration: 16ms (steps 0ms)
    
  Error output
skipped Pays_equal_records_equally
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Finish a tournament
    ═════════════════════════════
    
      Pays equal records equally ACCEPTANCE: FAILING
      ────────────────────────────────────
        · Given the night: Friday Thicket, 8 players at $10.00, three rounds reported, with the three 2-1 players on different tiebreakers — declared
        · When  FinishTournament: Friday Thicket — declared
        · Then  each 2-1 player is awarded $13.33, whatever their tiebreakers — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
      Duration: 16ms (steps 0ms)
    
  Error output
skipped Refuses_to_finish_with_a_match_unreported
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Finish a tournament
    ═════════════════════════════
    
      Refuses to finish with a match unreported ACCEPTANCE: FAILING
      ───────────────────────────────────────────────────
        · Given Friday Thicket with 8 players, round 3 paired, one of its tables unreported — declared
        · When  FinishTournament: Friday Thicket — declared
        · Then  the command is refused, and nothing is recorded — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
      Duration: 16ms (steps 0ms)
    
  Error output
skipped Answers_over_http
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Pair a round
    ══════════════════════
    
      Answers over http ACCEPTANCE: FAILING
      ───────────────────────────
        · Given Friday Thicket with Robin, Sam, Alex and Jordan registered and registration closed — declared
        · When  POST /tournaments/rounds with PairRound: Friday Thicket, round 1 — declared
        · Then  the answer is 204 No Content, and RoundPaired is recorded — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
      Duration: 16ms (steps 0ms)
    
  Error output
skipped Refuses_over_http_with_its_reason
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Drop a player
    ═══════════════════════
    
      Refuses over http with its reason ACCEPTANCE: FAILING
      ───────────────────────────────────────────
        · Given Friday Thicket with round 1 paired and reported — declared
        · When  POST /tournaments/drops with DropPlayer: Friday Thicket, no phone — declared
        · Then  the answer is 400, with the reason as its detail, and nothing is recorded — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
      Duration: 16ms (steps 0ms)
    
  Error output
skipped Refuses_to_finish_with_a_round_still_to_pair
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Finish a tournament
    ═════════════════════════════
    
      Refuses to finish with a round still to pair ACCEPTANCE: FAILING
      ──────────────────────────────────────────────────────
        · Given Friday Thicket with 8 players, rounds 1 and 2 reported, round 3 not paired — declared
        · When  FinishTournament: Friday Thicket — declared
        · Then  the command is refused, and nothing is recorded — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
      Duration: 16ms (steps 0ms)
    
  Error output
skipped Refuses_a_tournament_never_scheduled
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Register for a tournament
    ═══════════════════════════════════
    
      Refuses a tournament never scheduled ACCEPTANCE: FAILING
      ──────────────────────────────────────────────
        · Given nothing — declared
        · When  RegisterForTournament for a tournament never scheduled, phone 555-0142, Robin — declared
        · Then  the command is refused, and nothing is recorded — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
      Duration: 16ms (steps 0ms)
    
  Error output
skipped Refuses_when_too_few_of_the_buy_in_are_left
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Register for a tournament
    ═══════════════════════════════════
    
      Refuses when too few of the buy in are left ACCEPTANCE: FAILING
      ─────────────────────────────────────────────────────
        · Given SealedStocked: Thicket, set Wildwood, booster pack, $5.00, count 2 — declared
        · And   TournamentScheduled: Wildwood Draft, a buy-in of 3 of those booster packs — declared
        · When  RegisterForTournament: Wildwood Draft, phone 555-0142, Robin — declared
        · Then  the command is refused, and nothing is recorded — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
      Duration: 16ms (steps 0ms)
    
  Error output
skipped Refunds_nothing_for_a_buy_in
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Close registration
    ════════════════════════════
    
      Refunds nothing for a buy in ACCEPTANCE: FAILING
      ──────────────────────────────────────
        · Given TournamentScheduled: Wildwood Draft, a minimum of 4 to fire, a buy-in of 3 Wildwood booster packs — declared
        · And   PlayerRegistered for Wildwood Draft 3 times, each with that buy-in paid — declared
        · When  CloseRegistration for Wildwood Draft arrives — declared
        · Then  TournamentDidNotFire for Wildwood Draft: 3 players, $0.00 in cash fees refunded — declared
        · And   nothing is recorded on the Wildwood booster pack listing: each player keeps the product — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
      Duration: 16ms (steps 0ms)
    
  Error output
skipped Gives_the_bye_when_the_count_is_odd
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Pair a round
    ══════════════════════
    
      Gives the bye when the count is odd ACCEPTANCE: FAILING
      ─────────────────────────────────────────────
        · Given TournamentScheduled: Friday Thicket — declared
        · And   PlayerRegistered for Robin, Sam, Alex, Jordan and Casey — declared
        · And   RegistrationClosed for Friday Thicket: 5 players — declared
        · When  PairRound: Friday Thicket, round 1 — declared
        · Then  RoundPaired: round 1, two tables and a bye, each of the 5 players at one table or on the bye — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
      Duration: 16ms (steps 0ms)
    
  Error output
skipped Does_nothing_after_a_tournament_did_not_fire
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Close registration
    ════════════════════════════
    
      Does nothing after a tournament did not fire ACCEPTANCE: FAILING
      ──────────────────────────────────────────────────────
        · Given TournamentScheduled: Friday Thicket, a minimum of 4 to fire — declared
        · And   PlayerRegistered for Friday Thicket 3 times — declared
        · And   TournamentDidNotFire for Friday Thicket — declared
        · When  CloseRegistration for Friday Thicket arrives again — declared
        · Then  nothing is recorded — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
      Duration: 16ms (steps 0ms)
    
  Error output
skipped Refuses_over_http_with_its_reason
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Report a match
    ════════════════════════
    
      Refuses over http with its reason ACCEPTANCE: FAILING
      ───────────────────────────────────────────
        · Given Friday Thicket with round 1 paired, table 1 Robin and Sam — declared
        · When  POST /tournaments/matches with ReportMatch: Friday Thicket, round 1, table 1, 3-0 — declared
        · Then  the answer is 400, with the reason as its detail, and nothing is recorded — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
      Duration: 16ms (steps 0ms)
    
  Error output
skipped Never_gives_one_player_a_second_bye
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Pair a round
    ══════════════════════
    
      Never gives one player a second bye ACCEPTANCE: FAILING
      ─────────────────────────────────────────────
        · Given Friday Thicket with Robin, Sam, Alex, Jordan and Casey registered and registration closed — declared
        · And   round 1 reported: Robin beat Sam, Alex beat Jordan, and Casey on the bye — declared
        · When  PairRound: Friday Thicket, round 2 — declared
        · Then  RoundPaired: round 2, with the bye given to a player other than Casey — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
      Duration: 16ms (steps 0ms)
    
  Error output
skipped Refuses_a_tournament_never_scheduled
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Pair a round
    ══════════════════════
    
      Refuses a tournament never scheduled ACCEPTANCE: FAILING
      ──────────────────────────────────────────────
        · Given nothing — declared
        · When  PairRound for a tournament never scheduled, round 1 — declared
        · Then  the command is refused, and nothing is recorded — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
      Duration: 16ms (steps 0ms)
    
  Error output
skipped Reports_a_win
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Report a match
    ════════════════════════
    
      Reports a win ACCEPTANCE: FAILING
      ───────────────────────
        · Given Friday Thicket with Robin, Sam, Alex and Jordan registered and registration closed — declared
        · And   RoundPaired: round 1, table 1 Robin and Sam, table 2 Alex and Jordan — declared
        · When  ReportMatch: Friday Thicket, round 1, table 1, 2-1 — declared
        · Then  MatchReported: round 1, table 1, 2-1, so Robin wins — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
    
  Error output
skipped Refuses_a_tournament_with_no_name
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Schedule a tournament
    ═══════════════════════════════
    
      Refuses a tournament with no name ACCEPTANCE: FAILING
      ───────────────────────────────────────────
        · Given nothing — declared
        · When  ScheduleTournament with no name — declared
        · Then  the command is refused, and nothing is recorded or scheduled — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
    
  Error output
skipped Reports_a_draw
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Report a match
    ════════════════════════
    
      Reports a draw ACCEPTANCE: FAILING
      ────────────────────────
        · Given Friday Thicket with round 1 paired, table 1 Robin and Sam — declared
        · When  ReportMatch: Friday Thicket, round 1, table 1, 1-1 — declared
        · Then  MatchReported: round 1, table 1, 1-1, a draw — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
    
  Error output
skipped Refuses_an_entry_fee_under_zero
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Schedule a tournament
    ═══════════════════════════════
    
      Refuses an entry fee under zero ACCEPTANCE: FAILING
      ─────────────────────────────────────────
        · Given nothing — declared
        · When  ScheduleTournament with a cash fee of -$1.00 — declared
        · Then  the command is refused, and nothing is recorded or scheduled — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
    
  Error output
skipped Refuses_a_buy_in_of_a_sealed_listing_never_stocked
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Schedule a tournament
    ═══════════════════════════════
    
      Refuses a buy in of a sealed listing never stocked ACCEPTANCE: FAILING
      ────────────────────────────────────────────────────────────
        · Given nothing — declared
        · When  ScheduleTournament with a buy-in of 3 Wildwood booster packs, a sealed listing never stocked — declared
        · Then  the command is refused, and nothing is recorded or scheduled — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
    
  Error output
skipped Refuses_a_tournament_id_already_used
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Schedule a tournament
    ═══════════════════════════════
    
      Refuses a tournament id already used ACCEPTANCE: FAILING
      ──────────────────────────────────────────────
        · Given TournamentScheduled: Friday Thicket — declared
        · When  ScheduleTournament: Emberhowl Sunday, with Friday Thicket's tournament id — declared
        · Then  the command is refused, and nothing is recorded or scheduled — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
    
  Error output
skipped Refuses_a_game_the_shop_does_not_sell
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Schedule a tournament
    ═══════════════════════════════
    
      Refuses a game the shop does not sell ACCEPTANCE: FAILING
      ───────────────────────────────────────────────
        · Given nothing — declared
        · When  ScheduleTournament for the game Driftmoor — declared
        · Then  the command is refused, and nothing is recorded or scheduled — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
    
  Error output
skipped Refuses_a_minimum_above_the_seats
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Schedule a tournament
    ═══════════════════════════════
    
      Refuses a minimum above the seats ACCEPTANCE: FAILING
      ───────────────────────────────────────────
        · Given nothing — declared
        · When  ScheduleTournament with 8 seats, and a minimum of 9 — declared
        · Then  the command is refused, and nothing is recorded or scheduled — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
    
  Error output
skipped Answers_404_for_a_tournament_never_scheduled
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: See the pairings and standings
    ════════════════════════════════════════
    
      Answers 404 for a tournament never scheduled ACCEPTANCE: FAILING
      ──────────────────────────────────────────────────────
        · Given nothing — declared
        · When  GET /tournaments/{id}/standings for a tournament never scheduled — declared
        · Then  the answer is 404 Not Found — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
    
  Error output
skipped Allows_a_free_tournament
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Schedule a tournament
    ═══════════════════════════════
    
      Allows a free tournament ACCEPTANCE: FAILING
      ──────────────────────────────────
        · Given nothing — declared
        · When  ScheduleTournament: Friday Thicket, a $0.00 cash fee — declared
        · Then  TournamentScheduled: Friday Thicket, a $0.00 cash fee — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
    
  Error output
skipped Refuses_a_buy_in_of_another_game
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Schedule a tournament
    ═══════════════════════════════
    
      Refuses a buy in of another game ACCEPTANCE: FAILING
      ──────────────────────────────────────────
        · Given SealedStocked: Emberhowl, set Ashfall, booster pack — declared
        · When  ScheduleTournament: Thicket, with a buy-in of 3 of those Emberhowl booster packs — declared
        · Then  the command is refused, and nothing is recorded or scheduled — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
    
  Error output
skipped Refuses_over_http_with_its_reason
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Schedule a tournament
    ═══════════════════════════════
    
      Refuses over http with its reason ACCEPTANCE: FAILING
      ───────────────────────────────────────────
        · Given nothing — declared
        · When  POST /tournaments with ScheduleTournament with no name — declared
        · Then  the answer is 400, with the reason as its detail, and nothing is recorded or scheduled — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
    
  Error output
skipped Refuses_a_start_that_has_passed
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Schedule a tournament
    ═══════════════════════════════
    
      Refuses a start that has passed ACCEPTANCE: FAILING
      ─────────────────────────────────────────
        · Given nothing, on the clock at 10 AM on 10 December 2026 at the shop — declared
        · When  ScheduleTournament starting at 7:00 PM on 9 December 2026 — declared
        · Then  the command is refused, and nothing is recorded or scheduled — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
    
  Error output
skipped Answers_over_http
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Schedule a tournament
    ═══════════════════════════════
    
      Answers over http ACCEPTANCE: FAILING
      ───────────────────────────
        · Given nothing — declared
        · When  POST /tournaments with ScheduleTournament: Friday Thicket — declared
        · Then  the answer is 204 No Content, and TournamentScheduled is recorded — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
    
  Error output
skipped Shows_this_rounds_tables
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: See the pairings and standings
    ════════════════════════════════════════
    
      Shows this rounds tables ACCEPTANCE: FAILING
      ──────────────────────────────────
        · Given Friday Thicket with Robin, Sam, Alex and Jordan registered and registration closed — declared
        · And   RoundPaired: round 1, table 1 Robin and Sam, table 2 Alex and Jordan — declared
        · When  GET /tournaments/{id}/standings for Friday Thicket — declared
        · Then  it shows round 1: table 1 Robin and Sam, table 2 Alex and Jordan, by the players' names, none reported — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
    
  Error output
skipped Schedules_a_tournament
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Schedule a tournament
    ═══════════════════════════════
    
      Schedules a tournament ACCEPTANCE: FAILING
      ────────────────────────────────
        · Given nothing — declared
        · When  ScheduleTournament: Thicket, Friday Thicket, starting 18 December 2026 at 7:00 PM, 16 seats, a minimum of 4 to fire, a $10.00 cash fee — declared
        · Then  TournamentScheduled: Thicket, Friday Thicket, starting 18 December 2026 at 7:00 PM, 16 seats, a minimum of 4, a $10.00 cash fee — declared
        · And   CloseRegistration for that tournament is scheduled for 7:00 PM on 18 December 2026 — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
    
  Error output
skipped Refuses_a_buy_in_count_under_one
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Schedule a tournament
    ═══════════════════════════════
    
      Refuses a buy in count under one ACCEPTANCE: FAILING
      ──────────────────────────────────────────
        · Given SealedStocked: Thicket, set Wildwood, booster pack — declared
        · When  ScheduleTournament with a buy-in of 0 of those booster packs — declared
        · Then  the command is refused, and nothing is recorded or scheduled — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
    
  Error output
skipped Counts_a_bye_as_a_match_won_2_0
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: See the pairings and standings
    ════════════════════════════════════════
    
      Counts a bye as a match won 2 0 ACCEPTANCE: FAILING
      ─────────────────────────────────────────
        · Given Friday Thicket with Robin, Sam, Alex, Jordan and Casey registered and registration closed — declared
        · And   RoundPaired: round 1, two tables, and Casey on the bye — declared
        · When  GET /tournaments/{id}/standings for Friday Thicket — declared
        · Then  Casey shows 3 match points, a record of 1-0-0, and games won 2-0 — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
    
  Error output
skipped Lists_them_by_start
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: See upcoming tournaments
    ══════════════════════════════════
    
      Lists them by start ACCEPTANCE: FAILING
      ─────────────────────────────
        · Given TournamentScheduled: Emberhowl Sunday, starting 20 December 2026 — declared
        · And   TournamentScheduled: Friday Thicket, starting 18 December 2026 — declared
        · When  GET /tournaments — declared
        · Then  it lists Friday Thicket first, then Emberhowl Sunday — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
    
  Error output
skipped Leaves_out_a_tournament_once_registration_closes
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: See upcoming tournaments
    ══════════════════════════════════
    
      Leaves out a tournament once registration closes ACCEPTANCE: FAILING
      ──────────────────────────────────────────────────────────
        · Given TournamentScheduled: Friday Thicket — declared
        · And   RegistrationClosed for Friday Thicket — declared
        · When  GET /tournaments — declared
        · Then  it lists none — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
    
  Error output
skipped Lists_each_tournament_open_for_registration
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: See upcoming tournaments
    ══════════════════════════════════
    
      Lists each tournament open for registration ACCEPTANCE: FAILING
      ─────────────────────────────────────────────────────
        · Given TournamentScheduled: Thicket, Friday Thicket, starting 18 December 2026 at 7:00 PM, 16 seats, a $10.00 cash fee — declared
        · And   PlayerRegistered for Friday Thicket twice — declared
        · When  GET /tournaments — declared
        · Then  it lists Friday Thicket, 18 December at 7:00 PM, a $10.00 cash fee, 16 seats, 2 taken, 14 left — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
    
  Error output
skipped Breaks_ties_by_opponents_match_win_then_game_win
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: See the pairings and standings
    ════════════════════════════════════════
    
      Breaks ties by opponents match win then game win ACCEPTANCE: FAILING
      ──────────────────────────────────────────────────────────
        · Given Friday Thicket with two players level on match points after round 2, one of whom met opponents with a better match-win share — declared
        · When  GET /tournaments/{id}/standings for Friday Thicket — declared
        · Then  the player whose opponents won more comes first; and where opponents' match-win shares are level too, the player with the better game-win share comes first — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
    
  Error output
skipped Refuses_a_minimum_under_two
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Schedule a tournament
    ═══════════════════════════════
    
      Refuses a minimum under two ACCEPTANCE: FAILING
      ─────────────────────────────────────
        · Given nothing — declared
        · When  ScheduleTournament with 16 seats, and a minimum of 1 — declared
        · Then  the command is refused, and nothing is recorded or scheduled — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
    
  Error output
skipped Ranks_players_by_match_points
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: See the pairings and standings
    ════════════════════════════════════════
    
      Ranks players by match points ACCEPTANCE: FAILING
      ───────────────────────────────────────
        · Given Friday Thicket with Robin, Sam, Alex and Jordan registered and registration closed — declared
        · And   RoundPaired: round 1, table 1 Robin and Sam, table 2 Alex and Jordan — declared
        · And   MatchReported: round 1, table 1, Robin wins 2-0 — declared
        · And   MatchReported: round 1, table 2, 1-1, a draw — declared
        · When  GET /tournaments/{id}/standings for Friday Thicket — declared
        · Then  it ranks Robin with 3 match points, then Alex and Jordan with 1 each, then Sam with 0 — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
    
  Error output
skipped Schedules_one_with_a_buy_in
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Schedule a tournament
    ═══════════════════════════════
    
      Schedules one with a buy in ACCEPTANCE: FAILING
      ─────────────────────────────────────
        · Given SealedStocked: Thicket, set Wildwood, booster pack — declared
        · When  ScheduleTournament: Thicket, Wildwood Draft, 8 seats, a minimum of 4, a buy-in of 3 of those booster packs — declared
        · Then  TournamentScheduled: Wildwood Draft, 8 seats, a buy-in of 3 Wildwood booster packs — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
    
  Error output
skipped Refuses_fewer_than_two_seats
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: Schedule a tournament
    ═══════════════════════════════
    
      Refuses fewer than two seats ACCEPTANCE: FAILING
      ──────────────────────────────────────
        · Given nothing — declared
        · When  ScheduleTournament with 1 seat, and a minimum of 1 — declared
        · Then  the command is refused, and nothing is recorded or scheduled — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
      Duration: 1ms (steps 0ms)
    
  Error output
skipped Lists_none_when_none_are_scheduled
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: See upcoming tournaments
    ══════════════════════════════════
    
      Lists none when none are scheduled ACCEPTANCE: FAILING
      ────────────────────────────────────────────
        · Given nothing — declared
        · When  GET /tournaments — declared
        · Then  it answers an empty list — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
    
  Error output
skipped Counts_prizes
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: See store credit
    ══════════════════════════
    
      Counts prizes ACCEPTANCE: FAILING
      ───────────────────────
        · Given StoreCreditIssued to the customer with phone 555-0142: $5.20 — declared
        · And   PrizeAwarded to that customer: $10.00 — declared
        · Then  store credit for 555-0142 shows $15.20 — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
      Duration: 13ms (steps 0ms)
    
  Error output
skipped Spends_prize_credit_like_any_other
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: See store credit
    ══════════════════════════
    
      Spends prize credit like any other ACCEPTANCE: FAILING
      ────────────────────────────────────────────
        · Given PrizeAwarded to the customer with phone 555-0142: $10.00 — declared
        · And   StoreCreditSpent by that customer: $2.50 — declared
        · Then  store credit for 555-0142 shows $7.50 — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
      Duration: 12ms (steps 0ms)
    
  Error output
skipped Counts_entry_fees
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: See today's sales
    ═══════════════════════════
    
      Counts entry fees ACCEPTANCE: FAILING
      ───────────────────────────
        · Given SingleSold at $2.50 today — declared
        · And   PlayerRegistered with a $10.00 cash fee paid, today — declared
        · And   the sales are counted — declared
        · When  GET /sales/today — declared
        · Then  today's sales show 1 single, 1 entry and a total of $12.50 — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
      Duration: 13ms (steps 0ms)
    
  Error output
skipped Takes_off_fees_refunded
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: See today's sales
    ═══════════════════════════
    
      Takes off fees refunded ACCEPTANCE: FAILING
      ─────────────────────────────────
        · Given PlayerRegistered with a $10.00 cash fee paid, three times, today — declared
        · And   TournamentDidNotFire, refunding $30.00 in cash fees, today — declared
        · And   the sales are counted — declared
        · When  GET /sales/today — declared
        · Then  today's sales show 0 entries and a total of $0.00 — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
      Duration: 13ms (steps 0ms)
    
  Error output
skipped Counts_a_buy_in_once
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    
    Feature: See today's sales
    ═══════════════════════════
    
      Counts a buy in once ACCEPTANCE: FAILING
      ──────────────────────────────
        · Given SealedStocked: Thicket, set Wildwood, booster pack, $5.00, count 5 — declared
        · And   PlayerRegistered for a tournament with a buy-in of 3 of those booster packs paid, today — declared
        · And   SealedSold 3 times on that sealed listing at $5.00, today — declared
        · And   the sales are counted — declared
        · When  GET /sales/today — declared
        · Then  today's sales show 3 sealed products, 0 entries and a total of $15.00 — declared
    
        Pending: declared before the behaviour it describes.
    
      acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a failure.
      Duration: 14ms (steps 0ms)
    
  Error output
C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64) passed [+79/x0/?95] (10s 350ms)

  In process file artifacts produced:
    - C:\Code\CritterCards\TestResults\CritterCards.Specs-windows-net11.0-report.html

Test run summary: Passed!
  total: 174
  failed: 0
  succeeded: 79
  skipped: 95
  duration: 10s 632ms
$ echo $?
0
```

7. **Spec names.** The 174 lines: 79 `passed` and 95 `skipped`, none `failed`; compared with `diff --strip-trailing-cr` against the handoff's 174 lines: identical.

```text
$ dotnet test --solution CritterCards.slnx --output Detailed | grep -E '^(passed|skipped|failed) ' | sed 's/ (.*//' | sort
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

8. **NuGet check.** Exits 0, and matches the handoff's lines exactly (compared with `diff --strip-trailing-cr`): NuGet has gained no version since the freeze, and every floor is met.

```text
$ dotnet run scripts/nuget-check.cs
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
$ echo $?
0
```

9. **CI.** The `build-and-specs` check ran on pull request 41 at `1bda9b9`, the last commit pushed before this Summary was written, and passed: [run 49201263872](https://github.com/erikshafer/CritterCards/actions/runs/49201263872), 02:51:27 to 02:52:46 UTC. The run at the pull request's head is for the look-over to name.

### Deviations

1. **The pull request's body shortens check 6's output.** The handoff asks for the body to be this Summary, and for check 6 as its command and full output. That output is about 117 KB, nearly all of it the rendered report of each of the 95 acceptance specs, and a GitHub pull request body holds at most 65,536 characters. This report holds check 6's full output; the body gives its first and last lines, with the acceptance reports between them left out and a pointer to this file. Nothing else in the body differs from this Summary.
2. **`codegen test` was run during the skill review.** `marten-aggregate-handler-workflow` names it as the whole-application check that every attribute resolves. It is not among the commands the handoff names; it generates and compiles every chain in memory, with the same placeholder connection string the handoff allows for `codegen-preview`, and changed no file (`git status --short` empty after it). It reported `Success!`.

### Spent against projected

- **Wall-clock:** about 8 minutes of work, 02:47:00 to about 02:55 UTC, at the low end of the projected 8 to 15. Placing, the state page and the hashes took under half a minute; checks 1 to 8 about half a minute; the code previews, `codegen test` and five skills about two minutes; the CI run a little over a minute; the rest was this report.
- **Compute:** as projected: Erik's PC, Docker Desktop running PostgreSQL and the reaper for two spec runs of about 11 seconds each, one build that needed no restore, three state-page runs, one NuGet check, five code previews and one `codegen test`; GitHub Actions ran at `1bda9b9`, with one more at this report's commit.
- **Erik's attention:** as projected: no question; one look-over verdict and one yes naming pull request 41 are still to come.
- **Context and tokens:** moderate, as projected. The handoff was read once and the appendices placed by command; the five skills were the largest part.
- **The record:** eight paths on one branch, as projected; three commits (`d651acb` plan, `1bda9b9` files and state page, then this report), counted from `git log --oneline BASE..HEAD` once this report's commit is made; one pull request.
- **Scope:** as projected: exactly the handoff's eight paths.
- **Account usage:** as projected: one thread's run, and about a minute of GitHub Actions time per push.
