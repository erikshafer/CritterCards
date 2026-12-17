# Cut list

| Item | Parked on | Trigger |
|---|---|---|
| The Burrow, as the shop's name | 2026-12-08 | A version of CritterCards lifted for a particular audience, such as a conference or a user group |
| Graded and numbered singles, each one of a kind and kept as a record of its own rather than in a listing's count | 2026-12-08 | A scenario first needs a graded or numbered card |
| A counter sale of several items paid together | 2026-12-08 | The chapter after chapter 1 is chosen, or a scenario first needs two items in one sale |
| Changing a listing's price | 2026-12-08 | A scenario first needs a listing repriced |
| Preorders: a customer reserving a product before its release date | 2026-12-08 | A sealed-product slice first needs a release date |
| Opening a booster box to sell its packs one at a time | 2026-12-09 | A scenario first needs a loose pack from a box the shop opened |
| Buying sealed product in a trade-in | 2026-12-10 | A scenario first needs sealed product bought from a customer |
| Trade-in rates that change with a card's value or with the shop's stock, and bulk bought by the count | 2026-12-10 | A scenario first needs a rate other than 50% cash and 65% credit |
| Paying for one sale partly in store credit and partly in cash | 2026-12-10 | A counter sale of several items paid together comes back, or a scenario first needs it |
| Counting cash paid out for trade-ins at the till | 2026-12-10 | The first slice that counts the cash drawer |
| ID, age and holding-period rules on buying from customers, and store credit left unspent under unclaimed-property law | 2026-12-10 | The shop is placed in a particular state or city |
| Running the host in a Release build, with Wolverine's code generated ahead of time, CritterStackDefaults' Production settings and Wolverine's durability settings | 2026-12-10 | The shop is first deployed or run outside the specs |
| Dropping the pin on Microsoft.Bcl.Cryptography, which keeps the vulnerable version Alba brings in out of the specs | 2026-12-10 | Alba's dependencies first ask for Microsoft.Bcl.Cryptography 11.0.1 or later. Met on 2026-12-17 by Alba 9.0.1, which asks for 11.0.1; dropping the pin waits for a ruling |
| Catching a trade-in id used twice for store credit, as a trade-in for cash's started stream does | 2026-12-10 | A clerk's till or a retry first sends a trade-in twice |
| A command over HTTP that cannot take its stream's lock at all, when the wait for the lock runs out with `StreamLockedException`. It gets the answer of Wolverine's concurrency middleware, not the slice's 400 with its reason, and no ruling says what the clerk should see. Sent as a message, it is tried again by the retry policy box 5, pass 1 sets. Since WolverineFx 7.2.0 that policy covers the endpoints too, but the wait alone outlasts the two-second retry budget, so over HTTP it is still a 409 after about 30 seconds | 2026-12-11 | Lock contention shows up in practice. It then costs a ruling on the answer, such as a 409 or a 503 that says the listing is busy and to try again, a handoff, a pass and a look-over; its spec has to hold a lock past the deadline, which risks a flaky spec |
| Today's sales left behind with no sign. If the async projection cannot apply a sale, the daemon sets that day's document aside and `GET /sales/today` goes on answering the count from before it, with nothing to tell the clerk it is behind | 2026-12-12 | The shop is first deployed, or a till first reads today's sales |
| The shelf's order among listings of one card. `GET /shelf` orders by game, then card, so two listings of the same card in another set, finish or condition come back in an order PostgreSQL does not promise, and by the database's collation, not .NET's | 2026-12-12 | The shelf is first paged, or a till first lists the shelf |
| Two clerks stocking the same listing or sealed listing at once. Stock singles and stock sealed product fetch without a lock, so the loser meets the version check and gets a 409, not a refusal with its reason; no ruling covers it and no spec does | 2026-12-12 | A till first calls a stock endpoint |
| A command whose aggregate id is all zeros. Wolverine refuses it with a 400 whose detail is its own, "The identity of the Listing to write to is missing from the request", not the slice's reason; no spec covers it | 2026-12-12 | A till first sends a command |
| Cancelling a tournament by hand, withdrawing from one before its start with a refund, a waitlist, and late registration after the start | 2026-12-12 | A scenario first needs a player to leave before the start, or a tournament called off by the clerk |
| Prizes taken from the sealed shelf, and prize support folded into a buy-in, such as packs for each match won | 2026-12-12 | The first buy-in tournament that pays a prize, such as a prerelease |
| Paying a tournament's entry from store credit | 2026-12-12 | A scenario first needs an entry paid from store credit |
| A top-8 cut, and round timers | 2026-12-12 | A tournament first needs a playoff or a round clock |
| Tables of more than two players, such as Commander pods, and drafts of more than one pod | 2026-12-12 | The shop first runs a multiplayer or multi-pod event |
| More than one seat on one phone, such as a parent registering two children | 2026-12-12 | A scenario first needs two players on one phone |
| Correcting a match's result after the next round is paired | 2026-12-12 | A scenario first needs a result changed late |
| A finish or a trade-in for store credit over HTTP that is beaten to starting a customer's first store credit by a save that takes more than two seconds. Since WolverineFx 7.2.0 the retry policy box 6, pass 1 sets covers the endpoints too, so one beaten sooner is tried again and succeeds; past the two-second retry budget it records nothing and answers 409, with the event store's message about the stream's id as its detail, which tells a clerk nothing. Pressed again, it succeeds. WolverineFx 7.2.0 adds `OnCommitFailed`, a method on the handler that could answer it in words a clerk can read. No ruling says what those are, and no spec covers either case over HTTP | 2026-12-15 | A till first calls the finish endpoint |
