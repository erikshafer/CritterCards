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
