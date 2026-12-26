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
