# UNISATCOM Retailer Partner Network — Security Model

**Status:** Review proposal; no code or infrastructure exists. This is not a security certification or legal compliance claim.

## Trust and tenant model

- Retailer business is the tenant. Users can belong to multiple businesses through explicit active memberships; a business can have multiple staff accounts. Every request resolves a permitted membership and applies partner scope in the application/data-access layer. Never rely on frontend filtering or user-supplied PartnerId.
- Technician access is job-scoped to current assignment plus approved operational grants. Transfer revokes normal current-job access for prior assignee while immutable history remains available to authorized staff.
- Platform admins are not automatically entitled to read customer or finance data; use separate support, partner-approval, repair-operations, finance and security permissions with just-in-time access where appropriate.
- UNISATCOM identity is independent from UNICOMMERCE. PartnerCode is non-secret correlation data, not authentication.

## Proposed role/permission model (approval required)

- Partner Owner: manage their business profile and memberships, submit/view jobs, see partner prices and own ledger/statements.
- Partner Staff: same only if granted by partner owner/admin; limit membership management and financial visibility by permission.
- Technician: assigned jobs only; diagnosis/status/note actions allowed by transition matrix; no partner ledger or unrelated customer data.
- Dispatcher/Repair Operations: assignment/transfer and approved repair transitions within operational scope.
- Partner Reviewer: approve/reject/suspend/reactivate partners; cannot approve own application.
- Pricing Manager: propose pricing; separate authorized approver publishes/effects rules.
- Finance Operator: prepare adjustments/payout batches/reconciliation; separate Finance Approver approves material actions.
- Auditor/Support: read-only, time-limited scope, reason/ticket and audit; redact sensitive fields by default.
- Platform Administrator: technical configuration only; business/finance privileges are not implied.

Exact roles, thresholds and dual-control rules require stakeholder approval.

## Authentication and browser/API protections

Use a maintained identity solution with modern password hashing, account verification/recovery, lockout/rate limiting, session revocation and MFA for staff/finance/admin roles. Never store plaintext passwords or long-lived privileged browser secrets. Select same-origin BFF/cookie or bearer-token architecture before implementation. If cookies: Secure, HttpOnly, appropriate SameSite, narrow host/path, CSRF protection for unsafe requests, exact CORS origins and no wildcard credentials. If bearer: short lifetime, controlled refresh/revocation, XSS protections, no token in local/session storage unless a reviewed exception. Enforce HTTPS, HSTS at appropriate edge, strict input validation, safe headers, request bounds and anti-enumeration controls.

## Customer data and repair tracking

Recommended default: originating partner retains customer relationship; UNISATCOM processes only minimum contact/device/repair details needed to coordinate the job and notifications. Do not import UNICOMMERCE customer profiles or credentials. Any customer contact sharing/order association must be explicitly authorized, purpose-limited, logged, and approved by both owners. Guest tracking, if approved, uses expiring/revocable hashed capability tokens, minimal status-only views and rate limits; no contact, internal notes, finance, technician details, or cross-tenant data.

Partner/technician/admin views are separately filtered. Repair notes use explicit audience labels. Customer-facing warranty, failed-repair and dispute decisions are business/legal approvals; API must not silently promise refunds or warranties.

## Repair image/document storage

Use private object storage outside executable web roots. Generate opaque object keys; never trust user filename/path/MIME. Enforce allowlisted image/document formats, size/count/dimension/decompression limits, magic-byte/content parsing, malware scanning/quarantine, metadata stripping policy, encryption and short-lived authorized retrieval. Validate access against repair + partner/technician membership at every upload/download. Log uploader, content hash, scan state and read/write audit. Define attachment retention/legal hold before enabling uploads.

## Financial integrity

Server computes all prices, commission state and balance from versioned rule/quote snapshots and immutable ledger. Decimal arithmetic, currency code and approved rounding. Unique idempotency/source constraints prevent duplicate entries. Adjustments/reversals are new signed events with reason and approver, not updates/deletes. Keep independent lifecycle states and payout reconciliation evidence. Separate propose/approve/pay/reconcile permissions. Do not store raw MoMo PINs, bank credentials or provider secrets; payout destinations must be tokenized/provider-managed where possible.

## Audit events (minimum proposal)

Audit actor/service, effective partner scope, action, target IDs, UTC time, before/after redacted summary, reason/ticket, outcome, correlation/idempotency IDs for:

- Login/security changes, membership grants/revocations, role/permission changes, failed authorization on sensitive objects.
- Partner application evidence access, decisions, status suspension/reactivation/closure.
- Repair creation, view of protected customer fields, assignment/transfer, transitions, diagnosis/notes visibility, attachment upload/download/delete/scan, quote acceptance, cancellation/failure/completion/delivery and dispute/warranty actions.
- Pricing/commission rule proposal/approval/effective change, earning posting, adjustment/reversal/dispute, payout initiation/approval/submission/confirmation/failure, and reconciliation resolution.
- UNICOMMERCE credentials/config changes, request intent/attempt/result, idempotency conflicts and manual recovery.
- Exports, support access, retention deletion/legal hold, and administrative configuration.

Audit storage is append-only/restricted, monitored and retained under approved policy. Logs must exclude credentials, raw capability tokens, reset links, full personal payloads and sensitive financial secrets.

## Retention, backups, monitoring

Propose minimize/retain customer contact and attachments only for repair, warranty/dispute and approved legal/accounting periods; schedule deletion/de-identification, retain legal holds, audit deletion itself, and document customer rights workflow. Partner/accounting ledger/audit retention period requires Ghana-qualified accounting/legal/privacy advice. Encrypt backups and object storage, segregate keys/roles, define RPO/RTO, keep immutable/isolated backups, test restore and access controls, and define expiry/deletion from backup copies. Configure alerts for cross-tenant denial spikes, privileged changes, payout/reconciliation anomalies, upload scanning failures, auth abuse, integration unknown outcomes and backup failures. Exact intervals/owners require operations approval.

## Ghana launch considerations — not legal advice

Confirm GHS as initial operating/reporting currency and define decimal/minor-unit, rounding, FX and settlement rules with finance. Evaluate licensed/provider-supported Mobile Money and bank payout options; provider onboarding, settlement reconciliation, fees, reversals, KYC and contractual duties require confirmation. Decide business/retailer verification evidence and retention with compliance/legal. Review customer notices/consent, data controller/processor roles, breach/retention/deletion, cross-border hosting and applicable Ghanaian data protection, consumer, electronic transaction, tax, financial/payment and recordkeeping obligations with qualified Ghana counsel and competent authorities. Do not state compliance until reviewed and evidenced.

## Verification before launch

Test cross-tenant IDOR and multi-membership context switching; technician transfer revocation; every endpoint role matrix; CSRF/session/logout; guest tracking guessing/replay/expiry; upload content/parser abuse; ledger duplicate/reversal and payout approvals; integration auth/timeout/replay/unknown outcome; backup restore; secret/dependency scans; independent security assessment and staged incident exercise.


## Phase 3.1 approved authentication/evidence addendum — 26 December 2026

The Business Owner has selected the same-origin BFF with server-managed sessions, Secure/HttpOnly host-only cookies, SameSite=Strict as the default subject to documented compatibility review, and anti-forgery tokens plus Origin validation for state-changing requests. Every protected request revalidates session, account, active partner membership and permission server-side. Logout, suspension, membership revocation and role changes require server-side invalidation/re-evaluation. Browser storage must not contain session or bearer secrets. This supersedes the earlier undecided cookie-versus-bearer sentence above. Phase 3 binary evidence uploads are deferred; only structured metadata and out-of-band reference IDs are permitted. No object keys, raw files, upload/download routes or public evidence URLs in Phase 3.

See `PHASE-3.1-DETAILED-DESIGN-BASELINE.md` for cookie/CSRF controls, proposed role matrix, invitation/recovery/offboarding safeguards, duplicate detection, last-owner invariant and remaining review conditions. These are design requirements, not implemented controls or independent Security approval.
