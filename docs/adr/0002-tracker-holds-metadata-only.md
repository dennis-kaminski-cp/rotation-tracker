# 0002. The tracker holds rotation metadata only, never credential values

- Status: Accepted
- Date: 2026-11-30 (backfilled; decided at the project start, reasons reconstructed from `CLAUDE.md`)

## Context

The app tracks when credentials must be rotated and where they must be updated. Storing the values would turn a planning tool into a secret store, with the security burden that brings, and this is a public learning repo.

## Decision

The app stores policy, schedule, owner and the locations where a credential must be updated. No field, storage, log, error message, fixture or feature holds a credential value, not even temporarily or in tests. Fixtures use obviously fake placeholders.

## Rejected alternatives

- **Storing values encrypted**: still a secret store; vaults already do that job.

## Consequences

A rotation is something a person does elsewhere and marks complete here. Integrations that read values from a vault are out of scope.

## Enforced by

`ArchitectureTests.NoPropertyHoldsACredentialValue`; `review` (`review-pr`: CRITICAL).
