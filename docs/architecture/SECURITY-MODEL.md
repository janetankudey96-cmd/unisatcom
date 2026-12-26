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

Phase 3 uses the owner-selected same-origin BFF with server-managed opaque sessions. Cookies are Secure, HttpOnly and host-only, with SameSite=Strict as the default subject to documented compatibility review. State-changing requests require a session-bound anti-forgery token and server-side Origin/Referer validation. The BFF validates session, account, active partner status, membership and permission against authoritative database state on every protected request. No in-memory authorization or membership caching is permitted. Do not store session or bearer secrets in browser localStorage/sessionStorage; do not enable wildcard credentialed CORS or a cross-origin browser API. Rotate session identifiers after authentication and privilege/context changes; invalidate server-side on logout, account disablement, partner suspension, membership revocation and role change. Enforce HTTPS, HSTS at the edge, strict input validation, safe headers, request bounds, rate limits and anti-enumeration controls. Exact idle/absolute expiry and MFA policy are mandatory pre-coding decisions recorded below.

## Customer data and repair tracking

Recommended default: originating partner retains customer relationship; UNISATCOM processes only minimum contact/device/repair details needed to coordinate the job and notifications. Do not import UNICOMMERCE customer profiles or credentials. Any customer contact sharing/order association must be explicitly authorized, purpose-limited, logged, and approved by both owners. Guest tracking, if approved, uses expiring/revocable hashed capability tokens, minimal status-only views and rate limits; no contact, internal notes, finance, technician details, or cross-tenant data.

Partner/technician/admin views are separately filtered. Repair notes use explicit audience labels. Customer-facing warranty, failed-repair and dispute decisions are business/legal approvals; API must not silently promise refunds or warranties.

## Repair image/document storage — future Phase 4 only

Binary evidence/repair-file upload is excluded from Phase 3. Phase 3 stores structured evidence metadata and opaque out-of-band verification reference IDs only; no object keys, upload/download/preview routes, public/static URLs, file scan pipeline or object storage is permitted. Any future Phase 4 attachment capability requires a separate approved storage, malware scanning, access-control, retention and privacy design before implementation.

## Financial integrity

Server computes all prices, commission state and balance from versioned rule/quote snapshots and immutable ledger. Decimal arithmetic, currency code and approved rounding. Unique idempotency/source constraints prevent duplicate entries. Adjustments/reversals are new signed events with reason and approver, not updates/deletes. Keep independent lifecycle states and payout reconciliation evidence. Separate propose/approve/pay/reconcile permissions. Do not store raw MoMo PINs, bank credentials or provider secrets; payout destinations must be tokenized/provider-managed where possible.

## Audit events (minimum proposal)

Audit actor/service, effective partner scope, action, target IDs, UTC time, before/after redacted summary, reason/ticket, outcome, correlation/idempotency IDs for:

- Login/security changes, membership grants/revocations, role/permission changes, failed authorization on sensitive objects.
- Partner application evidence-metadata access, decisions, status suspension/reactivation.
- Repair creation, view of protected customer fields, assignment/transfer, transitions, diagnosis/notes visibility, (future-phase only) attachment upload/download/delete/scan, quote acceptance, cancellation/failure/completion/delivery and dispute/warranty actions.
- Pricing/commission rule proposal/approval/effective change, earning posting, adjustment/reversal/dispute, payout initiation/approval/submission/confirmation/failure, and reconciliation resolution.
- UNICOMMERCE credentials/config changes, request intent/attempt/result, idempotency conflicts and manual recovery.
- Exports, support access, retention deletion/legal hold, and administrative configuration.

Audit storage is append-only/restricted, monitored and retained under approved policy. Logs must exclude credentials, raw capability tokens, reset links, full personal payloads and sensitive financial secrets.

## Retention, backups, monitoring

Propose minimize/retain customer contact and attachments only for repair, warranty/dispute and approved legal/accounting periods; schedule deletion/de-identification, retain legal holds, audit deletion itself, and document customer rights workflow. Partner/accounting ledger/audit retention period requires Ghana-qualified accounting/legal/privacy advice. Encrypt backups and object storage, segregate keys/roles, define RPO/RTO, keep immutable/isolated backups, test restore and access controls, and define expiry/deletion from backup copies. Configure alerts for cross-tenant denial spikes, privileged changes, payout/reconciliation anomalies (future phase), authentication abuse, integration unknown outcomes (future phase) and backup failures. Exact intervals/owners require operations approval.

## Ghana launch considerations — not legal advice

Confirm GHS as initial operating/reporting currency and define decimal/minor-unit, rounding, FX and settlement rules with finance. Evaluate licensed/provider-supported Mobile Money and bank payout options; provider onboarding, settlement reconciliation, fees, reversals, KYC and contractual duties require confirmation. Decide business/retailer verification evidence and retention with compliance/legal. Review customer notices/consent, data controller/processor roles, breach/retention/deletion, cross-border hosting and applicable Ghanaian data protection, consumer, electronic transaction, tax, financial/payment and recordkeeping obligations with qualified Ghana counsel and competent authorities. Do not state compliance until reviewed and evidenced.

## Verification before launch

Test cross-tenant IDOR and multi-membership context switching; technician transfer revocation; every endpoint role matrix; CSRF/session/logout; guest tracking guessing/replay/expiry; upload content/parser abuse; ledger duplicate/reversal and payout approvals; integration auth/timeout/replay/unknown outcome; backup restore; secret/dependency scans; independent security assessment and staged incident exercise.


## Phase 3.1 approved authentication/evidence addendum — 26 December 2026

The Business Owner has selected the same-origin BFF with server-managed sessions, Secure/HttpOnly host-only cookies, SameSite=Strict as the default subject to documented compatibility review, and anti-forgery tokens plus Origin validation for state-changing requests. Every protected request revalidates session, account, active partner membership and permission server-side. Logout, suspension, membership revocation and role changes require server-side invalidation/re-evaluation. Browser storage must not contain session or bearer secrets. This supersedes the earlier undecided cookie-versus-bearer sentence above. Phase 3 binary evidence uploads are deferred; only structured metadata and out-of-band reference IDs are permitted. No object keys, raw files, upload/download routes or public evidence URLs in Phase 3.

See `PHASE-3.1-DETAILED-DESIGN-BASELINE.md` for cookie/CSRF controls, proposed role matrix, invitation/recovery/offboarding safeguards, duplicate detection, last-owner invariant and remaining review conditions. These are design requirements, not implemented controls or independent Security approval.


## Phase 3.1 approved BFF and revocation semantics

The revocation propagation SLA is **0 seconds (immediate) for every subsequent protected HTTP request after the revocation transaction commits**. Each protected request must query authoritative server-side session, account, partner status, membership and role state. There is no in-memory authorization/session-membership cache and no stale authorization snapshot. A request that completed its authorization check before the revocation commit may be in flight and is not guaranteed to be cancelled; the next request whose authorization check occurs after commit must be denied. This is the precise meaning of immediate revocation for this design.

### HMAC duplicate-detection key management and matching policy

Use a dedicated HMAC-SHA-256 key held only in the server-side secret manager, separate from session-signing, encryption and other application secrets. Store a key-version identifier beside each keyed matching value; never store the raw source identifier solely for matching. Rotation is versioned and staged: introduce the new active key version, compute new-version values for records whose source values are lawfully retained, query both active and still-valid prior versions during a bounded migration window, verify coverage, then retire the old key and delete old-version values. Old keys must not be retained indefinitely; rotation and destruction are audited. A key compromise triggers immediate key retirement and incident handling. Exact retention period and rotation cadence must be approved before implementation.

Matching thresholds are review signals only and never automatic rejection: (1) exact normalized business registration identifier match, where collection is independently justified, routes to restricted manual review; (2) both verified normalized business phone and verified business email matching routes to high-priority manual review; (3) a single verified contact match is a weak signal and cannot alone block an application. Shared family/agent contacts and multi-branch businesses require human resolution. Public responses remain generic and must not disclose a match or another applicant. Normalization rules and the matching policy version are recorded for reproducibility.

### Last active Partner Owner concurrency control

Every membership mutation that could revoke, suspend, disable or demote an active Partner Owner must, inside its transaction, acquire a row-level lock on the parent Partner first (equivalent to `SELECT id FROM partners WHERE id = @partnerId FOR UPDATE`). Only after the lock is held may the transaction count remaining active Partner Owner memberships. If the mutation would leave zero active Owners, reject it unless a verified replacement Owner is activated in the same transaction. All ownership-changing code paths must follow this lock order; lock membership rows afterward in deterministic order. Persist the membership mutation and audit event atomically. PostgreSQL `xmin` protects individual row updates but does not replace the parent Partner lock that serializes competing owner changes.

### MFA and session expiry — mandatory pre-coding decisions

MFA is mandatory for every Partner Reviewer, Platform Technical Administrator and Security Auditor/Support account. Partner Owner, Partner Admin and Partner Staff MFA policy must be explicitly approved before any partner account authentication is implemented; developers must not choose a weaker default. Exact idle and absolute session lifetime values, reauthentication triggers and concurrent-session policy likewise require documented Security/Business Owner approval before coding. Until those decisions are recorded, authentication implementation remains blocked.

### Phase 3 permission baseline

The endpoint-to-role permission matrix in `API-CONTRACTS.md` is normative for Phase 3 design. No generic Admin permission exists; Partner Admin cannot transfer ownership or approve applications; Platform Technical Administrator has no implied business-data access; support/auditor access is read-only, time-limited, ticket/reason-bound and audited. No repair, customer, finance, payout or UNICOMMERCE permission is in Phase 3.
