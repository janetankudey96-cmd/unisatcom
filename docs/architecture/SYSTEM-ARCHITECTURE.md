# UNISATCOM Retailer & Mobile Repair Partner Network — System Architecture

**Current status:** Phase 2 foundation closed with conditions. Phase 3 is not authorized. This document distinguishes the implemented local/test foundation from unapproved future proposals. UNISATCOM is separate from UNICOMMERCE; the current repository is not an operational retailer or repair portal.

## 1. Current implemented architecture

The current implementation consists only of a React portal shell, a small ASP.NET Core API, and optional local/test PostgreSQL readiness infrastructure. Operational business workflows and UNICOMMERCE integration are unimplemented and unauthorized.

- **Frontend:** TypeScript, React 19, and Vite. The portal is layout-only; navigation changes local UI state and business areas are inactive placeholders.
- **API:** C# and ASP.NET Core targeting .NET 10. It provides liveness, readiness, and system-status endpoints. OpenAPI is mapped only in Development.
- **Application and Domain:** project boundaries exist, but they do not currently implement retailer or repair business workflows.
- **Infrastructure:** Entity Framework Core/Npgsql configuration and an empty DbContext provide a database foundation, not an installed business schema.
- **Tests:** repository includes xUnit backend tests, Vitest frontend tests, and Playwright browser tests. See the Phase 2 closure report for the verification results recorded at closure.

The API accepts Development and Testing environments only. Production startup is rejected by the current foundation. No authentication, registration, authorization, or business mutation endpoints are exposed.

## 2. Current local/test execution flow

1. Vite serves the React portal shell. The optional `/api` proxy is used only when `UNISATCOM_API_PROXY_TARGET` is deliberately configured to the local UNISATCOM API.
2. ASP.NET Core starts with Development or Testing configuration and exposes `GET /health/live` and `GET /api/v1/system/status` for process/system status.
3. `GET /health/ready` evaluates readiness checks. When the isolated local/test PostgreSQL connection is configured, the readiness check connects and runs `SELECT 1`.
4. PostgreSQL is opt-in; Compose examples do not start automatically. The test database uses a separate loopback port and ephemeral data storage. No production database is configured.

The readiness check is a connectivity probe only; it does not create or verify business tables. Placeholder configuration is not a credential. Do not use production credentials, real customer data, or UNICOMMERCE endpoints.

## 3. Current project boundaries

The solution separates API, Application, Domain, and Infrastructure projects. The API references Application and Infrastructure; Application references Domain; Infrastructure references Application and Domain. This is a technical project structure only, not evidence that the future modules below exist.

Current API capabilities are limited to:

| Endpoint | Implemented behavior |
|---|---|
| `GET /health/live` | Reports that the API process is live. |
| `GET /health/ready` | Reports readiness, including configured local/test database connectivity. |
| `GET /api/v1/system/status` | Reports application/environment and disabled business-feature status. |

## 4. Planned future architecture — proposal only, not deployed or approved

The following preserves previously documented architectural proposals. It describes no current capability and grants no implementation authority. Business/product, partner operations, finance, security/privacy/legal, and relevant system owners must resolve applicable decisions before future implementation.

### Candidate modules and ownership

- Identity/access: users, sessions, roles, permissions, partner memberships, and technician scope.
- Partner management: applications, evidence review, approvals, business profiles, status, and membership history.
- Repair management: intake, authorized customer-reference/contact data, assignments/transfers, transitions, diagnosis, notes, attachments, quotes, and outcomes.
- Pricing: effective-dated service/labour rules, partner overrides, and accepted quote snapshots; not UNICOMMERCE product sell prices.
- Commission/finance: immutable earned/pending/approved/paid/reversed entries, adjustments, payouts, disputes, and reconciliation; balances would be server-derived.
- UNICOMMERCE adapter: only separately approved remote capabilities, with retries/idempotency, correlation, and integration audit.
- Reporting/operations: scope-checked reports, notifications/outbox, audit, and observability.

A proposed layered design keeps business rules/use cases in Domain and Application, thin API routes mapping DTOs, and persistence/identity/storage/notifications/remote adapters in Infrastructure. Modules should not query another module's EF entities directly. This is a proposal, not an implemented design decision.

### Candidate runtime topology

A proposed topology has retailer/technician/staff browsers connecting over HTTPS to a separately hosted portal and independently hosted UNISATCOM API, either cross-origin with an exact policy or through a same-origin reverse proxy; that choice remains undecided. The API could use a separate UNISATCOM PostgreSQL database and private object storage, with outbound notification and UNICOMMERCE API access only through separately approved service credentials. `www.unicommerce.shop` remains UNICOMMERCE's separate storefront. Shared domains would not imply shared deployment, cookies, identity, or data. None of this production topology is implemented or authorized.

### Tenant, repair, and commission proposals

- A proposed tenant model uses `Partner` as the business tenant and `PartnerMembership` to link users to one or more partners with scoped roles. Membership and active-context authorization remain unresolved.
- A proposed customer boundary keeps the originating partner accountable for its customer relationship, with UNISATCOM coordinating workflows and holding only minimum necessary data. UNICOMMERCE remains authoritative for its own commerce customer/order flows. Business/privacy owners must decide this; see D-06.
- A proposed technician transfer requires an authorized dispatcher, reason, preserved assignment history, and appropriately scoped access for current/prior assignees.
- Warranty and dispute responsibilities are unresolved. Prior proposal: partner handles customer-facing repair warranty; UNISATCOM records/routes platform and partner-process disputes; UNICOMMERCE handles product/parts/order/payment matters under its own terms. Business/legal approval is required.
- Optional guest repair tracking was proposed using an opaque, high-entropy, hashed, expiring/revocable token, rate limits, and minimal status-only disclosure. Approval is required.
- A proposed commission basis uses an eligible accepted repair quote labour/service subtotal, excluding parts, tax, discounts, and later refunded/credited amounts; applies an effective-dated rule; and snapshots calculation inputs. Formula, rounding, triggers, tax, currency, payout, and dispute rules remain open.
- A proposed lifecycle has pending, approved, paid-after-reconciliation, and reversal-by-linked-immutable-entry states. No such ledger or financial workflow exists in the current repository.

These proposals are not approvals. D-01 through D-20 remain Open in `OPEN-DECISIONS.md`; recommendations there must not be silently approved or implemented.

The prior detailed proposals are retained as unresolved: per-operation authorization against an explicitly selected PartnerMembership; originating-partner accountability for customer relationships and minimum-data coordination by UNISATCOM; dispatcher-authorized technician transfer with reason/history and limited access; proposed repair warranty/dispute split subject to business/legal approval; optional opaque, high-entropy, hashed, expiring/revocable guest tracking with minimal status disclosure and rate limiting; and a proposed commission basis using eligible accepted repair labour/service subtotal, excluding parts, tax, discounts, and refunded/credited amounts, with an effective-dated rule and input snapshot. The earlier commission lifecycle proposal was Pending on eligible completion/QA, Approved after review, Paid only after reconciliation, and Reversed via linked immutable entry; adjustments would be separately approved and traceable. Formula, triggers, rounding, tax, currency, payout, and dispute rules remain open.

The prior integration/operations proposal is also retained as unresolved: UNICOMMERCE remains authoritative for its commerce data, and future integration would use minimal external IDs/read snapshots, bounded timeouts, safe retries, write idempotency, and reconciliation for unknown outcomes. The proposed data conventions were UTC timestamps, ISO currency, and decimal amounts; GHS was only a proposal, and any NGN/USD expansion would require market-specific decisions. Any future production proposal would require isolated environment resources, least-privileged identities, verified TLS, secret-store configuration, encrypted backups, reviewed migrations, defined recovery objectives, incident contacts, retention, and monitoring. These are not current capabilities, approvals, or authorization.

## 5. UNISATCOM / UNICOMMERCE separation and integration boundary

UNISATCOM is intended, subject to future approval, to own retailer/partner relationships, partner staff and technician management, repair submissions and job tracking, repair pricing and operational reporting, and partner-facing commission records. These are not current features.

UNICOMMERCE independently owns its product catalogue and pricing, inventory and suppliers, orders and payments, refunds, and fulfilment. The systems must not share databases, authentication stores, or secrets. UNISATCOM must not write UNICOMMERCE data directly, share tables, duplicate inventory/order ledgers, or treat a Partner ID as authentication.

Any future cross-system interaction requires separate authorization, a reviewed/versioned API contract, an approved security model, and confirmation by the UNICOMMERCE API owner that the relevant endpoint exists. Proposed safeguards include bounded timeouts, retries only for safe/idempotent operations, idempotency keys for writes, and reconciliation for unknown outcomes rather than blind retry. Required capabilities remain unverified; see `INTEGRATION-BOUNDARIES.md` and D-15/D-16. Do not modify the UNICOMMERCE repository.

## 6. Environment and operational gates

The current foundation is local/test only. Production configuration, deployment, credentials, migrations, external provider connections, and live data are not authorized. Any future environment proposal calls for isolated databases, credentials, keys, object storage, and provider accounts; least-privileged identities; verified TLS; secret-store configuration; encrypted backups; reviewed migrations; and defined recovery, retention, monitoring, and incident procedures before any production-readiness claim.

## 7. Unresolved decisions and approvals

D-01 through D-20 in `OPEN-DECISIONS.md` remain Open. Recommendations are not approvals. Preserve the existing threat model, integration boundaries, security decisions, and recorded Phase 2 conditions. No architecture proposal or roadmap entry authorizes Phase 3. Phase 3 and all listed business capabilities remain unauthorized pending separate explicit approval and required decision records.
