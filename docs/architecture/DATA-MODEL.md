# UNISATCOM Retailer Partner Network — Data Model

**Status:** Conceptual proposal only. No schema, database, migrations or code exist. Business and privacy decisions are captured in `OPEN-DECISIONS.md`.

## Modeling invariants

- Independent UNISATCOM schema and migrations; never share UNICOMMERCE tables or database.
- UUID internal IDs; separate unique, non-secret `PartnerCode` for correlation only.
- A business has multiple user memberships; one user may belong to multiple partner businesses. Every tenant-owned record contains `PartnerId` and authorization checks membership/role at request time. Recommended; requires approval.
- Store timestamps as UTC, money as decimal/numeric with explicit currency, and use optimistic concurrency on mutable workflows.
- Financial records are append-only: reverse/adjust with linked entries, never edit/delete posted history.

## Identity and partner entities (proposed)

- `UserAccount`: identity subject, normalized login identifier, security/status metadata; password hash owned by vetted identity framework.
- `Partner`: internal ID, unique PartnerCode, legal/trading name, verified profile fields, market/currency, status and reason, reviewer/approval timestamps, version.
- `PartnerApplication`: applicant, submitted profile/evidence metadata, verification checklist, state, reviewer decision/reason and timestamps. Phase 3 evidence is metadata-only: controlled type, checklist/assertion, opaque out-of-band verification reference ID, verification state, reviewer/time/reason and retention/disposition metadata. The reference is not a URL, object key, token or authorization capability.
- `PartnerMembership`: PartnerId + UserId + scoped role/status, inviter/approver, starts/ends, unique active membership rule and PostgreSQL `xmin` concurrency token. Supports multiple partners per user and multiple users per partner.
- `PartnerStatusEvent`: append-only submission/approval/rejection/suspension/reactivation history. Phase 3 defines no closure event.
- `Role`, `Permission`, and scoped grants: permissions are evaluated in partner and organization context, never solely from a user-wide role.
- `TechnicianProfile`: optional account, employment/contract status, qualification/coverage metadata; no unneeded sensitive information.

Phase 3 partner statuses are limited to `PendingReview`, `Approved`, `Rejected` and `Suspended`, with transitions `PendingReview → Approved/Rejected` and `Approved ↔ Suspended`. `Rejected` is terminal for that application; any permitted reapplication is a new linked application. No `Closed` state or command exists in Phase 3. Suspension denies access while preserving history; reactivation is a new audited event.

## Repair and customer-reference entities

- `RepairJob`: PartnerId, public opaque tracking reference, minimal customer reference/contact if approved, device identifiers, reported fault, current state, assigned technician, priority, quote and lifecycle timestamps, version.
- `RepairStatusEvent`: immutable from/to state, actor, reason, timestamp, correlation, and visibility.
- `RepairAssignment`: job, technician, assigning actor, start/end, accept/decline/transfer reason; retain previous assignments.
- `RepairDiagnosis`, `RepairNote` and revisions: author, timestamp, explicit internal/partner/customer visibility, change history.
- `RepairQuote`/`RepairQuoteLine`: immutable accepted price snapshot, service/labour/parts references, currency, tax/discount components where approved, validity and acceptance evidence.
- `RepairOutcome`: completed, failed/irreparable, cancelled, rejected, warranty/dispute outcome, customer notice and financial impact reference; exact states and consequences require approval.
- `RepairAttachment` (future Phase 4 only): if separately approved, private object key, content digest, verified media type, size, uploader, scan state, visibility, retention/expiry and access audit. This is not a Phase 3 entity or capability.
- `GuestTrackingGrant`: if approved, store hash of high-entropy random token, repair ID, minimal permitted view, expiry/revocation, creation/rate-limit metadata. Never store the raw token.

Proposed states include `Submitted`, `UnderReview`, `Accepted`, `Assigned`, `Diagnosing`, `AwaitingParts`, `InRepair`, `QualityCheck`, `Completed`, `Delivered`, plus controlled `Rejected`, `Cancelled`, and `Failed`. Status transition graph, actor policy, customer notification, and commission consequence are explicit approval items.

## Pricing and financial ledger

- `RepairPriceRule`: service, market, optional partner scope, currency, labour/service components, effective period, proposer/approver, version/status. Reject overlapping active rules for same scope.
- `CommissionRule`: effective-dated formula version, eligible quote components, rate/fixed component, exclusions, rounding/currency policy and approval. Snapshot into earning record.
- `CommissionLedgerEntry`: partner, repair/source ID, entry kind, signed decimal amount, currency, rule/input snapshot, lifecycle state, effective and posting times, idempotency key, correlation, actor, optional dispute link. Unique source + rule/version + posting type/idempotency key prevents duplicate awards.
- Proposed commission lifecycle: `Pending` → `Approved` → `Paid`, or `Disputed`/`OnHold`; corrections use a linked `Reversed` entry and optional replacement entry. Never delete/recalculate historical entries in place.
- `CommissionAdjustment`: separate reasoned debit/credit entry, source, proposer, required approver and dispute reference.
- `PartnerPayment`: payout batch/instruction, partner/currency/amount, destination token/reference (no raw bank/MoMo credentials), initiator/approver, provider reference, submitted/settled/failed/reversed state events and reconciliation link.
- `ReconciliationBatch`/`ReconciliationLine`: provider statement/source reference, imported-file digest, expected/observed amounts, match/variance state, reviewer and resolution. Raw financial statements protected by restricted access and retention.
- `FinancialStatement`: immutable period, currency, ledger watermark/hash, generated time and download metadata; balance derived server-side from ledger and confirmed payouts.

Recommended commission formula is in SYSTEM-ARCHITECTURE.md. Calculation basis, payout calendar, MoMo/bank rail, taxes, rounding, dispute window and approval duties require finance/legal approval.

## Integration entities

- `ExternalReference`: system + entity type + external ID + local entity ID + first/last observed time; unique per source.
- `IntegrationOperation`: provider, contract version/operation, idempotency key, correlation ID, request digest, sanitized outcome, attempt schedule/status, external object ID, reconciliation state. Never store credentials or unrestricted payloads.
- `OutboxMessage`: local event and payload version, idempotency key, delivery attempts/state for notifications or remote orchestration.
- Optional parts order projection: external UNICOMMERCE order ID and minimal status/last-seen timestamp only; no duplicate lines/payment/refund/inventory source of truth.

## Audit and constraints

- `AuditEvent`: actor/service identity, action, target, partner scope, UTC time, reason, success/failure, correlation ID, redacted change summary. Append-only; restricted writer/read permissions.
- DB constraints: unique partner code; normalized user IDs/email policy; one active membership per defined user/partner role as approved; valid money/currency; valid effective ranges; unique idempotency/source keys; foreign keys and row-level ownership consistency.
- Atomic transactions: partner approval + membership, repair status + status event, commission posting + unique idempotency/source row, payout/reconciliation event + audit. Remote calls never occur inside those DB transactions.

## Data lifecycle proposal (requires approval)

Operational customer contact and repair attachments are retained only while needed for service, dispute/warranty/legal obligations, then deleted or de-identified under an approved schedule. Partner, financial ledger, payout and audit data may require longer statutory/business retention; periods must be set by Ghana-qualified legal/accounting review. Legal hold pauses deletion. Backups are encrypted, access-restricted, retention-limited, and restore-tested; deletion from backups follows documented expiry/crypto-erasure policy.


## Phase 3.1 approved evidence and lifecycle addendum — 26 December 2026

For Phase 3, replace the earlier proposed `EvidenceReference` object-key/digest/scan model with metadata-only evidence records: controlled evidence type, checklist/assertion metadata, opaque out-of-band verification reference ID, verification state, reviewer/time/reason, and retention/disposition metadata. The reference ID is not a URL, credential or authorization capability. No binary, object key, upload URL, content digest, file scan state or file storage record is part of Phase 3.

Phase 3 partner statuses are limited to `PendingReview`, `Approved`, `Rejected` and `Suspended`; transitions are PendingReview→Approved/Rejected and Approved↔Suspended. Rejected is terminal for that application. Any permitted reapplication creates a new linked application. Defer `Closed` state and commands from Phase 3. Use PostgreSQL `xmin` for optimistic concurrency after provider mapping is validated; PartnerCode uses a unique constraint and bounded retry only on unique collision. See `PHASE-3.1-DETAILED-DESIGN-BASELINE.md`. These are design constraints, not a schema or migration authorization.


## Phase 3.1 reconciliation — concurrency and lifecycle precision

For every Phase 3 transaction that revokes, suspends, disables or demotes a Partner Owner membership, acquire the parent Partner row lock first, inside the same database transaction, using the equivalent of:

```sql
SELECT id FROM partners WHERE id = @partnerId FOR UPDATE;
```

Only after acquiring that lock may the transaction count active Partner Owner memberships and determine whether the proposed mutation would leave at least one active Owner. If it would leave none, reject the operation unless the same atomic transaction activates a verified replacement Owner. All code paths that mutate PartnerMembership ownership/status must acquire the same parent-row lock first; acquire additional membership-row locks afterward in deterministic ID order. Perform the membership mutation and append-only audit event in the same transaction. PostgreSQL `xmin` remains the optimistic concurrency token for individual mutable rows; it does not replace this partner-scoped serialization lock. This rule prevents two concurrent owner removals from each observing two owners and both committing.

Phase 3 mutable Partner, PartnerApplication and PartnerMembership records use PostgreSQL `xmin` as the optimistic concurrency token, with provider mapping validated against the pinned EF Core/Npgsql version. PartnerCode has a database unique constraint; retry only unique-code collisions, using a bounded number of fresh cryptographically random candidates. Do not retry unrelated database failures.

The Phase 3 partner state machine excludes `Closed`. Evidence is metadata-only and out-of-band; Phase 3 has no binary, object-key, upload, download, scan or public evidence-file fields/endpoints. See `PHASE-3.1-DETAILED-DESIGN-BASELINE.md` for the complete decision record. These are design constraints, not schema or migration authorization.
