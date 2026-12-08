# Box 1 · pass 5 — report

## Plan

1. Commit this file with only `## Plan` and `## Projected spend`.
2. Start the Docker engine with the handoff's three commands, `mirror.gcr.io` in front of Docker Hub, and confirm it answers with the mirror. An error there is the stop clause's "no Docker".
3. Place the thirteen files, one per appendix (A to M), each with the handoff's `awk` command run at the repo root as a shell command at the prompt. No script file, no `dotnet new`, `dotnet add` or `dotnet sln`.
4. Run `sha256sum` on the thirteen files right after placing them. A mismatch is a stop.
5. Commit the thirteen files, staging by path.
6. Run checks 1 to 6 as the handoff gives them, with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set for every `dotnet` command: `git diff --name-only main...HEAD`, `sha256sum`, `dotnet build CritterCards.slnx`, `dotnet test --solution CritterCards.slnx`, the detailed `dotnet test` run filtered by `grep` and `sort`, and the `curl` check against NuGet. A refused image pull is rerun up to three runs in all.
7. Push the branch and open a pull request to `main`, so the CI workflow runs on it (check 7).
8. Finish this report with the CI run named, and set the pull request's body to the Summary.

## Projected spend

- **Wall-clock:** about 30 to 45 minutes, most of it the first restore, the image pulls and the CI run.
- **Compute:** one cloud container running a Docker engine; one restore, one build and two test runs of two small projects, each test run starting one PostgreSQL container; one HTTPS request to NuGet; one GitHub Actions run on `ubuntu-latest`.
- **Erik's attention:** one look-over of the pull request; no cards expected.
- **Context and tokens:** moderate. The handoff is read once; the appendices are placed by command, not retyped.
- **The record:** fourteen files on one branch (the thirteen in the handoff's table and this report); three or four commits; one pull request.
- **Scope:** exactly the handoff's thirteen files and this report.
- **Account usage:** one cloud thread's run on the Claude plan, and a few minutes of GitHub Actions time.
