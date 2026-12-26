# UNISATCOM Retailer Partner Network — System Architecture

**Status:** Phase 1B review proposal. No application code, deployment, database, Git repository, or infrastructure exists at this path. Nothing here is an implemented or approved business/legal policy.

## Purpose and non-negotiable boundaries

UNISATCOM is a separate retailer/repair-partner platform. It manages partner enrollment, repair referrals/jobs, technician assignments, partner-specific repair pricing, commission ledger and statements. It integrates with UNICOMMERCE for catalog/availability and, if the owner approves the capability, parts-order initiation/status.

- UNISATCOM and UNICOMMERCE have separate repositories, databases, deployments, identity systems, domain models, credentials, operational ownership, and migration histories.
- UNICOMMERCE remains authoritative for its catalog, sell prices, inventory, customer orders, payments, refunds, and fulfilment.
- UNISATCOM must not write UNICOMMERCE data directly, share tables, duplicate inventory/order ledgers, or treat a Partner ID as authentication.
- All cross-system interaction uses explicitly approved, versioned, authenticated APIs. No endpoint is considered available until the UNICOMMERCE owner confirms it.
- A partner business may have many staff memberships; a person may be a member of multiple businesses. Each operation is authorized against the selected business membership, not a globally trusted partner identifier. This is the recommended model pending business/security approval.

## Target technology (requirements, not current scaffold)

- ASP.NET Core API targeting .NET 10; modular monolith, EF Core/PostgreSQL.
- React 19/Vite responsive, accessible portal; API-driven, with no privileged secrets in browser code.
- xUnit and isolated database integration tests; Playwright browser/security-flow coverage.
- Structured redacted logs, audit trail, readiness/health, secret-store-backed configuration, migrations under a reviewed release process.

These are requested technology targets; dependencies and project build status remain absent/unverified.

## Modules and ownership

1. **Identity/access:** users, sessions, roles, permissions, partner memberships, technician scope.
2. **Partner management:** applications, evidence review, approval, business profiles, status and membership history.
3. **Repair management:** intake, authorized customer-reference/contact data, assignments/transfers, transitions, diagnosis, notes, attachments, quotes and outcomes.
4. **Pricing:** effective-dated service/labour rules, partner overrides and accepted quote snapshots. Does not own UNICOMMERCE product sell price.
5. **Commission/finance:** append-only earned/pending/approved/paid/reversed entries, adjustments, payouts, disputes and reconciliation. Balances are server-derived.
6. **UNICOMMERCE adapter:** only approved remote capabilities, retries/idempotency, correlation and integration audit.
7. **Reporting/operations:** scope-checked reports, notifications/outbox, audit and observability.

Domain and application layers own business rules/use cases. API routes remain thin and map DTOs. Infrastructure provides database, identity, private object storage, outbound notifications and remote API adapters. Modules must not query another module's EF entities directly.

## Proposed runtime topology

- Retailer/technician/staff browser → `retail.unicommerce.shop` frontend over HTTPS.
- Browser → independently hosted UNISATCOM API, either cross-origin with exact policy or same-origin reverse proxy; this is undecided.
- API → UNISATCOM PostgreSQL and private object storage.
- API/outbox worker → notification provider and UNICOMMERCE API through service-owned credentials.
- `www.unicommerce.shop` remains UNICOMMERCE's separate storefront. Shared domains do not imply shared deployment, cookies, identity, or data.

## Multi-tenant and repair ownership proposal

- `Partner` is the business tenant. `PartnerMembership` links users to one or more partners with scoped roles; one partner can have multiple staff users.
- Partner customer relationship: recommended default is the originating partner remains accountable for its customer relationship and communications; UNISATCOM coordinates platform workflows and stores only minimum required customer data. UNICOMMERCE is authoritative only for its own customer/order flows. Business/privacy owners must approve this division.
- Technician assignments can be transferred by an authorized dispatcher; preserve every prior assignment and reason. Current assigned technician has only the scoped job access defined by policy.
- Warranty/dispute responsibility is not assumed: proposed split is partner responsible for customer-facing repair warranty, UNISATCOM responsible for platform/partner process records, and UNICOMMERCE responsible for product/parts/order/payment issues within its own terms. Business/legal owners must approve or replace this.
- Customer guest tracking may use an opaque, high-entropy, expiring, revocable capability token stored only as a hash; it must reveal minimal status, be rate-limited, and not expose notes, price/commission, customer contact, or other partner jobs. Approval required.

## Commission model proposal

Recommended initial basis: compute referral commission from the accepted repair quote's eligible labour/service subtotal, excluding parts, tax, discounts, and amounts later refunded/credited; apply an effective-dated partner rule (percentage and/or fixed component), calculate in decimal, round once to the currency minor unit using an approved rule, and snapshot the inputs/rule on posting. Do not include UNICOMMERCE retail merchandise order value unless a separate contract/rule is approved.

Lifecycle proposal: `Pending` when an eligible repair reaches an approved completion/QA event; `Approved` after authorized review and dispute/quality checks; `Paid` only after payout reconciliation confirms receipt; `Reversed` through a new immutable reversal entry linked to the original, never by editing/deleting history. Adjustments are separate signed entries with reason, source, actor and approval. Exact trigger, window, formula, tax, currency, payout and dispute policy require finance/business approval.

## Integration and consistency

- UNICOMMERCE owns price/availability/order/payment/refund truth. UNISATCOM may retain external IDs and timestamped minimal read snapshots only.
- Required capabilities are itemized in `INTEGRATION-BOUNDARIES.md`; every item is unverified pending API owner confirmation.
- Use bounded timeouts; retry only safe/idempotent operations; use idempotency keys for writes; unknown outcome goes to reconciliation, not blind retry.
- Persist local intent, call remote API outside local DB transaction, then persist outcome and audit correlation.
- Store UTC timestamps, explicit ISO currency, decimal amounts. Launch currency GHS; NGN/USD expansion requires market-specific pricing/payout/legal decisions.

## Environments and operational gates

Local, CI, staging and production use isolated databases, credentials, keys, object storage and provider accounts. Production configuration must reject placeholders, use least-privileged service identities, verified TLS, secret-store values, encrypted backups and reviewed migrations. Define restore objectives, incident contacts, retention and monitoring before production. No production readiness is established by these documents.

## Approval gate

Business/product, partner operations, finance, security/privacy/legal and UNICOMMERCE API owners must review `OPEN-DECISIONS.md`. Only after approval should the team scaffold foundation and CI; no database/business modules are authorized by this Phase 1B review.
