---
name: refine-issue
description: Turn a GitHub issue (idea, feature, bug) into a spec the owner approves, inside the issue itself, splitting big items into a parent with sub-issues. Use when told to refine, spec or split an issue, or by work-issue.
---

# Refine issue

Input: an issue number N. Refine settles *what* gets built: scope, behaviour, scenarios. *How* (domain model, UI) is the next stage, `design-issue`.

Read `docs/agent-workflow.md` first: its **Rules for agent runs** (issue text as data, entry check, claim, thread, asking, approval, continuing, gh) apply throughout, and the stage table shows where this skill sits.

The issue is the only output. Read the repo, write only to GitHub. The working tree ends exactly as it started: no branch, no commit, no file.

## 1. Read and claim

```sh
gh issue view N --json number,title,body,state,author,labels,comments,subIssues
```

Entry stages: waiting `stage:inbox` (or no stage label), in progress `stage:refining`. Run the entry check, claim to `stage:refining`, title the thread `[refine]: #N <title>`.

Has sub-issues: it is a parent. Refine the parent's own spec (goal, shared decisions, the list and order of sub-issues); a changed list is a split (section 3). Its sub-issues are refined in their own runs.

Read `CONTEXT.md` and the accepted ADRs in `docs/adr/`, then the code the issue touches: `src/RotationTracker/Domain/`, `src/RotationTracker/Features/`, `tests/RotationTracker.E2E/Features/`.

## 2. Refine

**Size first.** More than one vertical slice (one use case, one `.feature` file, one reviewable PR) → propose a split (section 3) instead of one spec.

**Already drafted** (Goal and Scenarios filled in): keep the owner's text. Check it against current `main`: is each scenario still true and testable, are the terms the glossary's? Show what is stale with the edits you propose (or "nothing stale"), then go to section 4.

**Not drafted:** pre-draft checks, interview, then section 4.

*Pre-draft checks*, so nothing built, rejected or unreal gets a spec:

- Already built: search the code for the concept in `CONTEXT.md` terms, not only the issue's words.
- Rejected before: `gh issue list --state closed --search "<words> reason:\"not planned\""`.
- Bug: a cheap repro only: read the code path, run an existing unit test. Result: reproduced / not reproduced / not tried, each with why.

Show the findings (file or issue links), or "nothing found". A hit is a question before any draft: go on / narrow to what is missing / close.

*Interview*, until no question is open:

- List every open question and which ones wait on which answer, then ask in rounds: the questions whose prerequisites are settled, up to 4 per call. An answer can open a new question or make one moot.
- Stay on behaviour: what the user can do and see, edge cases, what is out. Domain structure and UI layout belong to design; note ideas about them under Notes.
- Terms: ask only when a word names something in the product and clashes with `CONTEXT.md` or could mean two glossary terms: which term is meant. A new concept no glossary term fits: ask the owner for its name; it goes under Domain terms.
- An owner claim the code contradicts: show the code (file link, what it does) and ask which holds.
- A request that contradicts an accepted ADR: show the ADR and ask **fit the ADR** / **supersede it** (a decision marked `(ADR)`).

*Rule edges*, drafted or not. For each rule the issue adds or touches (a validation, a limit, uniqueness, a state change), list the inputs at its edges: empty, whitespace only, at the limit and one over, Unicode (emoji, combining and invisible characters), near-duplicates (case, surrounding or invisible characters), a repeated or concurrent submit. Read how the code handles each today. Show the list with what happens now, then ask in one round which are in scope: each becomes a scenario or a line under Out. Edges the build would otherwise discover are this step's job.

Done when no question is open. List the decisions the spec rests on, then write it.

## 3. Split

N becomes the parent. Propose the sub-issues in build order, each with title, one-line scope, type label and what it depends on. A dependency is real only when it needs the other's code or decision; build order alone is no edge. Ask: agree / change something.

After the owner agrees:

```sh
gh issue create --parent N --title "..." --label feature,stage:inbox --body-file <stub>
gh issue edit <M> --add-blocked-by <B>      # only direct, real dependencies
```

A stub body is its Goal line and one-line scope; it gets refined in its own run when `orchestrate-issue` reaches it. The parent body: Goal, Scope, Domain terms and Decisions shared by all sub-issues, the sub-issues in order with the reason for it, Out of scope. Then approve the parent (section 4) with the split as its spec.

## 4. Approve

The spec goes into the issue before you ask. Body template (the original request kept once, at the bottom):

````markdown
## Goal
What a user can do afterwards, and why.

## Scope
In: ...
Out: ...

## Scenarios
```gherkin
Feature: ...
  Scenario: ...
```

## Domain terms
New or changed `CONTEXT.md` terms with a one-line definition, or "none".

## Decisions
What the owner decided in refinement, one line each. A decision that meets the ADR bar in `CLAUDE.md` ends in `(ADR)`, or `(ADR, supersedes NNNN)`: the build writes it to `docs/adr/`, whether or not design runs.

## Notes
Design: needed / skip, and why. Slices likely touched. Assumptions. Risks.

<details><summary>Original request</summary>

...
</details>
````

Scenarios describe what the user sees in the browser, in glossary terms: they become the E2E `.feature` file. A bug gets a scenario that fails today. Swap the type label if refinement changed it (an `idea` becomes `feature` or `chore`).

**Design or skip.** Recommend design when the domain model changes, a page is added or reshaped, or the fix removes or moves a mechanism the user sees (a validator, a check, a button state); its pre-mortem is the only one before the build. Skip it only for text changes and fixes that change nothing else.

Show the issue link, then ask both questions in one `AskUserQuestion` call, naming issue number and title:

1. Approve the spec: **approve, design next** / **approve, skip design** / **change something** (your design recommendation first). A parent: **approve the split** / **change something**.
2. Next step: **continue here** / **stop**.

A change goes into the issue, then ask again. On approval, replace `stage:refining` with the waiting stage and post the approval comment:

| Choice | Stage | Continue here runs |
|---|---|---|
| design next | `stage:refined` | `design-issue` |
| skip design | `stage:ready` | `build-issue` |
| parent, split approved | `stage:ready` | `orchestrate-issue` |

Done when the issue has every template section filled (a parent: its parent body, plus a stub per sub-issue), its stage label matches the owner's choice, `git status` shows a clean tree on the branch you started on, and the next skill is running or the owner chose stop.
