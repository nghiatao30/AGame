---
name: commit
description: Create a scoped local Git commit when the user asks to commit changes. For message-only requests, draft the message without changing Git state.
---

# Commit

1. Check `git status --short`, `git diff`, `git diff --cached`, and recent commit subjects. Inspect relevant untracked files separately.
2. Follow the scope the user specified. For a bare commit request, prefer already staged changes. If nothing is staged, use the current task's changes when clear. Ask a focused question if the intended scope remains ambiguous.
3. Review Unity changes for incidental editor rewrites, package updates, and project settings churn. Include matching `.meta` files for added, moved, or deleted assets. Preserve GUIDs on moves.
4. Stage only intended paths or hunks. Preserve unrelated staged and unstaged edits. If unrelated paths are already staged, use `git commit --only -- <paths>` only when the complete working copies of those paths belong in the commit. Check the proposed commit with the same path selection and `--dry-run`.
5. Review the exact changes, check whitespace, and run relevant available tests. Resolve failures within scope or report the blocker. Keep Git hooks enabled.
6. Use the user's message if supplied. Otherwise write a short, lowercase imperative subject matching this repo's history, such as `fix projectile pooling on scene reload`. Add a body when the motivation needs explanation.
7. Commit locally. Amend or push only when requested. Verify with `git show --stat -1` and `git status --short`. Report the short hash, subject, checks, and remaining changes. If nothing qualifies, say so and skip the commit.
