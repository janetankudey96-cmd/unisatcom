# UNISATCOM Retailer Partner Network — API Contracts

**Status:** Proposed contract shape only. No routes, DTOs, API implementation, or UNICOMMERCE capability are verified. Do not treat example route names below as existing endpoints.

## Contract invariants

- Use `/api/v1`; OpenAPI and versioned DTOs, never EF entities.
- UTC RFC 3339 timestamps; decimal JSON values plus explicit ISO currency; launch currency GHS only after finance approval.
- Server-side input validation, consistent sanitized problem details, trace/correlation ID, bounded pagination/request sizes, rate limits and allowlisted filters.
- Tenant scope comes from validated identity membership plus resource authorization. Caller-supplied `PartnerId` is not authority.
- Idempotency required for repair submissions where replay matters, commission postings/adjustments, payouts and remote order writes; document key scope, retention, payload-hash conflict behavior, and replay response.

## UNISATCOM API groups (proposal)

### Partner and membership

- Application submit/status and staff-only decision operations. Evidence accepts structured metadata and opaque out-of-band verification reference IDs only; there are no upload, download, preview or file-serving routes in Phase 3.
- Partner self-profile returns only current membership context; multi-business users select an authorized membership/context and the server rechecks session, account, membership, partner status and permission on every protected request.
- Staff partner list/detail/status/approval endpoints require specific permissions and audit reasons.
- No public partner lookup by sequential ID. Guest tracking, if approved, uses an opaque high-entropy expiring bearer capability with minimal read-only fields and revocation.

### Repairs

- Partner-scoped repair intake/list/detail.
- Dispatcher-only assignment/transfer command; every prior assignment remains visible in authorized history.
- Transition command requires target status, expected version, reason and optional customer-notice request; server validates transition/actor and atomically records event.
- Diagnosis, notes, quotes, attachments, completion, failed repair, cancellation and dispute endpoints enforce visibility and actor policies.
- Customer tracking must not reveal technician private data, partner internal notes, commission, customer contact, or other repair records.

### Pricing and ledger

- Partner-pricing read returns only effective current price rules and applicability; accepted quotes retain immutable snapshots.
- Staff pricing/commission rule commands are permission-gated, versioned, effective-dated and audited; finance approval is distinct from proposing.
- Partner commission statement/list reads are partner-scoped and server-derived.
- Adjustment, dispute, approval, payment initiation, payout confirmation and reconciliation commands are separate; append ledger/status events, use idempotency, and preserve reason/approver.
- Never accept frontend balance or treat a client-submitted commission amount as authoritative.

### Reports

- Partner repair/commission reports only for current authorized partner scope.
- Staff technician/performance reports require explicit operational permissions and constrain data by organizational scope.
- Exports are authorized, expiring, audited and protected from enumeration/cache leakage.

## UNICOMMERCE capability contract: unverified checklist

The system needs possible remote operations for catalog/product/variant search, authoritative current sell prices, availability/freshness, partner identification or eligibility if supported, parts-order creation, order status, and error/maintenance information. These are requirements to discuss with the UNICOMMERCE owner, not claimed existing endpoints.

Before implementing, obtain written confirmation of:

- Actual base URLs, API versions, schemas and environment/sandbox availability.
- Service-to-service authentication method, credential scopes, audience, rotation and revocation.
- Whether partner identity/PartnerCode is accepted and what authorization/consent is required for purchases.
- Catalog, price, stock/availability semantics and freshness guarantees.
- Whether order creation is supported; payment, customer ownership, fulfilment, cancellation, refunds and order-status owners.
- Idempotency semantics, duplicate detection, timeouts, rate limits, retry guidance, API deprecation and support escalation.
- Any webhooks: signature verification, replay windows, retry behavior and event ordering.

No endpoint path, payload, OAuth scope, webhook, or permission is assumed to exist. Integration adapter interfaces should remain behind UNISATCOM ports until the contract is reviewed.

## Service authentication and resilience proposal

Recommended default pending owner/security approval: dedicated service identity with short-lived signed client credentials or mutual TLS, narrowly scoped to only confirmed read operations and specifically approved order operations; secrets held in a secret manager. Do not reuse human session cookies, user passwords, JWT signing keys, or database credentials. Authentication method depends on UNICOMMERCE support.

For reads, short timeout and bounded retry with exponential backoff/jitter for transient failures, respecting rate-limit guidance. For writes, send idempotency key and stable request hash; persist intent first, call remote outside DB transaction, persist result. A timeout/connection loss after dispatch is `OutcomeUnknown`: query by idempotency key/reference if supported, otherwise quarantine for reconciliation before retry. Use circuit breaker/backpressure and partner-facing pending state. Do not retry validation/auth errors or non-idempotent write without confirmed safe lookup. Audit attempts/outcomes with correlation ID and redacted payload hash.

## Errors, authorization, evolution

Use 401 unauthenticated, 403 authenticated/forbidden, optionally 404 for unauthorized object non-disclosure, 409 concurrency/idempotency/state conflict, 422 semantic validation, 429 throttled, sanitized 5xx. Error bodies expose stable code/message/trace ID only. Contract changes are compatibility-checked; breaking changes require a new major API version and migration plan. Mock provider tests precede sandbox contract tests; production credentials are never used in CI.


## Phase 3.1 API contract addendum — 26 December 2026

Phase 3 partner application evidence endpoints accept structured metadata and opaque out-of-band verification reference IDs only. No multipart upload, direct object-store upload, file download, preview, public/static evidence URL or binary content endpoint is permitted. The reference ID does not authorize retrieval.

Browser-facing Phase 3 API traffic is same-origin through the BFF. Authentication uses a server-managed session cookie (Secure, HttpOnly, host-only; SameSite=Strict default subject to compatibility review) and anti-forgery token plus Origin validation for state-changing requests. The server validates session, active membership and permission on every protected request. No browser bearer-token storage or wildcard credentialed CORS. The Phase 3 lifecycle excludes Closed; Rejected is terminal for an application and any reapplication is a new linked application. Duplicate-review responses must be generic and must not disclose another applicant or application. See `PHASE-3.1-DETAILED-DESIGN-BASELINE.md` for the complete design and remaining review gates. These contracts are proposals, not implemented routes.


## Phase 3.1 endpoint-to-role permission matrix

This matrix is the Phase 3 authorization baseline. It is a design contract, not evidence that routes or permissions are implemented. Every listed operation also requires authenticated active session, active account, valid partner context where applicable, server-side tenant scoping, CSRF validation for state-changing browser requests, and audit where indicated.

| Proposed operation / API capability | Applicant | Partner Owner | Partner Admin | Partner Staff | Partner Reviewer | Platform Technical Administrator | Security Auditor / Support |
|---|---:|---:|---:|---:|---:|---:|---:|
| Submit own application; read own application status | Own only | — | — | — | — | — | — |
| Read review queue and application evidence metadata | — | — | — | — | Yes, assigned review scope | — | Read-only only if separately granted, ticket-bound |
| Approve/reject application; suspend/reactivate partner | — | — | — | — | Yes, independent reviewer; never own application | — | — |
| Read own partner profile/workspace | — | Yes | Yes | Yes, granted scope | — | — | Read-only only if separately granted, ticket-bound |
| Update partner profile | — | Yes | Delegated fields only | — | — | — | — |
| Invite ordinary Staff/Admin membership | — | Yes | Delegated ordinary staff actions only | — | — | — | — |
| Revoke/demote ordinary membership | — | Yes, subject to last-Owner invariant | Delegated ordinary staff actions only; cannot alter ownership | — | — | — | — |
| Grant, revoke or transfer Partner Owner | — | Owner transfer only with verified replacement and audited confirmation; cannot remove final active Owner | — | — | — | — | — |
| Select active partner context | — | Own active memberships only | Own active memberships only | Own active memberships only | Assigned review context only | No partner context by technical role | Explicit time-limited scope only |
| Technical health/configuration | — | — | — | — | — | Technical scope only; no implied business-data access | — |
| Read audit/support evidence | — | Own partner-scoped permitted events | Delegated partner-scoped events | — | Review-scope events | Technical logs only, redacted | Read-only, time-limited, ticket/reason-bound |

A dash means denied. No generic Admin role exists. No Phase 3 role receives repair, customer, technician, finance, payout or UNICOMMERCE permissions. Partner Admin cannot create/transfer an Owner or approve applications. Platform Technical Administrator cannot perform business approvals or obtain partner-data access merely by holding the technical role. Support/auditor access must be explicitly granted, read-only, scoped, ticket/reason-bound, time-limited and audited.

## Phase 3.1 BFF, revocation and lifecycle contract

All browser-facing Phase 3 requests use the same-origin BFF. Session cookies are server-managed, opaque, Secure, HttpOnly and host-only, with SameSite=Strict as the default subject to documented compatibility review. State-changing requests require a session-bound anti-forgery token and valid Origin/Referer policy. No browser bearer-token storage, wildcard credentialed CORS or cross-origin browser API is permitted.

Authorization freshness SLA: **0 seconds / immediate on subsequent requests after the revocation transaction commits**. The BFF must read authoritative session/account/partner/membership/role state from the database for every protected request; no in-memory authorization or membership cache may be used. A request whose authorization check completed before the revocation commit may already be in flight and is not retroactively cancelled by this SLA; every subsequent protected request whose validation occurs after commit must fail closed. Session expiry durations and MFA policy remain explicit pre-coding Security/Business Owner decisions and must not be improvised by developers.

The only Phase 3 partner lifecycle transitions are PendingReview→Approved/Rejected and Approved↔Suspended. Rejected is terminal for its application; reapplication, if permitted, is a new linked application. There is no Closed state, command or endpoint in Phase 3.
