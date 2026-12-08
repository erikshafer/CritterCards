# Box 2 · pass 1 — box 1's close, and two scripts

*Drafted 2026-12-08 after box 1's retrospective and the box 2 plan cards, and frozen when it merges to `main` on Erik's yes. Not edited after that; a revised handoff is a new file. Branch: `box-2/pass-1-close-and-scripts`. Base: `main` at the commit that adds this file. What `AGENTS.md` and `docs/rulings.md` say stands; this handoff names only how its pass differs.*

## Task

Write box 1's close into the repo: the rulings Erik gave on its open items, box 2's plan on the state page, the reworded scope, the cap, two rows on the cut list and the new copyright holder. Add the first two scripts, the NuGet check and the state-page rewrite, as single-file C# run with `dotnet run`. This pass is mechanical: every file it writes is given below, word for word, and every check below was run on these exact files before the freeze. It builds no slice, touches no project and needs no Docker.

**First:** commit `docs/handoffs/box-2-pass-1-report.md` holding only `## Plan` and `## Projected spend` (the seven currencies the glossary's "Spend" names). Box 1's reports projected between two and eighteen times the time their passes took, which was 3 to 15 minutes; project from that.

**Then place the files.** Each appendix holds one file's full text, between a line of four backticks with a language tag and the next line of four backticks. Place each with the command below, run at the repo root as a shell command at the prompt, with `X` the appendix letter and `FILE` the file's path. `scripts/` is new: make it with `mkdir -p scripts` first. This pass runs no `dotnet new`, `dotnet add` or `dotnet sln` command, and adds no project: a script is run straight from its `.cs` file.

```sh
awk -v h="## Appendix X " 'index($0,h)==1{f=1;next} f&&/^````/{if(o)exit;o=1;next} f&&o{print}' docs/handoffs/box-2-pass-1.md > FILE
```

| Appendix | File | Change |
|---|---|---|
| A | `LICENSE` | The copyright holder is Append Only LLC |
| B | `docs/charter.md` | The scope reworded; preorders and in-store events parked; the cap |
| C | `docs/cut-list.md` | Two rows added: preorders, and in-store events |
| D | `docs/glossary.md` | Ten terms added; Cap, Event and Modelling session reworded |
| E | `docs/rulings.md` | Fifteen entries appended: box 1's close and box 2's plan |
| F | `docs/state.md` | Box 2's box, plan and ledger; box 1's settled open items removed |
| G | `docs/tooling-triggers.md` | A status column; the two built rows removed; three rows due |
| H | `scripts/nuget-check.cs` | New: the NuGet check |
| I | `scripts/state-page.cs` | New: the state-page rewrite |

Commit them in one or more commits, staging by path.

**Done when.** Checks that are commands go into the report's Verified, each as the command and its full output, as the charter's Oracle requires. The rest are for the look-over to judge. Run every `dotnet` command with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set, so its output holds no first-run banner. Where a check names an exit code, show it as `$ echo $?` and its output, run in the same shell straight after the command. Checks 1 to 7 are commands, run at the repo root after the files are committed; checks 8 to 10 are for the look-over.

1. `git diff --name-only main...HEAD` prints exactly these 10 paths, and nothing else: `LICENSE`, `docs/charter.md`, `docs/cut-list.md`, `docs/glossary.md`, `docs/handoffs/box-2-pass-1-report.md`, `docs/rulings.md`, `docs/state.md`, `docs/tooling-triggers.md`, `scripts/nuget-check.cs`, `scripts/state-page.cs`.
2. `sha256sum LICENSE docs/charter.md docs/cut-list.md docs/glossary.md docs/rulings.md docs/state.md docs/tooling-triggers.md scripts/nuget-check.cs scripts/state-page.cs` prints exactly the hashes below. A mismatch means the file is not its appendix; it is a stop, not a fix by hand.

```text
0781119975187d9d4079a8c65a570b845bed39592febca8f3a3a4f271507dfc5  LICENSE
5cc21a1023eb97323d2b9f9cc362065e399378ce84a26d3a73c3c7d23144736e  docs/charter.md
2ebd03b2bb99e89b82dab6a26044e5e705cfc321c8592831ec3caffe27cb887f  docs/cut-list.md
93834b04cbc07d7cd77fb303f65b0fd02a53fbda06f3c4d3c43f091868e77570  docs/glossary.md
bf3411b029e774599284a23fea49a2ce60f87872aebf361ad67094d5b0047017  docs/rulings.md
2c2d07f63e596ed74afd25de9279327ee9354468ef6343d8f61118457628f532  docs/state.md
22e87147c271f841660f6d7b8ff37f4370063f09ae2c57bc8b3dcf2a2b54e1da  docs/tooling-triggers.md
fd901944f81492783f828d0414bfd45caf93231d1ab89a3bf6447aecdca10a2d  scripts/nuget-check.cs
287ba91fcf38e4f4b861cb0c8525f7ab13eedc46a057702e12d5a43e67100d8c  scripts/state-page.cs
```

3. `dotnet run scripts/nuget-check.cs` exits 0. Its first section has one line for each of the 11 pins in `Directory.Packages.props`, in that file's order, and its last line is `Every floor is met.` At the freeze it printed the output below. On each line of the first section, the newest version, the newest stable version and the verdict after them may have moved on NuGet since; that is not a deviation, and it moves no pin.

```text
Pins against NuGet (newest of every version NuGet holds, listed or not)
  CritterWatch 2.0.0-alpha.1: newest 2.0.0-alpha.1, newest stable 1.5.2; pin is newest
  Wolverine.CritterWatch 2.0.0-alpha.1: newest 2.0.0-alpha.1, newest stable 1.5.2; pin is newest
  WolverineFx 7.0.0-rc.1: newest 7.0.0-rc.9, newest stable 6.67.1; pin is behind
  WolverineFx.Bobcat 7.0.0-rc.1: newest 7.0.0-rc.9, newest stable 6.67.1; pin is behind
  Marten 10.0.0-rc.3: newest 10.0.0-rc.6, newest stable 9.64.0; pin is behind
  Bobcat 1.3.5: newest 1.3.5, newest stable 1.3.5; pin is newest
  Bobcat.Generators 1.3.5: newest 1.3.5, newest stable 1.3.5; pin is newest
  Bobcat.TUnit 1.3.5: newest 1.3.5, newest stable 1.3.5; pin is newest
  Alba 9.0.0: newest 9.0.0, newest stable 9.0.0; pin is newest
  TUnit 1.90.6: newest 1.90.6, newest stable 1.90.6; pin is newest
  Testcontainers.PostgreSql 4.17.0: newest 4.17.0, newest stable 4.17.0; pin is newest

Floors the pinned packages declare on each other
  CritterWatch 2.0.0-alpha.1 needs Marten >= 10.0.0-rc.3: pinned 10.0.0-rc.3, met
  CritterWatch 2.0.0-alpha.1 needs Wolverine.CritterWatch >= 2.0.0-alpha.1: pinned 2.0.0-alpha.1, met
  CritterWatch 2.0.0-alpha.1 needs WolverineFx >= 7.0.0-rc.1: pinned 7.0.0-rc.1, met
  Wolverine.CritterWatch 2.0.0-alpha.1 needs WolverineFx >= 7.0.0-rc.1: pinned 7.0.0-rc.1, met
  WolverineFx.Bobcat 7.0.0-rc.1 needs Bobcat >= 1.1.0: pinned 1.3.5, met
  WolverineFx.Bobcat 7.0.0-rc.1 needs WolverineFx >= 7.0.0-rc.1: pinned 7.0.0-rc.1, met
  Bobcat.TUnit 1.3.5 needs Bobcat >= 1.3.5: pinned 1.3.5, met

Every floor is met.
```

4. `dotnet run scripts/nuget-check.cs | sed -n '/^Floors/,$p'` prints exactly these lines. They cannot drift: a published package's declared floors never change.

```text
Floors the pinned packages declare on each other
  CritterWatch 2.0.0-alpha.1 needs Marten >= 10.0.0-rc.3: pinned 10.0.0-rc.3, met
  CritterWatch 2.0.0-alpha.1 needs Wolverine.CritterWatch >= 2.0.0-alpha.1: pinned 2.0.0-alpha.1, met
  CritterWatch 2.0.0-alpha.1 needs WolverineFx >= 7.0.0-rc.1: pinned 7.0.0-rc.1, met
  Wolverine.CritterWatch 2.0.0-alpha.1 needs WolverineFx >= 7.0.0-rc.1: pinned 7.0.0-rc.1, met
  WolverineFx.Bobcat 7.0.0-rc.1 needs Bobcat >= 1.1.0: pinned 1.3.5, met
  WolverineFx.Bobcat 7.0.0-rc.1 needs WolverineFx >= 7.0.0-rc.1: pinned 7.0.0-rc.1, met
  Bobcat.TUnit 1.3.5 needs Bobcat >= 1.3.5: pinned 1.3.5, met

Every floor is met.
```

5. The page as placed is what the script writes. `dotnet run scripts/state-page.cs -- stage "Stock singles" Green` exits 0 and prints the slice stages table below, and `git status --short docs/state.md` then prints nothing.

```text
## Slice stages
| Slice | Spec class | Stage |
|---|---|---|
| Stock singles | `StockSinglesSpecs` | Green |
| See the shelf | `ShelfListingSpecs` | Declared |
| Sell a single | `SellSingleSpecs` | Declared |
| See today's sales | `TodaysSalesSpecs` | Declared |
```

6. The script changes one row and nothing else. `cp docs/state.md /tmp/state.md && dotnet run scripts/state-page.cs -- --file /tmp/state.md stage "Sell a single" "Handed off" > /dev/null` exits 0, and `diff docs/state.md /tmp/state.md` then prints exactly:

```text
48c48
< | Sell a single | `SellSingleSpecs` | Declared |
---
> | Sell a single | `SellSingleSpecs` | Handed off |
```

7. The script adds one session and nothing else, and refuses what it cannot do. `cp docs/state.md /tmp/state.md && dotnet run scripts/state-page.cs -- --file /tmp/state.md ledger 2 2026-12-08 "A check of the state-page rewrite" > /dev/null` exits 0, and `diff docs/state.md /tmp/state.md` then prints exactly the first block below. Then `cp docs/state.md /tmp/state.md && dotnet run scripts/state-page.cs -- --file /tmp/state.md stage "Sell a single" Built 2>&1` prints the refusal in the second block and exits 1, and `cmp docs/state.md /tmp/state.md` then prints nothing and exits 0.

```text
28a29
> | 2 | 1 | 2026-12-08 | A check of the state-page rewrite |
```

```text
Refused: "Built" is not a stage. The stages are Modelled, Declared, Handed off, Green.
```

8. The CI workflow ran on the pull request, and its check passed. The report names the run.
9. The report is complete. After `## Projected spend` come this handoff's four headings (Task, Role, Context, Constraints) with what was done under each, then `## Summary` with exactly `### Verified`, `### Deviations` and `### Spent against projected`. Verified holds every check that is a command, each as its command and output. Formatting this handoff does not specify (blank lines, commit messages, the pull request's title) is not a deviation.
10. A pull request is open from the branch to `main`. Its body is the report's Summary.

## Role

You are placing records and two scripts for an owner who ruled every choice in them, on cards or in words, and whose yes on this handoff's pull request froze them. Every word is given. Place it, check it, and report anything that did not go as written. Do not reword, reorder or improve anything in the appendices, and do not give either script a feature beyond its appendix. If a line looks wrong, place it as written and say so in a numbered deviation.

## Context

- Why this pass: box 2's first good state on the state page, as Appendix F writes it: box 1's close written into the repo, with the NuGet check and the state-page rewrite as scripts.
- Decided before this pass. Box 1's close, ruled by Erik in words on 2026-12-08 in the thread that looked back on box 1 ("Nearly A for all of them", with item 6 left open and item 7 in his words): box 1 closes; it spent five of its seven sessions; the cap is three boxes; the scope reads "in-store only: business done across the counter, selling and buying"; preorders and in-store events are parked; `docs/constraints.md` stays open; the copyright holder is Append Only LLC; box 2's first pass adds the two scripts, and merging, starting a pass and the look-over stay by hand, marked due; only the look-over thread merges; the image stays at `postgres:19.0`. In the same thread Erik said he wants the latest major PostgreSQL and the latest major Testcontainers. Then box 2's plan cards: seven sessions and six good states; this pass builds no slice; the state-page rewrite takes its changes as arguments. Appendix E writes all of these into `docs/rulings.md`. It also proposes one entry, ruled by this handoff's freeze: passes are numbered within their box; handoffs show exit codes as `$ echo $?` and set `DOTNET_NOLOGO`; and the template's list of what the cloud environment does that is not a deviation also names the platform's attribution header and the environment's own branch name. The pull request that adds this handoff makes those changes to `docs/handoffs/template.md`, in its header line, its Done when, its Context and its report skeleton, so the template is already on `main` when this pass starts; this pass does not touch it.
- How the NuGet check works. It reads the pins from `Directory.Packages.props` at the repo root. For each pin it reads every version NuGet holds for the package, listed or not, and prints the pin, the newest version, the newest stable version, and whether the pin is the newest. Then, for each pin, it reads the pinned version's `.nuspec` and prints each floor it declares on another pinned package, once even where the package repeats it for each framework, with whether that package's pin meets it. It changes nothing; moving a pin stays a ruled step. It exits 0 when every floor is met, 1 when a pin is under a floor, and 2 when NuGet or the file cannot be read. It reads a declared range's lower bound as the floor, and does not check upper bounds; no pinned package declares one today. It orders versions as NuGet does, in code written out in the script, because the rule on scripts allows no package unless asked for first.
- How the state-page rewrite works. `stage "<slice>" "<stage>"` sets that slice's row in the slice stages table; with a spec class after it, it adds the row when there is none. `ledger <box> <date> "<outcome>"` adds that box's next session to the ledger. It rewrites only those two tables, prints the table it rewrote, and leaves every other line of the page as it was, line endings included. It refuses, exits 1 and leaves the page as it was when the stage is not one of the four, the slice has no row and no spec class is given, the spec class differs from the row's, the box or date is malformed, a cell would hold a `|`, a backtick or a line break, or the page cannot be read or written. It does not check the order of stages, so a stage can be set back to correct a mistake. `--file <path>` first points it at another copy of the page, which checks 6 and 7 use so that the committed page is not changed.
- The ledger gains a Box column, so box 1's five sessions stay on the page beside box 2's. Box 2's sessions are added by the coordinator, with the script, as Erik counts them.
- Not in this pass: no project, no package reference, no pin, no change to `global.json`, `CritterCards.slnx`, `Directory.Packages.props` or the CI workflow, and no Docker. No slice changes stage. No change to `README.md`, `AGENTS.md`, `docs/constraints.md` or `docs/handoffs/template.md`. The open items left on the state page stay open.
- Checked before the freeze, on 2026-12-08: in a scratch copy of `main` at `ec2835e`, on SDK 11.0.100, these exact files, placed with the command above, gave every output above. Both scripts run straight from their `.cs` files with `dotnet run <file>.cs`, which the SDK has done since .NET 10, with no project and no package; their build output stays outside the repo, and `git status` was clean after the runs. The first run of each script builds it, which took a few seconds; later runs reuse the build. On NuGet that day, WolverineFx had reached 7.0.0-rc.9 and Marten 10.0.0-rc.6, past their pins; they move with CritterWatch, which was still at 2.0.0-alpha.1, so no pin moves here.
- From earlier reports, still true: the cloud environment's GitHub tool appends a "Generated by Claude Code" footer to every pull request body it writes, the platform puts a two-line attribution header on top of it, and the environment's git identity is `Claude <noreply@anthropic.com>`. The environment also names its own working branch, `claude/project-thread-…`; the pass uses the branch this handoff names. None of these is a deviation. Do not work around them. The look-over thread keeps the header and footer out of the squash commit, and the squash merge carries Erik's name. Typing the placement command once inside a shell function, with `X` and `FILE` as its two arguments, and running `sha256sum -c` against the hashes above before check 2, are both fine, and neither is a deviation.

## Constraints

- Touch nothing this handoff does not name. No project, no package reference or pin, no change to the CI workflow, no skill, no `.claude/` folder, and no change to `README.md`, `AGENTS.md`, `docs/constraints.md` or `docs/handoffs/template.md`. Checks 6 and 7 write only to `/tmp/state.md`.
- Use no skill.
- Do not edit this file. Do not merge. Commit messages and the pull request body carry no AI attribution.
- Every departure from this handoff, and every choice it left open, is one numbered deviation in the report.
- Stop clause: if a check cannot run at all (no SDK, no route to NuGet), a hash does not match after placing a file with the command above, or a check's output differs from what it says other than in what check 3 allows to move, stop. Finish the report's Summary with what you found, push the branch and open the pull request, so the stop arrives as a report. A failing CI check is reported, not fixed.

---

## Appendix A — `LICENSE`

````text
MIT License

Copyright (c) 2026 Append Only LLC

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
````

## Appendix B — `docs/charter.md`

````markdown
# Charter

## Purpose

A reference project for the JasperFx Critter Stack: a trading-card shop's in-store system, modelled with Event Modeling and built one slice at a time. The shop is called CritterCards, the same as the repo, and it is a single seller.

## Scope

- In-store only: business done across the counter, selling and buying.
- Counter sales of singles and sealed product.
- Trade-ins: the shop buys cards from customers, for cash or store credit.
- The shop sells several fictional games. Every slice that touches a card says which game. The games are named in the modelling session, as the first scenarios need them.
- Anything else is out of scope unless a ruling adds it. A parked item is listed in the cut list with its trigger. Preorders and in-store events are parked there.

## Exit

CritterCards exits when counter sales and trade-ins run end to end, with every slice's specs green. The cap is three boxes, ruled when box 1 closed: box 2 finishes chapter 1 and does sealed product, and box 3 does trade-ins.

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
````

## Appendix C — `docs/cut-list.md`

````markdown
# Cut list

| Item | Parked on | Trigger |
|---|---|---|
| The Burrow, as the shop's name | 2026-12-08 | A v2 of CritterCards, or a version lifted for a particular audience, such as a conference or a user group |
| Graded and numbered singles, each one of a kind and kept as a record of its own rather than in a listing's count | 2026-12-08 | A scenario first needs a graded or numbered card |
| A counter sale of several items paid together | 2026-12-08 | The chapter after chapter 1 is chosen, or a scenario first needs two items in one sale |
| Changing a listing's price | 2026-12-08 | A scenario first needs a listing repriced |
| Preorders: a customer reserving a product before its release date | 2026-12-08 | A sealed-product slice first needs a release date |
| In-store events, such as tournaments | 2026-12-08 | Exit is reached |
````

## Appendix D — `docs/glossary.md`

````markdown
# Glossary

- **Acceptance spec.** A Bobcat spec written before the behaviour it describes. It runs every time; when it fails, Bobcat records the failure and the runner reports the spec skipped, so the build stays green.
- **Archive.** One of the closed projects: CritterMart, CritterBids or CritterCab.
- **Bobcat.** The JasperFx tool that renders tests as specifications and binds each to a slice of the Event Model. The specs reach it through its TUnit adapter, Bobcat.TUnit, and its source generator, Bobcat.Generators.
- **Bounded context.** A part of a domain with its own model and its own language, kept apart from the other parts. The term comes from domain-driven design; the archives use it.
- **Box.** A timebox counted in sessions. It has a session count, a good state named for each item, and one deliverable. It is cut, never extended.
- **Canvas.** The board the Event Model is drawn on.
- **Cap.** The most boxes CritterCards may spend: three, ruled when box 1 closed.
- **Card.** One decision put to Erik: one question, two to four options, the recommended one first.
- **Chapter.** A run of slices that tells one part of the shop's story in the Event Model.
- **CI.** Checks that GitHub runs on each pull request, from a workflow in the repo.
- **Command.** A request to change what the shop records, such as StockSingles. A slice that takes a command ends in events.
- **Condition.** How worn a single is: near mint, lightly played, moderately played, heavily played or damaged.
- **Container.** A program that Docker runs apart from the rest of the machine, started from an image.
- **Coordinator.** The Claude project conversation that plans the work, starts each pass and looks it over.
- **Counter sale.** A sale to a customer in the shop.
- **Cut list.** The parked items, each with its trigger, kept in `docs/cut-list.md`.
- **Declared.** The second stage of a slice: it is in code, with its specs pending.
- **Deviation.** One departure from a handoff, or one choice the handoff left open, numbered in the report.
- **Docker.** The container engine that Testcontainers starts PostgreSQL in for the specs.
- **Due.** A row in `docs/tooling-triggers.md` whose trigger has fired, and whose work stays by hand on a ruling until its tool is built.
- **EC.** Evaluation Criteria: the quality bar for a skill's output, owned by Erik.
- **Event.** A fact the shop records, such as SinglesStocked, kept in the event store. An in-store event, such as a tournament, is not one: it is parked on the cut list.
- **Event Model.** The shop's screens, commands, events and views, laid out in slices along a timeline and drawn on the canvas.
- **Event store.** Where events are kept: Marten on PostgreSQL. Earlier rulings call it the store. "In-store" and "store credit" mean the shop, not the event store.
- **Exit.** The point at which CritterCards is done. The charter names it.
- **Experience brief.** One page per archive, kept in `docs/brief/`, in two parts: domain facts, then past design choices. Box 1's second good state.
- **Finish.** Whether a single is foil or non-foil.
- **Floor.** The lowest version of another package that a package declares it needs.
- **Footing.** The first pass: the rules file, the governing docs, the state page, the pins and an empty solution.
- **Game.** One of the fictional card games the shop sells. The games are named in the modelling session.
- **Good state.** A point where the work can stop and still be worth having. A box names its good states before the work starts.
- **Green.** The fourth stage of a slice: its specs pass.
- **Handed off.** The third stage of a slice: it is in a frozen handoff.
- **Handler.** The code that takes one command and either refuses it or appends its events.
- **Handoff.** The frozen instructions one pass works from, kept in `docs/handoffs/`.
- **Image.** What Docker starts a container from, named by a tag such as `postgres:19.0`. A tag written in the repo is a pin.
- **Implementing thread.** A separate session that works one handoff on its own branch.
- **Ledger.** The table on the state page of the sessions each box has spent, one row per session.
- **Listing.** One game, card, set, finish and condition on the shelf, with a price and a count on hand. A single on the shelf is a listing.
- **Listing id.** The id a listing's events are kept under. It is a name-based UUID derived from the listing's game, card, set, finish and condition, so the same five always give the same id.
- **Look-over.** The coordinator's check of a finished pass against its handoff's "Done when". It reruns the commands the handoff names, and ends in merge or hold.
- **Look-over thread.** A thread the coordinator starts to run a look-over and act for it. It is the only thread that merges, on Erik's yes that names the pull request.
- **Major.** The first number of a version, such as 19 in PostgreSQL 19.0. A new major may change what worked on the last.
- **Model invocation.** Claude loading a skill by its own choice, because a request seems to match it. `disable-model-invocation: true` turns it off.
- **Modelled.** The first stage of a slice: it is on the canvas.
- **Modelling session.** A session that models a chapter on the canvas. The first modelled chapter 1, as box 1's fourth good state.
- **NuGet check.** The script `scripts/nuget-check.cs`. It compares each pin with the newest versions on NuGet, and each floor a pinned package declares on another pinned package with that package's pin. It changes nothing.
- **Oracle.** What says whether work is right. The charter names it.
- **Pass.** One implementing thread's work on one handoff.
- **Pending spec.** A spec in the Declared stage: an acceptance spec whose body holds its Given, When and Then as comments, and throws until its slice is built.
- **Pin.** An exact version, written in one place.
- **Pinned list.** Things that came up mid-box, one line each on the state page. It has nothing to do with version pins.
- **Preorder.** A customer reserving a product before its release date. Parked on the cut list.
- **Prerelease.** A version with a label after a hyphen, such as 7.0.0-rc.1, published ahead of its release. A stable version has no label.
- **Refused.** What happens to a command the shop will not take: nothing is recorded, and the reason is given.
- **Regression spec.** A spec whose slice is built. When it fails, the build fails. An acceptance spec becomes one when its slice is green.
- **Report.** What a pass writes back: its plan and projected spend, written before the work; then what was done under each of the handoff's headings; then a summary of what was verified, what deviated and what was spent.
- **Retrospective.** A short look back at a box or a slice, held in a thread, in chat only.
- **Ruled step.** A step taken only on a ruling, such as moving a pin.
- **Ruling.** Erik's decision, recorded as one entry in `docs/rulings.md`.
- **Script.** One file in `scripts/` for mechanical work the coordinator repeats: C#, a `.cs` file run with `dotnet run` on the SDK that `global.json` pins, by default, and Python only on a named reason, given in the script's first comment line.
- **Sealed product.** Unopened packs, boxes and decks, sold as they came from the maker.
- **Session.** One sitting of Erik's attention with a stated outcome. An unattended run does not count; reviewing it does.
- **Set.** The release a card was printed in.
- **Single.** One card sold by itself.
- **Skill.** A folder of instructions, with a `SKILL.md`, that Claude can load to do one kind of task.
- **Slice.** One unit of the Event Model that is specified, built and checked by itself. Its exact shape is set in the modelling session.
- **Spec.** A test, written before the code, that states what a slice must do.
- **Spend.** What a step costs, in seven currencies: wall-clock time, compute, Erik's attention, context and tokens, the record (what gets written to the repo), scope, and account usage (what it draws from the Claude plan).
- **Stage.** How far one slice has got: Modelled, Declared, Handed off or Green, in that order.
- **State-page rewrite.** The script `scripts/state-page.cs`. It sets one slice's stage, or adds one session to the ledger, on `docs/state.md`, and touches nothing else on the page.
- **Store credit.** Value the shop owes a customer, to be spent in the shop.
- **Stream.** The events of one listing, in the order they were recorded, kept in the event store under its listing id.
- **Testcontainers.** The library the specs use to start PostgreSQL in Docker for a spec run, and to remove it when the run ends.
- **Trade-in.** The shop buying cards from a customer, for cash or store credit.
- **Triage.** One row per skill, saying what it is for and Erik's verdict on it, written before any EC. Where the triage file lives is set when the first skill comes in.
- **Trigger.** The named event that reopens a parked item or moves a pin.
- **TUnit.** The test runner the specs run on.
- **Verified.** The part of a report's summary that gives each check its handoff names, as the command and its output.
- **View.** What a screen reads, built from events, such as the shelf.
- **Wolverine.** The Critter Stack's framework for handling commands and messages, WolverineFx on NuGet. Not used until a slice needs it.
````

## Appendix E — `docs/rulings.md`

````markdown
# Rulings

One entry per ruling: what was ruled, when, and whether it was the option Claude recommended.

- CritterCards is a single-seller trading-card shop, informed by CritterMart and CritterBids. (Pre-footing, 2026-12-06; the option Claude recommended.)
- It covers in-store selling only. (Pre-footing, 2026-12-06; Erik's own.)
- It is modelled with Event Modeling as if new. The archives are reference: they answer questions that come up while modelling, and nothing is copied from them or rebuilt to match them. (Pre-footing, 2026-12-06; Erik's own.)
- Specs written before the code are the measure of a slice. (Pre-footing, 2026-12-06; Erik's own.)
- CritterWatch leads the pins that ship on its release train: WolverineFx and its packages, and the store. Each is the version the pinned CritterWatch release was cut from, and they move together as one ruled step. Bobcat and Alba are pinned separately. (Pre-footing, 2026-12-06; the option Claude recommended.)
- CritterWatch is on the 2.0 line from the first slice. (Pre-footing, 2026-12-06; Erik's own.)
- Alba is pinned at the latest stable 9.x. (Pre-footing, 2026-12-06; Erik's own.)
- Bobcat is pinned at the latest stable 1.x. (Pre-footing, 2026-12-07; the option Claude recommended.)
- The coordinator runs the whole loop: it runs `git` and `gh`, and writes code or starts the implementing thread itself. Erik pastes nothing into a terminal. (Pre-footing, 2026-12-06; Erik's own.)
- Erik's EDD reference, version 0.4, governs skills. Every skill brought into the repo is triaged and has model invocation disabled before any EC is written for it. (Pre-footing, 2026-12-07; Claude's proposed amendment, Erik's yes.)
- The repo, the solution and the Project are named CritterCards. (Pre-footing, 2026-12-07; not the option Claude recommended.)
- Box 1 is seven sessions, with the five good states on the state page. (Pre-footing, 2026-12-07; the option Claude recommended.)
- CritterMart, CritterBids and CritterCab are closed. Each is tagged `<name>-closed` and archived on GitHub, read by that tag and never written to. (Pre-footing, 2026-12-07; the option Claude recommended.)
- Scripts are single-file C# by default, with Python on a named reason, and no packages unless needed and asked for first. (Pre-footing, 2026-12-07; Erik's own.)
- A frozen handoff is Erik's yes for commits and pushes on its own pass's branch. Merging still needs a yes that names the pull request. (Pre-footing, 2026-12-07; the option Claude recommended.)
- The footing pass runs in the cloud, in an environment whose setup script installs the pinned SDK. (Pre-footing, 2026-12-07; the option Claude recommended.)
- No session of box 1 is spent before the footing pass is looked over. (Pre-footing, 2026-12-07; the option Claude recommended.)
- The charter is ruled on cards first, and a pass then writes the rulings into the repo. (Charter, 2026-12-08; the option Claude recommended.)
- The event store is Marten on PostgreSQL. Marten is pinned at 10.0.0-rc.3, the floor that CritterWatch 2.0.0-alpha.1 declares, read the way WolverineFx was pinned. (Charter, 2026-12-08; the option Claude recommended.)
- The scope is counter sales of singles and sealed product, plus trade-ins: the shop buying cards from customers for cash or store credit. The card for this ruling noted that a trade-in is a purchase, which stretches the earlier ruling that CritterCards covers in-store selling only. How the two fit is not yet ruled. (Charter, 2026-12-08; not the option Claude recommended.)
- CritterCards exits when counter sales and trade-ins run end to end, with every slice's specs green. A cap is ruled when box 1 closes, once one slice's real cost is known. (Charter, 2026-12-08; the option Claude recommended.)
- A slice moves through four stages: Modelled, Declared, Handed off and Green. (Charter, 2026-12-08; the option Claude recommended.)
- A pass's "Verified" comes from commands its handoff names. The report pastes each command's output, and the coordinator reruns the commands at look-over, before saying merge. (Charter, 2026-12-08; the option Claude recommended.)
- The coordinator runs a skill only when Erik's message names it. (Charter, 2026-12-08; the option Claude recommended, given in Erik's words.)
- Candidate skills, and scripts for operations the coordinator repeats, are rows in `docs/tooling-triggers.md`. Each comes to Erik as a card once it has been done by hand a third time. (Charter, 2026-12-08; Erik's ask, put to him as a card; the option Claude recommended.)
- No skill comes into the repo during box 1. Erik can still name one of his own skills, under the ruling that the coordinator runs a skill only when Erik's message names it. (Charter, 2026-12-08; the option Claude recommended.)
- CI is one GitHub Actions workflow that builds and runs the specs on each pull request. The pass that adds the first specs adds it, and it runs the commands that "Verified" names. (Charter, 2026-12-08; the option Claude recommended.)
- CritterCards is licensed under MIT. (Charter, 2026-12-08; the option Claude recommended.)
- The shop is called CritterCards, the same as the repo. The Burrow is parked on the cut list. (Charter, 2026-12-08; the option Claude recommended, given in Erik's words, with the parked name his own.)
- The shop sells several fictional games. Every slice that touches a card says which game. (Charter, 2026-12-08; not the option Claude recommended.)
- The games are named in the modelling session, as the first scenarios need them. (Charter, 2026-12-08; the option Claude recommended.)
- The script that rewrites `docs/state.md` is a row in `docs/tooling-triggers.md`. The page is rewritten by hand until then, starting with pass 3. (Charter, 2026-12-08; the option Claude recommended.)
- Every handoff follows `docs/handoffs/template.md`: its fixed headings, its header line, "Done when" as commands, and the report's skeleton. The template lands with the next handoff's pull request, which also records this ruling. (Charter, 2026-12-08; the option Claude recommended.)
- The first chapter tells a single's story, from shelf to counter sale, in four slices: stock singles, see the shelf, sell a single, and see today's sales. Stock singles, the smallest, is built first. (Modelling, 2026-12-08; the option Claude recommended.)
- The shop's first two games are Thicket and Emberhowl. More games are named when a scenario needs one. (Modelling, 2026-12-08; the option Claude recommended. Erik asked that the two names not start with the same letter, so the second, first ruled as Tidewild, was renamed on a second card.)
- Questions that a shop's owner would answer, such as how singles are counted, are researched online before they come to Erik as a card. (Modelling, 2026-12-08; Erik's own.)
- A single on the shelf is a listing: one game, card, set, finish and condition, with a price and a count on hand. Selling takes one off the count, and selling with none left is refused. (Modelling, 2026-12-08; the option Claude recommended, after the research Erik asked for.)
- A counter sale in chapter 1 holds one single, sold at its listing's price. A sale of several items paid together is parked on the cut list. (Modelling, 2026-12-08; the option Claude recommended.)
- A restock at a price other than its listing's is refused. Changing a listing's price is parked on the cut list. (Modelling, 2026-12-08; the option Claude recommended, after the research Erik asked for.)
- Specs run on TUnit, through Bobcat.TUnit. (Modelling, 2026-12-08; not the option Claude recommended, given in Erik's words.)
- A pending spec is a Bobcat acceptance spec: its body holds its Given, When and Then as comments, and throws until its slice is built. (Modelling, 2026-12-08; the option Claude recommended.)
- The code is one app project, `src/CritterCards`, and one spec project, `tests/CritterCards.Specs`, with one file for each slice in each. (Modelling, 2026-12-08; the option Claude recommended.)
- TUnit is pinned at 1.90.6, the latest on NuGet on 2026-12-08, and Bobcat.TUnit and Bobcat.Generators at 1.3.5, the version of the pinned Bobcat. (Modelling, 2026-12-08; proposed in the pass 4 handoff, and ruled by its freeze.)
- A listing's id is derived from its game, card, set, finish and condition, as a name-based UUID, so the same five always give the same id and a restock finds its listing with no lookup. (Pass 5, 2026-12-08; the option Claude recommended, with research on how card sellers key their stock.)
- Stock singles runs on Marten alone. Wolverine comes in with the first slice that needs it. (Pass 5, 2026-12-08; the option Claude recommended.)
- The specs run against PostgreSQL 19, in a container that Testcontainers starts in Docker for each spec run. (Pass 5, 2026-12-08; Erik's own, given in his words, over Claude's recommendation of a PostgreSQL server that the run provides. Erik first confirmed 18, at its patch 18.7, on a second card, where it was the option Claude recommended, then chose 19 because, as a JasperFx core team member, he is to find bugs and provide patches and feedback.)
- The pass 5 handoff gives its code word for word, built and run green before the freeze, and Erik reviews that code in the handoff's pull request. (Pass 5, 2026-12-08; the option Claude recommended.)
- Testcontainers.PostgreSql is pinned at 4.17.0, the latest on NuGet on 2026-12-08. The PostgreSQL image is pinned at the tag `postgres:19.0`, written once in `tests/CritterCards.Specs/SpecStore.cs`, and moving it is a ruled step, as moving any pin is. (Pass 5, 2026-12-08; proposed in the pass 5 handoff, and ruled by its freeze.)
- Box 1 closes, with its deliverable and all five of its good states met. Box 2 opens with good states of its own, starting with chapter 1's other three slices, and its plan goes on the state page. (Box 1 close, 2026-12-08; the option Claude recommended.)
- Box 1 spent five of its seven sessions: the PR 1 merge, the pass 2 handoff and pass 2; the charter cards and pass 3; the modelling session and the pass 4 handoff; pass 4, the pass 5 handoff and pass 5; and the retrospective, as box 1's close. (Box 1 close, 2026-12-08; the option Claude recommended.)
- The cap is three boxes in all. Box 2 finishes chapter 1 and does sealed product, and box 3 does trade-ins. (Box 1 close, 2026-12-08; the option Claude recommended.)
- The scope is in-store only: business done across the counter, selling and buying. This rewords the ruling that CritterCards covers in-store selling only, so that trade-ins fit it. (Box 1 close, 2026-12-08; the option Claude recommended.)
- Preorders and in-store events are parked on the cut list. Preorders come back when a sealed-product slice first needs a release date, and in-store events when exit is reached. (Box 1 close, 2026-12-08; the option Claude recommended.)
- `docs/constraints.md` stays open, carried from Erik's guide. (Box 1 close, 2026-12-08; Erik's own.)
- The copyright holder in `LICENSE` is Append Only LLC, Erik's LLC for software engineering work: "Copyright (c) 2026 Append Only LLC". (Box 1 close, 2026-12-08; not the option Claude recommended, given in Erik's words.)
- Box 2's first pass adds two single-file C# scripts: the NuGet check, and the state-page rewrite, which rewrites only the page's slice stages and ledger. Merging on a yes, starting a pass and the look-over stay by hand, marked due in `docs/tooling-triggers.md`. (Box 1 close, 2026-12-08; the option Claude recommended.)
- Only the look-over thread merges, on Erik's yes that names the pull request. No other thread merges, the one that opened the pull request included. (Box 1 close, 2026-12-08; the option Claude recommended.)
- The PostgreSQL image stays at the exact tag `postgres:19.0`, not the floating `postgres:19`, so a look-over runs the same PostgreSQL as its pass. (Box 1 close, 2026-12-08; the option Claude recommended.)
- Erik wants the specs on the latest major PostgreSQL and the latest major Testcontainers. Moving to a new major of either stays a ruled step. (Box 1 close, 2026-12-08; Erik's own. Checked that day: `main` already used both, PostgreSQL 19 and Testcontainers.PostgreSql 4.17.0.)
- Box 2 is seven sessions, with the six good states on the state page. Its deliverable is chapter 1 built end to end, and sealed product stocked and sold at the counter, with every slice's specs green. (Box 2 plan, 2026-12-08; the option Claude recommended.)
- Box 2's first pass writes box 1's close into the repo and adds the two scripts, and builds no slice. Sell a single comes next, in a handoff of its own. (Box 2 plan, 2026-12-08; the option Claude recommended.)
- The state-page rewrite takes its changes as arguments: a slice and its stage, or a box's next session with its date and outcome. (Box 2 plan, 2026-12-08; the option Claude recommended.)
- A pass is numbered within its box, so box 2's first pass is box 2, pass 1. A handoff shows each exit code it asks for as `$ echo $?` and its output, run straight after the command, and runs `dotnet` with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set. `docs/handoffs/template.md` says so, in its Done when and its report skeleton, and its list of what the cloud environment does that is not a deviation now also names the platform's attribution header and the environment's own branch name. (Box 2 plan, 2026-12-08; proposed in the box 2, pass 1 handoff, and ruled by its freeze.)
````

## Appendix F — `docs/state.md`

````markdown
# State

*Rewritten in place. Kept to one page. `scripts/state-page.cs` rewrites the slice stages and the ledger; the rest is rewritten by hand.*

## Box

Box 2 of three: seven sessions. Deliverable: chapter 1 built end to end, and sealed product stocked and sold at the counter, with every slice's specs green.

Box 1 closed on 2026-12-08 with its deliverable, the first slice built with its specs green, and all five of its good states met.

## Plan: box 2's good states, cut from the bottom

1. Box 1's close written into the repo, with the NuGet check and the state-page rewrite as scripts. Box 2, pass 1.
2. Sell a single built, with its specs green.
3. See the shelf built, with its specs green.
4. See today's sales built, with its specs green. Chapter 1 then runs from shelf to counter sale.
5. Sealed product researched, modelled on the canvas and declared in code, with its specs pending.
6. Sealed product's slices built, with their specs green.

## Ledger

| Box | Session | Date | Outcome |
|---|---|---|---|
| 1 | 1 | 2026-12-08 | The PR 1 merge, the pass 2 handoff and pass 2: good state 2 |
| 1 | 2 | 2026-12-08 | The charter cards and pass 3: good state 3 |
| 1 | 3 | 2026-12-08 | The modelling session and the pass 4 handoff |
| 1 | 4 | 2026-12-08 | Pass 4, the pass 5 handoff and pass 5: good states 4 and 5 |
| 1 | 5 | 2026-12-08 | The retrospective, as box 1's close |

## Open items

| Item | Trigger |
|---|---|
| CritterWatch 2.0.0-alpha.1 | Its next release; the Critter Stack pins move with it |
| WolverineFx 7.0.0-rc.1 and Marten 10.0.0-rc.3 | Move with CritterWatch |
| WolverineFx.Marten and WolverineFx.Postgresql, not yet pinned | A project first needs them; they ride the CritterWatch train |
| The PostgreSQL image, `postgres:19.0` | Its next patch or major release; moving it is a ruled step |
| `docs/constraints.md`, carried from Erik's guide | Erik shares the guide |

## Slice stages

Chapter 1, a single from shelf to counter sale. Stock singles is built first, on Marten alone. Sealed product's slices are added when they are modelled.

| Slice | Spec class | Stage |
|---|---|---|
| Stock singles | `StockSinglesSpecs` | Green |
| See the shelf | `ShelfListingSpecs` | Declared |
| Sell a single | `SellSingleSpecs` | Declared |
| See today's sales | `TodaysSalesSpecs` | Declared |

## Pinned list

Empty.
````

## Appendix G — `docs/tooling-triggers.md`

````markdown
# Tooling triggers

Candidate skills and scripts for work the coordinator repeats. Each comes to Erik as a card once its trigger fires. A row whose trigger has fired, and that stays by hand on a ruling, is marked due.

Built so far: the NuGet check, `scripts/nuget-check.cs`, and the state-page rewrite, `scripts/state-page.cs`, both in box 2, pass 1.

| Tool | Trigger | Status |
|---|---|---|
| Merge on a yes: squash-merge a pull request after Erik's yes, keep the generated footer out of the commit message, and confirm the commit on `main` | Done by hand a third time | Due; by hand, by the look-over thread |
| Strip the footer the cloud GitHub tool adds to a pull request body | Done by hand a third time | Not fired |
| Start a pass: one implementing thread works a frozen handoff on its branch and opens a pull request | Done by hand a third time | Due; by hand |
| Look-over: rerun the commands a handoff names, compare them with the report, and say merge or hold | Done by hand a third time | Due; by hand |
````

## Appendix H — `scripts/nuget-check.cs`

````csharp
// The NuGet check: each pin in Directory.Packages.props against the newest versions on NuGet,
// and each floor a pinned package declares on another pinned package against that package's pin.
// Run at the repo root: dotnet run scripts/nuget-check.cs
// Exit code: 0 when every floor is met, 1 when a pin is under a floor, 2 when NuGet or the file cannot be read.
// It changes nothing: moving a pin is a ruled step.
// A floor is the lower bound of the range a package declares, read as inclusive; an upper bound is not checked.
// Pins are looked up as written, so they are written in NuGet's normal form, such as 1.0.0 rather than 1.0.

using System.Text.Json;
using System.Xml.Linq;

const string Feed = "https://api.nuget.org/v3-flatcontainer";
const string PinsFile = "Directory.Packages.props";

try
{
    var pins = XDocument.Load(PinsFile)
        .Descendants("PackageVersion")
        .Select(e => (Id: (string)e.Attribute("Include")!, Version: (string)e.Attribute("Version")!))
        .ToList();

    using var http = new HttpClient();
    http.DefaultRequestHeaders.UserAgent.ParseAdd("CritterCards-nuget-check");

    Console.WriteLine("Pins against NuGet (newest of every version NuGet holds, listed or not)");
    foreach (var (id, pin) in pins)
    {
        var versions = await Versions(http, id);
        var newest = versions.Max(SemVer.Comparer)!;
        var stable = versions.Where(v => !v.Contains('-')).Max(SemVer.Comparer) ?? "none";
        var verdict = SemVer.Compare(pin, newest) >= 0 ? "pin is newest" : "pin is behind";
        Console.WriteLine($"  {id} {pin}: newest {newest}, newest stable {stable}; {verdict}");
    }

    Console.WriteLine();
    Console.WriteLine("Floors the pinned packages declare on each other");
    var pinned = pins.ToDictionary(p => p.Id, p => p.Version, StringComparer.OrdinalIgnoreCase);
    var unmet = 0;
    foreach (var (id, pin) in pins)
    {
        var floors = (await Floors(http, id, pin))
            .Where(f => pinned.ContainsKey(f.Id))
            .Distinct()
            .OrderBy(f => f.Id, StringComparer.OrdinalIgnoreCase)
            .ThenBy(f => f.Floor, SemVer.Comparer);
        foreach (var (depId, floor) in floors)
        {
            var depPin = pinned[depId];
            var met = SemVer.Compare(depPin, floor) >= 0;
            if (!met) unmet++;
            Console.WriteLine($"  {id} {pin} needs {depId} >= {floor}: pinned {depPin}, {(met ? "met" : "NOT MET")}");
        }
    }

    Console.WriteLine();
    Console.WriteLine(unmet == 0 ? "Every floor is met." : $"{unmet} floor(s) not met.");
    return unmet == 0 ? 0 : 1;
}
catch (Exception e) when (e is HttpRequestException or TaskCanceledException or IOException
    or JsonException or KeyNotFoundException or System.Xml.XmlException)
{
    Console.Error.WriteLine($"Could not finish the check: {e.Message}");
    return 2;
}

static async Task<List<string>> Versions(HttpClient http, string id)
{
    var json = await http.GetStringAsync($"{Feed}/{id.ToLowerInvariant()}/index.json");
    using var doc = JsonDocument.Parse(json);
    return doc.RootElement.GetProperty("versions").EnumerateArray().Select(v => v.GetString()!).ToList();
}

static async Task<List<(string Id, string Floor)>> Floors(HttpClient http, string id, string version)
{
    var lower = id.ToLowerInvariant();
    var nuspec = XDocument.Parse(
        await http.GetStringAsync($"{Feed}/{lower}/{version.ToLowerInvariant()}/{lower}.nuspec"));
    return nuspec.Descendants()
        .Where(e => e.Name.LocalName == "dependency")
        .Select(e => ((string)e.Attribute("id")!, LowerBound((string?)e.Attribute("version") ?? "")))
        .Where(f => f.Item2.Length > 0)
        .ToList();
}

// A NuGet range such as "1.2.0", "[1.2.0, )" or "[1.2.0]" has its floor before the comma.
static string LowerBound(string range) =>
    range.Trim().TrimStart('[', '(').Split(',')[0].TrimEnd(']', ')').Trim();

// NuGet's version order, which is semantic versioning 2.0 with labels compared ignoring case: build metadata
// is ignored, numbers compare as numbers, and a prerelease comes before its release.
static class SemVer
{
    public static readonly IComparer<string> Comparer = Comparer<string>.Create(Compare);

    public static int Compare(string? a, string? b)
    {
        if (a is null || b is null) return a is null ? (b is null ? 0 : -1) : 1;
        var (coreA, preA) = Split(a);
        var (coreB, preB) = Split(b);

        var numsA = coreA.Split('.');
        var numsB = coreB.Split('.');
        for (var i = 0; i < Math.Max(numsA.Length, numsB.Length); i++)
        {
            var c = Number(numsA, i).CompareTo(Number(numsB, i));
            if (c != 0) return c;
        }

        if (preA.Length == 0 && preB.Length == 0) return 0;
        if (preA.Length == 0) return 1;
        if (preB.Length == 0) return -1;

        var idsA = preA.Split('.');
        var idsB = preB.Split('.');
        for (var i = 0; i < Math.Min(idsA.Length, idsB.Length); i++)
        {
            var isNumA = long.TryParse(idsA[i], out var nA);
            var isNumB = long.TryParse(idsB[i], out var nB);
            var c = (isNumA, isNumB) switch
            {
                (true, true) => nA.CompareTo(nB),
                (true, false) => -1,
                (false, true) => 1,
                _ => string.CompareOrdinal(idsA[i].ToLowerInvariant(), idsB[i].ToLowerInvariant()),
            };
            if (c != 0) return c;
        }
        return idsA.Length.CompareTo(idsB.Length);
    }

    private static (string Core, string Pre) Split(string version)
    {
        var plain = version.Split('+')[0];
        var dash = plain.IndexOf('-');
        return dash < 0 ? (plain, "") : (plain[..dash], plain[(dash + 1)..]);
    }

    private static long Number(string[] parts, int i) =>
        i < parts.Length && long.TryParse(parts[i], out var n) ? n : 0;
}
````

## Appendix I — `scripts/state-page.cs`

````csharp
// The state-page rewrite: sets one row of the slice stages table, or adds one session to the ledger,
// in docs/state.md. It touches nothing else on the page; the rest is rewritten by hand.
// Run at the repo root:
//   dotnet run scripts/state-page.cs -- stage "<slice>" "<stage>" [<spec class>]
//   dotnet run scripts/state-page.cs -- ledger <box> <yyyy-MM-dd> "<outcome>"
// Put --file <path> first to rewrite another copy of the page.
// Exit code: 0 when the page was rewritten or already said so, 1 when the request is refused.
// A refused request leaves the page as it was. It does not check the order of stages, so a stage can be set back
// to correct a mistake; nor does it check a box against the cap.

using System.Globalization;

string[] Stages = ["Modelled", "Declared", "Handed off", "Green"];

var path = "docs/state.md";
var rest = args.ToList();
if (rest.Count >= 2 && rest[0] == "--file")
{
    path = rest[1];
    rest = rest[2..];
}

try
{
    if (!File.Exists(path)) throw new Refusal($"There is no page at {path}.");
    var text = File.ReadAllText(path);
    var newline = text.Contains("\r\n") ? "\r\n" : "\n";
    var lines = text.Split(newline).ToList();

    var (heading, table) = rest switch
    {
        ["stage", var slice, var stage] => ("## Slice stages", SetStage(lines, slice, stage, null)),
        ["stage", var slice, var stage, var specClass] => ("## Slice stages", SetStage(lines, slice, stage, specClass)),
        ["ledger", var box, var date, var outcome] => ("## Ledger", AddSession(lines, box, date, outcome)),
        _ => throw new Refusal(
            "Usage: stage \"<slice>\" \"<stage>\" [<spec class>], or ledger <box> <yyyy-MM-dd> \"<outcome>\"."),
    };

    File.WriteAllText(path, string.Join(newline, lines));
    Console.WriteLine(heading);
    foreach (var line in table) Console.WriteLine(line);
    return 0;
}
catch (Refusal refusal)
{
    Console.Error.WriteLine($"Refused: {refusal.Message}");
    return 1;
}
catch (Exception e) when (e is IOException or UnauthorizedAccessException)
{
    Console.Error.WriteLine($"Refused: the page could not be read or written: {e.Message}");
    return 1;
}

List<string> SetStage(List<string> lines, string slice, string stage, string? specClass)
{
    if (!Stages.Contains(stage))
        throw new Refusal($"\"{stage}\" is not a stage. The stages are {string.Join(", ", Stages)}.");
    Cell(slice, "A slice");
    if (specClass is not null) Cell(specClass, "A spec class");

    var (start, end) = Table(lines, "## Slice stages");
    for (var i = start + 2; i < end; i++)
    {
        var cells = Cells(lines[i]);
        if (cells[0] != slice) continue;
        if (specClass is not null && cells[1].Trim('`') != specClass)
            throw new Refusal($"The spec class for {slice} is {cells[1]}, not `{specClass}`.");
        lines[i] = Row(cells[0], cells[1], stage);
        return lines[start..end];
    }

    if (specClass is null)
        throw new Refusal($"There is no row for {slice}. Give its spec class to add one.");
    lines.Insert(end, Row(slice, $"`{specClass}`", stage));
    return lines[start..(end + 1)];
}

List<string> AddSession(List<string> lines, string box, string date, string outcome)
{
    if (!int.TryParse(box, NumberStyles.None, CultureInfo.InvariantCulture, out var boxNumber) || boxNumber < 1)
        throw new Refusal($"\"{box}\" is not a box number.");
    if (!DateOnly.TryParseExact(date, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
        throw new Refusal($"\"{date}\" is not a date in the form yyyy-MM-dd.");
    Cell(outcome, "An outcome");

    var (start, end) = Table(lines, "## Ledger");
    var boxCell = boxNumber.ToString(CultureInfo.InvariantCulture);
    var session = lines[(start + 2)..end].Count(row => Cells(row)[0] == boxCell) + 1;
    lines.Insert(end, Row(boxCell, session.ToString(CultureInfo.InvariantCulture), date, outcome));
    return lines[start..(end + 1)];
}

// The table under a heading: the index of its header row, and the index just past its last row.
(int Start, int End) Table(List<string> lines, string heading)
{
    var at = lines.IndexOf(heading);
    if (at < 0) throw new Refusal($"The page has no \"{heading}\" heading.");
    var start = lines.FindIndex(at + 1, line => line.StartsWith('|') || line.StartsWith("## "));
    if (start < 0 || !lines[start].StartsWith('|') || start + 1 >= lines.Count || !lines[start + 1].StartsWith("|---"))
        throw new Refusal($"There is no table under \"{heading}\".");
    var end = start + 2;
    while (end < lines.Count && lines[end].StartsWith('|')) end++;
    return (start, end);
}

static string[] Cells(string row) => row.Trim().Trim('|').Split('|').Select(c => c.Trim()).ToArray();

static string Row(params string[] cells) => $"| {string.Join(" | ", cells)} |";

static void Cell(string value, string what)
{
    if (string.IsNullOrWhiteSpace(value) || value.Contains('|') || value.Contains('`') || value.Contains('\n')
        || value != value.Trim())
        throw new Refusal($"{what} must be one line of text, with no \"|\" or \"`\" and no space at either end.");
}

sealed class Refusal(string message) : Exception(message);
````

---

## Report skeleton

The pass writes `docs/handoffs/box-2-pass-1-report.md` in this form. Plan and Projected spend are committed before the work starts; the rest is written after it.

````markdown
# Box 2 · pass 1 — report

## Plan

1. <Each step, in order.>

## Projected spend

- **Wall-clock:** <estimate>
- **Compute:** <estimate>
- **Erik's attention:** <estimate>
- **Context and tokens:** <estimate>
- **The record:** <files, commits, pull requests>
- **Scope:** <what the pass touches>
- **Account usage:** <estimate>

## Task

<What was done, with commits.>

## Role

<How the role was kept.>

## Context

<What the context held, and anything in it that turned out not to be true.>

## Constraints

<How each constraint was kept.>

## Summary

### Verified

1. **<Check name>.** <One line on the result.>

```text
$ <command>
<full output>
$ echo $?
<its exit code, where the check names one>
```

### Deviations

1. <One departure, or one choice the handoff left open, and why.>

### Spent against projected

- **Wall-clock:** <actual, against projected>
- **Compute:** <actual, against projected>
- **Erik's attention:** <actual, against projected>
- **Context and tokens:** <actual, against projected>
- **The record:** <actual, against projected>
- **Scope:** <actual, against projected>
- **Account usage:** <actual, against projected>
````
