# The Wolverine move

- **Covers:** box 4, passes 1 to 3: chapters 1 and 2 moved onto Wolverine with HTTP endpoints, and the views answering GET endpoints.
- **Held:** 2026-12-12, in the cloud thread "Look back on the Wolverine move".
- **Pull requests:** 31 to 37; pull request 38 wrote its rulings.
- **Written:** 2026-12-13, after the fact, from the thread. Erik's words are quoted; the rest summarizes Claude's posts.
- **Rulings:** the entries in `docs/rulings.md` marked "Wolverine move retrospective, 2026-12-12".
- **Posts:** none yet.

Erik asked: "Let's start with the Wolverine retro." The thread brought the canvas in line with chapters 1 to 3 as built before it posted.

## What had to change, and why

- **The handlers shrank.** A sale had done its own `FetchForWriting`, thrown `Refused` and saved. It became `[WriteAggregate]` on a parameter, a `Validate` that returns `ProblemDetails`, and a one-line `Handle` that returns the event. One `Validate` answers a 400 over HTTP and stops quietly on the bus, so `Refused` was deleted.
- **The lost race.** The cut list said 500, but on WolverineFx 7.0.1 it was already a 409, since Wolverine.HTTP maps concurrency failures with no configuration. An exclusive fetch turns it into the 400 with its reason. Pass 1 missed one sale, the sealed counter sale, and a skill review caught it.
- **Folding.** `Create` and `Apply` became one instance `Evolve`. The static form in the docs does not build on Marten 10.0.1's generator.
- **The specs cost the most to invent:** `WhenInvoked`, because `WhenReceived` sends and a mediator-only host refuses that; an `[After(Test)]` hook, because Bobcat.TUnit 1.3.7 reports failed specs as passed; `AnotherClerk`, to stage a race; order steps of the project's own, because `ThenMatches` compares lists as sets; and reads over GET, because `ThenReadModel` waits on every async shard.
- **The views.** `StreamMany` sends Marten's stored JSON, which was PascalCase; moving to camelCase was free only because nothing had been deployed. `StreamOne` answers 404, but a quiet day has to show none sold.
- **Pace.** Each build took 6 to 7 minutes against 10 to 35 projected. The real work had moved into the handoffs.

## Put to Erik

Seven cards: one ledger row for the evening's three passes, one retrospective per pass in place of one per slice, chapter 3 on the decider idioms as box 4's good state 6, three small gaps parked with triggers, how Bobcat's two surprises go upstream, three template lines, and a docs-only PR for the rulings now. Erik picked Claude's lean on six. On the Bobcat card he chose minimal repros on his PC first, not issue texts drafted in the cloud. He had also asked that today's sales left behind when its projection fails be parked.
