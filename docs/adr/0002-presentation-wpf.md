# ADR 0002: Use WPF As The Presentation Layer

## Status

Accepted

## Context

The UI must follow Windows Presentation Foundation (WPF) and remain thin:

- No business logic in View/UI layer
- Controller -> UseCase/Application Service -> Repository -> Entity

The existing architecture already separates `Domain`, `Application`, and `Infrastructure`, so the UI can be swapped without impacting business rules or data access.

## Decision

- The official presentation layer is `src/AplikasiDokumenPernikahan.Wpf` using MVVM.
- ViewModels act as Controllers and only call `Application` services.
- Repositories and document generation remain in `Infrastructure`.

## Consequences

- UI becomes test-friendly (use cases remain unit-testable without WPF).
- Presentation changes do not affect persistence/document adapters.

