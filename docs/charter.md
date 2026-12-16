# Charter

## Purpose

A reference project for the JasperFx Critter Stack: a trading-card shop's in-store system, modelled with Event Modeling and built one slice at a time. The shop is called CritterCards, the same as the repo, and it is a single seller.

## Scope

- In-store only: business done across the counter, selling and buying.
- Counter sales of singles and sealed product.
- Trade-ins: the shop buys cards from customers, for cash or store credit.
- The shop sells several fictional games. Every slice that touches a card says which game. The games are named in the modelling session, as the first scenarios need them.
- From v2: in-store events, such as tournaments, run at the shop.
- Backend only: the shop is reached through its HTTP endpoints, with no till or other UI until the repo is feature complete.
- Anything else is out of scope unless a ruling adds it. A parked item is listed in the cut list with its trigger. Preorders are parked there.

## Exit

CritterCards exited when counter sales and trade-ins ran end to end, with every slice's specs green. That was reached when box 3, the last of its three boxes, closed on 2026-12-10.

V2 exits when every slice runs on Wolverine, each command with an HTTP endpoint, and in-store events run end to end, with every slice's specs green. Its cap is three boxes, numbered on from v1's: box 4 moves chapters 1 and 2 onto Wolverine and models in-store events as chapter 4, box 5 builds them, and box 6 is held in reserve. V2 reached its exit on 2026-12-15, with all 195 specs green at `bde181f`. Box 6, its reserve, readied the repo to be made public, and v2 closed with it on 2026-12-15, with all 200 specs green at `65df466`. It is tagged `v2.0.0`.

## Stages

A slice moves through four stages, in this order:

1. **Modelled.** It is on the canvas.
2. **Declared.** It is in code, with its specs pending.
3. **Handed off.** It is in a frozen handoff.
4. **Green.** Its specs pass.

## Oracle

- Specs written before the code are the measure of a slice.
- A pass's "Verified" comes from commands its handoff names. The report pastes each command's output, and the coordinator reruns the commands at look-over, before saying merge.
- From the pass that adds the first specs, one GitHub Actions workflow builds and runs the specs on each pull request. It runs the commands that "Verified" names.
