# Chapter 1: a single, from shelf to counter sale

*Written by `scripts/event-model.cs` from `board.json`, the canvas's snapshot. Do not edit it by hand.*

Four slices. The clerk stocks singles onto the shelf, the shelf shows what's for sale by game, the clerk sells a single at the counter, and the till shows today's sales. A single on the shelf is a listing: one game, card, set, finish and condition, with a price in US dollars to the cent and a count on hand. **All four run on Wolverine, each answering over HTTP, with their specs green.** Of two clerks selling the last copy at once, one waits, then is refused with its reason. Today's sales counts the shop's day in US Central time, kept by an async projection, so it can be a moment behind the till. **Blue** is a command, **orange** an event, **green** a view, **white** the clerk's screen. Every open question at the bottom is ruled.

![Chapter 1's Event Model](chapter-1.svg)

## 1 · Stock singles · built first · Green

- Clerk's screen: **Stock singles** (screen): game · card · set · finish · condition · price · count · Stock
- Command or view: **StockSingles** (command): game, card, set, finish, condition, price, count
- Events: **SinglesStocked** (event): listing id, game, card, set, finish, condition, price, count

### Specs

**Opens a listing.** Given nothing. When StockSingles: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, 3. Then SinglesStocked with those fields.

**Adds to a listing.** Given SinglesStocked: that listing, 3 at $2.50. When StockSingles: the same card and condition, 2 at $2.50. Then SinglesStocked, 2 more.

**Refuses a bad stock,** one spec a reason: a restock at another price, a price of zero or less, a count under one, a game the shop does not sell. Then refused, and nothing is recorded.

**Answers over http.** POST /stock/singles answers 204 for a stock, and 400 with the reason for a restock at another price, recording nothing.

## 2 · See the shelf · Green

- Clerk's screen: **Shelf** (screen): listings for sale, grouped by game, with how many are left
- Command or view: **Shelf** (view): each listing with any left: game, card, set, finish, condition, price, on hand

### Specs, each a GET /shelf, which answers 200

**Lists each listing under its game.** Given SinglesStocked: Thicket, Mossback Badger, 3; Emberhowl, Pyre Fox, 1; Thicket, Fernback Toad, 2. Then the shelf lists Pyre Fox, Fernback Toad, Mossback Badger: by game, then card, its fields named in camel case.

**Counts down on a sale.** Given SinglesStocked: 3, then SingleSold. Then the shelf shows 2 on hand.

**Keeps a listing with one left.** Given SinglesStocked: 2, then SingleSold. Then the shelf shows 1 on hand.

**Drops a listing at zero.** Given SinglesStocked: 1, then SingleSold. Then the shelf no longer shows it.

## 3 · Sell a single · Green

- Clerk's screen: **Ring up** (screen): pick a listing from the shelf · Sell one
- Command or view: **SellSingle** (command): listing id
- Events: **SingleSold** (event): listing id, game, price, sold at

### Specs

**Sells one at the listing's price.** Given SinglesStocked: 3 at $2.50. When SellSingle. Then SingleSold at $2.50.

**Refuses when none are left.** Given SinglesStocked: 1, then SingleSold. When SellSingle. Then refused.

**Refuses a listing never stocked.** Given nothing. When SellSingle. Then refused.

**Answers over http.** POST /sales/single answers 204 for a sale, and 400 with the reason for a listing never stocked, recording nothing.

**Refuses the sale that loses the race for the last copy.** Given SinglesStocked: 1, and another clerk's sale of it holding the listing. When SellSingle over http. Then it waits, and is refused: 400, "None are left on that listing.", nothing recorded.

## 4 · See today's sales · Green

- Clerk's screen: **Till** (screen): today's singles sold and takings
- Command or view: **Today's sales** (view): count and total of singles sold on the shop's day (US Central); a moment behind the till

### Specs, each a GET /sales/today once the sales are counted

**Counts today's sales only.** Given SingleSold at $3.00 yesterday evening at the shop, and at $2.50 and $4.00 this morning. Then today's sales: 2 singles, $6.50.

**Shows none sold on a quiet day.** Given SingleSold at $3.00 yesterday only. Then today's sales: 0 singles, $0.00. Ruled 2026-12-09.

## Open questions

| Question | Answer |
|---|---|
| Which games does the shop sell? | Thicket and Emberhowl. Ruled 2026-12-08. |
| Is a single one physical copy, or a listing with a count? | A listing per game, card, set, finish and condition, with a count. Ruled 2026-12-08. |
| Does a sale hold one single, or a basket paid together? | One single a sale, for now; a basket is parked. Ruled 2026-12-08. |
| How is a price written? | US dollars, to the cent. Ruled 2026-12-09. |
| Which conditions can a single have? | Near mint, lightly played, moderately played, heavily played, damaged. Ruled 2026-12-09. |
| What if a restock names a different price? | Refused; changing a listing's price is a later slice. Ruled 2026-12-08. |
| Which day is today? | The shop's day: midnight to midnight, US Central (America/Chicago). Ruled 2026-12-09. |
