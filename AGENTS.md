# Implementation requests

Before making changes for any implementation request in this repository, read and follow the [`$implements` skill](.agents/skills/implements/SKILL.md). Apply it whether the user asks to build a feature, change existing behavior, fix a bug, or refactor code. The user does not need to name the skill or use the word "implement".

## Choose the implementation workflow automatically

The lead agent inspects the affected code and chooses a workflow without asking the user to select one. Reassess if the scope grows. Agents assigned a ticket work within that ticket and report results to the lead.

### Simple changes

For one focused change with a clear verification path, implement directly, run the relevant checks and report the result. Skip new specs and tickets. If the request references an existing ticket, update it with the outcome.

### Complex changes

Use this workflow when the work has multiple independently testable deliverables, needs coordinated changes across systems, or requires staged implementation because of dependencies or integration risk.

1. Create or update the local feature spec using the issue tracker conventions below. Capture scope, constraints and testable acceptance criteria. Ask only about unresolved decisions that materially affect the result.
2. Create or reuse numbered tickets for each deliverable. Record acceptance checks, dependencies and triage status. Continue into implementation automatically.
3. Assign independent, unblocked `ready-for-agent` tickets to sub-agents in parallel under the delegation rules below. Handle tightly coupled work or unavailable agent capacity directly. Start dependent tickets once their prerequisites have been verified.
4. The lead maintains each ticket's `Assignee:` and `Progress:` fields separately from its triage `Status:`. Track progress as `pending`, `in-progress`, `blocked`, `verified` or `completed`. Record blockers and verification results in the ticket.
5. Integrate the work, review the combined changes and verify the feature against the spec. Mark verified tickets `completed` only after integration checks pass. Report the outcome, link the spec and identify any unfinished tickets.

## Agent skills

### Issue tracker

Use local Markdown in `.scratch/` for specs, tickets and planning maps. Before reading or publishing one, follow [issue-tracker.md](docs/agents/issue-tracker.md).

### Triage labels

When classifying an implementation ticket, use the local status values in [triage-labels.md](docs/agents/triage-labels.md).

### Domain docs

AGame shares one glossary and one set of architecture decisions. Before exploring game behavior or architecture, follow [domain.md](docs/agents/domain.md).

### Automatic skill selection

Read and follow relevant available skills without waiting for the user to name them. Respect explicit-only invocation settings. The plugin's `implement` and `implement-spec` workflows never replace the repository's `$implements` rule.

- Use the Unity skill matching the subsystem or editor operation when available.
- Use `diagnosing-bugs` for failures and performance regressions, `codebase-design` for module boundaries and reusable APIs, and `domain-modeling` for terminology and architecture decisions.
- Use `prototype` for disposable experiments and `tdd` for test-first work.
- Use `code-review` for requested reviews and after substantial implementation changes. For automatic reviews, use the starting revision as the baseline and distinguish pre-existing edits from the task's changes.
- Use `writing-for-agents` for agent instructions, `pr` for pull request descriptions and the [local commit skill](.agents/skills/commit/SKILL.md) for commit requests.

## Delegation

Spawn sub-agents without waiting for a separate request when independent investigations, implementation tasks or reviews would benefit from parallel work. Handle small or tightly coupled tasks directly.

- Give each agent a specific deliverable, applicable repository rules and a clear scope. Assign each edited file to one writer, including Unity scenes, prefabs and their metadata.
- Coordinate Unity editor operations and test runs so agents never compete for the same project instance.
- The lead agent integrates results, resolves conflicting findings, verifies the combined changes and reports any remaining gaps.
