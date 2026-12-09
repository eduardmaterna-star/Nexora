# NEXORA Architecture

## Target platform

- Windows 11 desktop
- C# / .NET 10
- WPF desktop UI
- SQLite for local operation history and future preferences

## Current solution layout

```text
NEXORA/
├── src/
│   ├── Nexora.App/             # WPF shell, navigation and Czech/English UI
│   ├── Nexora.Core/            # Risk levels, operation contracts and policy
│   ├── Nexora.Windows/         # Read-only Windows diagnostics (WMI/system APIs)
│   └── Nexora.Storage/         # SQLite persistence and operation-history repository
├── tests/
│   └── Nexora.Core.Tests/      # Core policy and SQLite history tests
├── docs/
│   ├── ARCHITECTURE.md
│   ├── ROADMAP.md
│   └── SECURITY.md
└── Nexora-F0.sln
```

## Layer boundaries

- **App:** presentation, navigation, localization, and user interaction. It should not directly mutate Windows state.
- **Core:** platform-independent models and rules; no direct OS mutation or WPF dependency.
- **Windows:** read-only Windows-specific diagnostics today; future system operations must be narrowly scoped and reviewed.
- **Storage:** local persistence behind repository interfaces. It must not collect or transmit data.
- **Tests:** unit and integration tests for risk classification, validation, storage behavior, and supported Windows functionality.

## Maintenance action lifecycle

1. Discover candidate and collect required facts.
2. Build an immutable action plan.
3. Show expected effect, scope, risk, and reversibility to the user.
4. Require explicit approval when the risk policy says so.
5. Validate preconditions again immediately before execution.
6. Execute through a narrowly scoped implementation.
7. Capture result and relevant logs.
8. Offer recovery guidance if the operation fails.

## Initial risk categories

- **Informational:** read-only diagnostics and reports.
- **Low risk:** clearly scoped cleanup of known temporary files, with validation and preview.
- **Elevated risk:** settings, startup changes, system repair, or broad cleanup; explicit confirmation and recovery guidance required.
- **Blocked by default:** security weakening, silent service disabling, registry tweaking without a reviewed use case, and destructive actions without a safe recovery path.

## Engineering rules

- Use dependency injection and interfaces at OS boundaries.
- Keep UI code free of system-operation logic.
- Prefer documented Windows APIs over fragile registry hacks.
- Use cancellation tokens for long-running scans and tasks.
- Never trust paths or process arguments supplied by UI input.
- Avoid launching PowerShell with concatenated user-controlled strings.
- Test permission failures, locked files, missing paths, cancellation, and partial completion.
