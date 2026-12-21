# Findings from the 409 post's claim check

Written 2026-12-20 for the coordinator, from the session that edits Erik's blog post "When a 409 Isn't Good Enough". Erik asked for it to be kept in this repo. It rules nothing and changes no file here. Anything below that needs a decision still goes to Erik as a card.

## Where it comes from

A separate reviewing agent checked every technical claim in the post against CritterCards at `v2.1.0` (`ba8fdde`) and the source of Wolverine `V7.2.0`, Marten `V10.4.0`, JasperFx `v3.30.0` and Npgsql `v11.0.0`. It could not run anything: it had no .NET SDK and no Docker. Its full report is `docs/409-post-claim-check-2026-12-20.md` in `C:\Code\append-only-website`, with file and line for every claim.

Each item below says how sure it is, in one of three ways:

- **Measured here:** this repo already records a run.
- **Read from source:** found in the pinned source or in this repo's code, and not run.
- **Predicted:** a consequence worked out from the source, and not run.

## The ask: three runs the post reports and this repo does not record

The post says its race was run on Wolverine 7.2.0 and Marten 10.4.0. The only record of the optimistic 409's body is dated 2026-12-16 and sits outside this repo, in `C:\Code\36-whole-slice`. The pins moved on 2026-12-17. Erik does not remember whether he saw the same body after the move. In this repo the body appears once, for the sealed listing, in `docs/handoffs/box-4-pass-2.md`, on earlier pins.

All three runs fit one scratch clone at `v2.1.0`, with the base command `dotnet test --solution CritterCards.slnx --treenode-filter "/*/*/SellSingleSpecs/*"`.

1. **The optimistic 409.** Take `LoadStyle = ConcurrencyStyle.Exclusive,` off `Handle` in `src/CritterCards/Singles/SellSingle.cs` and run the base command. Predicted: the race spec fails at `ThenResponseIs(400)` with a 409, and the other five specs stay green. Record the raw body, every member. Predicted members: `type` `https://tools.ietf.org/html/rfc9110#section-15.5.10`, `title` `Conflict`, `status` 409, and `detail` `Unexpected starting version number for event stream '819cdf12-0d52-59ac-87d9-5cc7b74a5700', expected 1 but was 2`. The post prints exactly these four and calls them untouched apart from formatting, so an extra member such as `traceId` matters.
2. **The retry.** In the same build, put `[RetryNow(typeof(ConcurrencyException), 50, 100, 250)]` on `Handle`, with the usings it needs. Predicted: the race spec passes with a 400 and "None are left on that listing." The post reports this as a run.
3. **The generated code.** Run `wolverine-diagnostics codegen-preview` for `POST /sales/single` on the unchanged clone. The post prints three lines from it: the `FetchForExclusiveWriting<Listing>` call, the call to `Validate` and the call to `Handle`. The first is predicted exactly by Wolverine's template. The variable names `problemDetails1`, `singleSold` and `_timeProvider` in the other two are unchecked.

The record that would close this is the body and the three lines as they came back, with the pins beside them, kept where this project keeps its measurements.

## Findings that bear on the shop

1. **A cold route may use up the retry budget before the first retry.** Predicted. `Program.cs` calls `MapWolverineEndpoints()` with no options, so routes warm up lazily, which is Wolverine's default (`WolverineHttpOptions.cs:433`). A lazy route generates and compiles its code on its first request, and the retry wrapper sits outside that work (`HttpChain.EndpointBuilder.cs:146-181`), so the first attempt's time includes it. A retry is made only if the time so far plus the next wait fits the two-second retry budget (`HttpErrorPolicies.cs:185-194`). So the first request to an endpoint after the host starts could fail, find the budget spent, and answer 409 where a later request would be tried again. This is one concrete way to meet the case the cut list parks on 2026-12-15, a save "that takes more than two seconds". Timing the first request to a cold endpoint would settle it. Wolverine has `opts.WarmUpRoutes = RouteWarmup.Eager`, and the settings parked with the Release build bear on it too.
2. **The shop's two retry policies have no jitter.** Read from source: `Program.cs:47-49`. Wolverine's own docs sample for retrying a concurrency failure ends in `.WithFullJitter()`, so that requests which failed together do not try again together. For the shop's collision policy, where two commands start one customer's store credit, this is a small point. It grows with the number of requests that fail at once.
3. **What a retry can and cannot do for a lost version check.** Read from source. `[RetryNow(..., 50, 100, 250)]` means three more tries, four in all, after waits of 50, 100 and 250 milliseconds. Each retry runs the whole request again with a new session. A request gets the 409 only if a different request commits ahead of it on each of its four tries. So with four or fewer requests for one stream at once, it cannot run out of tries inside the budget, and with ten at once between zero and six can. Erik's one run of ten sales at once, with 100 on hand, gave ten served with the lock and five with the retry, which fits that range. It was not repeated. This bears on the cut list's row of 2026-12-12, two clerks stocking the same listing at once: an exclusive fetch or a retry would each let the loser decide again.
4. **A save without a lock also waits on the stream's row.** Read from source: in Marten 10.4.0 every append first locks the stream's row `for no key update` inside `mt_quick_append_events`, then checks the version (`QuickAppendEventFunction.cs:212-237`). This is why `AnotherClerk` sees a waiting session in the optimistic race too. Predicted from it, with low confidence: a stock or trade-in save held behind a row for longer than the command timeout would fail as a `MartenCommandException`, which is not a `ConcurrencyException`, and so answer 500 and not 409. The cut list's row of 2026-12-11 covers a lock timeout at an exclusive fetch only. One run with a row held for 40 seconds would settle it.
5. **The 30 seconds of a lock timeout depend on how the store is connected.** Read from source. `EventStore.cs:28` calls `options.Connection(connectionString)`, which copies Npgsql's command timeout of 30 seconds (`StoreOptions.cs:994-1005`). A store given an `NpgsqlDataSource` falls back to Marten's own default of 5 seconds (`StoreOptions.cs:52`). Nothing sets PostgreSQL's `lock_timeout`, so the wait ends when the client cancels, and each waiting request holds a pooled connection and an open transaction until then. It matters only if the host's connection setup changes.

## Already on this project's books

The review met these and adds nothing to them:

- Two clerks stocking the same listing at once get a 409: the cut list, 2026-12-12.
- A lock timeout over HTTP is a 409 after about 30 seconds: the cut list, 2026-12-11, and the glossary's Lock timeout.
- A trade-in that races a sale answers 409, and a deadlock was measured between a credit trade-in and a sale for credit: `docs/rulings.md`.

## What stays with the post

The post's own wording was settled in the site repo and needs nothing from here beyond the three runs above. If the stocking race is ever closed, the post's line "The shop isn't finished" goes out of date.
