# 0004. Store data in Postgres through EF Core, migrating on startup

- Status: Accepted
- Date: 2026-11-30 (backfilled; decided at the project start, reasons not recorded then)

## Context

The app needs a relational store that runs the same locally (Docker Compose), in E2E tests and later on Kubernetes.

## Decision

- Postgres is the only database, accessed through EF Core (Npgsql provider).
- Handlers use `IDbContextFactory<AppDbContext>`, one context per handler call.
- Migrations are generated with `dotnet ef` and applied when the app starts.
- E2E tests run against a real Postgres in Testcontainers, never an in-memory provider.

## Rejected alternatives

Not recorded at the time.

## Consequences

Migrations must be safe to apply on startup to a database with data. Tests need Docker. Uniqueness races are caught by unique indexes and mapped in the handler.

## Enforced by

The E2E suite (Testcontainers Postgres); `review` (`review-pr`: data access and migration checks).
