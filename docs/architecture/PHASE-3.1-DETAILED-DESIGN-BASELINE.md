# UNISATCOM — Phase 3.1 Detailed Design Baseline

**Reference:** USC-P3.1-DDB-001  
**Version:** 0.1  
**Date:** 26 December 2026  
**Status:** Owner-approved design direction; detailed proposals remain subject to independent Security and Technical/Hosting review and applicable owner approval.  
**Repository branch:** `docs/phase-3b-decision-consolidation`

## 1. Authority, scope and precedence

The Business Owner approved two decisions for P3.1 on 26 December 2026:

- **DDB-A — Evidence handling:** Defer every binary file upload from Phase 3. Use structured evidence metadata and out-of-band verification reference IDs. Phase 3 has no upload, download, object-storage, malware-scanning or public evidence-file endpoint.
- **DDB-B — Browser authentication:** Adopt a same-origin Backend-for-Frontend (BFF) with server-managed sessions, Secure and HttpOnly cookies, anti-forgery protection for state-changing requests, and server-side session, membership and role validation on every protected request. SameSite=Strict is the approved default direction, subject to documented compatibility review of actual portal navigation and identity flows.

This document is the P3.1 reconciliation addendum. Where earlier draft wording conflicts with these decisions, this addendum supersedes it. It does not represent implementation, independent reviewer closure, legal advice, security certification or production approval.

**Authorization boundary:** P3.1 documentation only. Operational coding (P3.2–P3.4) remains blocked until applicable independent review findings are formally closed or dispositioned by the authorized reviewers. No migrations, live identity, real evidence, real personal data, PR merge, production deployment, UNICOMMERCE integration or later-phase work is authorized here.

## 2. Evidence and verification design — DDB-A

### Phase 3 permitted model

An application may contain structured evidence metadata only:
- evidence category/type from a controlled allowlist;
- applicant assertion or checklist response, with minimum necessary descriptive metadata;
- opaque out-of-band reference ID issued by the separately controlled verification process;
- verification state (for example, NotProvided, PendingManualCheck, Verified, Rejected, Expired);
- reviewer identity, decision time and reason where applicable;
- retention/disposition status and policy reference.

The reference ID is not a URL, credential, bearer token or permission. Resolving it requires a separate authorized manual process. Do not store an object-storage key, upload URL, raw file, binary content, or unrestricted external link in Phase 3. Do not expose evidence references in applicant-facing responses unless specifically authorized.

### Explicit exclusions

No multipart/form-data upload, direct-to-object-store upload, file download, file preview, public/static evidence path, file scanning pipeline, object-storage bucket, or evidence-file retention workflow is part of Phase 3. Reconsidering uploads requires a new change decision, storage/AV/retention design, privacy review and Security/Technical approval before implementation.

## 3. Same-origin BFF and session design — DDB-B

### Request topology

The browser communicates with one UNISATCOM origin. A same-origin ingress/reverse proxy routes browser-facing requests to the portal and BFF/API. The BFF owns the browser session boundary and forwards authenticated requests to application services over the private application boundary. No browser-to-cross-origin-API bearer-token architecture is selected. UNICOMMERCE remains a separate system with no shared identity, cookie, session, database or secret.

### Session cookie baseline

- Server-managed, opaque, high-entropy session identifier; session state and revocation status are held server-side.
- Cookie flags: `HttpOnly; Secure; SameSite=Strict; Path=/`; host-only cookie (omit Domain).
- Do not put access tokens, refresh tokens, session secrets or authorization claims in browser localStorage/sessionStorage.
- Rotate the session identifier after authentication and privilege/context changes; invalidate server-side on logout, account disablement, partner suspension, membership revocation and role change.
- Validate session status, account status, active partner membership and required permission on every protected request. Do not rely on a role or PartnerId cached in a browser cookie.
- Set bounded idle and absolute expiry, renewal and concurrent-session policies in the identity detailed design before implementation. Exact durations remain a Security/Business Owner decision, not silently assumed here.
- SameSite=Strict is the default. Before implementation, document whether external identity redirects, email links or cross-site return flows require an exception; any change to Lax/None requires a recorded rationale and Security approval. Never weaken cookie flags merely to make a flow work.
- TLS is mandatory in any deployed environment; Secure cookies are not a substitute for TLS or correct proxy trust configuration.

### CSRF and browser protections

- Use an anti-forgery token mechanism bound to the authenticated server session for every state-changing browser request.
- Validate token and request Origin/Referer policy server-side; reject missing, invalid or mismatched values. GET/HEAD/OPTIONS must not mutate state.
- Keep exact same-origin routing; do not enable wildcard credentialed CORS.
- Apply output encoding, content security policy and other reviewed browser protections to reduce XSS risk. HttpOnly limits cookie theft but does not prevent same-origin script abuse.
- Logout and session revocation are server-side operations; clearing a browser cookie alone is insufficient.

### Authorization and revocation

Every protected request must resolve the authenticated subject and current session, then validate account status, partner status, active PartnerMembership and permission from authoritative database state. A caller-supplied PartnerId, PartnerCode or active-context cookie is only a selector, never proof of authorization. **Revocation SLA: 0 seconds / immediate for every subsequent protected request after the revocation transaction commits.** The BFF must perform database validation on every protected request and must not cache session, membership, role or authorization state in memory. A request whose authorization check completed before the revocation commit may remain in flight; the next request whose check occurs after commit must fail closed.

## 4. Partner application duplicate detection — IMP-03 design proposal

Duplicate detection must not disclose whether another retailer has applied or been approved. It is an internal risk signal, not an automatic public identity lookup.

Proposed deterministic matching inputs, collected only where justified:
1. normalized business registration identifier, where the applicant is legally expected to have one;
2. normalized, verified business contact phone;
3. normalized, verified business contact email.

Normalization rules must be versioned and deterministic. For matching at rest, use keyed HMAC values with a dedicated server-side secret and key version rather than unsalted hashes of low-entropy phone/email/registration values. Restrict match-result access to designated reviewers; audit every lookup and manual resolution. Do not collect a Ghana tax identifier solely to improve matching absent documented necessity and privacy/legal approval. Define manual review for shared family/agent contact details and legitimate multi-branch businesses; no automatic rejection based only on a contact match.

Applicant-facing submission responses must be generic and must not reveal the matched record, its owner, status or existence. Return the same neutral acceptance shape (for example, 202 Accepted with a generic tracking reference) for submissions routed to manual duplicate review. Rate-limit and monitor repeated attempts. Matching policy: an exact normalized business-registration identifier match, where collection is justified, or a match on both verified normalized business phone and verified business email routes to restricted manual review; a single verified-contact match is a weak signal only. No match automatically rejects an application. Key management: use a dedicated secret-manager-held HMAC-SHA-256 key, separate from other secrets, with an explicit key version stored beside each matching value. Rotate by activating a new version, computing new values for lawfully retained source values, querying active and prior versions during a bounded migration window, verifying coverage, then retiring the prior key and values. Rotation cadence, retention and normalization policy require Security/privacy approval before implementation.

## 5. Roles, invitations, recovery and last-owner safeguards — IMP-04 design proposal

### Phase 3 role boundaries

| Role | Proposed allowed actions | Explicit limits |
|---|---|---|
| Partner Owner | View own partner workspace; manage profile; invite, accept and revoke ordinary memberships; assign permitted Partner Admin/Staff roles | Cannot approve own application; cannot grant platform roles; cannot remove/demote the final active Owner |
| Partner Admin | Perform explicitly delegated profile and ordinary staff-management actions | Cannot change ownership, create another Owner, approve partner applications or access platform-review functions |
| Partner Staff | Read/use only partner functions explicitly granted by the permission matrix | No membership administration or privileged review by default |
| Partner Reviewer | Review applications and execute approved partner status decisions | Must be independent of applicant; cannot act as applicant's partner member for the application under review |
| Platform Technical Administrator | Technical configuration and service health only | No implied partner-data access or business approval permission |
| Security Auditor / Support | If approved, read-only, time-bound, ticket/reason-bound access | No business decisions; access is least-privilege, logged and expires automatically |

This is a proposed Phase 3 matrix, not authorization to implement all listed functions. The endpoint-to-role matrix must map each command/query to a permission and negative test before coding.

### Invitation and account lifecycle

- Invitations are single-use, high-entropy, time-limited capabilities; store only a verifier/hash, bind to intended recipient and partner/role, and audit issue, resend, acceptance, expiry and revocation.
- Acceptance requires an authenticated account and verified recipient control; do not let an invitation alone establish identity.
- Recovery uses verified channels, rate limits, abuse monitoring and session revocation; privileged roles require MFA under the Security-approved policy.
- Offboarding disables/revokes memberships and active sessions promptly, preserves historical attribution, and prevents reuse of stale invitations.
- Role changes and owner transfer require explicit confirmation, reason and audit history.

### Last active Partner Owner invariant

A partner must retain at least one active Partner Owner. Reject any transaction that would remove, suspend, disable or demote the final active Owner unless the same atomic operation assigns and activates a verified replacement Owner. **Database serialization requirement:** every transaction that could mutate an active Owner membership must first lock the parent Partner row inside the transaction using `SELECT id FROM partners WHERE id = @partnerId FOR UPDATE`; only after acquiring that lock may it count active Owner memberships. All ownership mutation paths must use this lock first, then lock membership rows in deterministic ID order. Persist the membership change and audit event atomically. PostgreSQL `xmin` protects individual rows but does not replace this parent-row lock. Concurrent owner-removal attempts must never leave zero active Owners. Define an audited recovery/escalation process for an inaccessible or deceased owner with independent verification. Exact legal authority and exceptional recovery approvals remain owner/legal decisions.

## 6. Partner lifecycle boundary — IMP-06

Phase 3 partner status state machine is limited to:

- `PendingReview → Approved`
- `PendingReview → Rejected`
- `Approved → Suspended`
- `Suspended → Approved`

`Rejected` is terminal for that application. Reapplication, if allowed by the separately approved policy, creates a new application linked to the prior application; it does not reopen or overwrite the rejected record. The `Closed` state, close command, close UI and closure automation are deferred from Phase 3. Do not add a Closed enum value, endpoint, button or implied workflow in P3.2–P3.4. Historical records remain preserved.

Every transition requires authorized actor, reason, timestamp, expected version/concurrency token and an append-only status event plus audit event in the same database transaction. Invalid transitions fail closed.

## 7. Persistence and concurrency baseline — IMP-05 / THR-02

- EF Core migrations are generated and reviewed as version-controlled artifacts and applied only by a separate, explicitly invoked CLI/CI deployment job under a dedicated migration identity.
- Never call `Database.Migrate()` or equivalent automatic schema migration during application startup.
- Production deployment, production migrations and migration execution are outside this P3.1 authorization.
- Use PostgreSQL `xmin` as the optimistic concurrency token for mutable partner/application/membership records, with explicit conflict responses and tests. Verify the selected EF Core/Npgsql mapping against the pinned provider version during implementation design review.
- PartnerCode is generated server-side using a cryptographically secure random source and protected by a unique database constraint. On a unique-collision violation only, retry generation in a bounded loop with a fresh candidate; distinguish collision from unrelated database failures, record a safe metric, and fail closed after the configured small retry bound. Never silently reuse a code or retry arbitrary transaction failures.
- Approval, Partner creation, PartnerCode allocation, PartnerStatusEvent and AuditEvent must commit atomically. No external calls inside the transaction.
- Test teardown must assert an explicitly named disposable database/container and exact connection identity before destructive cleanup; reject missing or unexpected database names/hosts/ports. Never clean up developer, staging or production databases.

## 8. Acceptance and negative-test requirements

Before any operational coding proposal is submitted, detailed tests must cover at least:
- cookie flags, host-only scope, rotation, expiry, logout, session fixation and server-side revocation;
- missing/invalid CSRF token, Origin mismatch, and proof that safe HTTP methods do not mutate state;
- same-origin routing, no wildcard credentialed CORS, and no browser storage of bearer/session secrets;
- membership/role/partner suspension change during an existing session, denied on the next protected request within the approved revocation SLA;
- PartnerId/PartnerCode substitution, multi-membership context switching and cross-tenant object-ID substitution;
- generic duplicate-review responses and no applicant enumeration via status, timing, error or rate-limit behavior;
- invitation replay/expiry/recipient mismatch, recovery abuse, offboarding and session invalidation;
- concurrent attempts to remove/demote the final active Partner Owner;
- rejected application terminal behavior and absence of Closed command/UI/state;
- concurrent PartnerCode collision retry, transaction atomicity and optimistic concurrency conflicts;
- migration job separation and fail-closed database identity checks before test teardown;
- no binary upload/download route, static evidence URL, object key or raw file content in Phase 3.

## 9. Joint audit closure register — USC-P3-IMP-001

| Finding | P3.1 disposition in this baseline | Evidence required before coding / closure |
|---|---|---|
| IMP-01 High — evidence storage ambiguity | **Design decision made:** all Phase 3 binary uploads deferred; metadata/out-of-band reference only | Reconcile data model, API contracts and implementation specification; independent reviewers confirm no upload/object-key design remains |
| IMP-02 High — auth architecture undecided | **Design decision made:** same-origin BFF, server-managed HttpOnly/Secure cookie session, CSRF protection; SameSite=Strict default subject to compatibility review | Reconcile Security Model, System Architecture, API Contracts and tests; Security reviewer validates cookie/CSRF/session/revocation details |
| IMP-03 Medium — duplicate applicant matching | **Design specified and reconciled:** deterministic normalization, versioned keyed HMAC, staged key rotation, defined manual-review thresholds and generic responses | Independent Security/privacy review; approve retention/rotation cadence and verify anti-enumeration tests |
| IMP-04 Medium — invitations/recovery/offboarding/last owner | **Design specified and reconciled:** published endpoint-to-role matrix, invitation/recovery/offboarding controls and parent-Partner-row serialization for last Owner | Owner approval of exceptional recovery/transfer policy; independent Security review and concurrency-negative-test evidence |
| IMP-05 Medium — migrations and PartnerCode collision | **Design baseline specified** | Technical reviewer validates EF/Npgsql xmin mapping, standalone migration pipeline, bounded collision retry and destructive-test safeguards |
| IMP-06 Low — Closed lifecycle ambiguity | **Design decision made:** Closed state/command/UI excluded from Phase 3 | Reconcile lifecycle/data/API/specification; independent reviewer confirms rejected application and reapplication behavior |

No row is marked as independently closed merely because this document was authored. Independent reviewers must inspect the reconciled baseline and record explicit outcomes.

## 10. Related review findings still open

The prior independent review packs were limited-scope automated document reviews and did not inspect all baseline files, source code, live infrastructure or run security tests. The following remain open until the named reviewer supplies evidence:

- **SEC-01 / THR-01:** independent line-by-line review of the complete baseline document set at a stated commit SHA, with a document-to-finding review matrix.
- **SEC-02:** independent Security acceptance of the selected BFF/session model and its threat controls.
- **SEC-03:** zero-second subsequent-request revocation SLA is now specified; independent Security must validate the no-cache/per-request database design and inspect negative-test evidence.
- **SEC-04:** enforced applicant/reviewer separation and privileged access controls, including time-bound support elevation.
- **SEC-05:** repository visibility decision or approved documentation sanitization. Repository visibility is not changed by this work.
- **THR-02:** standalone migration process, xmin concurrency and safe test teardown validation.
- **THR-03:** upload deferral is reconciled across the Phase 3 baseline artifacts; independent Technical/Hosting reviewer must confirm no contradictory storage/upload capability remains.
- **THR-04:** specify and verify fail-closed startup configuration using `ValidateOnStart()` (or equivalent) for required secrets, public origins, environment flags and database identity; add negative startup tests proving missing, placeholder, malformed or unsafe values prevent startup. No such implementation/test result is claimed by this documentation update.
- **THR-05:** document and verify exact .NET SDK pinning with `global.json`, Node pinning with `.nvmrc` plus `package.json` `engines`, committed npm lockfile with `npm ci`, .NET locked restore, and a dependency patch/vulnerability review cadence. Presence and CI enforcement must be verified at the reviewed commit; no implementation result is claimed here.

Security/Technical approval of this design is not a Ghana legal/privacy opinion, penetration test, production readiness approval or permission to process real data.

## 11. P3.1 completion checklist

- [x] Business Owner approved evidence-upload deferral.
- [x] Business Owner approved same-origin BFF/session direction.
- [x] Documented Phase 3 lifecycle exclusion of Closed.
- [x] Documented standalone migrations, xmin and bounded PartnerCode retry baseline.
- [x] Reconcile DATA-MODEL.md, API-CONTRACTS.md, SECURITY-MODEL.md, SYSTEM-ARCHITECTURE.md, TESTING-STRATEGY.md and USC-P3-IMP-001 with the approved P3.1 design and joint-review precision notes.
- [ ] Independent reviewers inspect the reconciled artifacts at one exact commit and verify no contradictory active text remains.
- [x] Publish the Phase 3 endpoint-to-role permission matrix in API-CONTRACTS.md and reference it from SECURITY-MODEL.md.
- [ ] Obtain owner approval for invitation/recovery/offboarding exceptions and remaining MFA/session-expiry policy.
- [ ] Security reviewer inspects all required baseline documents and closes applicable findings.
- [ ] Technical/Hosting reviewer inspects all required baseline documents and closes applicable findings.
- [ ] CI verification on the updated draft branch recorded by exact SHA.

**Current gate:** P3.1 documentation work may continue. P3.2–P3.4 operational coding remains **BLOCKED**.
