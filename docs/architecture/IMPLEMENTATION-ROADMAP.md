# UNISATCOM Retailer Partner Network — Implementation Roadmap

**Status:** Phase 2 foundation is implemented and closed with conditions. D-01–D-20 have Business Owner/Product Owner approval; the Business Owner confirms lawyer approval of the full package. Phase 3C architecture and implementation-readiness review is in progress. Operational implementation remains gated by independent Security, Finance/Accounting and Technical/Hosting reviews and explicit phase authorization.

## Phase 1 — Inspection and architecture review (completed as documentation only)

- Repository path did not exist; created root plus `docs/architecture/` only.
- At initial inspection there was no Git metadata or application scaffold. Phase 2 subsequently created the local technical foundation, initialized Git, and published the repository to GitHub. The current branch-based documentation reconciliation is separate from the original local foundation history.
- `dotnet` and `npm` executables are available, but project build/test commands cannot run without manifests.
- Architecture proposals and Phase 2 status/operational documents describe design and current scaffold. No business functionality is implemented.
- UNICOMMERCE files, history and database were not changed.

**Decision status:** Business Owner/Product Owner approved D-01–D-20; the Business Owner confirms lawyer approval of the complete package. See `OPEN-DECISIONS.md` and `PHASE-3B-DECISION-AND-APPROVAL-REGISTER.md`. Independent Security, Finance/Accounting and Technical/Hosting reviews remain outstanding. The UNICOMMERCE API owner must separately authorize any integration. Do not infer implementation authorization from decision approval.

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

Complete Phase 3C readiness review: reconcile architecture documents, validate traceability from approved decisions to requirements/data/API/security controls, identify unresolved detailed design and acceptance criteria, and obtain independent Security, Finance/Accounting and Technical/Hosting reviews. Then present a bounded Phase 3 implementation plan for separate explicit authorization. Do not begin live authentication, real data, partner onboarding, repair workflows, financial operations, integrations or production work under this roadmap update.
