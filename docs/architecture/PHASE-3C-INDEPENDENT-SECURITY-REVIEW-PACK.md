# UNISATCOM — Independent Security Review Pack (Phase 3C)

**Document reference:** USC-P3C-SEC-REV-001  
**Version:** 0.1  
**Prepared:** 26 December 2026  
**Status:** Draft for independent review — not an approval or security certification  
**Repository:** `janetankudey96-cmd/unisatcom`  
**Review branch:** `docs/phase-3b-decision-consolidation`

## 1. Purpose and requested reviewer outcome

This pack commissions a bounded, independent security review of the proposed Phase 3C partner-management architecture before any operational Phase 3 implementation is authorized.

The reviewer is asked to provide a written outcome that:
1. Identifies the documents, versions/commit and assumptions reviewed.
2. Assesses the proposed controls and whether they are sufficient to proceed to a bounded, non-production implementation design.
3. Identifies findings, severity, evidence, impact, required remediation and accountable owner.
4. States explicit conditions, exclusions and residual risks.
5. Gives one outcome: **Approved**, **Approved with conditions**, or **Not approved** for the precise scope in Section 3.

This is not a penetration test, legal opinion, privacy certification, production security assessment or authorization to deploy. The current repository foundation is local/test only; the security and threat models are proposals, not implemented controls.

## 2. System context and non-negotiable boundaries

UNISATCOM is a separate retailer and mobile-repair partner system. It must remain independent of UNICOMMERCE:
- Separate repositories, databases, identity systems, credentials/secrets, infrastructure and deployments.
- No shared login/session, database tables, credentials or automatic customer/commerce data exchange.
- No UNICOMMERCE API calls, credentials, data access or integration work under this review.
- Any future integration requires separate authorization by the relevant UNICOMMERCE owner/API authority and a separately reviewed contract/security model.

Approved business directions relevant to this review:
- D-01: multiple individual staff accounts per retailer, with role-scoped permissions and auditable memberships.
- D-02: one user may have memberships in multiple retailers, with an explicitly selected and server-validated active context.
- D-03: human-reviewed retailer verification before activation.
- D-04: suspension restricts access/new work while preserving history and audit records.
- D-06: originating retailer owns the referred repair-customer relationship; UNISATCOM uses minimum necessary information; UNICOMMERCE independently controls its commerce data.
- D-17: independent UNISATCOM identity, secure sessions, CSRF protection, MFA for sensitive roles and server-side tenant authorization.
- D-20: separated infrastructure and environments, protected backups, encryption, access controls and approved recovery objectives.

These are Business Owner/Product Owner decisions. They do not establish that the controls exist in code or have been independently approved.

## 3. Exact scope for this review

### In scope — architecture and design review

1. Tenant isolation and resource-level authorization.
2. User identity, multi-membership, active-context selection and revocation.
3. Proposed roles, permissions, privileged access and separation of duties.
4. Partner application evidence access, reviewer independence and approval controls.
5. Suspension/reactivation access behavior and auditability.
6. Session, browser/API security, CSRF/XSS, MFA, account recovery and abuse controls.
7. Minimum-data customer privacy boundary and access logging.
8. Audit-event integrity, access to logs and sensitive-data redaction.
9. Security assumptions for future private attachments and guest tracking, clearly marked as not in Phase 3 implementation scope unless separately authorized.
10. CI/dependency/secret handling and the proposed local/test-to-future-environment boundary.
11. Threat-model completeness, security test strategy, incident and recovery prerequisites.

### Out of scope

- Implementing or activating authentication, real retailer onboarding, repair workflows or customer/device data.
- Repair intake/lifecycle, technician assignment/transfer, warranty and customer tracking (candidate Phase 4).
- Commission, ledger, payouts, reconciliation, payment processing, refunds or payable financial representations (candidate Phase 5; Finance/Accounting review required).
- UNICOMMERCE integration or data exchange.
- Production infrastructure, production migrations, deployment, live credentials or external provider activation.
- A legal compliance opinion or confirmation that statutory requirements have been met.

The reviewer must not interpret this review request as permission to test live systems, access real personal data, run intrusive scans, or change application/repository code.

## 4. Review baseline and evidence to inspect

Review the exact branch commit supplied by the Business Owner at the time of review. Record the full commit SHA and review date. Baseline documents include:

- `docs/architecture/PHASE-3B-DECISION-AND-APPROVAL-REGISTER.md`
- `docs/architecture/PHASE-3C-ARCHITECTURE-READINESS-REVIEW.md`
- `docs/architecture/SECURITY-MODEL.md`
- `docs/architecture/THREAT-MODEL.md`
- `docs/architecture/SECURITY-STATUS.md`
- `docs/architecture/SYSTEM-ARCHITECTURE.md`
- `docs/architecture/DATA-MODEL.md`
- `docs/architecture/API-CONTRACTS.md`
- `docs/architecture/INTEGRATION-BOUNDARIES.md`
- `docs/architecture/TESTING-STRATEGY.md`
- `docs/architecture/OPEN-DECISIONS.md`
- `.github/workflows/backend-ci.yml`
- `.github/workflows/frontend-ci.yml`

The PR documentation branch has passed its latest Backend CI and Frontend CI push and pull-request runs for commit `80f17e69db9996ad9d836d8999f6ad6accd59a2f`. This is evidence of workflow success only; it is not evidence that the proposed security architecture is implemented or independently assessed.

The reviewer should request additional evidence where needed, but must not request production secrets, raw customer data, private legal advice or unnecessary personal data. Legal approval evidence should remain in controlled project records and should not be copied into a public repository.

## 5. Mandatory review questions

### A. Tenant isolation and object authorization

- Is the retailer business the unambiguous tenant boundary?
- Does every tenant-owned read, write, search, export, attachment and background operation derive scope from a server-validated membership rather than a client-supplied PartnerId?
- Are object-level checks applied consistently to nested resources and indirect references?
- Are unauthorized object responses designed to avoid leaking existence or sensitive metadata?
- Are tenant-scoped database constraints and query patterns sufficient to prevent accidental cross-tenant access?
- Are privileged support/admin paths explicit, time-limited, justified and audited?

**Required evidence/recommendation:** authorization decision model; endpoint/resource matrix; tenant-scoping invariants; negative cross-tenant test cases.

### B. Multi-membership and active context

- Is active partner context selected only from memberships the authenticated user currently holds?
- Is membership and permission rechecked for every request, including after context switching, revocation, suspension or role change?
- Can stale sessions, cached responses, background jobs or concurrent requests continue under a revoked context?
- Is the effective user, partner membership and context captured in audit records?

**Required evidence/recommendation:** context lifecycle, revocation behavior, session/cache invalidation requirements and switching/revocation test cases.

### C. Identity, sessions and browser/API security

- Has one authentication architecture been selected before implementation (for example, same-origin BFF/cookie or a reviewed bearer-token approach)?
- Are password storage, account verification, recovery, lockout/rate limiting, session expiry/revocation and MFA requirements specified?
- Are cookie flags, CSRF defenses, CORS, origin validation, XSS protections, CSP, TLS/HSTS and security headers appropriately addressed for the selected architecture?
- Are tokens and privileged secrets excluded from browser storage, URLs, logs and error messages?
- Are sensitive account changes and privileged actions protected by step-up authentication where appropriate?

**Required evidence/recommendation:** selected pattern or decision criteria; session lifecycle; MFA scope; CSRF/XSS threat analysis; account recovery abuse cases.

### D. Roles, privilege and separation of duties

- Are partner owner/admin/staff roles distinct from technician, dispatcher, partner reviewer, support, platform administrator and any future finance roles?
- Are permissions granular and checked server-side for each operation?
- Can an applicant or reviewer approve their own application or bypass required independent review?
- Does platform administration avoid implicit access to customer/financial content?
- Are support and emergency access time-limited, ticketed, minimized and audited?

**Required evidence/recommendation:** role-permission matrix; prohibited combinations; reviewer separation rules; privileged access procedure.

### E. Partner verification, suspension and reactivation

- Are evidence types, minimum collection, secure storage, reviewer access, retention and deletion defined?
- Are duplicate applications and conflicting identities handled?
- Are approval/rejection decisions reasoned and attributable?
- Does suspension block new access/work as intended without destroying records or bypassing legitimate dispute/legal holds?
- Is reactivation a separately authorized, audited decision?
- Are owner/admin membership changes and offboarding controlled?

**Required evidence/recommendation:** lifecycle state diagram; evidence access controls; reviewer workflow; suspension/reinstatement test scenarios.

### F. Customer data and privacy boundary

- Does the proposed data model collect only the information necessary for the stated repair coordination purpose?
- Are originating retailer, UNISATCOM and UNICOMMERCE responsibilities represented without accidental data sharing?
- Are field-level visibility, support access, exports, notifications and logs covered?
- Are purpose, notices, retention, deletion/de-identification, rights handling, legal hold and incident procedures identified as pre-live gates?
- Are cross-border hosting and third-party processors left unresolved until qualified review?

**Required evidence/recommendation:** data-flow diagram, classification and access matrix, data-minimization assessment, retention/erasure dependencies. This security review does not replace Ghana-qualified privacy/legal review.

### G. Audit, logging and monitoring

- Are security-sensitive events attributable to the actual actor, service, partner context, target, timestamp, outcome and reason?
- Are audit records append-only or otherwise tamper-evident with restricted writer/read access?
- Are credentials, tokens, reset links, raw personal payloads and sensitive financial values excluded or redacted?
- Are failed authorization, membership/role changes, reviewer decisions, support access and privileged configuration changes monitored?
- Are alert ownership, response steps, retention and access review defined?

**Required evidence/recommendation:** audit event catalogue, log access model, redaction rules, alert/runbook ownership and integrity controls.

### H. Threat model and secure development

- Does the STRIDE-oriented threat model cover every trust boundary and sensitive data flow?
- Are abuse cases for IDOR, context confusion, account takeover, privilege escalation, CSRF/XSS, onboarding fraud, data leakage, audit tampering and availability addressed?
- Are dependency, secret, static analysis and build provenance controls adequate for the current stage?
- Are security test cases designed before any operational endpoint is implemented?
- Are findings tracked to closure with explicit residual-risk acceptance?

**Required evidence/recommendation:** updated threat model, risk register, security test plan, CI/security scanning recommendations and finding closure criteria.

### I. Future capabilities — assumptions only

Guest tracking, attachment uploads, repair workflows, financial operations and UNICOMMERCE integration are not authorized by this review. If their design appears in baseline documents, assess whether the stated future safeguards are directionally adequate and list additional gates. Do not approve or imply approval to activate them.

## 6. Minimum security acceptance criteria for a later Phase 3 implementation proposal

A reviewer should not recommend Phase 3 implementation authorization until the following design conditions are satisfied or explicitly listed as bounded conditions:

- Tenant scope is derived and enforced server-side for every tenant-owned operation.
- Membership context is revalidated on every request; revoked/suspended memberships lose access promptly.
- A selected identity/session architecture has documented controls for authentication, recovery, MFA, CSRF/XSS and revocation.
- A complete role/permission matrix and separation-of-duties rules are approved.
- Partner verification, approval, suspension and reactivation have auditable lifecycle rules.
- Data flows, minimum-data fields, field visibility and pre-live privacy gates are documented.
- Audit records are protected, attributable and redacted.
- Negative tests are specified for cross-tenant access, context switching, revoked memberships, privilege boundaries and reviewer separation.
- Threat-model findings have owners, severity, remediation and closure evidence.
- No future-scope financial, repair, guest-tracking, attachment or integration capability is silently enabled.
- No production/live-data authorization is inferred from a design review.

## 7. Finding severity and disposition

Use the following suggested scale, or explain an equivalent scale:

| Severity | Meaning | Expected disposition |
|---|---|---|
| Critical | Credible path to broad compromise, cross-tenant exposure, account takeover of privileged roles or irreversible material harm | Block; remediate and independently retest |
| High | Significant security/privacy/control weakness with realistic exploitation or serious impact | Block affected scope; remediate before approval |
| Medium | Meaningful weakness with constrained impact or compensating controls | Remediate before implementation or document a time-bound condition with owner and acceptance authority |
| Low | Limited impact, hardening or clarity gap | Track with owner and target date |
| Observation | Improvement or clarification, not a finding | Record recommendation |

Do not downgrade a finding solely because the affected feature is not yet implemented. Identify whether it is a design blocker, implementation prerequisite or future-phase issue.

## 8. Written reviewer response template

The independent reviewer should return a signed or otherwise attributable written report containing:

**Reviewer details**
- Name:
- Organization / professional role:
- Relevant security experience / independence:
- Date:
- Contact or verification method (controlled project record only):

**Review record**
- Repository and branch:
- Commit SHA:
- Documents/evidence reviewed:
- Interviews or clarifications:
- Limitations and exclusions:

**Outcome** (select one)
- [ ] Approved for the bounded Phase 3 design to proceed to a separate implementation-authorization decision.
- [ ] Approved with conditions (list each condition, owner, evidence and deadline).
- [ ] Not approved (list blocking findings and required retest evidence).

**Findings register**

| ID | Severity | Area | Evidence / affected design | Risk and impact | Required action | Owner | Retest / closure evidence |
|---|---|---|---|---|---|---|---|

**Residual risks and assumptions**
- Accepted residual risks:
- Unresolved assumptions:
- Scope explicitly not approved:
- Conditions before implementation:
- Conditions before staging or production:
- Recommended review date / change triggers:

**Reviewer declaration**
I confirm that this report reflects the scope and evidence listed above, identifies material limitations, and does not represent a legal compliance opinion or production security certification unless separately and explicitly stated with supporting evidence.

Name / signature:
Date:

## 9. Approval and implementation gate

The report must be retained in controlled project records and its outcome summarized in the repository without publishing confidential security details.

After the review:
1. The Business Owner and project technical owner classify and assign each finding.
2. Blocking findings are remediated in a separately authorized, bounded change and independently retested where appropriate.
3. The Technical/Hosting review remains a separate mandatory gate.
4. Finance/Accounting review remains mandatory before financial capabilities.
5. UNICOMMERCE owner/API authorization remains mandatory before any cross-system access.
6. The Business Owner must issue a separate explicit Phase 3 implementation authorization naming permitted modules, environments, synthetic-data limits and prohibited operations.

**Current decision remains: NOT READY for operational Phase 3 implementation.** Passing CI and preparing this review pack do not change that decision.

**End of document**
