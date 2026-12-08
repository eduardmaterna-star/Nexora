# NEXORA Architecture (initial proposal)

## Target platform

- Windows 11 desktop
- C# / .NET 10
- WPF UI with MVVM
- SQLite for local preferences, scan history, and operation records

## Proposed solution layout

```text
NEXORA/
├── src/
│   ├── Nexora.App/             # WPF shell, navigation, localization, composition root
│   ├── Nexora.Core/            # Domain models, risk levels, action contracts
│   ├── Nexora.Infrastructure/   # Windows APIs, storage scans, persistence
│   └── Nexora.Modules/          # Diagnostic and maintenance modules
├── tests/
│   ├── Nexora.Core.Tests/
│   └── Nexora.Infrastructure.Tests/
├── docs/
│   ├── ARCHITECTURE.md
│   ├── ROADMAP.md
│   └── SECURITY.md
└── README.md
```

## Layer boundaries

- **App:** presentation, navigation, localization, user interaction.
- **Core:** platform-independent models and rules; no direct OS mutation.
- **Infrastructure:** implementation of OS and persistence interfaces.
- **Modules:** independently testable diagnostics and maintenance workflows.
- **Tests:** unit tests for risk classification, path validation, and action planning; integration tests for supported Windows behavior.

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
