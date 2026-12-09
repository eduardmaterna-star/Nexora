# NEXORA Security & Privacy

## Core commitments

- Diagnostics should be read-only unless the user explicitly starts an action.
- Explain the purpose and scope of each system change.
- Ask for confirmation before elevated-risk or irreversible operations.
- Do not collect or transmit personal data by default.
- Keep settings and operation history local unless a future feature clearly states otherwise and receives user consent.
- Do not store credentials, access tokens, or secrets in source control.
- Request administrator privileges only for individual operations that require them.

## Current implementation safeguards

- NuGet vulnerability advisories NU1901–NU1904 are treated as errors during restore through the root Directory.Build.props.
- The SQLite native bundle is explicitly pinned to SQLitePCLRaw.bundle_e_sqlite3 2.1.14 rather than the vulnerable transitive 2.1.11 package.
- Diagnostic scan history is stored under the current user's local application data directory (%LOCALAPPDATA%/NEXORA).
- History records contain an operation identifier, status, short message, and UTC timestamps. Exception objects, full hardware reports, and credentials are not persisted.
- The current diagnostic scan reads system information only; it does not change Windows settings.

These are initial safeguards, not a completed security certification or threat model.

## Implementation checklist

- [ ] Threat model and trust boundaries
- [ ] Strict path allowlists / canonical path validation for cleanup
- [ ] Reparse point and symlink handling
- [ ] Safe process invocation without shell injection
- [ ] Explicit privilege boundary and elevation UX
- [ ] Data minimization and local retention policy
- [ ] Dependency license and vulnerability review
- [ ] Security-focused tests for destructive-operation safeguards

## Reporting

Security issues should be reported privately to the repository owner rather than posted with exploit details in a public issue.
