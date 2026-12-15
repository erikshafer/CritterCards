# Contributing

Thanks for taking a look at CritterCards. It is a reference project with one maintainer, built in small, ruled steps, so the most useful contributions are questions, ideas and reports of anything that looks wrong.

## Issues first

- **A bug:** something the shop does that a spec or a ruling says it shouldn't, a spec that fails on a clean clone, or a doc that no longer matches the code. Use the bug report form.
- **An idea or a question:** a Critter Stack idiom the repo could show better, a slice the shop is missing, or why something was built the way it was. Use the idea or question form. Many "why" questions are already answered in [`docs/rulings.md`](docs/rulings.md), and many "why not" ones in [`docs/cut-list.md`](docs/cut-list.md), where every parked item has the trigger that would bring it back.

## Pull requests

Open an issue before a pull request, and wait for a yes on it. The repo moves through boxes, handoffs and passes (see [`docs/charter.md`](docs/charter.md) and [`docs/state.md`](docs/state.md)), and every change is ruled before it is made, so an unplanned pull request may be closed even when it is good. A fix to a typo or a broken link is welcome without an issue.

When a pull request is welcome:

- Keep it to one change, on its own branch from `main`.
- Write the spec first. A slice's specs are the measure of whether it works, and each spec class names its slice with `[BobcatSlice]`.
- Leave the pins alone unless the issue is about them. The SDK is pinned in [`global.json`](global.json) and every package version in [`Directory.Packages.props`](Directory.Packages.props), and nowhere else. Moving one is a ruled step.
- Use a term the way [`docs/glossary.md`](docs/glossary.md) defines it.
- Pull requests are squash-merged.

## Build it and run the specs

You need the .NET SDK that `global.json` pins, exactly, and Docker running. Then, at the repo root:

```sh
dotnet build CritterCards.slnx
dotnet test --solution CritterCards.slnx
```

The specs start PostgreSQL in a container and remove it when the run ends. Read the run's `total:` and `succeeded:` lines as well as its exit code. CI runs the same two commands on every pull request.

## Conduct

Everyone taking part is expected to follow the [Code of Conduct](CODE_OF_CONDUCT.md). Report a security problem privately, as [SECURITY.md](SECURITY.md) says, not in an issue.
