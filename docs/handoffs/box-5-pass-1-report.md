# Box 5 · pass 1 — report

## Plan

1. Commit this file with only `## Plan` and `## Projected spend`, on the handoff's branch, `box-5/pass-1-calendar-and-registration`, cut at `2906ba10a61e0e95956690420247b320f19605ae` (BASE), the commit on `main` that adds the handoff.
2. Check Docker with the handoff's `docker info` command. If it errors, ask Erik in the thread to start Docker Desktop, and go on once it runs.
3. Place the eighteen files, one per appendix (A to R), each with the handoff's `awk` command run at the repo root at the Git Bash prompt, typed once inside a shell function as the handoff allows. Appendices D and M are new files; every other appendix replaces a file already there. No script file, and no `dotnet new`, `dotnet add` or `dotnet sln`.
4. Run the five state-page commands once each, as the handoff gives them.
5. Run `sha256sum -c` against the handoff's nineteen hashes. A mismatch is a stop.
6. Commit the eighteen files and the state page, staging by path.
7. Run checks 1 to 8 at the repo root as the handoff gives them, with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set for every `dotnet` command, BASE as the hash itself, and each exit code shown as `$ echo $?`, captured straight after its command.
8. Run the six JasperFx AI skills the Constraints name, over the files they name, as a review of the placed code, reading Wolverine's generated code with `codegen-preview` as the handoff allows. Log each run; change no file.
9. Push the branch and open a pull request to `main` with a placeholder body, so the CI workflow runs on it (check 9).
10. Finish this report with the CI run at the last pushed commit named, and set the pull request's body to the Summary. Do not merge.

## Projected spend

- **Wall-clock:** about 12 to 20 minutes of work. Box 4, pass 4 placed six files and ran three state-page commands in about 8 minutes; this pass places eighteen and runs five, its suite is a little larger (178 specs against 174) and one spec class now stops and runs a daemon of its own, and it runs six skill reviews against five.
- **Compute:** Erik's PC, in a Remote Control session; Docker Desktop running PostgreSQL and the Testcontainers reaper for each spec run; one build from the local package cache after a restore of the moved pins, two spec runs for checks 6 and 7, five runs of the state-page rewrite, one of the NuGet check and a code preview; one GitHub Actions run on `ubuntu-latest` per push.
- **Erik's attention:** one look-over verdict and one yes naming the pull request. No question is expected; Docker Desktop was already running when the pass started.
- **Context and tokens:** moderate to high. The handoff (about 2,200 lines) is read once in its prose; the appendices are placed by command, not retyped. Six skills are loaded for the review.
- **The record:** twenty paths on one branch (the eighteen in the handoff's table, `docs/state.md` and this report); three commits (this plan, the files with the state page, then the finished report); one pull request.
- **Scope:** exactly the handoff's twenty paths.
- **Account usage:** one thread's run on the Claude plan, and a few minutes of GitHub Actions time.
