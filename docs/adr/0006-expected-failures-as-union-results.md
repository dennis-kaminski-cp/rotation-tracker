# 0006. Return expected failures as C# union results, not exceptions

- Status: Accepted
- Date: 2026-11-30
- Issue: #14

## Context

`Project.Create` threw `ArgumentException` for an invalid name, and the handler returned a record with a nullable id and an error string. Callers had to know which exceptions to catch, and nothing told them when a new failure case appeared.

## Decision

- Expected failures (a broken invariant, a duplicate name) are values. Domain factories and handlers return a C# `union` of the success type and one typed error record per failure.
- Pages `switch` over the result with no discard arm, so a new case fails the build (CS8509), and map each error to the message text. User-facing text lives in the page.
- Unexpected and infrastructure failures stay exceptions. A handler may map a specific infrastructure exception to an expected error (the unique-index race maps to `DuplicateProjectName`).

## Rejected alternatives

- **Exceptions for expected failures**: invisible in signatures; a missed case is a runtime error.
- **FluentResults or OneOf**: a dependency for what the language has natively; FluentResults' error strings aren't checked for exhaustiveness.
- **Records with nullable fields (`Guid? Id, string? Error`)**: nothing enforces that exactly one is set.

## Consequences

Requires .NET 11 ([ADR 0005](0005-dotnet-11-sts.md)). Every new handler returns a union; error records can be shared between the domain union and the handler union.

## Enforced by

`ArchitectureTests.DomainFactoriesAndHandlers_ReturnUnions`; CS8509 as an error (`TreatWarningsAsErrors`) for switches without a discard; `review` for throws of expected failures.
