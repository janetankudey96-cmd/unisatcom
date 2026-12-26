# UNISATCOM — Phase 3 Implementation Specification and Delivery Plan

**Document reference:** USC-P3-IMP-001  
**Version:** 0.1  
**Prepared:** 26 December 2026  
**Status:** Draft implementation baseline — owner authorization received; independent review gates remain open  
**Repository:** `janetankudey96-cmd/unisatcom`  
**Branch:** `docs/phase-3b-decision-consolidation`

## 1. Purpose and authorization record

This document translates the approved Phase 3 business direction into a bounded implementation proposal.

On 26 December 2026, the Business Owner explicitly authorized proceeding toward Phase 3 implementation. This is a separate owner authorization, but it does **not** waive the previously agreed prerequisites: the independent Security review and Technical/Hosting review must return documented outcomes before operational Phase 3 coding begins. The authorization also does not authorize merging this draft PR, production deployment, live data, or later phases.

The latest recorded CI verification for commit `cdc8dbd5fece02c7492221130befaea351430a63` showed Backend CI and Frontend CI successful for both push and pull-request events. CI success is a build/test signal, not a specialist review or release approval.

## 2. Phase 3 objective

Deliver a secure, auditable partner-management foundation that allows a retailer to apply, undergo human verification, receive a unique partner code after approval, manage authorized staff memberships, and access only its own partner-scoped workspace.

### In scope

1. Partner application submission and application-status visibility.
2. Staff review queue and evidence-checklist decision workflow.
3. Approval or rejection with reason, reviewer attribution and audit history.
4. Unique, non-secret PartnerCode allocation after approval.
5. Partner profile and lifecycle status.
6. Multiple individual staff accounts per partner.
7. A user belonging to multiple partners through explicit memberships.
8. Partner-scoped roles and permission checks enforced server-side.
9. Explicit active partner context, revalidated on every protected request.
10. Suspension/reactivation with access restrictions and preserved history.
11. Partner-scoped dashboard/profile and membership management surfaces.
12. Audit events for security-sensitive partner and membership actions.

### Explicitly out of scope

- Repair intake, repair job lifecycle, customer/device records, customer notifications, technician assignment/transfer, warranty and guest tracking (Phase 4).
- Commission, payable balances, ledgers, financial statements, payout, reconciliation, payment, deposit, refund or provider integration (Phase 5).
- Any UNICOMMERCE API, shared identity, shared database, shared credentials, data import or data exchange.
- Production deployment, production migrations, real retailer onboarding, live customer/device data, live external services or production credentials.
- Public partner directory, public evidence/document access, and unrestricted evidence downloads.
- Mobile application or native app work.

## 3. Non-negotiable architecture and security invariants

- UNISATCOM remains a standalone system with its own repository, database, identity store, secrets, infrastructure and environments. No UNICOMMERCE resources are used.
- The retailer business is the tenant. Tenant authorization is resolved on the server from the authenticated subject and a currently valid membership. A caller-supplied PartnerId or PartnerCode is never authorization.
- Every tenant-owned query and command is scoped and authorized server-side. Hiding UI controls is not an authorization control.
- PartnerCode is unique and non-secret; it is not an authentication factor or bearer capability.
- Partner approval, rejection, suspension and reactivation are attributable, reasoned and auditable. No self-approval.
- Membership revocation and partner suspension must take effect promptly for subsequent requests; active sessions cannot retain stale authorization.
- Historical partner, membership and status-event records are preserved. No destructive deletion to represent suspension or closure.
- Sensitive evidence is private and minimum-necessary. Evidence files are not served from a public web root or unrestricted static path.
- Audit records exclude passwords, tokens, raw evidence, session secrets and unnecessary personal data.
- No live personal data is used during implementation or CI. Use synthetic fixtures only.
- No financial or repair domain entities/endpoints are introduced in Phase 3.

## 4. Proposed domain model — subject to review

The following is a logical model, not a migration instruction. Final schema and constraints must be approved in the detailed design and Technical/Hosting review.

### Core records

- **PartnerApplication** — applicant subject/contact reference, submitted profile fields, evidence metadata/references, state, submission version, timestamps.
- **Partner** — internal UUID, unique PartnerCode, approved business profile, status, status reason, approval actor/time, concurrency version.
- **PartnerMembership** — PartnerId, UserId, scoped role, status, grant/revoke actor and timestamps, concurrency version.
- **PartnerStatusEvent** — append-only event for submission, approval, rejection, suspension, reactivation and closure.
- **AuditEvent** — actor/service, effective partner context, action, target, UTC timestamp, outcome, reason/correlation and redacted change summary.
- **EvidenceReference** — opaque private object key, evidence type, content digest, size/media metadata, scan/verification state, uploader, access classification and retention metadata. Actual storage provider and retention are unresolved review items.

### Required invariants and constraints

- PartnerCode is generated by the server only after successful approval; allocation is atomic and protected by a unique database constraint.
- PartnerApplication approval and Partner creation/PartnerCode allocation must be one atomic local transaction, or use an explicitly designed recoverable workflow if the chosen persistence design cannot provide that transaction.
- An application cannot be approved by its applicant or by an actor lacking the dedicated review permission.
- A reviewer cannot approve their own application or a profile they materially submitted/changed where separation-of-duties policy prohibits it.
- Membership uniqueness and allowed role cardinality must be finalized in the permission matrix before schema creation.
- Partner status and membership status changes use optimistic concurrency and append a corresponding status/audit event in the same transaction.
- A suspension must revoke or invalidate all active memberships for access purposes without deleting membership history.
- No database schema or migration is created until the Security and Technical/Hosting review outcomes are documented and the reviewed model is baselined.

## 5. Partner lifecycle

### Application lifecycle

`Draft → Submitted → UnderReview → Approved`

Alternative terminal outcome: `Rejected`. A rejected application may be resubmitted only under a documented policy; do not silently reopen or overwrite the prior decision.

- Submission validates required fields and checklist completeness.
- Submitted applications become immutable snapshots for the review decision; applicant corrections create a new version or explicit resubmission event.
- Reviewers record checklist outcomes and a reasoned decision.
- Approval creates/activates the Partner and assigns PartnerCode.
- Rejection records reason and decision actor/time; private evidence retention follows approved policy.
- Duplicate detection must avoid exposing another applicant's private details. Matching signals and manual resolution rules must be documented before enabling onboarding.

### Partner lifecycle

`PendingReview → Approved → Suspended → Approved`

`Rejected` and `Closed` are terminal or controlled states under a separately approved transition policy.

- Only an authorized independent reviewer may approve.
- Suspension records reason, actor, timestamp and scope. It blocks partner access and new activity; Phase 3 has no repair jobs or financial obligations to process.
- Reactivation is a new reviewed, audited transition; it is not deletion of the suspension event.
- Closure policy, appeal process and retention rules must be defined before implementing closure if it is included at all. If not resolved, defer closure UI/command.

## 6. Membership, role and active-context model

### Role design baseline

The exact permission matrix is a Security-review deliverable. The initial role candidates are:

- **Partner Owner:** manage approved partner profile and invite/manage permitted partner staff.
- **Partner Admin:** manage permitted memberships/profile functions when explicitly delegated.
- **Partner Staff:** access only functions explicitly granted to staff.
- **Partner Reviewer:** review applications and partner status; separate from applicant and partner membership.
- **Platform Technical Administrator:** technical configuration only; no automatic business-review or partner-data privilege.
- **Security Auditor / Support:** read-only, time-limited and ticket/reason-bound access only if separately approved.

Do not implement an unrestricted generic Admin role. Do not introduce Technician, Dispatcher, Finance or Repair Operations roles in Phase 3.

### Membership requirements

- One user may hold memberships in multiple partner businesses.
- A partner may have multiple individual staff accounts.
- Membership status and role are scoped to a specific PartnerId.
- Invitation/acceptance, recovery, offboarding and last-owner protections must be defined before enabling staff self-service.
- A user cannot elevate their own role or create an unapproved privileged membership.
- Role changes and revocation are audited.

### Active partner context

- A user selects only from memberships returned by the server as currently active.
- The server validates the selected context on every protected request.
- Context switching never grants access by itself.
- A revoked membership, suspended partner or disabled account immediately fails authorization on subsequent requests, even if a stale context identifier remains in a browser session.
- Cross-tenant object identifiers must not bypass the context check; use 404 where deliberate non-disclosure is part of the reviewed error policy.

## 7. API and portal work packages

These are proposed API capabilities, not existing routes. Exact routes, DTOs, status codes and identity/session architecture require Security and Technical/Hosting review before implementation.

| Work package | Capability | Required controls |
|---|---|---|
| P3-A | Submit application; read own application status | Validation, throttling, anti-enumeration, synthetic tests |
| P3-B | Reviewer queue and application detail | Dedicated permission, evidence access audit, least privilege |
| P3-C | Approve/reject application | Separation of duties, reason, concurrency, atomic PartnerCode |
| P3-D | Partner profile and status | Tenant scope, field-level authorization, audit |
| P3-E | Membership invite/grant/revoke and role change | Scoped permissions, acceptance/verification, last-owner protection |
| P3-F | Select/read active partner context | Server-side membership revalidation per request |
| P3-G | Suspend/reactivate partner | Independent reviewer, reason, session/access invalidation, immutable event |
| P3-H | Partner workspace/dashboard | No cross-tenant data, no repair/finance placeholders that imply live capability |

Portal views must never imply that repair, financial, payment, customer or parts functionality is available. Any future-phase navigation should be clearly marked unavailable or omitted.

## 8. Identity and session decision gate

No production-grade or operational authentication code is authorized by this document alone. Before choosing or implementing authentication/session handling, the Security reviewer must approve the design, including:

- Identity provider/framework and account lifecycle.
- Password hashing or external identity boundary; account verification and recovery.
- MFA requirements for reviewer and privileged roles.
- Session/token model, expiry, refresh, revocation and active-context binding.
- CSRF, XSS, cookie flags, CORS and origin policy appropriate to the chosen model.
- Rate limits, lockout, enumeration resistance and abuse monitoring.
- Privileged access, support access and emergency access.
- Secret/key storage, rotation and environment separation.

A same-origin secure cookie/BFF model may be evaluated against a short-lived bearer model; neither is selected here. Do not store privileged tokens in browser localStorage. Do not reuse UNICOMMERCE identity or secrets.

## 9. Testing and acceptance criteria

All implementation tests use synthetic data and isolated disposable test infrastructure. Never point tests at a developer's existing database or any production resource.

### Domain and application tests

- Application cannot be approved before submission and required checklist completion.
- Applicant cannot approve their own application.
- Reviewer without the review permission cannot read restricted evidence or decide applications.
- Approval creates exactly one Partner and exactly one unique PartnerCode.
- Concurrent approval attempts cannot create duplicate Partner records or PartnerCodes.
- Rejection requires a reason and preserves the application/decision history.
- Suspension denies access and prevents new partner activity; reactivation is a new auditable event.
- Membership grant/revoke/role changes require the correct partner-scoped permission and are audited.
- A user with two memberships can access each authorized context and cannot access a third.
- Revoked membership and suspended partner context fail on the next protected request.
- Stale session/context and guessed PartnerId/PartnerCode do not grant access.
- Optimistic concurrency conflicts are handled without overwriting a newer decision.
- Audit records contain actor, target, effective context, time, outcome and reason where required, and redact secrets/private evidence.

### API integration tests

- Unauthenticated request is rejected.
- Authenticated but unauthorized request is denied.
- Cross-tenant read/write attempts fail for every tenant-owned resource.
- Object-ID substitution, query-filter manipulation and pagination/filter abuse do not cross tenant boundaries.
- Reviewer/partner role separation is enforced at endpoint and service layers.
- Suspension/revocation invalidates access independently of frontend state.
- Request size, evidence metadata and rate-limit boundaries are enforced.
- No endpoint exposes evidence via a public/static URL.
- Idempotent/replayed approval requests cannot create duplicate partner records.

### Browser tests

- Applicant sees only their own application status.
- Reviewer sees only the authorized review queue and can record reasoned decisions.
- Partner user sees only the selected authorized partner workspace.
- Switching partner context changes the displayed tenant and the server-side scope together.
- Revoked/suspended membership loses access after refresh and on subsequent API calls.
- No repair, finance, payment, customer, parts or UNICOMMERCE feature appears functional.
- Desktop/mobile shell remains usable; accessibility and keyboard behavior are tested for critical flows.

### CI and quality gates

- Backend restore/build/test and disposable PostgreSQL integration tests pass.
- Frontend install/build/unit/browser tests pass.
- Add reviewed dependency, secret and static-analysis checks before operational code is considered complete.
- Security-specific negative tests are mandatory, not optional smoke tests.
- Record exact commit SHA, run IDs, test totals, skips, failures and environment for every acceptance report.
- CI green does not substitute for independent security retest or Technical/Hosting approval.

## 10. Delivery sequence after review gates

| Stage | Deliverable | Exit evidence |
|---|---|---|
| P3.0 | Independent Security and Technical/Hosting reviews | Written outcomes, findings, owners and closure conditions |
| P3.1 | Detailed design baseline | Approved lifecycle, role matrix, data map, session decision, API contracts, audit catalogue, migration and rollback plan |
| P3.2 | Domain/application implementation | Unit tests, invariants, concurrency and audit tests |
| P3.3 | Persistence and API | Isolated migrations, tenant-negative tests, API contract tests |
| P3.4 | Portal workflows | Browser tests, accessibility checks, no cross-tenant leakage |
| P3.5 | Verification and handover | CI evidence, security retest, technical review closure, known limitations and next-phase exclusions |

Each stage must remain within the scope in Section 2. Scope changes require a written change record and any newly applicable review/authorization.

## 11. Required reviewer decisions before coding

### Independent Security reviewer

Must explicitly assess:
- Tenant boundary and per-request membership enforcement.
- Role/permission matrix and separation of duties.
- Identity/session architecture and privileged MFA.
- Reviewer independence and partner verification evidence access.
- Suspension/revocation semantics and active-context invalidation.
- Audit event integrity, redaction and access.
- Abuse cases and negative test coverage.

### Independent Technical/Hosting reviewer

Must explicitly assess:
- Standalone deployment topology and separation from UNICOMMERCE.
- Supported .NET/frontend/database versions and persistence approach.
- Environment configuration and secret/key management.
- Database migration ownership, rollback and concurrency strategy.
- Evidence storage isolation, encryption, malware scanning and backup policy (if evidence upload is in scope).
- Logging/monitoring, backup/restore, recovery objectives and operational ownership.
- CI/CD boundaries and safe disposable test infrastructure.

Each reviewer must return a written outcome: Approved, Approved with conditions, or Not approved, with findings and evidence. Silence, CI success or owner approval is not a review outcome.

## 12. Authorization and release boundaries

The Business Owner's Phase 3 authorization is recorded. Operational coding remains held until both independent review outcomes are documented and blocking findings are resolved or explicitly dispositioned by the appropriate authority.

Even after those gates:
- Work is limited to synthetic data and approved non-production development/test environments.
- No live retailer onboarding or real personal/device data is allowed by this specification.
- No production migration, deployment, external service, payment or UNICOMMERCE access is allowed.
- A separate production readiness and deployment authorization is required.
- Phase 4, Phase 5 and integration work require their own scope, reviews and explicit authorizations.

**Current execution state:** Phase 3 implementation specification prepared; operational coding gate remains **BLOCKED pending independent Security and Technical/Hosting reviews**.

**End of document**


## Phase 3.1 detailed design decisions — approved 26 December 2026

The Business Owner approved (A) deferring all binary file uploads from Phase 3, using structured evidence metadata and out-of-band verification reference IDs only, and (B) adopting a same-origin BFF with server-managed sessions, Secure/HttpOnly host-only cookies, SameSite=Strict as the default subject to documented compatibility review, anti-forgery tokens and server-side session/membership/role validation on every protected request. Session access must be invalidated/re-evaluated after logout, suspension, membership revocation or role change.

The P3.1 addendum also specifies the Phase 3 lifecycle without Closed, metadata-only evidence, standalone EF/SQL migrations (never automatic at app startup), PostgreSQL xmin concurrency, bounded PartnerCode collision retries, and proposed duplicate-detection/role/invitation/last-owner safeguards. Refer to `PHASE-3.1-DETAILED-DESIGN-BASELINE.md` as the reconciled detailed design. That document distinguishes approved owner decisions from proposals still requiring reviewer/owner validation. This addendum does not lift the independent Security and Technical/Hosting gates; operational coding remains BLOCKED.
