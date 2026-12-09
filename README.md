# NEXORA — PC Optimization & System Care

NEXORA is a Windows 11 desktop application focused on understandable system diagnostics, safe maintenance, performance monitoring, and user-controlled optimization.

## Project goals

- Help users diagnose common Windows performance and storage issues.
- Offer clear, explainable maintenance actions with previews.
- Separate safe operations from actions requiring explicit confirmation.
- Create a restore/backup point or relevant backup before important changes where supported.
- Keep the application modular, testable, and maintainable.
- Provide Czech and English UI localization.
- Never promise guaranteed FPS gains or perform hidden system changes.

## Planned capabilities

- Guided onboarding with selectable problem areas and five experience levels.
- Storage analysis and cleanup candidates: temporary files, caches, browser data, logs, recycle bin, and installer leftovers.
- System diagnostics, including SFC/DISM guidance and reports.
- Startup app review, disk and memory overview, gaming-oriented settings review.
- Driver and Windows Update status overview.
- FPS/performance and hardware monitoring where supported.
- Action preview, risk classification, confirmation for sensitive operations, and operation logs.

## Technology baseline

- C# and .NET 10
- WPF desktop shell
- SQLite for local operation history
- Windows APIs and carefully scoped PowerShell integration
- Hardware monitoring through a separately evaluated library (license and API review required)

## Safety principles

1. Read-only diagnostics by default.
2. Explain every proposed change before execution.
3. Require confirmation for risky or irreversible actions.
4. Use least privilege; request elevation only for a specific task that needs it.
5. Never disable security features, services, or updates silently.
6. Validate paths and inputs; avoid shell-string construction where safer APIs exist.
7. Log outcomes without collecting unnecessary personal data.

## Current implementation status

The repository contains an early WPF dashboard, a Czech/English interface switch, read-only Windows hardware/system diagnostics, a local SQLite history for diagnostic scans, an operation-risk policy in the core layer, and Windows CI.

**No cleanup, system-repair, driver, or performance-tuning actions are implemented yet.** The current application is an engineering preview, not a production release.

See [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md), [docs/ROADMAP.md](docs/ROADMAP.md), and [docs/SECURITY.md](docs/SECURITY.md).
