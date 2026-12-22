# Local Markdown issue tracker

Keep work under `.scratch/<feature-slug>/` at the repository root. Create directories on first use. Publishing to the tracker means writing local files. Use GitHub Issues only if the user explicitly requests it.

- Store the feature specification in `spec.md`.
- Give each implementation ticket its own `issues/NN-<slug>.md` file. Start at `01` and use the next unused number.
- Near the top, set `Status: needs-triage` for new unclassified tickets. Use [triage labels](triage-labels.md) for subsequent classification. List dependencies as `Blocked by: 01, 02` when applicable.
- Append discussion under `## Comments`. Fetch tickets by path or by number within the relevant feature.

## Wayfinder

For a multi-session planning effort, keep `.scratch/<effort>/map.md` with headings `Notes`, `Decisions so far` and `Fog`. Put each question in its own numbered issue file under that effort.

Planning tickets use a separate lifecycle. Set `Type:` to `research`, `prototype`, `grilling` or `task`, and start with `Status: open`. Use the same dependency format as implementation tickets.

Choose the lowest-numbered open ticket whose dependencies are all resolved. Save `Status: claimed` before starting. Append the result under `## Answer`, set `Status: resolved` and add a summary and link under `Decisions so far` in the map.
