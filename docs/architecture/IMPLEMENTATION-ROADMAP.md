# UNISATCOM Retailer Partner Network — Implementation Roadmap

**Status:** Phase 1B architecture review. No application code, Git repository, solution, frontend manifest, database, or migrations exist at the requested path. This roadmap describes future work only.

## Phase 1 — Inspection and architecture review (completed as documentation only)

- Repository path did not exist; created root plus `docs/architecture/` only.
- At initial inspection there was no Git metadata, branch, commit, solution, project manifest, app source, tests, migrations, or DB. Phase 2 later initialized local Git on `main` and scaffolded the technical projects; there are still no commits/remotes.
- `dotnet` and `npm` executables are available, but project build/test commands cannot run without manifests.
- Architecture proposals and Phase 2 status/operational documents describe design and current scaffold. No business functionality is implemented.
- UNICOMMERCE files, history and database were not changed.

**Human review gate:** Product/business, partner operations, finance, security/privacy/legal and UNICOMMERCE API owner review all `docs/architecture/` docs and record approvals in `OPEN-DECISIONS.md`. Decision classifications and the workshop are in `ARCHITECTURE-APPROVAL-WORKSHOP.md`; foundation proposal is in `PHASE-2-FOUNDATION-PLAN.md`. No decision is approved yet. Do not initialize Git or scaffold application projects until explicitly authorized and the gate is recorded.

## Phase 2 — Foundation (after approval)

1. Confirm repo ownership/license, Git initialization/branch policy, hosting/domains, environment topology, support and deployment owners.
2. Scaffold independent .NET 10 modular monolith: API, Domain, Application, Infrastructure, xUnit unit/integration tests; establish dependency direction and module contracts.
3. Scaffold React 19/Vite portal, accessible component baseline, typed API client, lint/format/build scripts and Playwright.
4. Select identity/session/MFA, PostgreSQL provider, private file storage, email/notification, secret manager, monitoring and backup products.
5. Add configuration validation, safe structured logs, correlation IDs, health/readiness, consistent errors, OpenAPI policy, UTC/money conventions and CI.
6. Provision disposable isolated PostgreSQL only for tests; migrations apply only to ephemeral CI/test DB until separately reviewed environments exist.
7. Add access-control/threat tests, dependency/secret scans, migration checks, browser smoke test and documented release gates.

Exit: clean CI build, unit tests pass, isolated integration DB tests pass, Playwright smoke checks pass, no secrets in repo, security/design review signed off.

## Phase 3 — Partner management

Implement multi-user businesses, multi-business user memberships, application evidence workflow, human-reviewed approval/rejection, unique PartnerCode, status history, suspension/reactivation without deletion, partner-scoped dashboard and authorization. Test cross-tenant reads/writes, membership switching, approval separation, suspension access, and audit evidence.

## Phase 4 — Repair management

Implement intake, controlled state machine, technician assignment and transfer history, diagnosis, role/audience-separated notes, validated private attachments, quotes, customer/partner tracking, cancellation/failure/outcome, notifications/outbox and dispute/warranty reference workflows. Do not promise warranty/refund policy until approved. Test every state transition/actor and ensure previous technicians lose current assignment access after transfer.

## Phase 5 — Pricing, commission and ledger

Approve formula, eligible basis, exclusions, tax, rounding, dispute windows, and effective dates first. Implement immutable quote snapshots and commission state lifecycle (`Pending`, `Approved`, `Paid`, `Disputed/OnHold`, `Reversed` via linked entry). Add source uniqueness/idempotency, adjustments/reversals, approval separation, payout batches, provider reconciliation, statements and arithmetic tests.

## Phase 6 — UNICOMMERCE integration

Block implementation on confirmed API owner, docs, sandbox, scopes, service-auth, catalog/availability semantics, order capability/ownership, idempotency, rate limits, retries, webhooks and support. Build isolated adapter + mocks first; then owner-approved sandbox contract tests. Keep external order state authoritative in UNICOMMERCE; handle unknown writes by lookup/reconciliation, never blind retry.

## Phase 7 — Reporting and Ghana production readiness

Build scope-checked repair/commission/technician/parts reports and secure exports. Confirm GHS, payout providers (MoMo/bank), verification/KYC, accounting/audit retention and customer consent/privacy with finance and qualified Ghana legal/compliance owners. Add monitoring, incident response, encrypted backup/restore drills, performance and security review, staged migration/rollback plan and deployment evidence. No legal compliance claim without counsel/regulator confirmation.

## Recommended next task

Hold the architecture decision workshop and record approvals/blockers in `OPEN-DECISIONS.md`. Once blocking approvals are recorded, implement only Phase 2 foundation and isolated CI/testing; do not begin partner/repair/finance business code before architecture review sign-off.
