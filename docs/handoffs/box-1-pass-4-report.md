# Box 1 · pass 4 — report

## Plan

1. Commit this file with only `## Plan` and `## Projected spend`.
2. Make the three folders with the handoff's `mkdir -p` command.
3. Place the twenty-two files, one per appendix (A to V), each with the handoff's `awk` command run at the repo root as a shell command at the prompt. No script file, no `dotnet new`, no `dotnet sln`.
4. Run `sha256sum` on the twenty-two files right after placing them. A mismatch is a stop.
5. Commit the twenty-two files, staging by path.
6. Run checks 1 to 5 as the handoff gives them, with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set for every `dotnet` command: `git diff --name-only main...HEAD`, `sha256sum`, `dotnet build CritterCards.slnx`, `dotnet test --solution CritterCards.slnx`, and the three `curl` checks against NuGet.
7. Push the branch and open a pull request to `main`, so the CI workflow runs on it (check 6).
8. Finish this report with the CI run named, and set the pull request's body to the Summary.

## Projected spend

- **Wall-clock:** about 30 to 45 minutes, most of it the first restore and the CI run.
- **Compute:** one cloud container; one restore, one build and one test run of two small projects; four HTTPS requests to NuGet; one GitHub Actions run on `ubuntu-latest`.
- **Erik's attention:** one look-over of the pull request; no cards expected.
- **Context and tokens:** moderate. The handoff is read once; the appendices are placed by command, not retyped.
- **The record:** twenty-three files on one branch (the twenty-two in the handoff's table and this report); three or four commits; one pull request.
- **Scope:** exactly the handoff's twenty-two files and this report.
- **Account usage:** one cloud thread's run on the Claude plan, and a few minutes of GitHub Actions time.
