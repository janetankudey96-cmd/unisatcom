# UNISATCOM
## Phase 3B — Final Decision and Approval Register

**Document reference:** USC-P3B-DAR-001  
**Version:** 1.0  
**Date:** 26 December 2026  
**Status:** Business Owner/Product Owner approved; lawyer approval confirmed by Business Owner; independent specialist reviews remain outstanding  
**Business structure:** Sole proprietorship

## 1. Approval record

| Approval authority | Recorded position |
|---|---|
| Business Owner / Sole Proprietor | Approved |
| Product Owner | D-01–D-20 approved |
| Lawyer / Ghana legal review | Approved — Business Owner confirms approval of the full package |
| Data Protection & Customer Privacy Policy, USC-DPP-2026-001 | Approved; written legal approval evidence to be retained |
| Security review | Outstanding |
| Finance / Accounting review | Outstanding |
| Technical / Hosting review | Outstanding |
| UNICOMMERCE owner / API authority | Separate approval required |

**Evidence qualification:** Legal approval is recorded on the Business Owner's confirmation. Retain the lawyer's signed or written approval in the controlled project records. This register does not independently verify signatures.

## 2. Consolidated decision register

All 20 decisions below are approved at Business Owner/Product Owner level. The Business Owner confirms lawyer approval of the full package. Specialist reviews remain as stated in Section 4.

| ID | Approved decision |
|---|---|
| D-01 | Multiple individual staff accounts per retailer, with role-based permissions and auditable memberships. |
| D-02 | A user may belong to multiple retailer businesses through explicit memberships and separately authorized active contexts. |
| D-03 | Retailer verification requires proportionate evidence and human approval before activation. |
| D-04 | Suspension blocks access and new work while preserving records, active-job handling and audit history. |
| D-05 | Authorized managers may transfer technician assignments with a recorded reason and full history. |
| D-06 | The originating retailer owns the referred repair customer relationship. UNISATCOM uses minimum necessary information. UNICOMMERCE independently controls its commerce data; no automatic sharing. |
| D-07 | Workmanship warranty responsibility rests with the responsible repair provider. UNISATCOM coordinates partner/platform disputes; UNICOMMERCE handles its own parts, order and payment remedies. |
| D-08 | Cancellations, failed repairs, deposits, refunds and commission eligibility require explicit recorded outcomes. No automatic refund of funds UNISATCOM does not control. |
| D-09 | Guest repair tracking may use an opaque, high-entropy, hashed, expiring and revocable capability with status-only access and rate limits. |
| D-10 | Commission is calculated only on the approved labour/service subtotal, excluding parts, tax, discounts and refunded sums. Rates require written approval. |
| D-11 | Commission follows pending, approved, paid, on-hold/disputed and reversed states. Payment is recorded only after reconciliation. |
| D-12 | GHS is the proposed initial operating and settlement currency. No automatic FX conversion. Tax, rounding, payout cadence and dispute rules require documented approval. |
| D-13 | Financial adjustments are append-only, evidence-backed and auditable. Material adjustments require independent approval. |
| D-14 | Reconciliation preserves source statements and evidence, matches external references and amounts, and requires human resolution of discrepancies. |
| D-15 | Any future UNICOMMERCE API integration must be separately authorized, authenticated and narrowly scoped. Initial proposed access is read-only catalogue, price and availability. |
| D-16 | Integration writes require idempotency, event deduplication, controlled retries and reconciliation before retrying uncertain writes. |
| D-17 | UNISATCOM uses an independent identity system, secure sessions, CSRF protection, MFA for sensitive roles and server-side tenant authorization. |
| D-18 | Ghana legal, privacy, regulatory, accounting and tax obligations must be reviewed before live customer or financial operations. Lawyer approval of the decision package is confirmed; operational compliance gates remain. |
| D-19 | GHS is the proposed initial currency. Payment and payout providers must undergo due diligence and receive separate approval before activation. |
| D-20 | UNISATCOM infrastructure remains separate from UNICOMMERCE, with separate environments, protected backups, encryption, access controls and approved recovery objectives. |

## 3. Privacy and data ownership

The following boundaries are approved:

1. The originating retailer owns the customer relationship for referred repair customers.
2. UNISATCOM processes only the minimum customer information needed to coordinate the repair service.
3. UNICOMMERCE independently controls its own customer, product, order and payment information.
4. No automatic exchange of customer or commerce data is permitted.
5. Any future data-sharing arrangement requires a separate documented purpose, authorization and security review.

The approved policy reference is **USC-DPP-2026-001**. Its formal adoption record, effective date, privacy contact and any required statutory registration or notices must be maintained.

## 4. Outstanding independent reviews and approvals

| Review / authority | Required scope | Status |
|---|---|---|
| Security | Identity, tenant isolation, authorization, MFA, guest tracking, audit and integration security | Outstanding |
| Finance / Accounting | Commission calculations, reconciliation, refunds, adjustments, settlement and accounting treatment | Outstanding |
| Technical / Hosting | Architecture, infrastructure separation, deployment design, backups, recovery and operational controls | Outstanding |
| UNICOMMERCE owner / API authority | Any future UNICOMMERCE data access or integration | Separate authorization required |

The sole-proprietor structure and legal approval do not replace independent specialist reviews.

## 5. Implementation authorization boundaries

This register authorizes documentation consolidation and planning based on the approved decisions.

It does not by itself authorize:

- Production deployment or public launch.
- Live authentication or onboarding of real retailers.
- Processing real customer or device data.
- Live repair operations or customer notifications.
- Commission calculations that create payment obligations.
- Payments, refunds, payouts or other financial operations.
- Activation of payment providers.
- UNICOMMERCE API integration or data exchange.
- Production database migrations or production infrastructure changes.

Each activity requires the appropriate subsequent phase authorization and completion of its applicable review gates.

## 6. Phase 3B completion criteria

- D-01–D-20 are represented consistently in the decision register.
- Business Owner/Product Owner approvals are recorded.
- The lawyer's approval is recorded on the Business Owner's confirmation and written evidence is retained.
- The approved privacy policy is referenced correctly.
- Outstanding specialist reviews are explicitly tracked.
- Repository documentation is reconciled with this register.
- No implementation or deployment boundary is silently widened.

## 7. Document control

**Prepared for:** UNISATCOM  
**Approving business authority:** Sole Proprietor / Business Owner  
**Product decision authority:** Product Owner  
**Legal review:** Lawyer approval confirmed by Business Owner; written evidence to be retained.

**Repository publication:** This document is maintained in the Phase 3B documentation branch pending review and merge.  
**End of document**
