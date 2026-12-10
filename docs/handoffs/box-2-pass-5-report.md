# Box 2 · pass 5 — report

## Plan

1. Commit this file with only `## Plan` and `## Projected spend`.
2. Start Docker with `mirror.gcr.io` in front of Docker Hub, with the handoff's three commands, and check that it prints a version and the mirror.
3. Place the twelve files, one per appendix (A to L), each with the handoff's `awk` command run at the repo root as a shell command at the prompt. Appendices A, `src/CritterCards/NameBasedId.cs`, and C, `src/CritterCards/Sealed/SealedListing.cs`, are new; the command creates them. No script file, no project or package reference, and no `dotnet new`, `dotnet add` or `dotnet sln`.
4. Run the four state-page commands once each, as the handoff gives them, to move See today's sales and chapter 2's three slices from Handed off to Green.
5. Run `sha256sum -c` against the handoff's thirteen hashes. A mismatch is a stop.
6. Commit the thirteen files, staging by path.
7. Run checks 1 to 7 at the repo root as the handoff gives them, with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set for every `dotnet` command, and each exit code shown as `$ echo $?` straight after its command, captured with `rc=$?` before anything else prints.
8. Push the branch and open a pull request to `main`, so the CI workflow runs on it (check 8).
9. Finish this report with the CI run at the last pushed commit named, and set the pull request's body to the Summary.

## Projected spend

- **Wall-clock:** about 10 to 20 minutes: Docker's start and the first image pulls, a restore and build, two spec runs, four state-page runs, the NuGet check and the CI run. Box 2, pass 4 took about 6 minutes for a smaller pass; this one places twelve files, not five.
- **Compute:** one cloud container; Docker pulling `postgres:19.0` and the `testcontainers/ryuk` image once; one restore and build, two spec runs (checks 5 and 6), four runs of the state-page rewrite and one of the NuGet check; one GitHub Actions run on `ubuntu-latest` per push.
- **Erik's attention:** one look-over of the pull request and one yes naming it; no cards expected.
- **Context and tokens:** moderate. The handoff is read once; the appendices are placed by command, not retyped.
- **The record:** fourteen files on one branch (the twelve in the handoff's table, `docs/state.md` and this report); three commits; one pull request.
- **Scope:** exactly the handoff's fourteen paths.
- **Account usage:** one cloud thread's run on the Claude plan, and a few minutes of GitHub Actions time.
