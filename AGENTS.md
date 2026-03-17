# Clean Architecture (Explicit)

## Goal

Keep the app easy to maintain, easy to test, and stable by separating concerns and enforcing dependency direction.

## Layers And Rules

This repo follows a layered architecture compatible with:

`Controller (UI handlers)` -> `UseCase/Application Service` -> `Repository` -> `Entity`

In Clean Architecture terms, dependency direction must always point inward:

`Presentation (WinForms)` -> `Application` -> `Domain`

`Infrastructure` -> `Application` -> `Domain`

Allowed references:

- `Domain`: no project references (pure business objects).
- `Application`: references `Domain` only. Contains use cases and interfaces (ports).
- `Infrastructure`: references `Application` (and therefore `Domain`). Contains adapters (SQLite, OpenXML, filesystem).
- `Presentation (WinForms)`: references `Application` and `Infrastructure`. Must not contain persistence or OpenXML logic.

## Project Structure

- `src/PernikahanApp.Domain`: entities/value objects, domain rules (no SQLite/OpenXML/WinForms).
- `src/PernikahanApp.Application`: use cases + interfaces (ports) for persistence/document generation.
- `src/PernikahanApp.Infrastructure`: SQLite + OpenXML implementations (adapters).
- `src/AplikasiDokumenPernikahan.Wpf`: WPF UI (MVVM). Composition root in `App.xaml.cs`.

## Conventions

- No `static` service singletons for app logic; prefer constructor injection.
- No UI components (`MessageBox`, `Application.StartupPath`) inside `Application`/`Infrastructure` except in `Presentation`.
- File/DB paths are configured in `Presentation` (composition root), not hardcoded inside use cases.
- All database access must go through `IPernikahanRepository` (or other repository ports defined in `Application`).
- Document generation must go through `IWordTemplateService` (or similar port defined in `Application`).
- Authorization (when enabled) must be policy-based and enforced in the `Application` layer (never trust UI for roles/scopes).

## WPF Presentation

- ViewModels act as `Controller` in the layered contract: they orchestrate input/output and delegate all business rules to `Application` services.
- Views/XAML must not call repositories or infrastructure directly.

## Testing

- Unit tests target `Domain` and `Application` (no WinForms).
- Use fakes/stubs for `IPernikahanRepository` and `IWordTemplateService` to test use cases.

## Common Commands

```powershell
dotnet build
dotnet test .\tests\PernikahanApp.Application.Tests\PernikahanApp.Application.Tests.csproj
```
