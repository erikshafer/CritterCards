# Box 3 · pass 1 — report

## Plan

1. Commit this file with only `## Plan` and `## Projected spend`, on the handoff's branch, `box-3/pass-1-trade-in-for-cash`, from `main` at `e99e892`.
2. Check Docker with the handoff's `docker info` command. An error is a stop.
3. Place the thirteen files, one per appendix (A to M), each with the handoff's `awk` command run at the repo root at the Git Bash prompt, typed once inside a shell function as the handoff allows. Appendices C, G and K are new; the command creates them. No script file, and no `dotnet new`, `dotnet add` or `dotnet sln`.
4. Run the two state-page commands once each, as the handoff gives them.
5. Run `sha256sum -c` against the handoff's fourteen hashes. A mismatch is a stop.
6. Commit the fourteen files, staging by path.
7. Run checks 1 to 7 at the repo root as the handoff gives them, with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set for every `dotnet` command, and each exit code shown as `$ echo $?`, captured with `rc=$?` straight after its command.
8. Push the branch and open a pull request to `main` with a placeholder body, so the CI workflow runs on it (check 8).
9. Finish this report with the CI run at the last pushed commit named, and set the pull request's body to the Summary. Do not merge.

## Projected spend

- **Wall-clock:** about 15 to 30 minutes: the first restore of the Wolverine and Alba packages, a build, two spec runs with the host's first start, two state-page runs, the NuGet check and the CI run. Box 2's passes 2 to 5 took about 4 to 10 minutes each; this one adds new packages and a web host.
- **Compute:** Erik's PC, in a Remote Control session; Docker Desktop running `postgres:19.0` and the Testcontainers reaper for each spec run; one restore and build, two spec runs (checks 5 and 6), two runs of the state-page rewrite and one of the NuGet check; one GitHub Actions run on `ubuntu-latest` per push.
- **Erik's attention:** one look-over verdict and one yes naming the pull request. One question raised at the start, on the JasperFx skills, since the handoff says to use none.
- **Context and tokens:** moderate. The handoff is read once; the appendices are placed by command, not retyped.
- **The record:** fifteen files on one branch (the thirteen in the handoff's table, `docs/state.md` and this report); three commits; one pull request.
- **Scope:** exactly the handoff's fifteen paths.
- **Account usage:** one thread's run on the Claude plan, and a few minutes of GitHub Actions time.
