# Box 7 · pass 1 — report

## Plan

1. Commit this file with only `## Plan` and `## Projected spend`, on the handoff's branch, `box-7/pass-1-handoff-lint`, cut at `ca2f90b46a435befefb8291548e2340fcad9f13b` (BASE), the commit on `main` that adds the handoff.
2. Check that the clone is not shallow, and that none of the handoff's paths moved on `main` between `ba8fdde` and BASE. A moved file is a stop.
3. Step 1, the EC: place Appendices A, B and C with the handoff's `awk` command, compare their hashes, commit the three files, and run check 3, which must show the harness failing with no tool.
4. Step 2, the skill: place Appendices D and E, compare their hashes, and commit the two files.
5. Step 3, the rules: place Appendices F and G, compare their hashes, and commit the two files.
6. Run checks 1, 2, 4, 5 and 6 as the handoff gives them, with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set.
7. Read `.claude/skills/handoff-lint/SKILL.md` and follow it for a pass's work, over this handoff. Log the run; change no file.
8. Push the branch and open a pull request to `main` with a placeholder body, so CI runs on it (check 7).
9. Finish this report, and set the pull request's body to its Summary. Do not merge.

## Projected spend

- **Wall-clock:** about 5 to 8 minutes of work to the pull request, and about 10 to 12 in all. Box 6, pass 1 placed ten files in one commit and took 2 minutes 4 seconds to its pull request and about 4 minutes in all; this pass places seven files in three commits, runs check 3 between them, and runs the harness, which takes about 15 seconds, and the tool, each a cold build.
- **Compute:** Erik's PC: a few `dotnet run` file-based builds and runs, no Docker and no specs; one GitHub Actions run for each push to the pull request.
- **Erik's attention:** one look-over verdict and one yes naming the pull request. No question is expected.
- **Context and tokens:** moderate. The handoff is long, about 1,800 lines, but the appendices are placed by command and need not all be read; the skill run reads one short file.
- **The record:** eight paths on one branch, five commits (plan, EC, skill, rules, report) and one pull request.
- **Scope:** exactly the handoff's eight paths.
- **Account usage:** one thread's run on the Claude plan, and a few minutes of GitHub Actions time.
