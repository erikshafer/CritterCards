# Box 4 · pass 3 — report

## Plan

1. Commit this file with only `## Plan` and `## Projected spend`, on the handoff's branch, `box-4/pass-3-views-on-wolverine`, cut at `6ce6803909694b9fef606a3abeedfd3d1fe82d39` (BASE), the commit on `main` that adds the handoff.
2. Check Docker with the handoff's `docker info` command. If it errors, ask Erik in the thread to start Docker Desktop, and go on once it runs.
3. Place the seven files, one per appendix (A to G), each with the handoff's `awk` command run at the repo root at the Git Bash prompt, typed once inside a shell function as the handoff allows. Every appendix replaces a file already there. No script file, and no `dotnet new`, `dotnet add` or `dotnet sln`.
4. Run the three state-page commands once each, as the handoff gives them.
5. Run `sha256sum -c` against the handoff's eight hashes. A mismatch is a stop.
6. Commit the seven files and the state page, staging by path.
7. Run checks 1 to 8 at the repo root as the handoff gives them, with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set for every `dotnet` command, BASE as the hash itself, and each exit code shown as `$ echo $?`, captured straight after its command.
8. Run the five JasperFx AI skills the Constraints name, over the files they name, as a review of the placed code, reading Wolverine's generated code with `codegen-preview` as the handoff allows. Log each run; change no file.
9. Push the branch and open a pull request to `main` with a placeholder body, so the CI workflow runs on it (check 9).
10. Finish this report with the CI run at the last pushed commit named, and set the pull request's body to the Summary. Do not merge.

## Projected spend

- **Wall-clock:** about 10 to 20 minutes: a build, two spec runs for checks 6 and 7, three state-page runs, the NuGet check, five skill reviews with code previews, and the CI run. Box 4, pass 2 placed six files and ran two state-page commands the same way in about 7 minutes of work.
- **Compute:** Erik's PC, in a Remote Control session; Docker Desktop running PostgreSQL and the Testcontainers reaper for each spec run; one build from the local package cache, two spec runs of about 10 to 20 seconds each, three runs of the state-page rewrite, one of the NuGet check and a few code previews; one GitHub Actions run on `ubuntu-latest` per push.
- **Erik's attention:** one look-over verdict and one yes naming the pull request. No question is expected; Docker is running at the start.
- **Context and tokens:** moderate. The handoff is read once; the appendices are placed by command, not retyped. Five skills are loaded for the review.
- **The record:** nine paths on one branch (the seven in the handoff's table, `docs/state.md` and this report); three commits (this plan, the files with the state page, then the finished report); one pull request.
- **Scope:** exactly the handoff's nine paths.
- **Account usage:** one thread's run on the Claude plan, and a few minutes of GitHub Actions time.
