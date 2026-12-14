# Box 5 · pass 1 — report

## Plan

1. Commit this file with only `## Plan` and `## Projected spend`, on the handoff's branch, `box-5/pass-1-calendar-and-registration`, cut at `2906ba10a61e0e95956690420247b320f19605ae` (BASE), the commit on `main` that adds the handoff.
2. Check Docker with the handoff's `docker info` command. If it errors, ask Erik in the thread to start Docker Desktop, and go on once it runs.
3. Place the eighteen files, one per appendix (A to R), each with the handoff's `awk` command run at the repo root at the Git Bash prompt, typed once inside a shell function as the handoff allows. Appendices D and M are new files; every other appendix replaces a file already there. No script file, and no `dotnet new`, `dotnet add` or `dotnet sln`.
4. Run the five state-page commands once each, as the handoff gives them.
5. Run `sha256sum -c` against the handoff's nineteen hashes. A mismatch is a stop.
6. Commit the eighteen files and the state page, staging by path.
7. Run checks 1 to 8 at the repo root as the handoff gives them, with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set for every `dotnet` command, BASE as the hash itself, and each exit code shown as `$ echo $?`, captured straight after its command.
8. Run the six JasperFx AI skills the Constraints name, over the files they name, as a review of the placed code, reading Wolverine's generated code with `codegen-preview` as the handoff allows. Log each run; change no file.
9. Push the branch and open a pull request to `main` with a placeholder body, so the CI workflow runs on it (check 9).
10. Finish this report with the CI run at the last pushed commit named, and set the pull request's body to the Summary. Do not merge.

## Projected spend

- **Wall-clock:** about 12 to 20 minutes of work. Box 4, pass 4 placed six files and ran three state-page commands in about 8 minutes; this pass places eighteen and runs five, its suite is a little larger (178 specs against 174) and one spec class now stops and runs a daemon of its own, and it runs six skill reviews against five.
- **Compute:** Erik's PC, in a Remote Control session; Docker Desktop running PostgreSQL and the Testcontainers reaper for each spec run; one build from the local package cache after a restore of the moved pins, two spec runs for checks 6 and 7, five runs of the state-page rewrite, one of the NuGet check and a code preview; one GitHub Actions run on `ubuntu-latest` per push.
- **Erik's attention:** one look-over verdict and one yes naming the pull request. No question is expected; Docker Desktop was already running when the pass started.
- **Context and tokens:** moderate to high. The handoff (about 2,200 lines) is read once in its prose; the appendices are placed by command, not retyped. Six skills are loaded for the review.
- **The record:** twenty paths on one branch (the eighteen in the handoff's table, `docs/state.md` and this report); three commits (this plan, the files with the state page, then the finished report); one pull request.
- **Scope:** exactly the handoff's twenty paths.
- **Account usage:** one thread's run on the Claude plan, and a few minutes of GitHub Actions time.

## Task

- **Report opening.** Committed this file with only `## Plan` and `## Projected spend` (commit `b0232c9`), on the handoff's branch, `box-5/pass-1-calendar-and-registration`, cut at BASE, `2906ba10a61e0e95956690420247b320f19605ae`, the commit on `main` that adds the handoff. `main` was pulled first, and it fast-forwarded from `7089100` to BASE before the branch was cut.
- **Docker.** At 06:06:54 UTC `docker info --format '{{.ServerVersion}}'` printed `29.10.1` and exited 0. Docker Desktop was already running; nothing was asked of Erik.
- **Files placed.** At 06:07:14 UTC placed the eighteen files with the handoff's `awk` command, run at the repo root at the Git Bash prompt, one per appendix, A to R, in the table's order, typed once inside a shell function `place X FILE` as the handoff allows. Appendices D (`Tournament.cs`) and M (`FridayNight.cs`) made new files; the other sixteen replaced files already there. No script file was written, and no `dotnet new`, `dotnet add` or `dotnet sln` command was run.
- **State page.** Ran the five state-page commands once each, as the handoff gives them, in its order, 06:07:20 to 06:07:23 UTC. Each exited 0.
- **Hashes.** Ran `sha256sum -c` against the handoff's nineteen hash lines, from a list kept outside the repo, straight after: all nineteen `OK`.
- **What changed,** read from `git show --stat` of the commit: nineteen files, 893 insertions and 298 deletions. The eighteen files and the state page were staged by path and committed together (commit `c07b49d`).
- **Checks 1 to 8** were run after that commit, 06:07:42 to 06:08:35 UTC, at the repo root, with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` exported and BASE given as the hash itself. Each command's output went to a file outside the repo, with its exit code captured straight after it, and both were shown afterwards. All eight came out as the handoff gives them: checks 1, 2, 4, 7 and 8 were compared with `diff --strip-trailing-cr` against the handoff's lines and are identical. `git status --short` was empty after the runs.
- **Skills.** At 06:09:26 to 06:09:34 UTC I read the code Wolverine generates for `CloseRegistration`, `ScheduleTournament` and `RegisterForTournament` as messages and for `POST /tournaments`, `POST /tournaments/registrations` and `GET /tournaments` with `codegen-preview` and a placeholder connection string, writing the previews outside the repo, as the handoff allows. (A first `codegen-preview --help` call at 06:09:08, before the placeholder was set in that shell, stopped on the missing connection string, as the handoff's note expects.) The six skills the Constraints name were then run over the files they name, 06:09:50 to about 06:11:30 UTC, as a review; during them I also ran `codegen test`, `describe-routing CloseRegistration` and `describe` (deviation 3). They changed no file. The log is under Constraints, and what they found is under Context.
- **Pull request.** The branch was pushed and [pull request 44](https://github.com/erikshafer/CritterCards/pull/44) opened to `main` at 06:11:51 UTC with a placeholder body, as the handoff allows, so the CI workflow ran on it (check 9). Erik is assigned, and his review was requested. This report was then finished and committed, and the pull request's body set to its Summary, with check 6's output shortened there (deviation 2). Nothing was merged.

## Role

- Every word placed came from the appendices, by command, and the state page from the handoff's five commands. Nothing was reworded, reordered or added. `global.json`, both `.csproj` files, `CritterCards.slnx`, the CI workflow, `Entry.cs`, `Swiss.cs`, `PairRound.cs`, `ReportMatch.cs`, `DropPlayer.cs`, `Standings.cs`, `FinishTournament.cs`, everything under `src/CritterCards/Credit/` and `src/CritterCards/Sealed/`, `SpecStore.cs`, `AnotherClerk.cs`, every other spec class and every doc the handoff names as untouched were not touched (check 1).
- One comment placed as written no longer says what the code does: `ShopHost.cs`'s summary says the specs of today's sales "catch it up rather than run a daemon of their own", where `TodaysSalesSpecs` pauses the host's daemon and runs its own, as the handoff's Context says. It was placed word for word; see deviation 1.

## Context

- The context held for the build and the specs. The SDK here was 11.0.101, as `global.json` pins, and Docker 29.10.1, as at the freeze. The restore took the moved pins from the local package cache. `dotnet test` reported 178 specs: 123 passing, 55 skipped as acceptance specs not yet passing, none failed. The NuGet check matched the freeze line for line, so no version has moved since.
- **The generated code is what the handoff says.** `CloseRegistration` fetches the tournament with `FetchForExclusiveWriting`, calls `Handle` and appends what it yields with `AppendMany`, then saves. `POST /tournaments` refuses a `Guid.Empty` id with a 400 (GH-5947), fetches the tournament with `FetchForWriting`, runs `LoadAsync` and `Validate`, appends `TournamentScheduled`, enqueues the scheduled close with `EnqueueCascadingAsync`, and saves once, so the close rides the outbox with the event. `RegisterForTournament` fetches the tournament for exclusive writing, then `LoadAsync` takes the listing for exclusive writing, then `Validate` and the void `Handle`, and one save. Three things beyond it:
  - **On the bus a never-scheduled tournament is not a 400.** `OnMissing.ProblemDetailsWith400` shapes the HTTP answer; the message handler has `EntityIsNotNullGuard`, which logs and returns. `Refuses_a_tournament_never_scheduled` acts on the bus and passes with `ThenCommandRefused` and `ThenNoEvents`.
  - **Over HTTP the retry policy is not in the chain.** `POST /tournaments` catches `StreamLockedException`, `ConcurrencyException`, a filtered `AggregateException`, `ExistingStreamIdCollisionException` and `DuplicateNaturalKeyException` and writes problem details through `ConcurrencyExceptionMiddleware`, as the handoff says. Two clerks scheduling the same new id at once would both see no tournament; the second save should then fail as a stream already started and answer through that catch. I did not measure it, and no spec covers it.
  - **`codegen test` reported `Success!`:** every chain generates and compiles.
- **What the skills found.** None is a defect against the rulings, and none changed a file.
  - `marten-aggregate-handler-workflow`: `CloseRegistration`'s `IEnumerable<object>` with `yield break` for a tournament not open, and `ScheduleTournament`'s `(TournamentScheduled, OutgoingMessages)` tuple, are the skill's return shapes, and its rule that `OutgoingMessages` are not events holds (the close is a message, the event is appended). Register for a tournament's void `Handle` over `IEventStream<Tournament>` is its direct-stream form, and the buy-in listing's stream comes from `LoadAsync`, not a second `[WriteAggregate]`, since its id is read off the tournament, not the command; the skill's note that exclusive fetches stay one at a time matches the fixed order, tournament then listing. The skill would start a new tournament with `MartenOps.StartStream<T>`; the handoff keeps `[WriteAggregate(Required = false)]` so an id already used is refused with its reason, a choice the skill does not rule out. No command carries a version, so no `VersionSource` applies.
  - `marten-projections-single-stream`: `UpcomingTournamentProjection` overrides the skill's `Evolve(TDoc?, TId, IEvent)` signature, returns null to delete, and names its four events with `IncludeType`. Each case that reads a field binds the payload (`scheduled.StartsAt`, not the envelope's `Timestamp`), the trap the skill warns of; the other cases read neither payload nor envelope. `Tournament.Evolve` likewise reads `scheduled.*` and `registered.*` only. `Tournament` has no snapshot registered, so `FetchForWriting` aggregates it live and the identity map setting has nothing of it to cache. The skill prefers `FetchLatest` to `AggregateStreamAsync`; I checked Marten 10.1.0's and JasperFx.Events 3.24.2's XML docs, and `FetchLatest` is declared on `IEventStoreOperations` (the document session's event store) and the batch query only, not on the query session's, so `ScheduleTournamentHandler.LoadAsync` over `IQuerySession` has no `FetchLatest` to call, as the handoff says.
  - `marten-projections-multi-stream`: `SalesByDayProjection` keeps `Create` and `Apply`, which is the skill's own rule when every event folds differently. It routes each event by its domain time (`SoldAt`, `RegisteredAt`, `CalledOffAt`) through `Shop.DayOf`, not the envelope's `Timestamp`, so a day is the shop's day. It stays `Async`, the skill's default for a multi-stream view, with the daemon run by Wolverine's managed distribution. Two things to know: a registration with a buy-in or a free entry, or a called-off tournament with no fees, on a day with no other sale creates that day's document with every count zero, which reads the same as the endpoint's answer for a day with none; and a refund on a later day than the fees gives a day negative entries, which the handoff names.
  - `wolverine-messaging-scheduled-messages`: the close is scheduled from a handler's return value, the skill's preferred form, and `CloseRegistrationHandler` checks on arrival whether it still applies, the skill's design rule. `describe-routing CloseRegistration` shows it routes to its local handler, on a `BufferedInMemory` local queue: that is the skill's row where a schedule would live in memory, and `AlwaysMakeScheduledMessagesDurable` is the line that keeps it in the message store; the handoff records that WolverineFx 7 has it on by default, a finding against the skill already named. Two things the skill raises that the handoff does not, neither measured here: a store-backed schedule is polled every 5 seconds by default, so the close can run a few seconds after the start, and register for a tournament decides on the tournament's stage, not the clock, so a registration in those seconds is still taken and counted; and once due, the close runs on that buffered queue, so what happens to a close released from the store when the process stops before handling it is not covered by a spec.
  - `wolverine-messaging-resiliency-policies`: `OnException<StreamLockedException>().RetryWithCooldown(500 ms, 2.5 s, 10 s)` is a global rule, so it covers every message handler, the sales' exclusive fetches on the bus included, not only the tournament's. The skill says `RetryWithCooldown` applies inside `InvokeAsync` too, as the handoff says. One nuance, by the skill's account and not measured here: once the three retries are spent, a queued message, which is how the scheduled close arrives, moves to the dead letter queue, but a command sent with `InvokeAsync` has the exception thrown to its caller instead, since moving to the error queue applies only to queued messages. The handoff's "and then goes to the dead letter queue" holds for the close as it arrives in the shop. The policy names `StreamLockedException`, narrower than `ConcurrencyException`, so a failed expected version is not retried. The skill points to `dotnet run -- describe` for the active policies; with the placeholder connection string it exited 1 partway through, after its Marten section and before any error-handling section, so the policy was read from `Program.cs` alone. Its output also lists the shell's environment variables, so it was deleted unread past that point.
  - `critterstack-sdd-bobcat-authoring`: the TUnit binding, `[BobcatFeature]` with `[BobcatScenario]` and `[BobcatSlice(SliceType = …)]`, is the skill's form; the own steps (`ThenTheCloseIsScheduledForTheStart`, `GivenTheSalesAreCounted`) are `internal` with `[Then]` and `[Given]`, which BOBCAT039 allows; the build has no BOBCAT043, so every `Task` step is awaited. The scheduled close is run with `WhenScheduledMessagesAreExecuted`, as the skill says, and the two close specs that claim `ThenTheActSucceeded` with no events act with `WhenInvoked`, so a handler ran and the skill's only-scheduled trap does not apply. `ThenMatches` on the calendar compares as a set, as the skill says, which is why the order has its own step. `TodaysSalesSpecs` pauses the host's projection coordinator and never resumes it; per the skill, Bobcat's `ResetAsync` pauses and resumes every daemon around its delete, which the next spec runs first. Two things to know: the skill describes Bobcat 1.0.0 and WolverineFx.Bobcat 6.56.0, older than the pins (1.3.8 and 7.1.1), and `ShopSpec`'s `FailOnAWrongStep` is still the ruled workaround; `BOBCAT_LIFECYCLE=strict` would fail the 55 acceptance specs, and the CI workflow does not set it.
- As expected and not deviations: the environment's own working branch was `claude/project-thread-dwtzoc`, and the pass used the handoff's branch; the pull request body carries the platform's attribution header; the specs' host logs "The async daemon is disabled" at startup.

## Constraints

- **Touch nothing not named.** The branch changes exactly the twenty paths of check 1. No package reference beyond Appendix A, no CI workflow, no skill file and no `.claude/` folder. The five state-page commands ran once each, and the state page changed in no other way (check 4).
- **Skills.** The six named skills were run only after the files were placed and checks 1 to 8 came out as given, each over the files the Constraints name, as a review. They changed no file. What they found is under Context. The skills stay on Erik's PC: none was copied, uploaded or committed.
- **Handoff, merge and attribution.** The handoff was not edited. Nothing was merged. The commit messages carry no AI attribution; the pull request body carries only the platform's header, which the look-over keeps out of the squash commit.
- **Deviations.** Three, numbered under Summary.
- **Stop clause.** No stop arose: the SDK and Docker were there, every hash matched, check 3 printed nothing and exited 1, and the build and specs came out as checks 5 to 7 say.
- **Docker.** It was running at the start; nothing was asked of Erik.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 06:09:50 | `marten-aggregate-handler-workflow` | `ScheduleTournament.cs`, `RegisterForTournament.cs`, `CloseRegistration.cs`, `Tournament.cs`, and the generated code | Nothing | The tuple, `yield` and void direct-stream shapes are the skill's; the listing comes from `LoadAsync` since its id is on the tournament; `[WriteAggregate(Required = false)]` in place of `StartStream` keeps the id-used refusal. On the bus a never-scheduled tournament is logged and returned, not a 400. `codegen test`: `Success!`. |
| 06:10:10 (about) | `marten-projections-single-stream` | `UpcomingTournament.cs`, `Tournament.cs`, `EventStore.cs` | Nothing | `Evolve` signature, null to delete, all four events named, payload bound wherever a field is read. `FetchLatest` is on the session's event store only, so `AggregateStreamAsync` over `IQuerySession` stands. |
| 06:10:20 (about) | `marten-projections-multi-stream` | `TodaysSales.cs` | Nothing | `Create`/`Apply` kept, the skill's rule when each event folds differently; routed by domain time. A buy-in or free registration alone makes a zero document for the day. |
| 06:10:35 (about) | `wolverine-messaging-scheduled-messages` | `Program.cs`, `ScheduleTournament.cs`, `CloseRegistration.cs`, and `describe-routing CloseRegistration` | Nothing | Scheduled from a return value; the close checks on arrival. Routes to a `BufferedInMemory` local queue, kept durable by `AlwaysMakeScheduledMessagesDurable`. Polling lets the close run seconds after the start, while registration still decides on stage, not clock. |
| 06:10:50 (about) | `wolverine-messaging-resiliency-policies` | `Program.cs` | Nothing | The policy is global and applies inside `InvokeAsync`; after the retries a queued close goes to the dead letter queue, an `InvokeAsync` caller gets the exception. `describe` exited 1 partway, before any error-handling section. |
| 06:11:10 (about) | `critterstack-sdd-bobcat-authoring` | The five spec classes, `ShopSpec.cs`, `ShopHost.cs`, `FridayNight.cs` | Nothing | TUnit binding, `internal` own steps, no BOBCAT043, `WhenScheduledMessagesAreExecuted` for the close, set comparison behind the order step. The host's coordinator is paused and left for the next reset to resume. `BOBCAT_LIFECYCLE=strict` would fail the 55 pending specs. |

## Summary

### Verified

1. **Changed paths.** Exactly the 20 paths the handoff lists, compared with `diff --strip-trailing-cr` against its list: identical.

```text
$ git diff --name-only 2906ba10a61e0e95956690420247b320f19605ae...HEAD
Directory.Packages.props
docs/handoffs/box-5-pass-1-report.md
docs/state.md
src/CritterCards/EventStore.cs
src/CritterCards/Program.cs
src/CritterCards/Singles/TodaysSales.cs
src/CritterCards/Tournaments/CloseRegistration.cs
src/CritterCards/Tournaments/RegisterForTournament.cs
src/CritterCards/Tournaments/ScheduleTournament.cs
src/CritterCards/Tournaments/Tournament.cs
src/CritterCards/Tournaments/UpcomingTournament.cs
src/CritterCards/TradeIns/TradeInForCredit.cs
tests/CritterCards.Specs/CloseRegistrationSpecs.cs
tests/CritterCards.Specs/FridayNight.cs
tests/CritterCards.Specs/RegisterForTournamentSpecs.cs
tests/CritterCards.Specs/ScheduleTournamentSpecs.cs
tests/CritterCards.Specs/ShopHost.cs
tests/CritterCards.Specs/ShopSpec.cs
tests/CritterCards.Specs/TodaysSalesSpecs.cs
tests/CritterCards.Specs/UpcomingTournamentsSpecs.cs
```

2. **Hashes.** All nineteen match the handoff; the output compared with `diff --strip-trailing-cr` against its nineteen lines is identical.

```text
$ sha256sum -t Directory.Packages.props src/CritterCards/Program.cs src/CritterCards/EventStore.cs src/CritterCards/Tournaments/Tournament.cs src/CritterCards/Tournaments/ScheduleTournament.cs src/CritterCards/Tournaments/RegisterForTournament.cs src/CritterCards/Tournaments/CloseRegistration.cs src/CritterCards/Tournaments/UpcomingTournament.cs src/CritterCards/Singles/TodaysSales.cs src/CritterCards/TradeIns/TradeInForCredit.cs tests/CritterCards.Specs/ShopHost.cs tests/CritterCards.Specs/ShopSpec.cs tests/CritterCards.Specs/FridayNight.cs tests/CritterCards.Specs/ScheduleTournamentSpecs.cs tests/CritterCards.Specs/RegisterForTournamentSpecs.cs tests/CritterCards.Specs/CloseRegistrationSpecs.cs tests/CritterCards.Specs/UpcomingTournamentsSpecs.cs tests/CritterCards.Specs/TodaysSalesSpecs.cs docs/state.md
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

3. **No TUnit assert, `SpecStore` helper, pending `throw`, `MartenOps`, mediator-only mode, `Create` or `Apply`.** `git grep` prints nothing and exits 1.

```text
$ git grep -nE 'Assert\.That|SpecStore\.(Given|EventsOf|EventCount)|NotImplementedException|MartenOps|MediatorOnly|\b(Create|Apply)\(' -- tests/CritterCards.Specs/ScheduleTournamentSpecs.cs tests/CritterCards.Specs/RegisterForTournamentSpecs.cs tests/CritterCards.Specs/CloseRegistrationSpecs.cs tests/CritterCards.Specs/UpcomingTournamentsSpecs.cs tests/CritterCards.Specs/TodaysSalesSpecs.cs tests/CritterCards.Specs/ShopHost.cs src/CritterCards/Tournaments/Tournament.cs src/CritterCards/Tournaments/ScheduleTournament.cs src/CritterCards/Tournaments/RegisterForTournament.cs src/CritterCards/Tournaments/CloseRegistration.cs src/CritterCards/Tournaments/UpcomingTournament.cs
$ echo $?
1
```

4. **State page.** Only the five rows changed, Handed off to Green, in the handoff's order; compared with `diff --strip-trailing-cr`: identical.

```text
$ git diff -U0 2906ba10a61e0e95956690420247b320f19605ae...HEAD -- docs/state.md | grep '^[-+]|'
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

5. **Build.** Exits 0 with no warnings and no errors.

```text
$ dotnet build CritterCards.slnx
  Determining projects to restore...
  Restored C:\Code\CritterCards\src\CritterCards\CritterCards.csproj (in 68 ms).
  Restored C:\Code\CritterCards\tests\CritterCards.Specs\CritterCards.Specs.csproj (in 72 ms).
  CritterCards -> C:\Code\CritterCards\src\CritterCards\bin\Debug\net11.0\CritterCards.dll
  CritterCards.Specs -> C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:01.45
$ echo $?
0
```

6. **Specs.** Exits 0; `total: 178`, `failed: 0`, `succeeded: 123`, `skipped: 55`. The full output follows; between its first line and its summary it holds the rendered report of each of the 55 acceptance specs.

```text
$ dotnet test --solution CritterCards.slnx
Running tests from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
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
      Duration: 14ms (steps 0ms)
    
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
      Duration: 15ms (steps 0ms)
    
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
      Duration: 15ms (steps 0ms)
    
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
      Duration: 14ms (steps 0ms)
    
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
      Duration: 14ms (steps 0ms)
    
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
      Duration: 14ms (steps 0ms)
    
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
      Duration: 15ms (steps 0ms)
    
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
      Duration: 15ms (steps 0ms)
    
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
      Duration: 14ms (steps 0ms)
    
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
      Duration: 14ms (steps 0ms)
    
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
      Duration: 15ms (steps 0ms)
    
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
      Duration: 15ms (steps 0ms)
    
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
      Duration: 15ms (steps 0ms)
    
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
      Duration: 15ms (steps 0ms)
    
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
      Duration: 15ms (steps 0ms)
    
  Error output
skipped Keeps_a_dropped_player_in_the_standings
  acceptance spec, not yet passing: System.NotImplementedException: Pending: declared before the behaviour it describes.
  from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
  Standard output
    [testcontainers.org 00:00:00.10] Connected to Docker:
      Host: npipe://./pipe/docker_engine
      Server Version: 29.10.1
      Kernel Version: 6.6.87.2-microsoft-standard-WSL2
      API Version: 1.57
      Operating System: Docker Desktop
      Total Memory: 30.18 GB
      Labels: 
        com.docker.desktop.address=npipe://\\.\pipe\docker_cli
    [testcontainers.org 00:00:00.28] Docker container 399cfa115236 created
    [testcontainers.org 00:00:00.31] Start Docker container 399cfa115236
    [testcontainers.org 00:00:00.52] Wait for Docker container 399cfa115236 to complete readiness checks
    [testcontainers.org 00:00:01.57] Docker container 399cfa115236 ready
    [testcontainers.org 00:00:01.71] Docker container a07079c08796 created
    [testcontainers.org 00:00:01.72] Start Docker container a07079c08796
    [testcontainers.org 00:00:01.90] Wait for Docker container a07079c08796 to complete readiness checks
    [testcontainers.org 00:00:01.92] Execute "pg_isready --host localhost --dbname postgres --username postgres" at Docker container a07079c08796
    [testcontainers.org 00:00:03.00] Execute "pg_isready --host localhost --dbname postgres --username postgres" at Docker container a07079c08796
    [testcontainers.org 00:00:03.06] Docker container a07079c08796 ready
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
      Duration: 15ms (steps 0ms)
    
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
      Duration: 14ms (steps 0ms)
    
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
      Duration: 14ms (steps 0ms)
    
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
      Duration: 14ms (steps 0ms)
    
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
      Duration: 14ms (steps 0ms)
    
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
      Duration: 14ms (steps 0ms)
    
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
      Duration: 15ms (steps 0ms)
    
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
      Duration: 14ms (steps 0ms)
    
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
      Duration: 14ms (steps 0ms)
    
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
      Duration: 15ms (steps 0ms)
    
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
      Duration: 15ms (steps 0ms)
    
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
      Duration: 14ms (steps 0ms)
    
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
      Duration: 15ms (steps 0ms)
    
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
      Duration: 15ms (steps 0ms)
    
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
      Duration: 15ms (steps 0ms)
    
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
      Duration: 15ms (steps 0ms)
    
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
      Duration: 15ms (steps 0ms)
    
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
      Duration: 14ms (steps 0ms)
    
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
      Duration: 15ms (steps 0ms)
    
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
      Duration: 14ms (steps 0ms)
    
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
      Duration: 14ms (steps 0ms)
    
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
      Duration: 15ms (steps 0ms)
    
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
      Duration: 14ms (steps 0ms)
    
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
      Duration: 15ms (steps 0ms)
    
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
      Duration: 14ms (steps 0ms)
    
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
      Duration: 14ms (steps 0ms)
    
  Error output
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
      Duration: 15ms (steps 0ms)
    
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
      Duration: 14ms (steps 0ms)
    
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
      Duration: 15ms (steps 0ms)
    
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
      Duration: 14ms (steps 0ms)
    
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
      Duration: 15ms (steps 0ms)
    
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
      Duration: 15ms (steps 0ms)
    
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
      Duration: 14ms (steps 0ms)
    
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
      Duration: 14ms (steps 0ms)
    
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
      Duration: 14ms (steps 0ms)
    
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
      Duration: 14ms (steps 0ms)
    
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
      Duration: 14ms (steps 0ms)
    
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
      Duration: 15ms (steps 0ms)
    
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
      Duration: 14ms (steps 0ms)
    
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
      Duration: 14ms (steps 0ms)
    
  Error output
C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64) passed [+123/x0/?55] (11s 592ms)

  In process file artifacts produced:
    - C:\Code\CritterCards\TestResults\CritterCards.Specs-windows-net11.0-report.html

Test run summary: Passed!
  total: 178
  failed: 0
  succeeded: 123
  skipped: 55
  duration: 11s 841ms
$ echo $?
0
```

7. **Every spec by outcome.** 178 lines, 123 passed and 55 skipped, none failed; compared with `diff --strip-trailing-cr` against the handoff's 178 lines: identical.

```text
$ dotnet test --solution CritterCards.slnx --output Detailed | grep -E '^(passed|skipped|failed) ' | sed 's/ (.*//' | sort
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

8. **NuGet check.** Exits 0, and matches the handoff's lines exactly (compared with `diff --strip-trailing-cr`): NuGet has gained no version since the freeze, and every floor is met.

```text
$ dotnet run scripts/nuget-check.cs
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
$ echo $?
0
```

9. **CI.** The `build-and-specs` check ran on pull request 44 at `c07b49d`, the last commit pushed before this Summary was written, and passed: [run 49225126618](https://github.com/erikshafer/CritterCards/actions/runs/49225126618), 06:11:54 to 06:13:08 UTC. The run at the pull request's head is for the look-over to name.

### Deviations

1. **`ShopHost.cs`'s summary comment was placed as written, though it is stale.** Appendix K's summary says the specs of today's sales "catch it up rather than run a daemon of their own, since two on one store would race on its progress". `TodaysSalesSpecs` (Appendix R) instead pauses the host's projection coordinator and runs a daemon of its own until it has caught up, as the handoff's Context says, and as its own reasons for not taking `PauseThenCatchUpOnMartenDaemonActivityAsync` explain. The Role says to place a line that looks wrong as written and say so here; the comment changes no behaviour, check 2's hash holds, and pass 2's handoff is to mend it.
2. **The pull request's body shortens check 6's output.** The handoff asks for the body to be this Summary, and for check 6 as its command and full output. That output is about 69 KB on its own, nearly all of it the rendered report of each of the 55 acceptance specs, and a GitHub pull request body holds at most 65,536 characters. This report holds check 6's full output; the body gives its first and last lines, with the acceptance reports between them left out and a pointer to this file. Nothing else in the body differs from this Summary.
3. **Three read-only commands beyond the handoff's were run during the skill review.** `codegen test`, which `marten-aggregate-handler-workflow` names as the whole-application check that every attribute resolves, generated and compiled every chain in memory and reported `Success!`. `wolverine-diagnostics describe-routing CloseRegistration`, which `wolverine-messaging-scheduled-messages` names to confirm a scheduled message routes somewhere, showed its local handler on a `BufferedInMemory` queue. `describe`, which `wolverine-messaging-resiliency-policies` names to list the active policies, exited 1 partway through and was not used; its output, which lists the shell's environment, was written outside the repo and deleted. Each ran with the same placeholder connection string the handoff allows for `codegen-preview`, and none changed a file (`git status --short` empty after them).

### Spent against projected

- **Wall-clock:** about 10 minutes of work, 06:06:24 to about 06:16 UTC, under the projected 12 to 20. Placing, the state page and the hashes took under half a minute; checks 1 to 8 about a minute (two spec runs of about 12 seconds each); the code previews, the three extra commands and six skills about two and a half minutes; the CI run a little over a minute; the rest was this report.
- **Compute:** as projected: Erik's PC, Docker Desktop running PostgreSQL and the reaper for two spec runs, one build with a restore of the moved pins from the local cache, five state-page runs, one NuGet check, six code previews, `codegen test`, `describe-routing` and `describe`; GitHub Actions ran at `c07b49d`, with one more at this report's commit.
- **Erik's attention:** as projected: no question; one look-over verdict and one yes naming pull request 44 are still to come.
- **Context and tokens:** moderate to high, as projected. The handoff's prose was read once and the appendices placed by command; the six skills were the largest part.
- **The record:** twenty paths on one branch, as projected; three commits (`b0232c9` plan, `c07b49d` files and state page, then this report), counted from `git log --oneline BASE..HEAD` once this report's commit is made; one pull request.
- **Scope:** as projected: exactly the handoff's twenty paths.
- **Account usage:** as projected: one thread's run, and about a minute of GitHub Actions time per push.
