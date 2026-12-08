# Box 1 · pass 1 — report

## Plan

1. Commit this file with only `## Plan` and `## Projected spend`.
2. Run `dotnet --list-sdks`. If `11.0.100` is not listed, stop and report.
3. Place `AGENTS.md`, `docs/rulings.md`, `docs/glossary.md`, `docs/state.md`, `global.json` and `Directory.Packages.props` from Appendices A to E, byte for byte, by extracting each appendix's fenced block from the handoff rather than retyping it.
4. Write `CLAUDE.md`, `docs/charter.md`, `docs/constraints.md`, `docs/cut-list.md`, `docs/tooling-triggers.md`, `README.md` and `.gitattributes` as the handoff's table describes.
5. Run `dotnet new gitignore` and `dotnet new sln -n CritterCards`, and keep their output unchanged.
6. Diff each appendix-given file against its appendix. Run `dotnet --version` and `dotnet build` at the repo root.
7. Query NuGet's flat-container index and each package's `.nuspec` to confirm the six pins and to read the three findings. Move no pin.
8. Finish this report, push the branch and open a pull request to `main` whose body is the Summary.

## Projected spend

- **Wall-clock:** about 15 minutes.
- **Compute:** one cloud container; one SDK build of an empty solution; about a dozen HTTPS requests to NuGet.
- **Erik's attention:** one look-over of the pull request; no cards expected.
- **Context and tokens:** small. The handoff is read once, appendix text is extracted by script, not retyped.
- **The record:** 16 new files on one branch (the 15 in the handoff's table, counting the solution, plus this report); a few commits; one pull request.
- **Scope:** exactly the handoff's table. No product code, no project, no package reference.
- **Account usage:** one cloud thread's run on the Claude plan.
