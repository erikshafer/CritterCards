# Box 5 · pass 3 — report

## Plan

1. Commit this file with only `## Plan` and `## Projected spend`, on the handoff's branch, `box-5/pass-3-finish-and-prizes`, cut at `1af6ec2e5b79afe726581a8ea23359b388e71095` (BASE), the commit on `main` that adds the handoff.
2. Check Docker with the handoff's `docker info` command. If it errors, ask Erik in the thread to start Docker Desktop, and go on once it runs.
3. Place the ten files, one per appendix (A to J), each with the handoff's `awk` command run at the repo root at the Git Bash prompt, typed once inside a shell function as the handoff allows. Every appendix replaces a file already there. No script file, and no `dotnet new`, `dotnet add` or `dotnet sln`.
4. Run the two state-page commands once each, as the handoff gives them.
5. Run `sha256sum -c` against the handoff's eleven hashes. A mismatch is a stop.
6. Commit the ten files and the state page, staging by path.
7. Run checks 1 to 8 at the repo root as the handoff gives them, with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set for every `dotnet` command, BASE as the hash itself, and each exit code shown as `$ echo $?`, captured straight after its command.
8. Run the four JasperFx AI skills the Constraints name, over the files they name, as a review of the placed code, reading Wolverine's generated code with `codegen-preview` as the handoff allows. Log each run; change no file.
9. Push the branch and open a pull request to `main` with a placeholder body, so the CI workflow runs on it (check 9).
10. Finish this report with the CI run at the last pushed commit named, and set the pull request's body to the Summary. Do not merge.

## Projected spend

- **Wall-clock:** about 4 to 6 minutes of work to the pull request, and about 10 to 13 in all. Box 5, pass 2 placed fourteen files and ran four state-page commands in 3 minutes 17 seconds to its pull request (17:04:19 to 17:07:36 UTC), and about 9 minutes in all with CI and its report; its report's "about 7 minutes" miscounted those times. This pass places ten and runs two, with the same four skill reviews over a little more code (the finish's `LoadAsync` and its lock order), and a suite of 195 specs against 185.
- **Compute:** Erik's PC, in a Remote Control session; Docker Desktop running PostgreSQL and the Testcontainers reaper for each spec run; one build after a restore of TUnit 1.93.0, two spec runs for checks 6 and 7, two runs of the state-page rewrite, one of the NuGet check and the code previews; one GitHub Actions run on `ubuntu-latest` per push.
- **Erik's attention:** one look-over verdict and one yes naming the pull request. No question is expected unless Docker Desktop is not running.
- **Context and tokens:** moderate to high. The handoff (about 2,000 lines) is read once in its prose; the appendices are placed by command, not retyped. Four skills are loaded for the review.
- **The record:** twelve paths on one branch (the ten in the handoff's table, `docs/state.md` and this report); three commits (this plan, the files with the state page, then the finished report); one pull request.
- **Scope:** exactly the handoff's twelve paths.
- **Account usage:** one thread's run on the Claude plan, and a few minutes of GitHub Actions time.
