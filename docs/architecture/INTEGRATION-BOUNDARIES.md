# UNISATCOM — Integration Boundaries

**Status:** Boundary proposal. No UNICOMMERCE API endpoint, auth mechanism, schema, sandbox or webhook has been confirmed in this work. This document deliberately distinguishes needed capabilities from verified capabilities.

## Systems of record

| Data/capability | System of record | UNISATCOM may retain |
|---|---|---|
| Partner application, business profile, membership/status | UNISATCOM | Full authorized partner domain data under approved retention. |
| Repair job, assignment, diagnosis, quote, status/history | UNISATCOM | Full repair workflow data subject to customer/partner privacy policy. |
| Repair commission, adjustments, payout and statement | UNISATCOM | Immutable financial ledger and reconciliation evidence. |
| Product catalog, SKU/variant and current sell price | UNICOMMERCE | Minimal timestamped read projection/cache if API contract permits; always identify freshness/source. |
| Available-to-sell quantity | UNICOMMERCE | Short-lived display snapshot only; never owned inventory or reservation truth. |
| Parts order, payment, refund, fulfilment and supplier state | UNICOMMERCE | External IDs and minimal status snapshot for partner history only, if allowed. No duplicate order/financial state. |
| Customer identity/account | Owner-defined per interaction | Minimum fields required for a repair; do not import/share customer profiles implicitly. UNICOMMERCE identity is never reused for UNISATCOM auth. |
| Authentication, sessions, partner permissions | UNISATCOM for its application | No shared cookie/signing keys or account authority with UNICOMMERCE. |

## Minimum UNICOMMERCE capabilities to request and confirm

The following are requirements, not claims that routes exist:

1. Authenticated product/variant search and detail, stable IDs/SKUs, localized descriptions and image references where permitted.
2. Current authoritative customer-facing price, currency, price-validity/source timestamp, and eligibility/visibility rules.
3. Availability query with freshness semantics, constraints and explicit statement that a query is not a stock reservation.
4. If supported and contractually approved: create a parts order with authenticated partner reference, customer/recipient details under consent, currency, line identifiers/quantities, idempotency key and response status/reference.
5. If supported: query order status and allowed cancellation/exception state, with ownership authorization and event/update semantics.
6. Error/maintenance/rate-limit responses, version/deprecation policy, sandbox, support contact, API health expectations and reconciliation lookup for uncertain writes.
7. If asynchronous events/webhooks are supported: event schema/version, signature/authentication, replay protection, delivery retries, ordering/duplication semantics, and redelivery mechanism.

UNISATCOM must not implement order creation until owner confirms endpoint, request permissions, payment owner, cancellation/refund/fulfilment boundaries, idempotency behavior and customer-consent flow.

## Authentication proposal

Preferred direction, pending confirmation of provider support: separate machine identity per environment, short-lived credentials, narrow API audience/scopes and rotation via secret manager. OAuth2 client credentials with private-key/JWT or mTLS are possible patterns only if the UNICOMMERCE owner supports them; do not assume either. Use TLS certificate/hostname verification. Never reuse human passwords, browser cookies, UNICOMMERCE JWT signing keys or database credentials. Restrict outbound egress to approved UNICOMMERCE hosts; redact authorization headers from telemetry.

## Request, retry and idempotency lifecycle

1. Validate partner permission, consent, product/price snapshot and requested quantities on UNISATCOM side; the UNICOMMERCE service still performs its authoritative validation.
2. Create local `IntegrationOperation` intent with stable idempotency key, payload digest, correlation ID, partner reference and `Pending` status. Do not hold DB transaction open for network call.
3. Call only approved API endpoint with bounded connect/request timeouts, request size limits and service credentials. Send idempotency key on writes if the provider contract supports it.
4. Classify result: confirmed success, definite rejection, retryable read/transport failure, or `OutcomeUnknown` if the write may have been processed but response was lost.
5. Retry reads for bounded transient failures with backoff/jitter, respect Retry-After/rate limits, circuit-break on sustained faults. Do not retry auth/validation/permission errors.
6. For writes, retry only with documented idempotency guarantees. For unknown outcome, query by idempotency/external reference if supported; otherwise hold for operator reconciliation. Never create a second order blindly.
7. Persist sanitized response classification, external reference, attempts and timestamps. Maintain partner-visible pending/failed status without asserting order/payment success until authoritative confirmation.
8. Reconcile outstanding unknown operations, duplicate/late webhook events and stale projections. Manual recovery requires scoped permission, reason and audit record.

## Failure and data behavior

- UNICOMMERCE outage: keep its functionality unavailable/degraded with safe retry; do not fabricate catalog, price, availability, order or payment state.
- Stale price/availability: show source timestamp and fail closed for order initiation if freshness policy is exceeded; exact threshold owner decision.
- Schema/version mismatch: reject/park response, alert integration owner and avoid applying unknown state.
- Duplicate event/webhook: idempotently record provider event ID and deduplicate; preserve event history.
- Price/stock changes between read and order: UNICOMMERCE revalidates; show authoritative failure/new total and require user reconfirmation where needed.
- Customer PII: send only fields the approved order/repair flow requires; define data controller/processor responsibilities and deletion propagation contract.
- No cross-database reads, triggers, shared storage paths or shared authentication secrets.

## Contract testing and operations

- Unit test adapter mapping, validation, redaction, idempotency and retry classification with mocks.
- Contract tests use owner-provided schemas/examples and check version compatibility.
- Sandbox tests cover auth expiry, rate limits, timeouts, duplicate requests, unknown outcomes, stale price/stock, invalid order, delayed/duplicate webhook, cancellation boundaries and reconciliation.
- Production changes require approved integration contract version, secret rotation procedure, support/on-call ownership, alerting, audit retention and rollback/disable switch.

## Required approvals before integration

UNISATCOM product/business owner, UNICOMMERCE API/data owner, both security owners, privacy/legal owner for PII transfer, and finance/operations owner for order/payment/payout boundaries. Record confirmed endpoints, scopes, schemas, idempotency, SLA/rate limits, event semantics and support path in a reviewed contract; until then capabilities above remain unverified.
