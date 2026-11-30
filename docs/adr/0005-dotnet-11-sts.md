# 0005. Run on .NET 11 (STS) instead of .NET 10 (LTS)

- Status: Accepted
- Date: 2026-11-30
- Issue: #14

## Context

[ADR 0006](0006-expected-failures-as-union-results.md) uses native C# `union` types, which need .NET 11. .NET 11 is a standard-term release with a shorter support window than .NET 10 LTS.

## Decision

The solution targets .NET 11: `global.json`, all projects, the Microsoft and Npgsql packages, `dotnet-ef`, and the Docker images (`sdk:11.0`, `aspnet:11.0`).

## Rejected alternatives

- **Stay on .NET 10 LTS with a result library (FluentResults, OneOf)**: a new dependency for something the language now has, and no compiler-checked exhaustiveness.

## Consequences

The runtime must move to .NET 12 before .NET 11 support ends. Going back to an LTS release would mean replacing the union types first (supersede ADR 0006).

## Enforced by

`global.json` and the target frameworks (the build fails on another SDK); `review`.
