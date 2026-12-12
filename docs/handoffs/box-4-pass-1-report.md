# Box 4 · pass 1 — report

## Plan

1. Commit this file with only `## Plan` and `## Projected spend`, on the handoff's branch, `box-4/pass-1-chapter-1-on-wolverine`, cut at `03aa3af670b6a4f2c55ddc971a25a3167a6310ff` (BASE), the commit on `main` that adds the handoff.
2. Check Docker with the handoff's `docker info` command. If it errors, ask Erik in the thread to start Docker Desktop, and go on once it runs.
3. Place the eleven files, one per appendix (A to K), each with the handoff's `awk` command run at the repo root at the Git Bash prompt, typed once inside a shell function as the handoff allows. Appendices G and H are new files; the rest replace files already there. No script file, and no `dotnet new`, `dotnet add` or `dotnet sln`.
4. Run the three state-page commands once each, as the handoff gives them.
5. Run `sha256sum -c` against the handoff's twelve hashes. A mismatch is a stop.
6. Commit the twelve files, staging by path.
7. Run checks 1 to 7 at the repo root as the handoff gives them, with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set for every `dotnet` command, BASE as the hash itself, and each exit code shown as `$ echo $?`, captured straight after its command.
8. Run the five JasperFx AI skills the Constraints name, over the files they name, as a review of the placed code. Log each run; change no file.
9. Push the branch and open a pull request to `main` with a placeholder body, so the CI workflow runs on it (check 8).
10. Finish this report with the CI run at the last pushed commit named, and set the pull request's body to the Summary. Do not merge.

## Projected spend

- **Wall-clock:** about 20 to 35 minutes: a restore and build with a new package, two spec runs for checks 5 and 6, three state-page runs, the NuGet check, five skill reviews and the CI run. Box 3, pass 2 built three slices the same way in about 25 minutes, with a wait on Docker.
- **Compute:** Erik's PC, in a Remote Control session; Docker Desktop running PostgreSQL and the Testcontainers reaper for each spec run; one restore (WolverineFx.Bobcat.Http and TUnit 1.91.2 are new to the cache or not) and build, two spec runs of about 15 seconds each, three runs of the state-page rewrite and one of the NuGet check; one GitHub Actions run on `ubuntu-latest` per push.
- **Erik's attention:** one look-over verdict and one yes naming the pull request. No question is expected; Docker is running at the start.
- **Context and tokens:** moderate. The handoff is read once; the appendices are placed by command, not retyped. Five skills are loaded for the review.
- **The record:** thirteen files on one branch (the eleven in the handoff's table, `docs/state.md` and this report); three commits; one pull request.
- **Scope:** exactly the handoff's thirteen paths.
- **Account usage:** one thread's run on the Claude plan, and a few minutes of GitHub Actions time.
