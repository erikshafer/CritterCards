# The Event Model

CritterCards was modelled with Event Modeling before any of it was built: each chapter's screens, commands, events and views laid out in slices along a timeline, on a canvas. This folder holds that model.

![The whole Event Model, one row for each slice](event-model.svg)

## The chapters

| Chapter | Drawing | Slices, specs and open questions |
|---|---|---|
| 1, a single, from shelf to counter sale | [`chapter-1.svg`](chapter-1.svg) | [`chapter-1.md`](chapter-1.md) |
| 2, sealed product, from shelf to counter sale | [`chapter-2.svg`](chapter-2.svg) | [`chapter-2.md`](chapter-2.md) |
| 3, trade-ins, from a customer's stack to the shelf | [`chapter-3.svg`](chapter-3.svg) | [`chapter-3.md`](chapter-3.md) |
| 4, a tournament, from the calendar to its prizes | [`chapter-4.svg`](chapter-4.svg) | [`chapter-4.md`](chapter-4.md) |

## How to read it

Each chapter's drawing reads left to right, as time runs, one column for each slice. Its three lanes are the clerk's screen, the command or view, and the events. The whole model above turns that on its side so that it fits a page: time runs down, one row for each slice.

- **White** is a clerk's screen.
- **Gray**, with six sides, is an automation: a step the shop takes by itself, with no clerk.
- **Blue** is a command.
- **Orange** is an event.
- **Green** is a view.

An arrow runs from a screen to the command it sends, from a command to the events it records, from an event to the views it changes, and from a view to the screen that shows it. A dashed arrow is an event that takes something off a view, such as a sale taking a copy off the shelf. A slice that a later chapter changes appears again in that chapter under its own number, such as 4 · See today's sales, with sealed.

Each slice's label gives its stage, as [`docs/state.md`](../state.md) does. Each chapter's page lists every slice's screen, command or view and events, then its specs, given, when and then, and ends with the open questions the modelling raised and how each was ruled.

## Where it comes from

The canvas, a board kept outside the repo, stays the model's source. [`board.json`](board.json) is a snapshot of its elements: each block, label, slice and arrow, with its place on the board, one element a line, so that a diff shows what the canvas changed. Everything else in this folder is drawn from that snapshot by [`scripts/event-model.cs`](../../scripts/event-model.cs), and none of it is edited by hand.

When a retrospective's thread brings the canvas in line with what was built, it also exports the canvas's elements, takes a new snapshot and draws the model again, at the repo root:

```sh
dotnet run scripts/event-model.cs -- snapshot <export file>
```

The export is the canvas's `elements` collection, one document a line, each with its id and data. To draw again from the snapshot as it is, after a change to the script:

```sh
dotnet run scripts/event-model.cs -- render
```
