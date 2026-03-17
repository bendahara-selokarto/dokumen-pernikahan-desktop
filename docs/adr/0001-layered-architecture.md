# ADR 0001: Layered Architecture And Dependency Rules

## Status

Accepted

## Context

This solution is a desktop application that:

- Persists data (SQLite)
- Generates Word documents (OpenXML)
- Must remain easy to maintain, easy to test, and stable

We must enforce:

- Controller -> UseCase/Application Service -> Repository -> Entity
- No business logic in UI/controller
- All data access through repositories
- Single Source of Truth (SSOT) for core entities
- Policy-based authorization with backend authority (do not trust UI for roles/scopes)

## Decision

We implement a layered architecture using separate projects:

- `PernikahanApp.Domain` (Entity)
- `PernikahanApp.Application` (UseCase/Application Services + Repository ports)
- `PernikahanApp.Infrastructure` (Repository adapters: SQLite/OpenXML/filesystem)
- `Presentation` (Desktop UI; see ADR 0002 for the concrete framework choice)

Dependency rules:

- `Domain` has no dependencies.
- `Application` references `Domain` only.
- `Infrastructure` references `Application` only.
- `Presentation` references `Application` and `Infrastructure` (composition root).

Authorization:

- Authorization checks (policies) are evaluated in `Application` use cases/services.
- UI must not decide roles/scopes; it only supplies user intent/input.
- Infrastructure can provide the "current user context" adapter when requirements are defined.

## Consequences

- Business logic becomes unit-testable without WinForms/SQLite/OpenXML.
- UI remains thin and stable, reducing regressions.
- Swapping persistence/document implementation does not affect `Application`/`Domain`.
