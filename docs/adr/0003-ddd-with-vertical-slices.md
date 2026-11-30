# 0003. Structure the app as a DDD domain plus vertical slices

- Status: Accepted
- Date: 2026-11-30 (backfilled; decided at the project start, reasons reconstructed from `CLAUDE.md`)

## Context

Agents build the app one use case at a time. Each change should touch one place, and domain rules must hold no matter which page calls them.

## Decision

- `Domain/` holds aggregates and value objects; invariants live there (factories and methods), not in handlers.
- `Features/<Area>/` holds one slice per use case: a handler and its Razor page together. Handlers coordinate; slices don't depend on each other.
- `Infrastructure/` holds `AppDbContext`, EF mappings and migrations. The domain doesn't depend on EF, infrastructure or features.

## Rejected alternatives

- **MediatR**: indirection with no payoff at this size; a handler is a plain class the page injects.
- **Layered architecture (services and repositories)**: spreads one use case over several folders; `DbContext` already is the repository.

## Consequences

A slice is easy to add and review in isolation. Logic two slices both need goes into the domain, not into a shared service.

## Enforced by

`ArchitectureTests.Domain_DoesNotDependOnEfCoreInfrastructureOrFeatures`, `ArchitectureTests.Slices_DoNotDependOnEachOther`; `review` for slice shape and invariants in the domain.
