# Box 2 · pass 2 — report

## Plan

1. Commit this file with only `## Plan` and `## Projected spend`.
2. Start Docker with `mirror.gcr.io` in front of Docker Hub, with the handoff's three commands, and check that it prints a version and the mirror.
3. Place the five files, one per appendix (A to E), each with the handoff's `awk` command run at the repo root as a shell command at the prompt. No script file, no project or package, and no `dotnet new`, `dotnet add` or `dotnet sln`.
4. Run the state-page rewrite once, as the handoff gives it, to move Sell a single from Handed off to Green.
5. Run `sha256sum -c` against the handoff's six hashes. A mismatch is a stop.
6. Commit the six files, staging by path.
7. Run checks 1 to 6 at the repo root as the handoff gives them, with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set for every `dotnet` command, and each exit code shown as `$ echo $?` straight after its command, captured before anything else prints.
8. Push the branch and open a pull request to `main`, so the CI workflow runs on it (check 7).
9. Finish this report with the CI run named, and set the pull request's body to the Summary.

## Projected spend

- **Wall-clock:** about 15 to 25 minutes: Docker's start and the first image pulls, two spec runs, and the CI run. Box 1, pass 5 took about 15 minutes for the same kind of pass.
- **Compute:** one cloud container; Docker pulling `postgres:19.0` and the `testcontainers/ryuk` image once; one build, two spec runs (checks 5 and 6), and one run of the state-page rewrite; one GitHub Actions run on `ubuntu-latest`.
- **Erik's attention:** one look-over of the pull request; no cards expected.
- **Context and tokens:** moderate. The handoff is read once; the appendices are placed by command, not retyped.
- **The record:** seven files on one branch (the five in the handoff's table, `docs/state.md` and this report); three commits; one pull request.
- **Scope:** exactly the handoff's seven paths.
- **Account usage:** one cloud thread's run on the Claude plan, and a few minutes of GitHub Actions time.
