# Box 1 · pass 3 — report

## Plan

1. Commit this file with only `## Plan` and `## Projected spend`.
2. Place the nine files, one per appendix (A to I), each with the handoff's `awk` command run at the repo root as a shell command at the prompt. No script file.
3. Run `sha256sum` on the nine files right after placing them. A mismatch is a stop.
4. Commit the nine files, staging by path.
5. Run checks 1 to 4 as the handoff gives them: `git diff --name-only main...HEAD`, `sha256sum`, `dotnet build CritterCards.slnx`, and the two `curl` checks against NuGet.
6. Finish this report, push the branch and open a pull request to `main` whose body is the Summary.

## Projected spend

- **Wall-clock:** about 15 to 30 minutes.
- **Compute:** one cloud container; one `dotnet build` of an empty solution; three HTTPS requests to NuGet.
- **Erik's attention:** one look-over of the pull request; no cards expected.
- **Context and tokens:** small. The handoff is read once; the appendices are placed by command, not retyped.
- **The record:** ten files on one branch (the nine in the handoff's table and this report); two or three commits; one pull request.
- **Scope:** exactly the handoff's nine files and this report.
- **Account usage:** one cloud thread's run on the Claude plan.

## Task

- **Report opening.** Committed this file with only `## Plan` and `## Projected spend` (commit `8535f3e`).
- **Files placed.** Each of the nine files was placed with the handoff's `awk` command, run at the repo root as a shell command at the prompt, one per appendix, A to I, in the table's order. No script file was written. `sha256sum` was run on all nine straight after placing them, and every hash matched the handoff's. The nine files were committed together in one commit, staged by path (commit `dfd7436`).
- **What changed,** read from `git diff main` after placing: `AGENTS.md` gains one line under Skills; `docs/charter.md` has all five sections written; `docs/rulings.md` gains fifteen entries; `docs/glossary.md` gains twenty-two terms, with Look-over and Stage reworded; `docs/state.md` is rewritten; `docs/cut-list.md` gains one row; `docs/tooling-triggers.md` gains one line of text and six rows; `Directory.Packages.props` gains the Marten pin; `LICENSE` is new. Each matches the handoff's table.
- **Checks 1 to 4** were run after the commit, as the handoff gives them. All four passed. Their commands and output are under Verified.

## Role

- Every word placed came from the appendices, by command. Nothing was reworded, reordered or added.
- No line in the appendices looked wrong. The counts in the handoff's table (twenty-two terms, fifteen entries, six rows) match what was placed.

## Context

- `docs/constraints.md` and `README.md` are unchanged. The three open items (constraints, trade-ins, preorders and events) are placed as Appendix E gives them; none is settled here.
- The Marten pin, 10.0.0-rc.3, was confirmed again on NuGet by check 4: the version is listed, and CritterWatch 2.0.0-alpha.1's nuspec declares it as its floor in both of its dependency groups.
- No project is in the solution, so the build restores nothing and the new pin is referenced by nothing.
- The cloud environment's git identity, `Claude <noreply@anthropic.com>`, authored both commits. The pull request body will carry the footer the cloud GitHub tool adds. Neither is a deviation, as the handoff says.

## Constraints

- Touched only the ten paths check 1 lists. No project, package reference, CI workflow, skill or `.claude/` folder was added.
- No skill was used. The handoff was not edited. Nothing was merged.
- Commit messages carry no AI attribution. See deviation 2.
- The stop clause did not fire: every check ran, and every hash matched.

## Summary

### Verified

1. **Paths.** Ten paths, exactly the handoff's list.

```text
$ git diff --name-only main...HEAD
AGENTS.md
Directory.Packages.props
LICENSE
docs/charter.md
docs/cut-list.md
docs/glossary.md
docs/handoffs/box-1-pass-3-report.md
docs/rulings.md
docs/state.md
docs/tooling-triggers.md
```

2. **Hashes.** All nine match the handoff's.

```text
$ sha256sum AGENTS.md docs/charter.md docs/rulings.md docs/glossary.md docs/state.md docs/cut-list.md docs/tooling-triggers.md Directory.Packages.props LICENSE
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

3. **Build.** Exit code 0, on SDK 11.0.100. The one warning is NuGet finding no project to restore, which is expected with no project in the solution. The SDK's first-run banner, printed before the build, is left out.

```text
$ dotnet build CritterCards.slnx; echo "exit code: $?"
  Determining projects to restore...
/usr/share/dotnet/sdk/11.0.100/NuGet.targets(200,5): warning : Unable to find a project to restore! [/home/user/CritterCards/CritterCards.slnx]

Build succeeded.

/usr/share/dotnet/sdk/11.0.100/NuGet.targets(200,5): warning : Unable to find a project to restore! [/home/user/CritterCards/CritterCards.slnx]
    1 Warning(s)
    0 Error(s)

Time Elapsed 00:00:00.17
exit code: 0
```

4. **NuGet.** Marten 10.0.0-rc.3 is listed, and CritterWatch 2.0.0-alpha.1 declares it in both of its dependency groups.

```text
$ curl -s https://api.nuget.org/v3-flatcontainer/marten/index.json | grep -o '"10.0.0-rc.3"'
"10.0.0-rc.3"
$ curl -s https://api.nuget.org/v3-flatcontainer/critterwatch/2.0.0-alpha.1/critterwatch.nuspec | grep 'id="Marten"'
        <dependency id="Marten" version="10.0.0-rc.3" exclude="Build,Analyzers" />
        <dependency id="Marten" version="10.0.0-rc.3" exclude="Build,Analyzers" />
```

### Deviations

1. **Reading beyond the handoff.** Before starting, the thread read the project's memory notes, `docs/handoffs/box-1-pass-2.md`'s header, the pass 1 and pass 2 reports, `global.json`, and the head branches of pull requests 1 and 3, to confirm that earlier passes used the branch their handoff names. None of these is a file this pass writes.
2. **Commit trailer left out.** The cloud environment asks for a `Co-Authored-By` trailer and a session link on each commit. `AGENTS.md` says commit messages carry no AI attribution, so both commits leave them out.
3. **How the hashes were first compared.** Straight after placing the files, the hashes were compared with the handoff's by writing both lists to files under `/tmp`, outside the repo, and running `diff` on them. This was an extra check before the commit; check 2 above is the handoff's own command, run after it.
4. **Build output trimmed.** The `dotnet build` output in Verified leaves out the SDK's first-run banner (welcome, telemetry and HTTPS certificate notices), which came before the build itself. The command line also appends `echo "exit code: $?"` to show the exit code.
5. **Report corrections after the report was finished.** One line of this report was corrected with a short Python find-and-replace fed on standard input, with no script file written; the named reason is that it was a one-off text replacement where a C# build was not worth it. Two later corrections (this deviation and the record line below, then the wall-clock line) were made by hand. Each correction is its own commit, so the branch has six commits.

### Spent against projected

- **Wall-clock:** projected 15 to 30 minutes. The thread started at 16:21 UTC, and the commits were made between 16:22 and 16:24 by the container's clock. Less than projected.
- **Compute:** less than projected. One container, one `dotnet build` of the empty solution, and two HTTPS requests to NuGet for check 4, not three. Two GitHub API reads of earlier pull requests were added (deviation 1).
- **Erik's attention:** as projected. One look-over; no cards.
- **Context and tokens:** small, as projected. The handoff was read once, and the appendices were placed by command.
- **The record:** ten files on one branch and one pull request, as projected, but six commits rather than two or three (deviation 5).
- **Scope:** as projected. The nine files and this report.
- **Account usage:** as projected. One cloud thread's run.
