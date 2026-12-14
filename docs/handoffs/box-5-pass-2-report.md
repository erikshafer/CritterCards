# Box 5 · pass 2 — report

## Plan

1. Commit this file with only `## Plan` and `## Projected spend`, on the handoff's branch, `box-5/pass-2-the-night-itself`, cut at `fe767cf13fb52a7233cceef7cdd0777d1f28a691` (BASE), the commit on `main` that adds the handoff.
2. Check Docker with the handoff's `docker info` command. If it errors, ask Erik in the thread to start Docker Desktop, and go on once it runs.
3. Place the fourteen files, one per appendix (A to N), each with the handoff's `awk` command run at the repo root at the Git Bash prompt, typed once inside a shell function as the handoff allows. Every appendix replaces a file already there. No script file, and no `dotnet new`, `dotnet add` or `dotnet sln`.
4. Run the four state-page commands once each, as the handoff gives them.
5. Run `sha256sum -c` against the handoff's fifteen hashes. A mismatch is a stop.
6. Commit the fourteen files and the state page, staging by path.
7. Run checks 1 to 8 at the repo root as the handoff gives them, with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set for every `dotnet` command, BASE as the hash itself, and each exit code shown as `$ echo $?`, captured straight after its command.
8. Run the four JasperFx AI skills the Constraints name, over the files they name, as a review of the placed code, reading Wolverine's generated code with `codegen-preview` as the handoff allows. Log each run; change no file.
9. Push the branch and open a pull request to `main` with a placeholder body, so the CI workflow runs on it (check 9).
10. Finish this report with the CI run at the last pushed commit named, and set the pull request's body to the Summary. Do not merge.

## Projected spend

- **Wall-clock:** about 8 to 12 minutes of work. Box 5, pass 1 placed eighteen files and ran five state-page commands in about 10 minutes, with six skill reviews; this pass places fourteen and runs four, with four skill reviews, but its suite is larger (185 specs against 178, 170 of them passing against 123), so each spec run takes a little longer.
- **Compute:** Erik's PC, in a Remote Control session; Docker Desktop running PostgreSQL and the Testcontainers reaper for each spec run; one build after a restore of the moved CritterWatch pins, two spec runs for checks 6 and 7, four runs of the state-page rewrite, one of the NuGet check and the code previews; one GitHub Actions run on `ubuntu-latest` per push.
- **Erik's attention:** one look-over verdict and one yes naming the pull request. No question is expected unless Docker Desktop is not running.
- **Context and tokens:** moderate to high. The handoff (about 2,150 lines) is read once in its prose; the appendices are placed by command, not retyped. Four skills are loaded for the review.
- **The record:** sixteen paths on one branch (the fourteen in the handoff's table, `docs/state.md` and this report); three commits (this plan, the files with the state page, then the finished report); one pull request.
- **Scope:** exactly the handoff's sixteen paths.
- **Account usage:** one thread's run on the Claude plan, and a few minutes of GitHub Actions time.

## Task

- **Report opening.** Committed this file with only `## Plan` and `## Projected spend` (commit `6686525`), on the handoff's branch, `box-5/pass-2-the-night-itself`, cut at BASE, `fe767cf13fb52a7233cceef7cdd0777d1f28a691`, the commit on `main` that adds the handoff. `main` was pulled first, and it fast-forwarded to BASE before the branch was cut at 17:04:19 UTC.
- **Docker.** At 17:04:33 UTC `docker info --format '{{.ServerVersion}}'` printed `29.10.1` and exited 0. Docker Desktop was already running; nothing was asked of Erik.
- **Files placed.** At 17:04:39 UTC placed the fourteen files with the handoff's `awk` command, run at the repo root at the Git Bash prompt, one per appendix, A to N, in the table's order, typed once inside a shell function `place X FILE` as the handoff allows. Each replaced a file already there. No script file was written, and no `dotnet new`, `dotnet add` or `dotnet sln` command was run.
- **State page.** Ran the four state-page commands once each, as the handoff gives them, in its order, 17:04:43 to 17:04:48 UTC. Each exited 0.
- **Hashes.** Ran `sha256sum -c` against the handoff's fifteen hash lines, from a list kept outside the repo, straight after: all fifteen `OK`.
- **What changed,** read from `git show --stat` of the commit: fifteen files, 1003 insertions and 280 deletions. The fourteen files and the state page were staged by path and committed together (commit `9ba884e`).
- **Checks 1 to 8** were run after that commit, 17:05:09 to 17:05:48 UTC, at the repo root, with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` exported and BASE given as the hash itself. Each command's output went to a file outside the repo, with its exit code captured straight after it, and both are shown below (deviation 1). All eight came out as the handoff gives them: checks 1, 2, 4, 7 and 8 were compared with `diff --strip-trailing-cr` against the handoff's lines and are identical. `git status --short` was empty after the runs.
- **Skills.** At 17:06:09 to 17:06:16 UTC I read the code Wolverine generates for `PairRound`, `ReportMatch` and `DropPlayer` as messages and for `POST /tournaments/rounds`, `POST /tournaments/matches`, `POST /tournaments/drops` and `GET /tournaments/{id}/standings` with `codegen-preview` and a placeholder connection string, writing the previews outside the repo, as the handoff allows. The four skills the Constraints name were then run over the files they name, 17:06:25 to about 17:07:20 UTC, as a review; during the first I ran `codegen test` at 17:06:41, which the handoff also allows. They changed no file. The log is under Constraints, and what they found is under Context.
- **Pull request.** The branch was pushed at 17:07:26 UTC and [pull request 47](https://github.com/erikshafer/CritterCards/pull/47) opened to `main` at 17:07:36 UTC with a placeholder body, as the handoff allows, so the CI workflow ran on it (check 9). Erik is assigned, and his review was requested. This report was then finished and committed, and the pull request's body set to its Summary. Nothing was merged.

## Role

- Every word placed came from the appendices, by command, and the state page from the handoff's four commands. Nothing was reworded, reordered or added. `global.json`, both `.csproj` files, `CritterCards.slnx`, the CI workflow, `Entry.cs`, `FinishTournament.cs`, the handlers of pass 1, `UpcomingTournament.cs`, `EventStore.cs`, everything under `src/CritterCards/Credit/`, `Sealed/`, `Singles/` and `TradeIns/`, `ShopSpec.cs`, `SpecStore.cs`, `AnotherClerk.cs`, every other spec class and every doc the handoff names as untouched were not touched (check 1).
- No placed line looked wrong against the rulings and the handoff's Context. `ShopHost.cs`'s summary comment, which pass 1's report named as stale, now says the specs of today's sales pause the host's daemon and run their own, which is what `TodaysSalesSpecs` does.

## Context

- The context held for the build and the specs. The SDK here was 11.0.101, as `global.json` pins, and Docker 29.10.1, as at the freeze. The build restored the moved CritterWatch pins without a change to any project, since no project references them. `dotnet test` reported 185 specs: 170 passing, 15 skipped as acceptance specs not yet passing, none failed. The NuGet check matched the freeze line for line, so no version has moved since.
- **The generated code is what the handoff says.** Over HTTP each of the three POST chains refuses a `Guid.Empty` id with a 400 (GH-5947), fetches the tournament with `FetchForExclusiveWriting`, answers a tournament never scheduled with a 400 and "That tournament was never scheduled.", runs `Validate`, then `Handle`, appends with `AppendOne` (pair a round, drop a player) or `AppendMany` (report a match), saves once, and sets 204 for the empty response. `GET /tournaments/{id}/standings` parses `id` and answers 404 if it is not a GUID, reads the tournament with `FetchLatest`, answers 404 if it is null, and writes the standings as JSON. `codegen test` reported `Success!`: every chain generates and compiles. Two things beyond it:
  - **On the bus a refusal is logged, not thrown.** The message handlers stop on a never-scheduled tournament with `EntityIsNotNullGuard`, which logs and returns, and on a refusal with `ProblemDetailsContinuationPolicy.WriteProblems`, which logs and returns. A caller of `InvokeAsync` sees no exception. The bus specs claim refusals with `ThenCommandRefused` and `ThenNoEvents`, as pass 1's did.
  - **The standings' chain opens a write session for a read.** It builds an outboxed `IDocumentSession`, calls `SaveChangesAsync` with nothing pending, flushes outgoing messages, and carries the same concurrency catches as the POST chains. That is what Wolverine generates for `[ReadAggregate]` on these pins; it costs a little and changes nothing, and no spec measures it.
- **What the skills found.** None is a defect against the rulings, and none changed a file.
  - `marten-aggregate-handler-workflow`: the three handlers take `[WriteAggregate]` on the aggregate parameter, the skill's preferred form, and each command names the tournament by `TournamentId`, the skill's `{Aggregate}Id` convention. Pair a round and drop a player return one event, report a match an `IEnumerable<object>` with one `yield`, which are the skill's return shapes; the iterator is what lets report a match return one of two event types without Wolverine reading an `object` return as a cascading message. `Validate` takes the loaded tournament and returns `ProblemDetails`, the skill's form. No command carries a version, so no `VersionSource` applies, and each handler is a pure function of the command and the tournament (with the draw and the clock), testable without a store. `Tournament` folds with one `Evolve(IEvent)` and has no `Create` or `Apply` (check 3), and no snapshot is registered, so it is aggregated live.
  - `wolverine-http-marten-integration`: `[ReadAggregate]` on `GET /tournaments/{id}/standings` takes the route's `id`, the skill's second identity rule, uses `FetchLatest` and answers 404 by default, as the preview shows; it returns a `Standings` DTO, not the aggregate, the skill's guardrail. The POST endpoints carry `[EmptyResponse]`, so no event is written as the body, the anti-pattern the skill names. The guards of report a match and drop a player name the stage they require, `RegistrationClosed`, as the skill asks; pair a round's names `Open` first for its own reason and then refuses `not RegistrationClosed`, which is the same rule. The endpoints take the tournament's id from the body, not the route, as pass 1's `POST /tournaments/registrations` does; the skill's `[AsParameters]` route form is an option, not a rule. `UseIdentityMapForAggregates` has nothing to save here, since no endpoint returns `UpdatedAggregate`.
  - `critterstack-troubleshooting-concurrency`: the three handlers fetch for exclusive writing and carry no expected version, so a second clerk waits on the stream's row lock and then decides on what the first saved: the outcome of a race is a decision, not a `ConcurrencyException`, and the three race specs claim it (the round leaves the drop out, both tables are recorded, the drop is refused as round 2 is under way). `AnotherClerk` saves only once `pg_locks` shows a session waiting, so each act does start while the lock is held. The retry policy and the generated HTTP catch both name `JasperFx.Events.StreamLockedException`; the skill says Marten's own type derives from `MartenException` until Marten 10, and the pins are on Marten 10.1.0, where the generated chain catches the JasperFx type. Which type Marten 10.1.0 throws on a lock timeout is not measured here, since no spec times a lock out, as ruled. One thing to know: the policy's cooldowns (500 ms, 2.5 s, 10 s) are longer than the skill's rule of thumb of a few hundred milliseconds for `RetryWithCooldown`, which holds the listener while it waits; the skill would move the longer waits to `ScheduleRetry`. The policy was ruled in box 5, pass 1, and over HTTP a lock that times out is answered by `ConcurrencyExceptionMiddleware` with no retry, as the cut list parks.
  - `critterstack-sdd-bobcat-authoring`: the TUnit binding, `[BobcatFeature]` with `[BobcatScenario]` and `[BobcatSlice(SliceType = …)]`, is the skill's form; the own steps (`ThenTheRoundHasResultsFor`, `ThenTheStandingsRank`) are `internal` with `[Then]`, which BOBCAT039 allows, and the build has no warning, so no BOBCAT043. `WhenReading` returns null on a 4xx, which is why the standings' specs read `standings?.`, and the 404 spec claims `ThenNotFound`. `ThenMatches` on the players compares as a set, as the skill says, so `ThenTheStandingsRank` claims the order with `SpecAssert.Check`. `ShopHost`'s draw is swapped with `RemoveAll` and `AddSingleton`, as its clock is, so round 1's specs name exact tables. Two things to know: `Leaves_a_dropped_player_out_of_later_rounds` acts with `PairRound` and `Keeps_a_dropped_player_in_the_standings` with `WhenReading`, so on Bobcat's generated Event Model their act is another slice's command or a query, while `[BobcatSlice]` binds them to drop a player, which the canvas sync may want to know; and the skill describes Bobcat 1.0.0 and WolverineFx.Bobcat 6.56.0, older than the pins (1.3.8 and 7.1.1), so `ShopSpec`'s `FailOnAWrongStep` is still the ruled workaround. `BOBCAT_LIFECYCLE=strict` would fail the 15 acceptance specs, and the CI workflow does not set it.
- As expected and not deviations: the environment's own working branch was `claude/project-thread-wv2b0q`, and the pass used the handoff's branch; the pull request body carries the platform's attribution header; the specs' host logs "The async daemon is disabled" at startup.

## Constraints

- **Touch nothing not named.** The branch changes exactly the sixteen paths of check 1. No package reference beyond Appendix A, no CI workflow, no skill file and no `.claude/` folder. The four state-page commands ran once each, and the state page changed in no other way (check 4).
- **Skills.** The four named skills were run only after the files were placed and checks 1 to 8 came out as given, each over the files the Constraints name, as a review. They changed no file. What they found is under Context. The skills stay on Erik's PC: none was copied, uploaded or committed.
- **Handoff, merge and attribution.** The handoff was not edited. Nothing was merged. The commit messages carry no AI attribution; the pull request body carries only the platform's header, which the look-over keeps out of the squash commit.
- **Deviations.** One, numbered under Summary.
- **Stop clause.** No stop arose: the SDK and Docker were there, every hash matched, check 3 printed nothing and exited 1, and the build and specs came out as checks 5 to 7 say.
- **Docker.** It was running at the start; nothing was asked of Erik.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 2026-12-14 17:06:25 (about) | `marten-aggregate-handler-workflow` | `PairRound.cs`, `ReportMatch.cs`, `DropPlayer.cs`, `Tournament.cs`, and the generated code | Nothing | `[WriteAggregate]`, the `TournamentId` convention, one event or an `IEnumerable<object>` returned and appended with `AppendOne` or `AppendMany`; no version, so no `VersionSource`; `Evolve` only. On the bus a refusal is logged and returned. `codegen test`: `Success!`. |
| 2026-12-14 17:06:50 (about) | `wolverine-http-marten-integration` | `Standings.cs` and the three POST endpoints | Nothing | `[ReadAggregate]` by `id`, `FetchLatest`, 404 for a non-GUID or a missing tournament, a DTO returned; `[EmptyResponse]` keeps events out of the body; the guards name the stage they require. The read chain opens a write session and saves nothing. |
| 2026-12-14 17:07:00 (about) | `critterstack-troubleshooting-concurrency` | The three handlers' exclusive fetches, `Program.cs`'s retry policy, the three race specs and `AnotherClerk.cs` | Nothing | Exclusive fetch with no version: the second clerk waits and decides afresh, so the race specs claim decisions, not exceptions. Policy and HTTP catch name the JasperFx `StreamLockedException` on Marten 10.1.0. Cooldowns longer than the skill's rule of thumb, as ruled. |
| 2026-12-14 17:07:10 (about) | `critterstack-sdd-bobcat-authoring` | The four spec classes, `ShopHost.cs`, `FridayNight.cs` | Nothing | TUnit binding, `internal` own steps, no BOBCAT043; `WhenReading` null on a 4xx and `ThenNotFound`; set comparison behind the order step. Two drop specs act with another slice's command or a query. `BOBCAT_LIFECYCLE=strict` would fail the 15 pending specs. |

## Summary

### Verified

1. **Changed paths.** Exactly the 16 paths the handoff lists, compared with `diff --strip-trailing-cr` against its list: identical.

```text
$ git diff --name-only fe767cf13fb52a7233cceef7cdd0777d1f28a691...HEAD
Directory.Packages.props
docs/handoffs/box-5-pass-2-report.md
docs/state.md
src/CritterCards/Program.cs
src/CritterCards/Tournaments/DropPlayer.cs
src/CritterCards/Tournaments/PairRound.cs
src/CritterCards/Tournaments/ReportMatch.cs
src/CritterCards/Tournaments/Standings.cs
src/CritterCards/Tournaments/Swiss.cs
src/CritterCards/Tournaments/Tournament.cs
tests/CritterCards.Specs/DropPlayerSpecs.cs
tests/CritterCards.Specs/FridayNight.cs
tests/CritterCards.Specs/PairRoundSpecs.cs
tests/CritterCards.Specs/ReportMatchSpecs.cs
tests/CritterCards.Specs/ShopHost.cs
tests/CritterCards.Specs/StandingsSpecs.cs
```

2. **Hashes.** All fifteen match the handoff; the output compared with `diff --strip-trailing-cr` against its fifteen lines is identical.

```text
$ sha256sum -t Directory.Packages.props src/CritterCards/Program.cs src/CritterCards/Tournaments/Tournament.cs src/CritterCards/Tournaments/Swiss.cs src/CritterCards/Tournaments/PairRound.cs src/CritterCards/Tournaments/ReportMatch.cs src/CritterCards/Tournaments/DropPlayer.cs src/CritterCards/Tournaments/Standings.cs tests/CritterCards.Specs/ShopHost.cs tests/CritterCards.Specs/FridayNight.cs tests/CritterCards.Specs/PairRoundSpecs.cs tests/CritterCards.Specs/ReportMatchSpecs.cs tests/CritterCards.Specs/DropPlayerSpecs.cs tests/CritterCards.Specs/StandingsSpecs.cs docs/state.md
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

3. **No forbidden form.** The command printed nothing and exited 1.

```text
$ git grep -nE 'Assert\.That|SpecStore\.(Given|EventsOf|EventCount)|NotImplementedException|MartenOps|MediatorOnly|\b(Create|Apply)\(' -- tests/CritterCards.Specs/PairRoundSpecs.cs tests/CritterCards.Specs/ReportMatchSpecs.cs tests/CritterCards.Specs/DropPlayerSpecs.cs tests/CritterCards.Specs/StandingsSpecs.cs tests/CritterCards.Specs/ShopHost.cs src/CritterCards/Tournaments/Tournament.cs src/CritterCards/Tournaments/Swiss.cs src/CritterCards/Tournaments/PairRound.cs src/CritterCards/Tournaments/ReportMatch.cs src/CritterCards/Tournaments/DropPlayer.cs src/CritterCards/Tournaments/Standings.cs
$ echo $?
1
```

4. **State page.** The eight lines the handoff gives, in its order; compared with `diff --strip-trailing-cr`: identical.

```text
$ git diff -U0 fe767cf13fb52a7233cceef7cdd0777d1f28a691...HEAD -- docs/state.md | grep '^[-+]|'
-| Pair a round | `PairRoundSpecs` | Handed off |
-| Report a match | `ReportMatchSpecs` | Handed off |
-| Drop a player | `DropPlayerSpecs` | Handed off |
-| See the pairings and standings | `StandingsSpecs` | Handed off |
+| Pair a round | `PairRoundSpecs` | Green |
+| Report a match | `ReportMatchSpecs` | Green |
+| Drop a player | `DropPlayerSpecs` | Green |
+| See the pairings and standings | `StandingsSpecs` | Green |
```

5. **Build.** Exit 0, `0 Warning(s)` and `0 Error(s)`.

```text
$ dotnet build CritterCards.slnx
  Determining projects to restore...
  All projects are up-to-date for restore.
  CritterCards -> C:\Code\CritterCards\src\CritterCards\bin\Debug\net11.0\CritterCards.dll
  CritterCards.Specs -> C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:05.25
$ echo $?
0
```

6. **Specs.** Exit 0; `total: 185`, `failed: 0`, `succeeded: 170`, `skipped: 15`. The output is mostly the rendered report of each of the 15 acceptance specs.

```text
$ dotnet test --solution CritterCards.slnx
Running tests from C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64)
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
      Duration: 8ms (steps 0ms)
    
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
      Duration: 8ms (steps 0ms)
    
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
      Duration: 8ms (steps 0ms)
    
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
      Duration: 8ms (steps 0ms)
    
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
      Duration: 8ms (steps 0ms)
    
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
      Duration: 8ms (steps 0ms)
    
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
      Duration: 8ms (steps 0ms)
    
  Error output
skipped Awards_no_credit_for_a_free_tournament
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
    [testcontainers.org 00:00:00.30] Docker container 45254648c94f created
    [testcontainers.org 00:00:00.32] Start Docker container 45254648c94f
    [testcontainers.org 00:00:00.57] Wait for Docker container 45254648c94f to complete readiness checks
    [testcontainers.org 00:00:01.60] Docker container 45254648c94f ready
    [testcontainers.org 00:00:01.74] Docker container bb5889205b81 created
    [testcontainers.org 00:00:01.74] Start Docker container bb5889205b81
    [testcontainers.org 00:00:01.93] Wait for Docker container bb5889205b81 to complete readiness checks
    [testcontainers.org 00:00:01.94] Execute "pg_isready --host localhost --dbname postgres --username postgres" at Docker container bb5889205b81
    [testcontainers.org 00:00:03.04] Execute "pg_isready --host localhost --dbname postgres --username postgres" at Docker container bb5889205b81
    [testcontainers.org 00:00:03.09] Docker container bb5889205b81 ready
    Warning: The async daemon is disabled.
    Projections CritterCards.Singles.SalesByDayProjection will not be executed without the async daemon enabled
    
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
      Duration: 8ms (steps 0ms)
    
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
      Duration: 8ms (steps 0ms)
    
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
      Duration: 8ms (steps 0ms)
    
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
      Duration: 8ms (steps 0ms)
    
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
      Duration: 8ms (steps 0ms)
    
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
      Duration: 8ms (steps 0ms)
    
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
      Duration: 10ms (steps 0ms)
    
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
      Duration: 9ms (steps 0ms)
    
  Error output
C:\Code\CritterCards\tests\CritterCards.Specs\bin\Debug\net11.0\CritterCards.Specs.dll (net11.0|x64) passed [+170/x0/?15] (18s 116ms)

  In process file artifacts produced:
    - C:\Code\CritterCards\TestResults\CritterCards.Specs-windows-net11.0-report.html

Test run summary: Passed!
  total: 185
  failed: 0
  succeeded: 170
  skipped: 15
  duration: 18s 316ms
$ echo $?
0
```

7. **Every spec by name.** The 185 lines the handoff gives, 170 passed and 15 skipped, none failed; compared with `diff --strip-trailing-cr`: identical.

```text
$ dotnet test --solution CritterCards.slnx --output Detailed | grep -E '^(passed|skipped|failed) ' | sed 's/ (.*//' | sort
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

8. **NuGet.** Exit 0, and the lines the handoff gives; compared with `diff --strip-trailing-cr`: identical. No version has moved since the freeze.

```text
$ dotnet run scripts/nuget-check.cs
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
$ echo $?
0
```

9. **CI.** The CI workflow ran on the pull request at `9ba884e`, the last commit pushed before this Summary was written: [run 49343660567](https://github.com/erikshafer/CritterCards/actions/runs/49343660567), check `build-and-specs`, success, 17:07:39 to 17:09:12 UTC. The run at the pull request's head, this report's commit, is the look-over's to name.

### Deviations

1. **How each check's output was captured.** The handoff left open how a command's output and exit code reach the report. Each check's command ran at the repo root with its output written to a file outside the repo and `echo $? > file` run straight after it, before anything else printed; the outputs and exit codes above are those files, shown as the command, its output and `$ echo $?`. Check 7's pipeline ran in two steps over the same output: `dotnet test --solution CritterCards.slnx --output Detailed` to a file (exit 0), then `grep -E '^(passed|skipped|failed) ' | sed 's/ (.*//' | sort` over that file. The lines it printed are the 185 the handoff gives. Box 5, pass 1 captured its checks the same way.

### Spent against projected

- **Wall-clock:** about 7 minutes of work to the pull request, 17:04:19 to 17:07:36 UTC, and about 6 more for CI and this report, under the projected 8 to 12 in all. Placing, the state page and the hashes took under half a minute; checks 1 to 8 under a minute (two spec runs of about 18 seconds each); the code previews, `codegen test` and four skills about a minute; the CI run about a minute and a half; the rest was this report.
- **Compute:** as projected: Erik's PC, Docker Desktop running PostgreSQL and the reaper for two spec runs, one build with the moved pins restored, four state-page runs, one NuGet check, seven code previews and `codegen test`; GitHub Actions ran at `9ba884e`, with one more at this report's commit.
- **Erik's attention:** as projected: no question; one look-over verdict and one yes naming pull request 47 are still to come.
- **Context and tokens:** moderate to high, as projected. The handoff's prose was read once and the appendices placed by command; the four skills were the largest part.
- **The record:** sixteen paths on one branch, as projected; three commits (`6686525` plan, `9ba884e` files and state page, then this report), counted from `git log --oneline BASE..HEAD` once this report's commit is made; one pull request.
- **Scope:** as projected: exactly the handoff's sixteen paths.
- **Account usage:** as projected: one thread's run, and about a minute and a half of GitHub Actions time per push.
