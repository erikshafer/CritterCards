# Box 2 · pass 1 — report

## Plan

1. Commit this file with only `## Plan` and `## Projected spend`.
2. Make `scripts/` with `mkdir -p scripts`, then place the nine files, one per appendix (A to I), each with the handoff's `awk` command run at the repo root as a shell command at the prompt. No `dotnet new`, `dotnet add` or `dotnet sln`, and no project.
3. Run `sha256sum -c` against the handoff's hashes right after placing. A mismatch is a stop.
4. Commit the nine files, staging by path.
5. Run checks 1 to 7 at the repo root as the handoff gives them, with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set for every `dotnet` command, and each exit code shown as `$ echo $?` straight after its command. Checks 6 and 7 write only to `/tmp/state.md`.
6. Push the branch and open a pull request to `main`, so the CI workflow runs on it (check 8).
7. Finish this report with the CI run named, and set the pull request's body to the Summary.

## Projected spend

- **Wall-clock:** about 15 to 25 minutes, most of it the first build of each script and the CI run. Box 1's reports ran two to eighteen times over, so this is projected low.
- **Compute:** one cloud container; one build of each script and about eight script runs; a few dozen HTTPS requests to NuGet from the NuGet check (two runs); one GitHub Actions run on `ubuntu-latest`.
- **Erik's attention:** one look-over of the pull request; no cards expected.
- **Context and tokens:** moderate. The handoff is read once; the appendices are placed by command, not retyped.
- **The record:** ten files on one branch (the nine in the handoff's table and this report); three commits; one pull request.
- **Scope:** exactly the handoff's nine files and this report.
- **Account usage:** one cloud thread's run on the Claude plan, and a few minutes of GitHub Actions time.
