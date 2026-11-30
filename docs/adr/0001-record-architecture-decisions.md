# 0001. Record architecture decisions as ADRs

- Status: Accepted
- Date: 2026-11-30

## Context

Agents build this repo from issues. A decision made while refining or designing one issue ends up in that issue's `## Decisions` and maybe as one line in `CLAUDE.md`. Once the issue closes, the rule is still there but the reasons are gone, and the next agent can't tell a deliberate choice from an accident. Issue #14 (union results, .NET 11) was a cross-cutting decision like that, and it skipped design, which was the only stage that asked for an ADR.

## Decision

- A decision gets an ADR in `docs/adr/NNNN-kebab-title.md` (from `0000-template.md`) when it sets a pattern beyond one issue, had real alternatives, or would be costly to reverse.
- Accepted ADRs are binding. To change one, write a new ADR that supersedes it and set the old one's status to `Superseded by`. Never rewrite an accepted ADR's decision.
- Every ADR names what enforces it. Where the rule can be automated, a test or analyzer does it; `review` is for what only judgement can check.
- `refine-issue` and `design-issue` mark such decisions `(ADR)` in the issue; `build-issue` writes the ADR in the same PR; `review-pr` checks both.

## Rejected alternatives

- **Decisions only in issues**: closed issues are hard to find and don't read as rules.
- **Decisions only in `CLAUDE.md`**: it holds the rules, but has to stay short, so it can't carry context and rejected alternatives.
- **ADR tooling (adr-tools, log4brains)**: a numbered folder covers it.

## Consequences

`CLAUDE.md` keeps the short rule; the ADR keeps the reason. Small, issue-local decisions stay in the issue.

## Enforced by

`review` (`review-pr`): a marked decision without an ADR, code that contradicts an accepted ADR, or an edited accepted ADR is HIGH.
