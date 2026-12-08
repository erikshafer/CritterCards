# Charter

## Purpose

A reference project for the JasperFx Critter Stack: a trading-card shop's in-store system, modelled with Event Modeling and built one slice at a time. The shop is called CritterCards, the same as the repo, and it is a single seller.

## Scope

- In-store selling only, as ruled before the charter. Trade-ins are a purchase, so how they fit that wording is not yet ruled.
- Counter sales of singles and sealed product.
- Trade-ins: the shop buys cards from customers, for cash or store credit.
- The shop sells several fictional games. Every slice that touches a card says which game. The games are named in the modelling session, as the first scenarios need them.
- Anything else is out of scope unless a ruling adds it. A parked item is listed in the cut list with its trigger. Preorders and events were on no scope option Erik chose, and whether they are parked is not yet ruled.

## Exit

CritterCards exits when counter sales and trade-ins run end to end, with every slice's specs green. A cap is ruled when box 1 closes, once one slice's real cost is known.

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
