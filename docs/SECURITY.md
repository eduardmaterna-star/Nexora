# NEXORA Security & Privacy

## Core commitments

- Diagnostics should be read-only unless the user explicitly starts an action.
- Explain the purpose and scope of each system change.
- Ask for confirmation before elevated-risk or irreversible operations.
- Do not collect or transmit personal data by default.
- Keep settings and operation history local unless a future feature clearly states otherwise and receives user consent.
- Do not store credentials, access tokens, or secrets in source control.
- Request administrator privileges only for individual operations that require them.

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
