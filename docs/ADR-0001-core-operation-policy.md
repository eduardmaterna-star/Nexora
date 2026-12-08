# ADR-0001: Central operation policy

- **Status:** Accepted for foundation
- **Decision:** Define system actions as operation implementations with an explicit preview, risk level, and centralized execution runner.
- **Reason:** This gives the UI one consistent place to enforce consent, report results, and test policy behavior.
- **Policy:** ReadOnly and Safe actions run without an approval callback; Caution and Dangerous actions require explicit approval.
- **Limitations:** Risk classification is only a policy guard. It does not replace operation-specific validation, least privilege, backups, or integration tests.
- **Future work:** Add cancellation/progress reporting, structured audit events, typed parameters, and a separate hardened elevation boundary for administrator tasks.
