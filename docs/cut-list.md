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
| Dropping the pin on Microsoft.Bcl.Cryptography, which keeps the vulnerable version Alba brings in out of the specs | 2026-12-10 | Alba's dependencies first ask for Microsoft.Bcl.Cryptography 11.0.1 or later |
| Catching a trade-in id used twice for store credit, as a trade-in for cash's started stream does | 2026-12-10 | A clerk's till or a retry first sends a trade-in twice |
| Adopting the JasperFx AI skills' newer idioms in chapter 3's trade-ins and its store credit view, which v2 adopts in chapters 1 and 2 as they move onto Wolverine, and in chapter 3's two sales for store credit with chapter 1's move: `[WriteAggregate]` in place of a hand-written `FetchForWriting` where a stream's id is on the command, one `Evolve` in place of `Create` and `Apply`, `UseIdentityMapForAggregates`, and Bobcat's step vocabulary in place of comments and TUnit asserts | 2026-12-11 | The next change to the handlers, views or specs they touch |
| A sale that cannot take its listing's or its customer's lock at all, when the wait for the lock runs out with `StreamLockedException`. Over HTTP it gets the answer of Wolverine's concurrency middleware, not the slice's 400 with its reason, and no ruling says what the clerk should see. Sent as a message, no error policy covers it: `InvokeAsync` applies only retry policies, and none is set, so the exception goes to the caller | 2026-12-11 | Commands first arrive as real messages, from a transport or a background job, or lock contention shows up in practice. It then costs a ruling on the answer, such as a 409 or a 503 that says the listing is busy and to try again, a handoff, a pass and a look-over; its spec has to hold a lock past the deadline, which risks a flaky spec |
