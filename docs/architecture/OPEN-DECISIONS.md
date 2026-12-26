# UNISATCOM — Architecture Decision and Approval Register

**Status:** D-01 through D-20 approved at Business Owner/Product Owner level. The Business Owner confirms that their lawyer approved the full decision package, including USC-DPP-2026-001. Independent specialist reviews and phase-specific implementation gates remain outstanding. The detailed approval record is in `PHASE-3B-DECISION-AND-APPROVAL-REGISTER.md`.

**Approval basis:** The sole proprietor has approved the proposed approaches for all 20 decisions. The lawyer's approval is recorded on the Business Owner's confirmation; written evidence must be retained. This file does not claim independent verification of signatures or substitute for security, finance/accounting, technical/hosting, or UNICOMMERCE-owner approvals.

## Phase classification for Phase 1C

| Phase/category | Decision IDs | Gate |
|---|---|---|
| BLOCKER | D-01, D-02, D-06, D-17 | Minimum tenancy, customer-data boundary, and identity/session principles required before foundation architecture is frozen. Phase 2 may proceed only with these explicitly approved or an approved design that keeps the unresolved capability disabled. |
| PHASE 2 | D-17, D-20 (foundation subset) | Authentication/session baseline and environment/configuration/hosting assumptions before implementing identity, DB, infrastructure, CI or local setup. D-20 production deployment details remain PRODUCTION. |
| PHASE 3 | D-01, D-02, D-03, D-04 | Membership, evidence/approval, suspension/reactivation and partner-owner controls before partner management. |
| PHASE 4 | D-05, D-06, D-07, D-08, D-09 | Transfers, customer relationship, warranty/disputes, cancellation/failure/refund responsibilities and guest tracking before repair workflows. |
| PHASE 5 | D-08, D-10, D-11, D-12, D-13, D-14, D-19 | Cancellation/failure/refund consequences, commission formula/states, tax/rounding, adjustments, payout/reconciliation and financial currency/rails before financial implementation. |
| INTEGRATION | D-06, D-08, D-15, D-16 | Customer data and payment ownership plus actual API capabilities, service auth, idempotency, events and recovery before UNICOMMERCE integration. D-19 applies if funds/payouts cross provider boundaries. |
| PRODUCTION | D-03, D-04, D-06, D-07, D-08, D-12, D-14, D-17, D-18, D-19, D-20 | Legal/privacy/financial verification, partner evidence, customer remedies, payout operations, identity hardening and hosting/DR before live launch. |

Classification identifies where a decision gates implementation; it does not by itself authorize a phase. An item appears in multiple categories where it gates more than one phase. Although the Business Owner/Product Owner has approved D-01 through D-20, the independent reviews and phase-specific gates below still apply. Phase 2 may prepare technical scaffolding under reversible assumptions, but may not activate unresolved authentication, tenant, customer-data or external-payment behavior. Exact dependency/count details are in `ARCHITECTURE-APPROVAL-WORKSHOP.md`.

| ID | Decision and impact | Recommended option | Approving stakeholder | State |
|---|---|---|---|---|
| D-01 | May one retailer business have multiple staff accounts? Affects access, audit attribution, offboarding and dashboard membership. | Yes; model `PartnerMembership` with owner/admin/staff scopes and revocation history. | Product owner + Partner Operations + Security | Approved — Business Owner/Product Owner; lawyer approval confirmed by owner; specialist sign-offs pending |
| D-02 | May one user belong to several retailer businesses? Affects tenant context switching and IDOR risk. | Yes; explicit multi-membership, choose active context per request/session, re-authorize each resource. | Product owner + Security | Approved — Business Owner/Product Owner; lawyer approval confirmed by owner; specialist sign-offs pending |
| D-03 | Partner application verification/approval evidence? Affects fraud, privacy, operations and onboarding latency. | Staff-reviewed checklist, least-data evidence collection, independent approver for approval; exact documents based on Ghana legal/compliance advice. | Partner Operations + Compliance/Legal + Security | Approved — Business Owner/Product Owner; lawyer approval confirmed by owner; specialist sign-offs pending |
| D-04 | Can a partner be suspended without deleting history? Affects records, access, outstanding money and disputes. | Yes; status transition blocks normal work/access as defined while preserving ledger/audit/history and legal holds. | Product owner + Partner Operations + Finance + Legal | Approved — Business Owner/Product Owner; lawyer approval confirmed by owner; specialist sign-offs pending |
| D-05 | Technician transfer and access after transfer? Affects job continuity and customer data. | Dispatcher-authorized transfer with reason, event history, new assignee notification; old assignee loses current assignment access but retains no broad history access. | Repair Operations + Security | Approved — Business Owner/Product Owner; lawyer approval confirmed by owner; specialist sign-offs pending |
| D-06 | Customer relationship/data owner? Affects contact sharing, consent, support and privacy roles. | Originating partner owns customer relationship; UNISATCOM is a minimum-data processor/coordinator. UNICOMMERCE retains its own customer data for its own commerce flows. | Product owner + Partner Operations + Privacy/Legal + UNICOMMERCE owner | Approved — Business Owner/Product Owner; lawyer approval confirmed by owner; specialist sign-offs pending |
| D-07 | Repair warranty/dispute responsibility? Affects remedies, support escalation and finance. | Partner owns customer-facing repair workmanship/warranty; UNISATCOM records and routes platform/partner disputes; UNICOMMERCE owns product/parts/order/payment remedies under its own policies. Contract terms must override only after review. | Product owner + Repair Operations + Legal + UNICOMMERCE owner | Approved — Business Owner/Product Owner; lawyer approval confirmed by owner; specialist sign-offs pending |
| D-08 | Cancellation, failed repair, deposits/refunds and commission consequences? Affects customer harm and ledger correctness. | Explicit reasoned outcomes; no automatic refund from UNISATCOM. Partner/provider that collected funds owns payment/refund; commission remains pending until approved outcome, then void/reverse by linked immutable entry. | Repair Operations + Finance + Legal + UNICOMMERCE owner | Approved — Business Owner/Product Owner; lawyer approval confirmed by owner; specialist sign-offs pending |
| D-09 | Can a customer track a repair without partner account? Affects exposure and support load. | Optional opaque high-entropy, hashed, expiring/revocable capability; status-only fields, rate limiting and audit. | Product owner + Privacy/Legal + Security | Approved — Business Owner/Product Owner; lawyer approval confirmed by owner; specialist sign-offs pending |
| D-10 | Commission calculation basis/formula? Affects partner compensation, margin, tax and disputes. | Default proposal: percentage/fixed rule on accepted repair labour/service subtotal only; exclude parts, taxes, discounts and refunded/credited sums; snapshot effective rule and quote. | Finance + Product owner + Partner Operations + Legal/Tax | Approved — Business Owner/Product Owner; lawyer approval confirmed by owner; specialist sign-offs pending |
| D-11 | Commission lifecycle and trigger? Affects payable balances and statements. | Pending on eligible repair completion/QA; approved after review; paid only on reconciled payout; disputed/on-hold blocks payout; reverse through immutable linked entry. | Finance + Repair Operations | Approved — Business Owner/Product Owner; lawyer approval confirmed by owner; specialist sign-offs pending |
| D-12 | Rounding, tax, currency conversion, payout frequency/minimum, dispute window and negative balance policy? | Use decimal and GHS at launch; no FX conversion in initial commission calculation unless explicitly approved; settle only by approved schedule, rounding and tax policy. | Finance + Accounting/Tax + Legal | Approved — Business Owner/Product Owner; lawyer approval confirmed by owner; specialist sign-offs pending |
| D-13 | Adjustment and dispute authority/separation? Affects fraud and financial control. | Append signed adjustment with reason/source, idempotency key and evidence; proposer cannot approve own material adjustment; disputes freeze only the affected payable amount. | Finance + Internal Control/Audit | Approved — Business Owner/Product Owner; lawyer approval confirmed by owner; specialist sign-offs pending |
| D-14 | Reconciliation source/process? Affects proof of payout and correction handling. | Import provider/bank/MoMo statement, preserve digest/source, match idempotency/provider reference and amount/currency, report unmatched/variance, reviewer resolves, no silent ledger edit. | Finance + Accounting + Payout Provider owner | Approved — Business Owner/Product Owner; lawyer approval confirmed by owner; specialist sign-offs pending |
| D-15 | UNICOMMERCE minimum API capabilities/auth? Affects integration feasibility and order ownership. | Read catalog/current prices, availability with freshness, and (only if supported) authorized partner parts-order create/status. Use dedicated scoped service identity; no shared user cookies/DB. | UNICOMMERCE API owner + UNISATCOM Security/Architect | Approved — Business Owner/Product Owner; lawyer approval confirmed by owner; specialist sign-offs pending |
| D-16 | UNICOMMERCE idempotency, retries, unknown outcomes and events? Affects duplicate orders/payments. | Write only with documented idempotency; bounded timeout; safe retry for reads; uncertain write enters lookup/reconciliation, never blind retry. | UNICOMMERCE API owner + UNISATCOM Architect/Operations | Approved — Business Owner/Product Owner; lawyer approval confirmed by owner; specialist sign-offs pending |
| D-17 | Identity/session/MFA/Cookie vs bearer and domains? Affects CSRF, XSS, CORS and account lifecycle. | Evaluate same-origin BFF/cookie for web portal; require Secure/HttpOnly/CSRF and isolated `retail` host if selected. Staff/finance MFA strongly recommended. | Security + Product owner + Hosting owner | Approved — Business Owner/Product Owner; lawyer approval confirmed by owner; specialist sign-offs pending |
| D-18 | Ghana partner verification, customer consent/privacy, retention, financial recordkeeping and regulatory obligations? | Commission qualified Ghana legal/privacy/accounting review; document controller/processor roles, lawful basis/consent, record retention, breach process, payout/KYC obligations before live data. | Ghana-qualified Legal/Privacy + Finance/Accounting + Business owner | Approved — Business Owner/Product Owner; lawyer approval confirmed by owner; specialist sign-offs pending |
| D-19 | GHS launch and payout rails? | GHS as launch operating currency; evaluate licensed provider-supported Mobile Money and bank payouts. No provider selection or compliance claim until due diligence. | Finance + Business owner + Legal/Compliance | Approved — Business Owner/Product Owner; lawyer approval confirmed by owner; specialist sign-offs pending |
| D-20 | Hosting, data residency, storage, backup/DR and operational targets? | Separate staging/production, managed PostgreSQL/object storage, secret manager, encrypted isolated backups and tested restore with approved RPO/RTO. Provider choice remains open. | CTO/Platform Operations + Security + Privacy/Legal | Approved — Business Owner/Product Owner; lawyer approval confirmed by owner; specialist sign-offs pending |

## Approval record template

For each item, record `ID`, final decision, rejected alternatives, rationale, approver name/role, date, conditions, and documents/contracts referenced. An “open” item is not permission to assume the recommendation. Blocking items for foundation: D-01/D-02 membership model, D-06 data ownership, D-10 to D-14 finance rules (before financial module), D-15/D-16 integration contract (before integration), D-17 security pattern (before auth), D-18/D-19 Ghana launch review (before live operations), D-20 deployment (before staging/prod).


## Consolidated approval record — 26 December 2026

| Approval authority | Recorded status | Evidence / qualification |
|---|---|---|
| Business Owner / Sole Proprietor | Approved | User confirmation in the project decision workshop. |
| Product Owner | D-01–D-20 approved | User explicitly approved the proposed approaches for all 20 decisions. |
| Lawyer / Ghana legal review | Approved, as confirmed by Business Owner | Business Owner confirmed that the lawyer approved the entire D-01–D-20 package and USC-DPP-2026-001. Retain the lawyer's signed or written approval in the controlled project records. |
| Data Protection & Customer Privacy Policy USC-DPP-2026-001 | Approved by Business Owner; lawyer approval confirmed by owner | Formal adoption details and evidence must be retained. |
| Security review | Outstanding | Independent review remains required for identity, tenant isolation, authorization, guest tracking, audit, and integration security. |
| Finance / Accounting review | Outstanding | Independent review remains required for commission, reconciliation, settlement, refunds, tax and accounting treatment. |
| Technical / Hosting review | Outstanding | Independent review remains required for architecture, infrastructure, hosting, backups, recovery and deployment controls. |
| UNICOMMERCE owner / API authority | Separate approval required | No integration, data access, credentials, or API activation is authorized by this register. |

## Approved decision summaries

The detailed approved decisions remain in the D-01–D-20 table above. The following boundaries are particularly important:

- **D-01–D-05:** Individual role-based accounts, explicit multi-retailer memberships, human-reviewed partner verification, controlled suspension, and auditable technician transfers.
- **D-06:** The originating retailer owns the referred repair customer relationship. UNISATCOM uses minimum necessary customer information. UNICOMMERCE independently controls its own commerce data; no automatic data sharing.
- **D-07–D-09:** Repair-provider workmanship responsibility, explicit cancellation/refund outcomes, and restricted status-only guest tracking.
- **D-10–D-14:** Commission basis and lifecycle, GHS initial operating currency proposal, append-only adjustments, and evidence-backed reconciliation. No financial operation is activated by decision approval alone.
- **D-15–D-16:** Any future UNICOMMERCE integration requires a separate authenticated, narrowly scoped contract, idempotency, safe retries, and reconciliation. These are architecture decisions, not integration authorization.
- **D-17–D-20:** Independent identity/security design, Ghana legal/privacy obligations, payout-provider due diligence, and separated infrastructure with approved backup/recovery controls.

## Implementation and release gates

This approval register supports documentation consolidation and continued gated planning. It does not authorize:

- Production deployment, production migrations, or public launch.
- Live authentication or real retailer/customer/device data.
- Operational retailer onboarding, repair intake, technician assignment, or customer notifications.
- Commission calculations that create payment obligations, payouts, payment processing, refunds, or live financial ledgers.
- Activation of payment providers or payout rails.
- UNICOMMERCE API integration, data exchange, or use of its credentials.
- Production credentials, production infrastructure changes, or external service connections.

Each capability requires the applicable independent review, documented evidence, and separate explicit phase authorization. The UNISATCOM and UNICOMMERCE repositories, databases, identity systems, secrets, and deployments remain separate.


## Phase 3.1 decision record — 26 December 2026

Two additional Business Owner decisions are approved for P3.1 detailed design:

| Reference | Decision | State |
|---|---|---|
| DDB-A | Defer all binary file uploads in Phase 3; use structured evidence metadata and out-of-band verification reference IDs only. | Approved by Business Owner, 26 Dec 2026 |
| DDB-B | Adopt same-origin BFF with server-managed sessions, Secure/HttpOnly host-only cookies, SameSite=Strict default subject to documented compatibility review, anti-forgery tokens, and per-request server-side session/membership/role validation. | Approved by Business Owner, 26 Dec 2026 |

These approvals authorize P3.1 documentation only. They do not authorize operational coding, PR merge, production deployment, live authentication/data or external integration. The six findings in USC-P3-IMP-001 are dispositioned in `PHASE-3.1-DETAILED-DESIGN-BASELINE.md`; IMP-03 and IMP-04 remain design proposals pending the required owner/reviewer validation. Independent Security and Technical/Hosting reviews remain outstanding. Repository visibility is unchanged.
