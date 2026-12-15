# Chapter 2: sealed product, from shelf to counter sale

*Written by `scripts/event-model.cs` from `board.json`, the canvas's snapshot. Do not edit it by hand.*

Sealed product is unopened packs, boxes and decks, sold as they came from the maker. A sealed listing is one game, set and kind (booster pack, booster box or starter deck), with a price in US dollars to the cent and a count on hand, and no finish or condition. Three new slices stock it, show it on the sealed shelf and sell it, one item a sale as in chapter 1, and today's sales (slice 4) gains a count of sealed product sold. Opening a box to sell its packs is parked. **All four run on Wolverine, each answering over HTTP, with their specs green;** a race for the last pack is refused with its reason, as in chapter 1. Colours as in chapter 1. Every open question at the bottom is ruled.

![Chapter 2's Event Model](chapter-2.svg)

## 5 · Stock sealed product · Green

- Clerk's screen: **Stock sealed** (screen): game · set · kind · price · count · Stock
- Command or view: **StockSealed** (command): game, set, kind, price, count
- Events: **SealedStocked** (event): sealed listing id, game, set, kind, price, count

### Specs

**Opens a sealed listing.** Given nothing. When StockSealed: Thicket, set Wildwood, booster box, $110.00, 2. Then SealedStocked with those fields: 2 on hand.

**Adds to a sealed listing.** Given SealedStocked: that listing, 2 at $110.00. When StockSealed: the same, 1 at $110.00. Then SealedStocked, 1 more: 3 on hand.

**Refuses a bad stock,** one spec a reason: a price of zero or less, a count under one, a game the shop does not sell, a restock at another price. Then refused, and nothing is recorded.

**Answers over http.** POST /stock/sealed answers 204 for a stock, and 400 with the reason for a restock at another price, recording nothing.

## 6 · See sealed on the shelf · Green

- Clerk's screen: **Shelf** (screen): singles and sealed product for sale, grouped by game
- Command or view: **Sealed shelf** (view): each sealed listing with any left: game, set, kind, price, on hand

### Specs, each a GET /shelf/sealed, which answers 200

**Lists each sealed listing under its game.** Given SealedStocked: Thicket, Wildwood, booster box, 2; Emberhowl, Ashfall, starter deck, 4; Thicket, Wildwood, booster pack, 36. Then the sealed shelf lists the Ashfall deck, the Wildwood pack, the Wildwood box: by game, then set, then kind.

**Counts down on a sale.** Given SealedStocked: 3, then SealedSold. Then the sealed shelf shows 2 on hand.

**Keeps a sealed listing with one left.** Given SealedStocked: 2, then SealedSold. Then the sealed shelf shows 1 on hand.

**Drops a sealed listing at zero.** Given SealedStocked: 1, then SealedSold. Then the sealed shelf no longer shows it.

## 7 · Sell sealed product · Green

- Clerk's screen: **Ring up** (screen): pick a sealed listing from the shelf · Sell one
- Command or view: **SellSealed** (command): sealed listing id
- Events: **SealedSold** (event): sealed listing id, game, kind, price, sold at

### Specs

**Sells one at the listing's price.** Given SealedStocked: Thicket, Wildwood, booster pack, 3 at $4.50. When SellSealed. Then SealedSold at $4.50.

**Refuses when none are left.** Given SealedStocked: 1, then SealedSold. When SellSealed. Then refused.

**Refuses a sealed listing never stocked.** Given nothing. When SellSealed. Then refused.

**Answers over http.** POST /sales/sealed answers 204 for a sale, and 400 with the reason for a sealed listing never stocked, recording nothing.

**Refuses the sale that loses the race for the last pack.** Given SealedStocked: 1, and another clerk's sale of it, at the counter or for store credit, holding the sealed listing. When SellSealed over http. Then it waits, and is refused: 400, "None are left on that sealed listing.", nothing recorded.

## 4 · See today's sales, with sealed · Green

- Clerk's screen: **Till** (screen): today's singles and sealed product sold, and takings
- Command or view: **Today's sales** (view): singles sold, sealed sold and their total on the shop's day (US Central)

### Specs, a GET /sales/today, as in chapter 1

**Counts sealed product too.** Given SingleSold at $2.50 today, SealedSold at $110.00 today, and SealedSold at $4.50 yesterday. Then today's sales: 1 single, 1 sealed, $112.50.

Chapter 1's two specs stay, each showing 0 sealed.

## Open questions: sealed product

| Question | Answer |
|---|---|
| What is one sealed product on the shelf? | A sealed listing: game, set and kind, with a price and a count on hand; no finish or condition, as it is sold factory sealed. Ruled 2026-12-10. |
| Which slices does sealed product get? | Stock, see on the shelf and sell sealed product, and today's sales counts it; opening a box into packs is parked. Ruled 2026-12-10. |
| Which kinds of sealed product does the shop sell? | Booster pack, booster box and starter deck. Ruled 2026-12-10. |
| Is a set's release date checked before a sale? | No: release dates, and preorders with them, stay parked. Proposed in the pull request that declares sealed product; ruled by its merge. |
