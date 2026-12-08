# Box 1 · pass 3 — the charter, written down

*Drafted 2026-12-08 after the charter cards and one independent read, and frozen when it merges to `main` on Erik's yes. Not edited after that; a revised handoff is a new file. Branch: `box-1/pass-3-charter`. Base: `main` at the commit that adds this file. What `AGENTS.md` and `docs/rulings.md` say stands; this handoff names only how its pass differs.*

## Task

Write the charter rulings of 2026-12-08 into the repo, by placing the nine files this handoff's appendices give. This pass is mechanical: every word it places is given below.

**First:** commit `docs/handoffs/box-1-pass-3-report.md` holding only `## Plan` and `## Projected spend` (the seven currencies the glossary's "Spend" names).

**Then place the files.** Each appendix holds one file's full text, between a line of four backticks with a language tag and the next line of four backticks. Place each with the command below, run at the repo root as a shell command at the prompt, with `X` the appendix letter and `FILE` the file's path. This pass writes no script file.

```sh
awk -v h="## Appendix X " 'index($0,h)==1{f=1;next} f&&/^````/{if(o)exit;o=1;next} f&&o{print}' docs/handoffs/box-1-pass-3.md > FILE
```

| Appendix | File | Change |
|---|---|---|
| A | `AGENTS.md` | One line added under Skills |
| B | `docs/charter.md` | Every section written |
| C | `docs/rulings.md` | Fifteen entries appended |
| D | `docs/glossary.md` | Twenty-two terms added; Look-over and Stage reworded |
| E | `docs/state.md` | Rewritten |
| F | `docs/cut-list.md` | One row |
| G | `docs/tooling-triggers.md` | One line of text and six rows |
| H | `Directory.Packages.props` | The Marten pin added |
| I | `LICENSE` | New: the MIT licence |

Commit them in one or more commits, staging by path.

**Done when.** Checks 1 to 4 are commands. Paste each command and its full output into the report's Verified, as the charter's Oracle now requires. Checks 5 and 6 are for the look-over to judge.

1. `git diff --name-only main...HEAD` prints exactly these ten paths, and nothing else: `AGENTS.md`, `Directory.Packages.props`, `LICENSE`, `docs/charter.md`, `docs/cut-list.md`, `docs/glossary.md`, `docs/handoffs/box-1-pass-3-report.md`, `docs/rulings.md`, `docs/state.md`, `docs/tooling-triggers.md`.
2. `sha256sum AGENTS.md docs/charter.md docs/rulings.md docs/glossary.md docs/state.md docs/cut-list.md docs/tooling-triggers.md Directory.Packages.props LICENSE` prints exactly the hashes below. A mismatch means the file is not its appendix; it is a stop, not a fix by hand.

```text
8cc65349a3b0fdffb00624ba9305cb669308dea19173e053777ca9e784168889  AGENTS.md
ea95b001f16e831983a439f734127636235d1612a829a536f04b18b29bcf2bbb  docs/charter.md
d5a228bde153fb218ed9ba768b191ca03c11c7de3481caa3197bc0b5e044d2a7  docs/rulings.md
ea6faa0ec33ce8f54424554a145ee9a994c0c036a634b64c62c7f798b64b29ad  docs/glossary.md
03a91dde4b1d244de586ac350eae1ba2dbe118a939f4a4bebfe755d6638bb5a4  docs/state.md
b5605194b76f876860923c76fd193d87afab350fb4030b109b48315be01cd7dd  docs/cut-list.md
9d513536a5b6ae9d1033c372efaf41de028f877ab44fe3e3048d013665da2c2c  docs/tooling-triggers.md
ec765c33ed7bb8082df520a52eea309afef2c655f64bd9988e1f54f5abf6de34  Directory.Packages.props
f12ee774d589d256928bbc50ed1c970cdd66c7b1930e0a49d15c1dbac1ed4cb2  LICENSE
```

3. `dotnet build CritterCards.slnx` exits 0.
4. `curl -s https://api.nuget.org/v3-flatcontainer/marten/index.json | grep -o '"10.0.0-rc.3"'` prints `"10.0.0-rc.3"`, and `curl -s https://api.nuget.org/v3-flatcontainer/critterwatch/2.0.0-alpha.1/critterwatch.nuspec | grep 'id="Marten"'` prints dependency lines whose version is `10.0.0-rc.3`.
5. The report is complete. After `## Projected spend` come this handoff's four headings (Task, Role, Context, Constraints) with what was done under each, then `## Summary` with exactly `### Verified`, `### Deviations` and `### Spent against projected`. Verified holds checks 1 to 4, each as its command and output. Formatting this handoff does not specify (blank lines, commit messages, the pull request's title) is not a deviation.
6. A pull request is open from the branch to `main`. Its body is the report's Summary.

## Role

You are writing down what Erik ruled, for an owner who has already ruled it. Every word is given. Place it, check it, and report anything that did not go as written. Do not reword, reorder or improve anything in the appendices; if a line looks wrong, place it as written and say so in a numbered deviation.

## Context

- Why this pass: box 1's third good state on `docs/state.md` is "Charter ruled on cards". Erik ruled fifteen cards in the coordinator's thread on 2026-12-08. Appendix C lists each ruling, and its first entry rules that a pass writes them into the repo.
- Not in this pass: `docs/constraints.md` stays as it is. It is carried from Erik's guide, which no session has yet. Two questions from the cards are also still open: how trade-ins fit the ruling "in-store selling only", and whether preorders and events are parked. Appendix E lists all three as open items; this pass settles none of them.
- The Marten pin follows the ruling that the store's pin is the version the pinned CritterWatch release was cut from, read the way WolverineFx was pinned: the floor CritterWatch 2.0.0-alpha.1 declares, 10.0.0-rc.3. Checked on NuGet on 2026-12-08; check 4 confirms it again. Newer Marten and WolverineFx release candidates are on NuGet. They move no pin.
- No project is in the solution, so the new pin is referenced by nothing yet. Check 3 only shows that the props file still builds.
- From pass 1's report, still true: the cloud environment's GitHub tool appends a "Generated by Claude Code" footer to every pull request body it writes, and its git identity is `Claude <noreply@anthropic.com>`. Neither is a deviation. Do not work around them. The coordinator keeps the footer out of the squash commit, and the squash merge carries Erik's name.

## Constraints

- Touch nothing this handoff does not name. No project, no package reference, no CI workflow, no skill, no `.claude/` folder, no change to `README.md` or `docs/constraints.md`.
- Use no skill.
- Do not edit this file. Do not merge. Commit messages and the pull request body carry no AI attribution.
- Every departure from this handoff, and every choice it left open, is one numbered deviation in the report.
- Stop clause: if a check cannot run at all (no SDK, no route to NuGet), or a hash does not match after placing a file with the command above, stop. Finish the report's Summary with what you found, push the branch and open the pull request, so the stop arrives as a report.

---

## Appendix A — `AGENTS.md`

````markdown
# CritterCards

A reference project for the JasperFx Critter Stack: a trading-card shop's in-store system, modelled with Event Modeling and built one slice at a time.

This file holds only what is always true. Everything else is under `docs/`. Read `docs/state.md` first. `CLAUDE.md` holds one line that imports this file.

## Who does what

- **Erik** rules on every decision, owns the EC of every skill, and says yes to merges and to anything that cannot be undone.
- **The coordinator** reads the repo, drafts cards, plans and handoffs, starts each pass as an implementing thread, runs `git` and `gh`, and looks finished work over. It writes code itself only when Erik asks.
- **An implementing thread** works one frozen handoff on its own branch, opens a pull request and writes the report. It never merges, never edits the handoff, and touches nothing the handoff does not name.

## Where things are

| File | Holds |
|---|---|
| `docs/state.md` | Where the project stands |
| `docs/charter.md` | Why, scope and exit |
| `docs/constraints.md` | The process rules |
| `docs/rulings.md` | Every ruling, one entry each |
| `docs/cut-list.md` | Parked items and their triggers |
| `docs/glossary.md` | Every term a rule, a handoff or a skill uses |
| `docs/tooling-triggers.md` | Tools not yet built or adopted, each with its trigger |
| `docs/handoffs/` | Frozen handoffs and their reports |

## Decisions

- Every decision goes to Erik as a card: one question, two to four options, the recommended one first, each defended against each alternative, plus "something else".
- Before any non-trivial step, name its cost and a cheaper alternative.
- Never attribute a verdict to Erik that he did not state.
- A term used in a rule, a handoff or a skill is defined in `docs/glossary.md`, or it is not used.

## Versions

- The SDK is pinned in `global.json`. Package versions are pinned in `Directory.Packages.props` and nowhere else.
- Moving a pin is a ruled step. Check versions on NuGet, not from memory.

## Git

- Commit on Erik's yes, staging by path. A frozen handoff is that yes for commits and pushes on its own pass's branch. Merge only on a yes that names the pull request.
- Squash merges only. No force-push. No history rewrite.
- Commit messages and pull request bodies carry no AI attribution.

## Scripts

- **C# by default.** A script is one `.cs` file run with `dotnet run`, on the SDK that `global.json` pins.
- **Python on a named reason.** Use Python only when the script is small and simple enough that a cold build is not worth it, or when the task plainly fits Python better. State the reason in the script's first comment line.
- **No packages unless needed.** A script uses only what ships with .NET or Python. If one truly needs a NuGet or pip package, ask first, then name the package and the reason in the script's first comment lines.
- If it is unclear which applies, ask before writing the script.

## Skills

- A skill brought into the repo sets `disable-model-invocation: true` and is triaged before any EC is written for it.
- A pass uses no skill its handoff does not name.
- The coordinator runs a skill only when Erik's message names it.

## Stops

- Stop and ask when a rule would be broken, when something required is missing, or when a result contradicts the task.
- A check that cannot run goes back to the coordinator. It is not worked around.
````

## Appendix B — `docs/charter.md`

````markdown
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
````

## Appendix C — `docs/rulings.md`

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
````

## Appendix D — `docs/glossary.md`

````markdown
# Glossary

- **Archive.** One of the closed projects: CritterMart, CritterBids or CritterCab.
- **Bounded context.** A part of a domain with its own model and its own language, kept apart from the other parts. The term comes from domain-driven design; the archives use it.
- **Box.** A timebox counted in sessions. It has a session count, a good state named for each item, and one deliverable. It is cut, never extended.
- **Canvas.** The board the Event Model is drawn on.
- **Cap.** The most boxes CritterCards may spend. Ruled when box 1 closes.
- **Card.** One decision put to Erik: one question, two to four options, the recommended one first.
- **Chapter.** A run of slices that tells one part of the shop's story in the Event Model.
- **CI.** Checks that GitHub runs on each pull request, from a workflow in the repo.
- **Coordinator.** The Claude project conversation that plans the work, starts each pass and looks it over.
- **Counter sale.** A sale to a customer in the shop.
- **Cut list.** The parked items, each with its trigger, kept in `docs/cut-list.md`.
- **Declared.** The second stage of a slice: it is in code, with its specs pending.
- **Deviation.** One departure from a handoff, or one choice the handoff left open, numbered in the report.
- **EC.** Evaluation Criteria: the quality bar for a skill's output, owned by Erik.
- **Event store.** Where events are kept: Marten on PostgreSQL. Earlier rulings call it the store. "In-store" and "store credit" mean the shop, not the event store.
- **Exit.** The point at which CritterCards is done. The charter names it.
- **Experience brief.** One page per archive, kept in `docs/brief/`, in two parts: domain facts, then past design choices. Box 1's second good state.
- **Floor.** The lowest version of another package that a package declares it needs.
- **Footing.** The first pass: the rules file, the governing docs, the state page, the pins and an empty solution.
- **Game.** One of the fictional card games the shop sells. The games are named in the modelling session.
- **Good state.** A point where the work can stop and still be worth having. A box names its good states before the work starts.
- **Green.** The fourth stage of a slice: its specs pass.
- **Handed off.** The third stage of a slice: it is in a frozen handoff.
- **Handoff.** The frozen instructions one pass works from, kept in `docs/handoffs/`.
- **Implementing thread.** A separate session that works one handoff on its own branch.
- **Look-over.** The coordinator's check of a finished pass against its handoff's "Done when". It reruns the commands the handoff names, and ends in merge or hold.
- **Model invocation.** Claude loading a skill by its own choice, because a request seems to match it. `disable-model-invocation: true` turns it off.
- **Modelled.** The first stage of a slice: it is on the canvas.
- **Modelling session.** The session that models the first chapter on the canvas: box 1's fourth good state.
- **Oracle.** What says whether work is right. The charter names it.
- **Pass.** One implementing thread's work on one handoff.
- **Pin.** An exact version, written in one place.
- **Pinned list.** Things that came up mid-box, one line each on the state page. It has nothing to do with version pins.
- **Report.** What a pass writes back: its plan and projected spend, written before the work; then what was done under each of the handoff's headings; then a summary of what was verified, what deviated and what was spent.
- **Ruling.** Erik's decision, recorded as one entry in `docs/rulings.md`.
- **Sealed product.** Unopened packs, boxes and decks, sold as they came from the maker.
- **Session.** One sitting of Erik's attention with a stated outcome. An unattended run does not count; reviewing it does.
- **Single.** One card sold by itself.
- **Skill.** A folder of instructions, with a `SKILL.md`, that Claude can load to do one kind of task.
- **Slice.** One unit of the Event Model that is specified, built and checked by itself. Its exact shape is set in the modelling session.
- **Spec.** A test, written before the code, that states what a slice must do.
- **Spend.** What a step costs, in seven currencies: wall-clock time, compute, Erik's attention, context and tokens, the record (what gets written to the repo), scope, and account usage (what it draws from the Claude plan).
- **Stage.** How far one slice has got: Modelled, Declared, Handed off or Green, in that order.
- **Store credit.** Value the shop owes a customer, to be spent in the shop.
- **Trade-in.** The shop buying cards from a customer, for cash or store credit.
- **Triage.** One row per skill, saying what it is for and Erik's verdict on it, written before any EC. Where the triage file lives is set when the first skill comes in.
- **Trigger.** The named event that reopens a parked item or moves a pin.
- **Verified.** The part of a report's summary that gives each check its handoff names, as the command and its output.
````

## Appendix E — `docs/state.md`

````markdown
# State

*Rewritten in place. Kept to one page.*

## Box

Box 1: seven sessions. Deliverable: the first slice built, with its specs green.

## Plan: box 1's good states, cut from the bottom

1. Footing: rules file, governing docs, state page, pins, and an empty solution that builds. Done 2026-12-08.
2. Experience brief: one page per archive, in two parts (domain facts, then past design choices). Done 2026-12-08.
3. Charter ruled on cards. Ruled 2026-12-08, and written into the repo by pass 3.
4. First chapter modelled on a canvas and declared in code, with its specs pending.
5. First slice built from a frozen handoff, with its specs green.

## Ledger

| Session | Date | Outcome |
|---|---|---|

## Open items

| Item | Trigger |
|---|---|
| CritterWatch 2.0.0-alpha.1 | Its next release; the Critter Stack pins move with it |
| WolverineFx 7.0.0-rc.1 and Marten 10.0.0-rc.3 | Move with CritterWatch |
| WolverineFx.Marten and WolverineFx.Postgresql, not yet pinned | A project first needs them; they ride the CritterWatch train |
| `docs/constraints.md`, carried from Erik's guide | Erik shares the guide |
| How trade-ins fit the ruling "in-store selling only" | Erik's word |
| Whether preorders and events are parked | Erik's word |
| The cap | Box 1 closes |
| The games' names | The modelling session |
| The sessions box 1 has spent, for the ledger | Erik's count |

## Slice stages

Stages: Modelled, Declared, Handed off, Green. No slice yet.

## Pinned list

Empty.
````

## Appendix F — `docs/cut-list.md`

````markdown
# Cut list

| Item | Parked on | Trigger |
|---|---|---|
| The Burrow, as the shop's name | 2026-12-08 | A v2 of CritterCards, or a version lifted for a particular audience, such as a conference or a user group |
````

## Appendix G — `docs/tooling-triggers.md`

````markdown
# Tooling triggers

Candidate skills and scripts for work the coordinator repeats. Each comes to Erik as a card once its trigger fires.

| Tool | Trigger |
|---|---|
| A script that rewrites `docs/state.md` | The page has been rewritten by hand a third time |
| Merge on a yes: squash-merge a pull request after Erik's yes, keep the generated footer out of the commit message, and confirm the commit on `main` | Done by hand a third time |
| Strip the footer the cloud GitHub tool adds to a pull request body | Done by hand a third time |
| Start a pass: one implementing thread works a frozen handoff on its branch and opens a pull request | Done by hand a third time |
| Look-over: rerun the commands a handoff names, compare them with the report, and say merge or hold | Done by hand a third time |
| NuGet check: compare the pins with the latest versions on NuGet and with the floors each pinned package declares, for a pin card or a pin move | Done by hand a third time |
````

## Appendix H — `Directory.Packages.props`

````xml
<Project>
  <PropertyGroup>
    <ManagePackageVersionsCentrally>true</ManagePackageVersionsCentrally>
  </PropertyGroup>
  <ItemGroup>
    <PackageVersion Include="CritterWatch" Version="2.0.0-alpha.1" />
    <PackageVersion Include="Wolverine.CritterWatch" Version="2.0.0-alpha.1" />
    <PackageVersion Include="WolverineFx" Version="7.0.0-rc.1" />
    <PackageVersion Include="WolverineFx.Bobcat" Version="7.0.0-rc.1" />
    <PackageVersion Include="Marten" Version="10.0.0-rc.3" />
    <PackageVersion Include="Bobcat" Version="1.3.5" />
    <PackageVersion Include="Alba" Version="9.0.0" />
  </ItemGroup>
</Project>
````

## Appendix I — `LICENSE`

````text
MIT License

Copyright (c) 2026 Erik Shafer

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
