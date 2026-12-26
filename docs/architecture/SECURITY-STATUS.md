# Security Status — Phase 2 Foundation

**Status:** Not production secure/certified. This page describes a local foundation and known gaps only; legal compliance is not assessed.

## Present in this foundation

- Production environment is rejected by API startup; database configuration permits only explicitly named loopback Development/Testing databases and rejects known synthetic/template password strings.
- Database connection validation rejects placeholders, remote hosts, wrong local database names and wrong ports.
- Portal origins are exact; non-loopback HTTP, path-bearing origins, user info, query/fragment and duplicate origins are rejected. CORS permits only read/diagnostic methods pending authentication/CSRF approval.
- Structured JSON console logging; global exception handler returns a generic problem response and trace ID. Exception detail remains server-side log content and logs must be access-controlled.
- Security response headers include `nosniff`, `DENY` frame policy, and `no-referrer`; TLS termination and HSTS are not configured in this local foundation.
- Readiness can make an explicit connection to a configured loopback dev/test DB; liveness does not require DB.
- Portal has no auth, forms, customer/partner records, business APIs, payments or external integration. Business areas display inactive status.
- EF Core context is empty; no operational tables or migrations exist.

## Not implemented / not approved

- Identity, password handling, session cookies/BFF, CSRF token issuance, login/registration, role-based/partner-scoped authorization and MFA.
- Partner/technician accounts, repair submissions, customer tracking or PII storage.
- Commission/ledger, payout, Mobile Money/bank/payment, reconciliation or refunds.
- UNICOMMERCE APIs, credentials, webhooks, data sync or order/inventory access.
- Private object storage, upload scanning, customer consent, retention/deletion, legal holds or backup/restore.
- Production hosting, TLS/DNS/HSTS policy, key management, monitoring/alerts, incident response, RPO/RTO or security assessment.
- Ghana legal/privacy/tax/financial compliance review.

## Security risks and cautions

- No auth exists: API diagnostics/status must not be treated as business services; do not deploy publicly.
- Development connection profile contains synthetic sample password; replace it locally and never commit a real credential. Configuration validation rejects known template/synthetic password markers, but cannot judge arbitrary password strength or reuse.
- Docker/PostgreSQL configurations are examples only; no persistent Development DB was started. The closure audit used one separately named disposable PostgreSQL test service and removed only that service. Review ports and existing containers before future startup.
- Current front-end prototype uses external icon library package but no remote fonts/analytics; third-party package review remains due.
- Git is initialized locally with no commit/remote. Review all files, generated outputs and secrets before any commit; no commit/push authorized. The root solution is an extra empty artifact; use `backend/UniSatCom.Retailer.sln`.

## Required next security gates

1. Complete independent Security review of the Business Owner/Product Owner-approved D-17 identity/session and D-01/D-02 tenant membership direction before auth/authorization implementation.
2. Approve D-06 customer-data role and D-18 Ghana privacy/legal/recordkeeping review before collecting PII.
3. Threat-model implementation, role matrix, cross-tenant tests, dependency/secret scans and security review before enabling users.
4. Select secret/key management, TLS topology, private storage, audit retention, monitoring and backup/restore before staging.
5. Obtain formal production security/legal approval before any public deployment or real data/money handling.


## Phase 3.1 decisions — approved design, not implemented

On 26 December 2026, the Business Owner approved a same-origin BFF with server-managed sessions, Secure/HttpOnly host-only cookies, SameSite=Strict as the default subject to documented compatibility review, anti-forgery tokens for state-changing requests, and server-side session/membership/role validation on every protected request. Access must be invalidated/re-evaluated after logout, suspension, membership revocation or role changes. The Business Owner also deferred all Phase 3 binary uploads; only structured evidence metadata and out-of-band reference IDs are allowed. These capabilities remain **not implemented**.

The detailed design is in `PHASE-3.1-DETAILED-DESIGN-BASELINE.md`. Security review findings remain open until independently inspected and formally closed; no security certification or production approval is implied.
