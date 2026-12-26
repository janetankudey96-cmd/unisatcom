# UNISATCOM — Threat Model

**Status:** Initial design-time STRIDE-oriented threat model. No implementation, cloud topology or penetration test exists; validate and update during design, threat modeling with operators, and each major release. This is not a security certification.

## Scope and assumptions

Assets: partner/business identity and records; repair/customer contact and device data; assignments/notes/images; pricing and quotes; commission ledger, payout destinations and statements; API credentials; audit records; UNICOMMERCE external IDs/order references; backups and operational logs.

Trust boundaries: browser ↔ portal/API; partner tenant ↔ another tenant; technician ↔ dispatcher/staff; API ↔ database; API ↔ private object storage; API/outbox ↔ notification provider; UNISATCOM ↔ independently owned UNICOMMERCE APIs; operator ↔ deployment/secret manager; application ↔ backup/archive.

Assumptions to verify: public HTTPS domains are controlled; UNICOMMERCE API is not yet verified; customer tracking may or may not be enabled; payment/payout providers are unselected; Ghana legal and privacy obligations require qualified review.

## Threats, mitigations and residual questions

| Threat | Example abuse / impact | Proposed controls | Verification / owner |
|---|---|---|---|
| Cross-tenant authorization failure | Retailer changes a URL/ID to read another partner's repair, quote, ledger, attachment or statement. | Resolve active membership server-side; scope queries by PartnerId; object-level authorization on every endpoint/export/storage read; avoid leaking existence; audit denials. | IDOR tests across all APIs and files; Security + API team. |
| Membership/context confusion | User belongs to two businesses; stale UI context or tampered PartnerId causes action under wrong business. | Explicit active membership context; validate membership for each request; bind audit/command to membership; no client authority. | Context-switch and revoked-membership tests; Identity owner. |
| Technician privilege escalation | Formerly assigned technician accesses job after transfer or views partner financial/customer data. | Assignment-scoped policy, immediate recheck/revocation, minimal fields, separate staff permissions; preserve history but not current access. | Transfer/revocation tests; Repair Operations + Security. |
| Account takeover / credential abuse | Phishing, password spraying, reset abuse or stolen staff session. | Maintained auth framework, strong password hashing, rate limit/lockout, verification/recovery, staff/finance MFA, secure session revocation and alerts. | Auth abuse tests, recovery threat review; Identity/Security. |
| CSRF/XSS/session theft | Attacker submits state-changing request or steals/replays session. | Choose BFF/cookie or token architecture; cookie Secure/HttpOnly/SameSite and CSRF, strict origin policy; CSP/output encoding, dependency controls, no privileged browser keys. | Browser security tests and CSP review; Web/Security. |
| Partner onboarding fraud | Fake business/technician gains access or bypasses approval. | Evidence checklist, independent review, duplicate detection, approval separation, partner status lifecycle, audit, re-verification policy. | Approval workflow tests and operational sampling; Partner Operations + Legal. |
| Repair workflow manipulation | Unauthorized status jump, deletion of failed/cancelled job, hidden note exposure, commission-triggering fake completion. | Domain transition graph, expected version, authorized actors, immutable status events, quote/QA/completion evidence, note visibility labels. | State-machine/property tests and audit assertions; Repair Operations. |
| Unsafe customer tracking | Token guessing, leaked URL exposes contact, internal notes, finances, or other jobs. | Optional only; cryptographically random high entropy token stored hashed, expiry/revocation, rate limits, minimal status fields, no indexing/referrer leakage, audit. | Enumeration/replay/expiry tests; Product + Privacy + Security. |
| Malicious file upload | Polyglot/script, oversized/decompression bomb, malware, path traversal, malicious image parser. | Private generated object keys, allowlist and decode validation, size/pixel limits, scan/quarantine, metadata policy, short-lived authorized access, no executable web root. | Fuzz/content-type/size/authorization tests; Platform/Security. |
| Commission fraud/duplicate | Replay request generates duplicate earnings; editable balance or silent adjustment misstates payable. | Unique idempotency/source keys, immutable entries, signed adjustment/reversal links, rule/quote snapshots, separated approval, DB constraints, reconciliation. | Concurrency/replay/arithmetic tests; Finance + Engineering. |
| Payout redirection / insider abuse | Change payout destination or self-approve payout; fake payment confirmation. | Verified/tokenized destination changes with step-up and cooling period, dual control, provider confirmation, immutable status events, statement reconciliation. | Role matrix and payout simulation; Finance + Internal Audit. |
| Integration duplicate or confused response | Timeout after UNICOMMERCE order creation; retry duplicates order; spoofed/stale response mutates local state. | Owner-verified service auth, TLS, exact host allowlist, idempotency, bounded timeout, outcome-unknown reconciliation, schema validation, correlation and redacted logs. | Contract mocks + sandbox failure tests; both API owners. |
| SSRF/secrets exfiltration | User-supplied URL or compromised logs read internal metadata or secrets. | Fixed outbound destinations, no arbitrary callback URLs, egress/network controls, secret manager, log redaction, no secret values in errors. | Static/config tests and egress review; Platform/Security. |
| Data leakage/over-retention | Customer contact/images retained indefinitely or exposed to wrong party; backups/logs keep deleted data. | Data minimization, purpose/consent, field-level access, retention and legal hold, deletion/de-identification, backup expiry, encryption and access audit. | Privacy impact review, deletion/restore test; Privacy/Legal + Operations. |
| Audit tampering/repudiation | Staff denies approval or changes payout record; audit store altered by same principal. | Append-only event model, restricted write/read roles, integrity checks, separate log storage, actor/correlation/reason, monitored privileged access. | Audit integrity review and separation test; Internal Audit + Security. |
| Availability / resource abuse | Login floods, report/export load, upload flood, remote API outage or retry storm. | Rate/concurrency quotas, request/upload limits, pagination, async exports, circuit breaking/backpressure, bounded retries, queue limits, monitoring and recovery. | Load/failure tests and runbooks; Operations. |
| Backup compromise or recovery failure | Attacker obtains snapshots or service cannot restore after incident. | Encryption, separate account/keys, least privilege, immutable copies, defined RPO/RTO, restoration drills, access logs and retention. | Restore exercise; Platform Operations + Security. |
| Regulatory/contract misstatement | Platform claims compliant payments/privacy/warranty without evidence. | Qualified Ghana legal/privacy/accounting review, provider due diligence, approved notices/contracts, no compliance claims until documented. | Signed review and evidence register; Business + qualified advisors. |

## High-risk data flows

1. Partner user → API → partner-scoped repair/financial query. Authorize membership and object scope before returning data.
2. Technician → assigned job transition/note/upload. Recheck assignment and allowed transition; write state and audit atomically.
3. Repair completion → commission posting. Validate completion evidence and rule snapshot; one idempotent immutable posting; keep pending until approved.
4. Finance operator → payout provider → reconciliation. Separate initiate/approve, never infer payment success from client input, reconcile provider statement and retain variance history.
5. UNISATCOM → UNICOMMERCE order operation (if supported). Persist intent/key, use verified service identity and documented idempotency, then reconcile unknown outcome.
6. Browser guest tracking (if approved) → minimal repair status. Hash/expire/revoke token, rate limit and never use as bearer authority for other operations.

## Security review gates

Before foundation approval: resolve identity/session, multi-tenant membership, customer data roles, upload provider, logging/audit ownership, payout separation and API service auth. Before staging: authorization matrix tests, IDOR tests, upload abuse tests, dependency/secret scans, integration fault tests, backup restore and privacy/legal review. Before production: independent security assessment, threat-model refresh, incident exercise, monitored rollout and approved residual-risk sign-off.
