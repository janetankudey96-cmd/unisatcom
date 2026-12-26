# Testing Strategy

**Status:** Phase 2 checks are being established. Test results must be recorded from actual runs; template placeholders are not test evidence.

## Backend

- xUnit unit tests cover origin/database configuration validation and later pure Domain/Application rules.
- API integration tests use `WebApplicationFactory` with `Testing` environment and synthetic in-memory configuration for liveness/status; no external service is needed for those tests.
- PostgreSQL readiness integration test is explicitly opt-in via `UNISATCOM_TEST_POSTGRES_CONNECTION`. It validates loopback host, test DB name and port before opening a connection. It skips when unset. Only the disposable `unisatcom_test` service on port 55434 may be used. Phase 2 closure audit ran it against isolated PostgreSQL 17.6 using tmpfs; it passed and the uniquely named audit service was stopped/removed without deleting volumes.
- No DbSets/migrations/business schema exist. Do not run migration tests against existing Development or production DB.

## Frontend

- Vitest + Testing Library tests assert inactive placeholder text/navigation only; no business data fixtures.
- Playwright tests cover desktop/mobile layout shell and clear separation/no UNICOMMERCE data connection.
- `npm ci` must use the pinned lockfile; production build uses `tsc -b && vite build`.

## CI

- Backend workflow uses .NET 10 and a dedicated ephemeral PostgreSQL test service; integration connection is passed only to that job.
- Frontend workflow pins Node and uses `npm ci`, unit tests, production build and Playwright Chromium.
- Add dependency audit/secret scanning/static analysis once chosen and reviewed; do not claim security certification.

## Safety constraints

No real PII, partner/technician account, payment/payout, customer data or UNICOMMERCE API is used in tests. Never connect a test runner to an existing DB. Confirm service identity, DB name/port and disposable lifecycle before opt-in integration test runs. Tests must not remove/overwrite unrelated containers or persistent volumes.


## Phase 3.1 required security and persistence tests

Before operational coding can be considered ready, the test plan must include BFF session-cookie flags and rotation/expiry/revocation, CSRF token and Origin rejection, same-origin/no-wildcard-credentialed-CORS behavior, per-request database validation of session/account/partner/membership/role with no in-memory authorization cache, zero-second subsequent-request revocation after commit, cross-tenant ID substitution, generic duplicate-review responses, HMAC key-version rotation and matching thresholds, invitation replay/expiry/recipient binding, recovery/offboarding, concurrent last-owner protection using a parent Partner row lock, terminal Rejected/no Closed lifecycle, bounded PartnerCode collision retry, PostgreSQL xmin conflicts, atomic status/audit events, standalone migration-job behavior, strict database identity assertions before teardown, and proof that no Phase 3 binary upload/download route or object-key field exists.

See `PHASE-3.1-DETAILED-DESIGN-BASELINE.md` for detailed acceptance cases. These are planned tests, not test results. Existing Phase 2 CI results do not establish these controls.


## Phase 3.1 mandatory concurrency and revocation test detail

- **Last Owner race:** create a partner with exactly two active Owners. Run two concurrent transactions attempting to revoke/demote different Owners. Both transactions must acquire the parent Partner row `FOR UPDATE` lock before counting active Owners. Exactly one operation may commit unless it atomically installs a verified replacement; the database must never finish with zero active Owners. Repeat for revoke, suspend, disable and role-demotion paths. Verify consistent lock ordering and atomic audit records.
- **Immediate revocation:** establish an authenticated session, commit membership revocation/partner suspension/role reduction, then issue a new protected request. The request must be denied using authoritative database state. Verify no in-memory cache can return stale authorization. Document that a request whose authorization check preceded the commit may be in flight; the SLA applies to subsequent checks.
- **HMAC duplicate matching:** test normalization determinism, active and previous key-version lookup during rotation, retirement of old versions after migration, strong registration-ID and dual verified-contact signals, weak single-contact signal, generic public response and manual-review-only behavior. No automatic rejection.
- **Role matrix:** generate positive and negative authorization tests for every operation/role cell in `API-CONTRACTS.md`, including Partner Admin ownership restrictions, reviewer independence, technical-admin isolation and ticket-bound read-only support.
- **Lifecycle:** assert no Closed enum, API operation, UI action or transition is present. Rejected application cannot be reopened; any allowed reapplication is a new linked application.

These are required future tests, not evidence that implementation or test execution has occurred.
