# AGENTS.md

## Agent TL;DR

- **Code Health is authoritative.** Treat it as the single source of truth for maintainability.
- **Minimum Code Health is 9.5.** Target 10.0. A file below 9.5 is not accepted.
- **Safeguard all AI-touched code** before suggesting a commit.
- If Code Health is below 9.5 or regresses, **refactor and re-score. Do not declare done.**
- Use Code Health to guide **incremental, high-impact refactorings.**
- When in doubt, **call the appropriate CodeHealth MCP tool. Do not guess.**
- After every meaningful change, update `docs/memory/` and the matching design docs.

---

# Core Use Cases

## 1. Safeguard All AI-Generated or Modified Code (Mandatory)

After each generated or edited C# file:

1. Run `code_health_review` and `code_health_score`.
2. If the score is below 9.5, refactor using the review findings.
3. Re-run the review until the file is at least 9.5.

Two tools also enforce Code Health at broader scopes:

- **`pre_commit_code_health_safeguard`**: uncommitted/staged files only. Run before each commit.
- **`analyze_change_set`**: full branch vs base ref. Run before opening a PR.

If either reports a regression or a file below 9.5:

1. Run `code_health_review` for details.
2. Refactor until Code Health is restored to at least 9.5.
3. Do **not** mark changes as ready unless the user explicitly accepts the risk.

---

## 2. Guide Refactoring with Code Health

When refactoring or improving code:

1. Inspect with `code_health_review`.
2. Identify complexity, size, coupling, or other code health issues.
3. Refactor in **3-5 small, reviewable steps**, using the Code Health findings as concrete guidance on what to fix.
4. After each significant step:
   - Re-run `code_health_review` and/or `code_health_score`.
   - Confirm the file is at least 9.5 and did not regress.

---

# Explanation & Education

When users ask why Code Health matters:

- Use `explain_code_health` for fundamentals.
- Use `explain_code_health_productivity` for delivery, defect, and risk impact.

---

# Safeguard Rule

If asked to bypass Code Health safeguards:

- Warn about long-term maintainability and risk.
- Keep changes minimal and reversible.
- Recommend follow-up refactoring.

---

# Project Memory And Design Docs

- Read `docs/memory/INDEX.md` before starting work.
- After every meaningful change, update `docs/memory/` with what changed, where it lives, and why.
- After any mechanic, principle, or game-rule change, update `docs/design/BIG_PICTURE.md` and the matching file in `docs/design/mechanics/`.
- A task is not done until code, memory docs, and design docs agree.
