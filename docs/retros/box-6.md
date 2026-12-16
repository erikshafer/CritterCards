# Box 6, the release box

- **Covers:** box 6, the last of v2's three boxes, and its close, which closes v2: the public-release files, the Event Model in `docs/`, the README put in order for visitors, and box 6, pass 1, which closed the four gaps box 5 left.
- **Held:** 2026-12-15, in the cloud thread "Close box 6 and release v2.0.0".
- **Pull requests:** 53 (the public-release files), 54 (the Event Model), 55 (the README), 56 (the pass 1 handoff) and 57 (pass 1). The pull request that adds this file records the close.
- **Written:** 2026-12-15, from the thread, the same day. It holds Claude's takes only.
- **Rulings:** "Box 6 pass 1, 2026-12-15" for the `Marten.AspNetCore` pin, and "Box 6's close, 2026-12-15".
- **Posts:** none yet.

It was held in the light form: Claude's takes, with no cards and no questions. The thread brought the canvas in line with the five specs pass 1 added, as its ruling asks: finish a tournament's specs now name the last-ranked player's prize and a third race spec, a first store credit started as it finishes; report a match's refusals name a negative game count for either player, and the 2–2 slip that was already specified; and trade in for store credit's specs name the first prize started as it is made. Chapter 4's description says box 6, pass 1 closed four gaps. A new snapshot of the canvas redrew the model in `docs/event-model/`; only the chapter pages changed, since the drawings show no specs.

## What went well

- Box 6 met all three good states in one day and two sessions, of the three it was given. The release files, the Event Model and the README went out from the cloud as pull requests of docs alone, and the one code pass ran on Erik's PC, as the ruling on where threads run says.
- Pass 1 was the shortest pass yet: 2 minutes 4 seconds of work to its pull request, and about 4 minutes in all, against 4 to 6 and 8 to 10 projected. Each look-over then ran the suite 10 or more times at each head, 200 of 200 every time, and broke the code by hand once for each gap: every break was caught by the spec the handoff named.
- Measuring before the freeze caught a wrong premise. Box 5's close named the fourth gap's exception as `ConcurrencyException`; the handoff writer measured `ExistingStreamIdCollisionException`, and a policy on `ConcurrencyException` left both commands failing. The ruling records what was measured, not what was assumed.
- Releases were tagged once the cloud found it could not do it: the session was refused tags and releases, so Erik got prefilled links, and both releases match their drafts.

## What it taught

- A snapshot of the canvas shows drift a picture hides. Trade in for store credit's specs on the canvas never got box 4, pass 4's race spec, losing the race for the customer's credit with a 409, though that pass's retrospective checked the canvas. This close added it. A check that every spec class's names appear in the chapter pages would catch it; no such check exists, and none is proposed here.
- A pin moved at a word in the thread, after the report, lands with no ruling until someone writes one. PR 57's look-over found the gap; this close fills it. Erik's ask covered the JasperFX packages "we use", and one such package, `JasperFx.SourceGenerator`, still comes in unpinned at 3.24.2 through WolverineFx, behind 3.28.0 on NuGet as this was written. It runs at build time only, and the build thread found the same generated code on 3.27.0, the newest then.
- The fast pass is the fruit of a heavy handoff: about 1,860 lines, every word of code given, ten files placed by command. The handoff took most of the time; the pass took minutes.

## What slipped

- The review request on each pull request opened from Erik's PC still cannot succeed, since GitHub does not let an author be asked to review; the cloud's requests get a 422 for the same reason when Erik's account opens them.
- Three settings writes (topics, the wiki, private vulnerability reporting), the release tags and deleting a helper branch were refused from the cloud, so each became a click for Erik.

## Watch next

- What comes after v2 is not ruled. No box is open.
- A finish over HTTP that loses the race to start a player's first store credit answers 409, parked on the cut list; the bus retries it, HTTP does not.
- The retry policy matches one collision at a time. Two failures in one save could arrive as an `AggregateException`, which it would not match; pass 1 measured one such case in a scratch clone and the finish succeeded, but no spec claims it.
- Carried: `FailOnAWrongStep` and the inline-view reads stay until Bobcat ships its two fixes, still not in Bobcat.TUnit 1.4.0 or WolverineFx.Bobcat 7.1.1; which exception a lock timeout throws on Marten 10.3.0, unmeasured.

## Skills used

None in this retrospective. Pass 1's handoff ran three reviews and the pass three more over the placed code, none of which changed a file: `critterstack-troubleshooting-concurrency`, `wolverine-messaging-resiliency-policies` and `critterstack-sdd-bobcat-authoring`. Their logs are in the handoff and the report.

## Put to Erik

Nothing on this retrospective. He said yes to the close: "Start the close, yes."
