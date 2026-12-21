# Tooling triggers

Candidate skills and scripts for work the coordinator repeats. Each comes to Erik as a card once its trigger fires. A row whose trigger has fired, and that stays by hand on a ruling, is marked due.

Built so far: the NuGet check, `scripts/nuget-check.cs`, and the state-page rewrite, `scripts/state-page.cs`, both in box 2, pass 1; and the first of the repo's own skills, `handoff-lint`, with its tool `scripts/handoff-lint.cs` and its harness `scripts/handoff-lint-evals.cs`, in box 7, pass 1.

| Tool | Trigger | Status |
|---|---|---|
| Merge on a yes: squash-merge a pull request after Erik's yes, keep the generated footer out of the commit message, and confirm the commit on `main` | Done by hand a third time | Due; by hand, by the look-over thread |
| Strip the footer the cloud GitHub tool adds to a pull request body | Done by hand a third time | Not fired |
| Start a pass: one implementing thread works a frozen handoff on its branch and opens a pull request | Done by hand a third time | Due; by hand |
| Look-over: rerun the commands a handoff names, compare them with the report, and say merge or hold | Done by hand a third time | Due; by hand |
