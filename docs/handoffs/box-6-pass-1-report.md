# Box 6 · pass 1 — report

## Plan

1. Commit this file with only `## Plan` and `## Projected spend`, on the handoff's branch, `box-6/pass-1-four-gaps`, cut at `ab113d37579e8f8216a334e852f4e07a0d23ac55` (BASE), the commit on `main` that adds the handoff.
2. Check Docker, and check that none of the ten files moved on `main` between `7370e4b` and BASE. A moved file is a stop.
3. Place the ten files, one per appendix (A to J), each with the handoff's `awk` command, and compare their hashes. A mismatch is a stop.
4. Commit the ten files, staging by path.
5. Run checks 1 to 7 as the handoff gives them.
6. Run the three JasperFx AI skills the Constraints name, over the files they name, as a review. Log each run; change no file.
7. Push the branch and open a pull request to `main` with a placeholder body, so CI runs on it (check 8).
8. Finish this report, and set the pull request's body to its Summary. Do not merge.

## Projected spend

- **Wall-clock:** about 4 to 6 minutes of work to the pull request, and about 8 to 10 in all. Box 5, pass 3 placed ten files in 3 minutes 17 seconds to its pull request, and took about 6 minutes in all; this pass places ten too, with one skill review fewer.
- **Compute:** Erik's PC, with Docker Desktop running PostgreSQL for two spec runs; one build and one NuGet check; one GitHub Actions run for each push to the pull request.
- **Erik's attention:** one look-over verdict and one yes naming the pull request. No question is expected.
- **Context and tokens:** moderate. This thread wrote the handoff, so it is already in context; the appendices are placed by command, and the three skills are loaded again for the review.
- **The record:** eleven paths on one branch, three commits and one pull request.
- **Scope:** exactly the handoff's eleven paths.
- **Account usage:** one thread's run on the Claude plan, and a few minutes of GitHub Actions time.
