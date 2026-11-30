# 0007. The domain owns validation rules; pages only map errors to text

- Status: Accepted
- Date: 2026-11-30
- Issue: #17

## Context

The create-project form's data annotations (`[Required]`, `[StringLength]`) duplicated `Project.Create`'s rules, but checked the untrimmed input. They rejected names the domain accepts (a 100-character name with a surrounding space) and showed different text for the same rule ("The Name field is required." vs "Project name is required.").

## Decision

- Every input rule lives in the domain factory or method that owns the invariant.
- Rules that need the database (uniqueness) are checked by the handler ([ADR 0003](0003-ddd-with-vertical-slices.md)).
- Pages and forms carry no validation of their own: no data annotations, no `DataAnnotationsValidator`. They call the handler and map each error case to text ([ADR 0006](0006-expected-failures-as-union-results.md)).
- Type conversion (e.g. a future `InputNumber` or `InputDate` parse failure) is not a domain rule; the first slice that needs it decides how it shows.

## Rejected alternatives

- **Keep annotations as a client-side mirror of the domain rules**: the two drift apart, as #17 shows.
- **Feed domain errors into the `EditContext` as field messages**: more page code for no gain in rules at this size.

## Consequences

Errors show after submit, not live while typing. A new rule is one domain change plus one page arm, and CS8509 points at the arm.

## Enforced by

`ArchitectureTests.Features_DoNotUseDataAnnotations`; `review` for hand-written checks in pages.
