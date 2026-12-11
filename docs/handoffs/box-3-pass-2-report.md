# Box 3 · pass 2 — report

## Plan

1. Commit this file with only `## Plan` and `## Projected spend`, on the handoff's branch, `box-3/pass-2-store-credit`, cut from `origin/main` at `ced149c642879c27a4d990ea1e3fd6ef385d3cb4` (BASE), the commit that adds the handoff.
2. Check Docker with the handoff's `docker info` command. An error is a stop.
3. Place the nine files, one per appendix (A to I), each with the handoff's `awk` command run at the repo root at the Git Bash prompt, typed once inside a shell function as the handoff allows. Every appendix replaces a file already there. No script file, and no `dotnet new`, `dotnet add` or `dotnet sln`.
4. Run the three state-page commands once each, as the handoff gives them.
5. Run `sha256sum -c` against the handoff's ten hashes. A mismatch is a stop.
6. Commit the ten files, staging by path.
7. Run checks 1 to 7 at the repo root as the handoff gives them, with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set for every `dotnet` command, BASE as the hash itself, and each exit code shown as `$ echo $?`, captured with `rc=$?` straight after its command.
8. Run the full spec suite several more times, since the handoff fixes a flake in today's sales' specs, and report every run.
9. Run the five JasperFx AI skills the Constraints name, over the files they name, as a review of the placed code. Log each run; change no file.
10. Push the branch and open a pull request to `main` with a placeholder body, so the CI workflow runs on it (check 8).
11. Finish this report with the CI run at the last pushed commit named, and set the pull request's body to the Summary. Do not merge.

## Projected spend

- **Wall-clock:** about 15 to 25 minutes: a build, two spec runs for checks 5 and 6, several more spec runs for the flake, three state-page runs, the NuGet check, five skill reviews and the CI run. Box 3, pass 1 took about 8 minutes with four skills and two spec runs.
- **Compute:** Erik's PC, in a Remote Control session; Docker Desktop running `postgres:19.0` and the Testcontainers reaper for each spec run; one restore and build, about eight spec runs of about 10 seconds each, three runs of the state-page rewrite and one of the NuGet check; one GitHub Actions run on `ubuntu-latest` per push.
- **Erik's attention:** one look-over verdict and one yes naming the pull request. No question is expected.
- **Context and tokens:** moderate. The handoff is read once; the appendices are placed by command, not retyped. Five skills are loaded for the review.
- **The record:** eleven files on one branch (the nine in the handoff's table, `docs/state.md` and this report); three or four commits; one pull request.
- **Scope:** exactly the handoff's eleven paths.
- **Account usage:** one thread's run on the Claude plan, and a few minutes of GitHub Actions time.
