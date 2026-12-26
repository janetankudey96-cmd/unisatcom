# UNISATCOM — Architecture Approval Workshop

**Purpose:** Historical decision-workshop record and rationale for D-01–D-20. This document preserves the options and alternatives discussed; its former Open status snapshot is superseded by `OPEN-DECISIONS.md` and `PHASE-3B-DECISION-AND-APPROVAL-REGISTER.md`. Business Owner/Product Owner approval is recorded for all 20 approaches. The Business Owner confirms lawyer approval of the full package. Independent specialist and system-owner reviews remain pending as identified below. This workshop does not itself authorize implementation.

## Decision summary and gate counts

Counts are category memberships, not mutually exclusive counts: one decision can gate multiple phases.

| Category | Count | Meaning |
|---|---:|---|
| BLOCKER | 4 | Must be resolved before committing to the foundation's tenant, customer-data and identity/session architecture. |
| PHASE 2 | 2 | Must be resolved before corresponding auth, database, environment or infrastructure implementation. |
| PHASE 3 | 4 | Must be resolved before partner management implementation. |
| PHASE 4 | 5 | Must be resolved before repair workflow implementation. |
| PHASE 5 | 7 | Must be resolved before pricing, commission, ledger or payout implementation. |
| INTEGRATION | 4 | Must be resolved before UNICOMMERCE API integration or cross-system customer/order handling. |
| PRODUCTION | 11 | Must be resolved before live deployment/data collection/financial operations. |

A gate label is not a decision outcome or implementation authorization. D-01 through D-20 have Business Owner/Product Owner approval; the Business Owner confirms lawyer approval of the complete package, including USC-DPP-2026-001. Independent security, finance/accounting and technical/hosting reviews remain outstanding. Relevant operational and UNICOMMERCE owner sign-offs must also be retained or separately obtained where applicable.

## Decisions for workshop

### D-01 — Multiple staff accounts per retailer business

- **Current status:** Business Owner/Product Owner approved; Partner Operations and Security review pending. **Category:** BLOCKER, PHASE 3.
- **Business impact:** Determines delegation, owner accountability, offboarding and whether a single account is a practical operating model.
- **Technical impact:** Membership table, scoped roles, audit actor attribution, concurrent membership revocation and tenant authorization.
- **Recommendation:** Allow multiple users per business through explicit `PartnerMembership`; define owner/admin/staff scopes and revoke memberships without deleting history.
- **Alternatives:** One shared account (not recommended due to weak attribution); one named account per business (limits operations); several users with no differentiated permissions (poor least privilege).
- **Approving stakeholder:** Product owner, Partner Operations, Security.
- **Implementation phase affected:** BLOCKER before foundation authorization model; Phase 3 partner management.

### D-02 — One user belonging to multiple retailer businesses

- **Current status:** Business Owner/Product Owner approved; Partner Operations and Security review pending. **Category:** BLOCKER, PHASE 3.
- **Business impact:** Supports agents/accountants/owners working across businesses; increases risk of acting in the wrong business context.
- **Technical impact:** Explicit membership selection, session/context handling, per-request object-scope enforcement and audit context.
- **Recommendation:** Permit multiple memberships; require explicit authorized context and re-check partner membership for every operation. Never treat client `PartnerId` as authority.
- **Alternatives:** One user/one business only (simpler, less flexible); multiple businesses but separate accounts (strong separation, poorer usability).
- **Approving stakeholder:** Product owner, Partner Operations, Security.
- **Implementation phase affected:** BLOCKER before foundation identity/tenant decisions; Phase 3.

### D-03 — Partner verification and approval evidence

- **Current status:** Business Owner/Product Owner approved; Partner Operations and Security review pending. **Category:** PHASE 3, PRODUCTION.
- **Business impact:** Fraud prevention, onboarding time, partner eligibility, evidence retention and regulatory exposure.
- **Technical impact:** Application/evidence workflow, reviewer permissions, private document storage, status history, retention/legal hold.
- **Recommendation:** Human-reviewed checklist and independent approver; collect the minimum evidence confirmed by Ghana-qualified compliance/legal review; keep evidence private and access-audited.
- **Alternatives:** Invite-only onboarding; self-attestation with later sampling; automated provider verification if a vetted provider is selected. None is approved.
- **Approving stakeholder:** Partner Operations, Compliance/Legal, Security, Business owner.
- **Implementation phase affected:** Phase 3; PRODUCTION before onboarding real partners.

### D-04 — Suspension without deleting partner history

- **Current status:** Business Owner/Product Owner approved; Partner Operations and Security review pending. **Category:** PHASE 3, PRODUCTION.
- **Business impact:** Handles risk, disputes, dormant partners and outstanding obligations while preserving records.
- **Technical impact:** Status transition, access denial, active-job/payout policy, history retention, legal hold and reactivation audit.
- **Recommendation:** Suspend access/new work without deleting partner, repair, ledger or audit history; define how active jobs and outstanding balances are handled; reactivation is a new reviewed event.
- **Alternatives:** Soft-close only; disable account but retain partner; hard deletion only where a reviewed retention/legal rule requires erasure of eligible personal data. Never erase immutable financial/audit obligations casually.
- **Approving stakeholder:** Product owner, Partner Operations, Finance, Legal.
- **Implementation phase affected:** Phase 3; PRODUCTION retention/access policy.

### D-05 — Repair transfer between technicians

- **Current status:** Business Owner/Product Owner approved; Repair Operations and Security review pending. **Category:** PHASE 4.
- **Business impact:** Enables workload rebalancing and absence coverage; determines technician accountability and customer continuity.
- **Technical impact:** Assignment history, transfer command, notification, authorization revocation for prior technician and audit reason.
- **Recommendation:** Dispatcher-authorized transfer with reason and event history; prior technician loses current assignment access; authorized operations retain history.
- **Alternatives:** No transfer (close/recreate job, not recommended); allow technician self-transfer with dispatcher approval; allow dispatcher transfer only (recommended initial control).
- **Approving stakeholder:** Repair Operations, Security.
- **Implementation phase affected:** Phase 4.

### D-06 — Customer relationship and data ownership

- **Current status:** Business Owner/Product Owner approved; lawyer approval confirmed by owner; formal evidence/contract and data-protection operational checks must be retained. **Category:** BLOCKER, PHASE 4, INTEGRATION, PRODUCTION.
- **Business impact:** Determines who contacts customer, handles consent/complaints, fulfils privacy requests and owns service expectations.
- **Technical impact:** Customer-data fields, controller/processor roles, access boundaries, consent evidence, cross-system API payload and deletion workflow.
- **Recommendation:** Originating retailer owns the repair customer relationship; UNISATCOM coordinates as minimum-data processor/service platform; UNICOMMERCE remains separate controller/owner for its own customer/order flow. Confirm contracts/roles before storing live PII.
- **Alternatives:** UNISATCOM is customer-facing controller; partner and UNISATCOM joint responsibility; use only opaque customer references and no direct contact storage. Requires legal/product choice.
- **Approving stakeholder:** Business owner, Partner Operations, Privacy/Legal, UNICOMMERCE owner.
- **Implementation phase affected:** BLOCKER for data boundaries; Phase 4; INTEGRATION; PRODUCTION.

### D-07 — Repair warranty and dispute responsibility

- **Current status:** Business Owner/Product Owner approved; Repair Operations and relevant contract/UNICOMMERCE boundary sign-offs pending. **Category:** PHASE 4, PRODUCTION.
- **Business impact:** Assigns remedies, consumer communications, repair-quality responsibility and dispute escalation.
- **Technical impact:** Warranty/claim states, evidence, deadlines, ownership routing, financial/commission hold and customer notices.
- **Recommendation:** Partner is responsible for workmanship warranty to its customer; UNISATCOM records/routes partner and platform process disputes; UNICOMMERCE is responsible only for its parts/order/payment obligations under its own terms. Must be contractually confirmed.
- **Alternatives:** UNISATCOM takes direct repair responsibility; partner and platform share defined obligations; warranty excluded where lawful. No legal view assumed.
- **Approving stakeholder:** Business owner, Repair Operations, Ghana-qualified Legal, UNICOMMERCE owner for its boundary.
- **Implementation phase affected:** Phase 4; PRODUCTION before repairs are accepted.

### D-08 — Cancellation, failed repair, deposits/refunds and commission impact

- **Current status:** Business Owner/Product Owner approved; Finance/Accounting and Repair Operations sign-offs pending. **Category:** PHASE 4, PHASE 5, INTEGRATION, PRODUCTION.
- **Business impact:** Customer remedy, cash custody, provider obligations, partner liability and commission fairness.
- **Technical impact:** Repair outcome state machine, payment/refund owner, ledger hold/reversal, evidence and reconciliation.
- **Recommendation:** Explicit cancellation/failure reasons and customer notice; no automatic refund by UNISATCOM. The entity that collected funds owns refund execution. Keep commission pending until approved outcome; reverse via linked immutable entry if needed.
- **Alternatives:** Partner refunds directly; platform payment provider executes; no deposit/refund flow in first release. Must align with actual collection/payment contracts.
- **Approving stakeholder:** Repair Operations, Finance, Legal, UNICOMMERCE owner if its order/payment is involved.
- **Implementation phase affected:** Phase 4/5; INTEGRATION; PRODUCTION.

### D-09 — Customer guest repair tracking

- **Current status:** Business Owner/Product Owner approved; Privacy/Legal evidence and Security review pending. **Category:** PHASE 4, PRODUCTION.
- **Business impact:** Customer convenience without retailer account; increases link leakage and support risk.
- **Technical impact:** Token issuance/storage, expiry/revocation, rate limits, minimal response DTO, access audit.
- **Recommendation:** Optional guest tracking using high-entropy random token stored hashed, expiring/revocable, status-only scope and rate limiting; no customer contact, notes, commissions or technician private data.
- **Alternatives:** Partner relays status manually; customer account; no direct customer tracking in first release.
- **Approving stakeholder:** Product owner, Privacy/Legal, Security, Partner Operations.
- **Implementation phase affected:** Phase 4; PRODUCTION privacy/security.

### D-10 — Commission calculation model

- **Current status:** Business Owner/Product Owner approved; Finance/Accounting and tax sign-offs pending. **Category:** PHASE 5, PRODUCTION.
- **Business impact:** Partner compensation, service margin, disputes, tax and profitability.
- **Technical impact:** Effective-dated rule engine, quote snapshots, decimal arithmetic, versioning and reproducible statement calculations.
- **Recommendation:** Percentage and/or fixed referral amount over eligible accepted repair labour/service subtotal only; exclude parts, tax, discounts and amounts refunded/credited; snapshot rule and inputs. Do not base on UNICOMMERCE merchandise sales absent separate agreement.
- **Alternatives:** Fixed per completed repair; percentage of full service invoice; tiered volume schedule; no commission in pilot. Finance must define exact inclusions/exclusions.
- **Approving stakeholder:** Finance, Product owner, Partner Operations, Accounting/Tax, Legal.
- **Implementation phase affected:** Phase 5; PRODUCTION before payable amounts are represented as due.

### D-11 — Commission states and earning trigger

- **Current status:** Business Owner/Product Owner approved; Finance/Accounting and Repair Operations sign-offs pending. **Category:** PHASE 5, PRODUCTION.
- **Business impact:** Controls when earnings appear, become payable, can be disputed and are reported.
- **Technical impact:** State machine, ledger posting trigger, approvals, payout eligibility and reversal records.
- **Recommendation:** Pending at eligible repair completion/QA; Approved after review/dispute checks; Paid only after reconciled payout; Disputed/OnHold freezes affected amount; reversal is a linked new entry.
- **Alternatives:** Auto-approve on completion; pay on customer payment settlement; batch approval after warranty window. Approve trigger/window and no double-award rule.
- **Approving stakeholder:** Finance, Repair Operations, Product owner.
- **Implementation phase affected:** Phase 5; PRODUCTION reporting/payment.

### D-12 — Currency, rounding, taxes, payout schedule and disputes

- **Current status:** Business Owner/Product Owner approved; Finance/Accounting and tax sign-offs pending. **Category:** PHASE 5, PRODUCTION.
- **Business impact:** GHS accuracy, tax/reporting obligations, FX exposure, payout timing and negative balances.
- **Technical impact:** Currency metadata, rounding rule, FX snapshot if any, ledger precision, statement periods and payout constraints.
- **Recommendation:** GHS at launch; no FX conversion in commission calculations until approved; use decimal and one documented rounding point; establish tax, payout schedule/minimum, dispute window and negative-balance policy with finance/accounting/legal.
- **Alternatives:** Immediate settlement per repair; monthly batch; multiple currencies at launch (higher complexity); defer payouts and pilot statement-only.
- **Approving stakeholder:** Finance, Accounting/Tax, Legal, Business owner.
- **Implementation phase affected:** Phase 5; PRODUCTION.

### D-13 — Adjustments and dispute controls

- **Current status:** Business Owner/Product Owner approved; Finance and Internal Control/Audit sign-offs pending. **Category:** PHASE 5, PRODUCTION.
- **Business impact:** Corrects errors and resolves partner disputes without hiding past transactions.
- **Technical impact:** Append-only debit/credit entries, evidence links, dispute hold, idempotency and separation-of-duties policy.
- **Recommendation:** Reasoned adjustment with source/evidence, proposer and independent approver above defined threshold; freeze only disputed amount; resolve with additional ledger event.
- **Alternatives:** Any finance operator can adjust with audit only; all adjustments require dual approval; tiered thresholds. Decide thresholds and appeal process.
- **Approving stakeholder:** Finance, Internal Control/Audit, Partner Operations.
- **Implementation phase affected:** Phase 5; PRODUCTION finance control.

### D-14 — Payout and reconciliation method

- **Current status:** Business Owner/Product Owner approved; Finance/Accounting and provider-owner sign-offs pending. **Category:** PHASE 5, PRODUCTION.
- **Business impact:** Proof that partners received funds; exceptions, fees and settlement mismatch handling.
- **Technical impact:** Provider/bank statement ingestion, idempotent matching, payout state, evidence retention and variance workflow.
- **Recommendation:** Import provider/bank/MoMo statement, retain protected source digest, match external reference + amount/currency, surface unmatched/variance, require reviewer resolution, never rewrite ledger entries.
- **Alternatives:** Manual dual-reviewed reconciliation; provider API reconciliation; bank statement upload plus manual exception review. Provider capability must be confirmed.
- **Approving stakeholder:** Finance, Accounting, payout provider owner, Internal Audit.
- **Implementation phase affected:** Phase 5; PRODUCTION.

### D-15 — UNICOMMERCE API capabilities and authentication

- **Current status:** Business Owner/Product Owner approved as architecture direction; UNICOMMERCE API owner and Security/technical approval remain separate. **Category:** INTEGRATION.
- **Business impact:** Determines whether parts catalog/orders can be offered and who authorizes customer/partner purchases.
- **Technical impact:** Adapter contracts, service identity/scopes, network/security setup, authoritative price/availability and external references.
- **Recommendation:** Request catalog, current price, freshness-qualified availability; request order create/status only if supported and approved. Use a distinct least-privileged machine identity per environment, method chosen jointly with API owner.
- **Alternatives:** Read-only catalog link-out; no integration in initial launch; service credential, OAuth client credentials, signed client assertion or mTLS only if owner supports it.
- **Approving stakeholder:** UNICOMMERCE API/data owner, UNISATCOM Product owner, Security owners.
- **Implementation phase affected:** INTEGRATION.

### D-16 — UNICOMMERCE idempotency, retry, events and recovery

- **Current status:** Business Owner/Product Owner approved as architecture direction; UNICOMMERCE API owner and Security/technical approval remain separate. **Category:** INTEGRATION.
- **Business impact:** Prevents duplicate orders and unresolved customer charge/order outcomes.
- **Technical impact:** Idempotency persistence, retries, webhook/event inbox, reconciliation tools and on-call responsibility.
- **Recommendation:** Bounded timeouts; retry transient reads safely; write only with documented idempotency; treat uncertain writes as OutcomeUnknown and reconcile before retry; deduplicate verified event IDs.
- **Alternatives:** Synchronous-only with manual operator reconciliation; provider-supported webhooks plus polling; no order-write integration until safe lookup exists.
- **Approving stakeholder:** UNICOMMERCE API owner, UNISATCOM Architect/Operations, Security.
- **Implementation phase affected:** INTEGRATION.

### D-17 — Identity/session, MFA and portal/API topology

- **Current status:** Business Owner/Product Owner approved as design direction; independent Security and Hosting/Platform review pending. **Category:** BLOCKER, PHASE 2, PRODUCTION.
- **Business impact:** Login experience, staff account protection, cross-domain behavior and recovery.
- **Technical impact:** Cookie/BFF versus bearer design, CSRF/CORS, session revocation, secret/key management, MFA and DNS/proxy decisions.
- **Recommendation:** Evaluate same-origin BFF with Secure/HttpOnly cookies for browser portal; require CSRF and exact origin controls; MFA for staff/finance/admin. Keep identity signing/session keys independent from UNICOMMERCE.
- **Alternatives:** Direct bearer SPA; external identity provider; separate partner/technician directories. Select after threat and hosting review.
- **Approving stakeholder:** Security, Product owner, Hosting/Platform owner.
- **Implementation phase affected:** BLOCKER and Phase 2 before auth foundation; PRODUCTION hardening.

### D-18 — Ghana legal, privacy, verification and financial recordkeeping obligations

- **Current status:** Business Owner/Product Owner approved; lawyer approval confirmed by owner; statutory, privacy and operational compliance evidence remains to be verified. **Category:** PRODUCTION.
- **Business impact:** Lawful data collection, partner/customer trust, tax/accounting records, provider duties and consumer remedies.
- **Technical impact:** Data fields, consent notices, retention/deletion/legal holds, audit periods, data residency, KYC and payment/payout workflows.
- **Recommendation:** Obtain Ghana-qualified privacy/legal/accounting review; record controller/processor roles, lawful purpose/consent, retention/deletion, breach, KYC/payout and recordkeeping requirements before live data. Make no compliance claim without evidence.
- **Alternatives:** Limit pilot to synthetic data; defer customer accounts/payouts; launch only after documented controls. Business decides scope with counsel.
- **Approving stakeholder:** Ghana-qualified Legal/Privacy, Finance/Accounting, Business owner.
- **Implementation phase affected:** PRODUCTION, and any earlier phase collecting regulated/sensitive data.

### D-19 — GHS and payout rails (Mobile Money/bank)

- **Current status:** Business Owner/Product Owner approved; Finance/provider due diligence, legal review and provider selection pending. **Category:** PHASE 5, PRODUCTION.
- **Business impact:** Partner payment access, fees, settlement delay, reversals and geographic reach.
- **Technical impact:** Provider adapter, payout status/reconciliation, currency/fees, destination tokenization and provider credentials.
- **Recommendation:** Launch accounting currency GHS; evaluate licensed/provider-supported MoMo and bank options with due diligence; keep provider-specific adapter isolated and no raw PIN/bank credentials.
- **Alternatives:** Manual bank batch; regulated payout provider; statement-only pilot with payouts handled offline under dual controls. No selection is approved.
- **Approving stakeholder:** Finance, Business owner, Legal/Compliance, payout provider owner.
- **Implementation phase affected:** Phase 5; PRODUCTION.

### D-20 — Hosting, data residency, storage, backups and recovery objectives

- **Current status:** Business Owner/Product Owner approved; independent Technical/Hosting, Security and Privacy review pending. **Category:** PHASE 2, PRODUCTION.
- **Business impact:** Cost, availability, data jurisdiction, recovery and operational responsibility.
- **Technical impact:** Cloud/provider selection, network topology, managed PostgreSQL, private object storage, secret manager, logging, backups, RPO/RTO and deployment design.
- **Recommendation:** Separate local/CI/staging/production; choose managed PostgreSQL and private encrypted object storage only after residency/security review; isolated encrypted backups and tested restore with approved RPO/RTO.
- **Alternatives:** Self-hosted infrastructure; cloud-managed platform; regional hosting. Compare support, cost, jurisdiction, resilience and staff capability.
- **Approving stakeholder:** CTO/Platform Operations, Security, Privacy/Legal, Business owner.
- **Implementation phase affected:** Phase 2 before infrastructure choices; PRODUCTION before deployment.

## Completion/approval record

All twenty decision approaches have Business Owner/Product Owner approval. The Business Owner confirms lawyer approval of the full package; retain written evidence. Specialist and system-owner sign-offs remain outstanding as listed in each decision and the Phase 3B register. These approvals do not authorize live data, authentication, operational workflows, financial operations, external orders/integrations, production deployment or migrations.
