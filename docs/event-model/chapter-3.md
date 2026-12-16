# Chapter 3: trade-ins, from a customer's stack to the shelf

*Written by `scripts/event-model.cs` from `board.json`, the canvas's snapshot. Do not edit it by hand.*

Trade-ins: the shop buys singles across the counter from a customer's stack, for cash or store credit, and puts them on the shelf. **All four trade-in slices are built on Wolverine, with their specs green, and See the shelf counts copies traded in: chapter 3 runs from a customer's stack to the shelf, and from store credit to a sale.** A trade-in is a stack of lines, each as Stock singles takes it (game, card, set, finish, condition, the shop's price, count), bought together or refused together. For each card the shop pays a fixed share of its own price, rounded down to the cent: 50% in cash or 65% in store credit, since card shops' published buylists pay more in credit than in cash. Copies bought go onto their listings, so See the shelf (slice 2) counts them. Store credit is kept for each customer under the digits of their phone number, updated inline so a sale checks the balance the clerk sees, and spent on one single or one sealed product, recorded as the same sale as at the counter. Every command and the store credit view also answer over HTTP. Colours as in chapter 1. The answers at the bottom are ruled.

![Chapter 3's Event Model](chapter-3.svg)

## 8 · Trade in for cash · Green

- Clerk's screen: **Trade-in** (screen): each card: game · card · set · finish · condition · price · count · the offer · Pay cash
- Command or view: **TradeInForCash** (command): trade-in id; lines of game, card, set, finish, condition, price, count
- Events: **SinglesTradedIn** (event): one a line, on its listing: listing id, game, card, set, finish, condition, price, count, trade-in id; **TradeInPaidInCash** (event): trade-in id, cards, cash paid, paid at

### Specs

**Buys a stack for cash.** Given nothing. When TradeInForCash: Thicket, Mossback Badger, Wildwood, non-foil, near mint, $2.50, 2; and Emberhowl, Cinder Wolf, Ashfall, foil, lightly played, $4.00, 1. Then SinglesTradedIn for each line, and TradeInPaidInCash: 3 cards, $4.50.

**Adds to a listing.** Given SinglesStocked: Mossback Badger, 3 at $2.50. When TradeInForCash: the same card, 2 at $2.50. Then SinglesTradedIn, 2 more: 5 on hand.

**Rounds each card down to the cent.** When TradeInForCash: one card at $2.99. Then TradeInPaidInCash: $1.49.

**Refuses a bad trade-in,** one spec a reason: an empty stack, a price of zero or less, a count under one, a game the shop does not sell, a price that is not its listing's. Then refused, and nothing is recorded.

**Answers over http.** POST /trade-ins/cash answers 204 for a stack bought, and 400 with the reason for one refused, recording nothing.

## 2 · See the shelf, with trade-ins · Green

- Clerk's screen: **Shelf** (screen): listings for sale, grouped by game, traded-in copies counted
- Command or view: **Shelf** (view): each listing with any left, from SinglesStocked, SinglesTradedIn and SingleSold

### Specs

**Counts traded-in copies.** Given SinglesStocked: 3, then SinglesTradedIn: 2. Then the shelf shows 5 on hand.

**Shows a listing a trade-in opened.** Given SinglesTradedIn: Emberhowl, Cinder Wolf, 1. Then the shelf shows it under Emberhowl, 1 on hand.

Chapter 1's four specs stay.

## 9 · Trade in for store credit · Green

- Clerk's screen: **Trade-in for credit** (screen): customer's phone · each card as for cash · the offer · Pay in credit
- Command or view: **TradeInForCredit** (command): trade-in id, customer's phone; lines as for cash
- Events: **SinglesTradedIn** (event): one a line, on its listing, as for cash; **StoreCreditIssued** (event): customer id, trade-in id, credit, issued at

### Specs

**Buys a stack for store credit.** Given nothing. When TradeInForCredit: customer 555-0142; Emberhowl, Cinder Wolf, Ashfall, foil, lightly played, $4.00, 2. Then SinglesTradedIn, 2, and StoreCreditIssued to that customer: $5.20.

**Rounds each card down to the cent.** When TradeInForCredit: one card at $2.50. Then StoreCreditIssued: $1.62.

**Issues credit on top of a first prize awarded as it is made.** The customer has no store credit, and a tournament's finish starts it, $13.33, as the trade-in is made: the trade-in meets it at the save, is tried again and issues $5.20 on top, $18.53.

**Refuses a bad trade-in,** one spec a reason: no customer's phone, an empty stack, a price of zero or less, a count under one, a game the shop does not sell, a price that is not its listing's. Then refused, and nothing is recorded.

**Answers over http.** POST /trade-ins/credit answers 204 for a stack bought, and 400 with the reason for one with no phone, recording nothing.

**Loses the race for the customer's credit with a 409.** Another clerk's sale for credit holds the customer's credit as the trade-in is posted: it answers 409 and records nothing.

## 10 · See store credit · Green

- Clerk's screen: **Store credit** (screen): look up a customer by phone · their balance
- Command or view: **Store credit** (view): one customer's balance: credit issued less credit spent

### Specs

**Shows a customer's balance.** Given StoreCreditIssued: $5.20 and $1.62, then StoreCreditSpent: $2.50, all for 555-0142. Then store credit for 555-0142: $4.32.

**Shows none for a customer with none.** Given StoreCreditIssued: $5.20 for 555-0142. Then store credit for 555-0199: $0.00.

**Finds a customer however their phone is written.** Given StoreCreditIssued: $5.20 for 555-0142. Then store credit for (555) 0142: $5.20.

**Answers over http.** Given the same. GET /store-credit/555-0142 answers 200 with $5.20.

## 11 · Sell for store credit · Green

- Clerk's screen: **Ring up for credit** (screen): pick a listing or sealed listing · customer's phone · Sell for credit
- Command or view: **SellSingleForCredit · SellSealedForCredit** (command): listing or sealed listing id, customer's phone
- Events: **SingleSold or SealedSold** (event): as at the counter, so the shelves and today's sales count it; **StoreCreditSpent** (event): customer id, amount, spent at

### Specs

**Sells a single for store credit.** Given SinglesStocked: 3 at $2.50, and StoreCreditIssued: $5.20 for 555-0142. When SellSingleForCredit: that listing, 555-0142. Then SingleSold at $2.50, and StoreCreditSpent: $2.50.

**Sells sealed product for store credit.** Given SealedStocked: booster pack, 3 at $4.50, and StoreCreditIssued: $5.20. When SellSealedForCredit. Then SealedSold at $4.50, and StoreCreditSpent: $4.50.

**Refuses when the credit is short.** Given StoreCreditIssued: $1.62. When SellSingleForCredit at $2.50. Then refused, and nothing is recorded.

**Refuses when none are left** and **refuses a listing never stocked,** as a counter sale does. **Refuses sealed product when the credit is short** ($1.62 for $4.50) and **when none are left.** Then refused, and nothing is recorded.

**Answers over http,** for a single and for sealed product. POST /sales/single-for-credit and /sales/sealed-for-credit answer 204 for a sale, and 400 with the reason when the credit is short, recording nothing.

**Refuses the sale that loses the race,** for the last copy and for the customer's credit. Another clerk's sale holds the listing, or the credit; this one waits, then is refused with its reason, a 400, recording nothing.

## Open questions: trade-ins

| Question | Answer |
|---|---|
| What does one trade-in hold? | A stack of singles, each line as Stock singles takes it, bought together or refused together; sealed product isn't bought. Ruled 2026-12-10. |
| How much does the shop pay? | A fixed share of its own price, each card rounded down to the cent: 50% in cash, 65% in store credit. Ruled 2026-12-10. |
| How is store credit spent? | On one single or one sealed product at the counter, from the customer's balance, recorded as the same sale plus StoreCreditSpent; refused if short. Ruled 2026-12-10. |
| Who is the customer, for store credit? | Their phone number, digits only, turned into a name-based id; events keep only the id. Ruled 2026-12-10. |
| Can store credit be cashed out, or expire? | Neither: it has no cash value and does not expire. Unclaimed-property law on old credit varies by state, and is not modelled. Ruled 2026-12-10. |
| Can one sale be paid partly in credit, partly in cash? | No: shop tills do split a payment, but a sale here holds one item, so the credit must cover its price; split payment is parked. Ruled 2026-12-10. |
| Does the till show cash paid out for trade-ins? | No: today's sales stays sales only; counting the cash drawer is parked. Ruled 2026-12-10. |
| Does the shop check ID or age, or hold bought cards before selling them? | Not modelled: secondhand-dealer rules (ID, records, hold periods, sellers under 18) vary by city and state, and are parked. Ruled 2026-12-10. |
| What if a trade-in line names another price than its listing's? | Refused, as a restock at another price is; changing a listing's price stays parked. Ruled 2026-12-10. |
| Does the shop buy bulk by the count, or pay more for pricier cards or ones it is short of? | Not yet: every card goes onto its listing at one flat rate each way; bulk by the count, rates by card value and rates by stock are parked. Ruled 2026-12-10. |
