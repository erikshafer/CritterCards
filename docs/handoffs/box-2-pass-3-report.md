# Box 2 · pass 3 — report

## Plan

1. Commit this file with only `## Plan` and `## Projected spend`.
2. Start Docker with `mirror.gcr.io` in front of Docker Hub, with the handoff's three commands, and check that it prints a version and the mirror.
3. Place the five files, one per appendix (A to E), each with the handoff's `awk` command run at the repo root as a shell command at the prompt. No script file, no project or package reference, and no `dotnet new`, `dotnet add` or `dotnet sln`.
4. Run the two state-page commands once each, as the handoff gives them: the `sed` that deletes the open item for the moved pins, then the state-page rewrite that moves See the shelf from Handed off to Green.
5. Run `sha256sum -c` against the handoff's six hashes. A mismatch is a stop.
6. Commit the six files, staging by path.
7. Run checks 1 to 7 at the repo root as the handoff gives them, with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set for every `dotnet` command, and each exit code shown as `$ echo $?` straight after its command, captured before anything else prints.
8. Push the branch and open a pull request to `main`, so the CI workflow runs on it (check 8).
9. Finish this report with the CI run at the last pushed commit named, and set the pull request's body to the Summary.

## Projected spend

- **Wall-clock:** about 15 to 25 minutes: Docker's start and the first image pulls, a restore of the moved pins, two spec runs, the NuGet check and the CI run. Box 2, pass 2 took about 5 minutes of machine time for the same kind of pass.
- **Compute:** one cloud container; Docker pulling `postgres:19.0` and the `testcontainers/ryuk` image once; one restore and build, two spec runs (checks 5 and 6), one run each of the state-page rewrite and the NuGet check; one GitHub Actions run on `ubuntu-latest` per push.
- **Erik's attention:** one look-over of the pull request and one yes naming it; no cards expected.
- **Context and tokens:** moderate. The handoff is read once; the appendices are placed by command, not retyped.
- **The record:** seven files on one branch (the five in the handoff's table, `docs/state.md` and this report); three commits; one pull request.
- **Scope:** exactly the handoff's seven paths.
- **Account usage:** one cloud thread's run on the Claude plan, and a few minutes of GitHub Actions time.
