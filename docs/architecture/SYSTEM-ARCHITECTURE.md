# UNISATCOM Retailer & Mobile Repair Partner Network — System Architecture

**Current status:** Phase 2 foundation closed with conditions. D-01–D-20 have Business Owner/Product Owner approval, and the Business Owner confirms lawyer approval of the full decision package. Phase 3 architecture/readiness planning may proceed; operational implementation remains gated by independent Security, Finance/Accounting and Technical/Hosting reviews and separate phase authorization. The current repository remains a local/test foundation, not an operational retailer or repair portal. UNISATCOM is separate from UNICOMMERCE.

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

## 4. Planned future architecture — approved business direction, not deployed or implementation-authorized

The following preserves the approved business/architecture direction for future capabilities. It describes no current capability and grants no implementation authority. Independent specialist reviews, applicable operational/system-owner sign-offs, detailed design, and explicit phase-specific implementation authorization remain prerequisites.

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

The Phase 3 browser design selects one same-origin UNISATCOM origin. An ingress/reverse proxy routes browser requests to the portal and BFF/API; the BFF owns server-managed sessions and performs authoritative session, account, partner-membership and permission checks on every protected request. Cookies are Secure, HttpOnly and host-only, with SameSite=Strict as the default subject to documented compatibility review; state-changing requests require anti-forgery validation and Origin/Referer checks. No cross-origin browser bearer-token architecture or wildcard credentialed CORS is selected. The separately owned UNISATCOM PostgreSQL database remains isolated from UNICOMMERCE. Phase 3 evidence uses metadata and out-of-band verification reference IDs only; no object storage, upload/download or scanning pipeline is included. `www.unicommerce.shop` remains UNICOMMERCE's separate storefront. None of this future architecture is deployed or operationally authorized.

### Tenant, repair, and commission proposals

- The approved direction uses `Partner` as the business tenant and `PartnerMembership` to link users to one or more partners with scoped roles. The Phase 3 endpoint-to-role matrix is defined in `API-CONTRACTS.md`; the BFF validates authoritative session, membership and role state on every protected request, with no in-memory authorization cache. Independent Security review remains required.
- The approved D-06 boundary keeps the originating partner accountable for its repair customer relationship, with UNISATCOM using minimum necessary data. UNICOMMERCE remains independently authoritative for its own commerce customer/order flows; no automatic data sharing is allowed. Preserve legal approval evidence and complete operational privacy controls before live data.
- A proposed technician transfer requires an authorized dispatcher, reason, preserved assignment history, and appropriately scoped access for current/prior assignees.
- D-07 approves the responsibility split: the responsible repair provider owns workmanship warranty; UNISATCOM coordinates platform/partner disputes; UNICOMMERCE owns its own parts/order/payment remedies. No warranty promise becomes effective until applicable terms are documented and approved.
- D-09 approves optional guest tracking only with an opaque, high-entropy, hashed, expiring/revocable token, rate limits and status-only disclosure. Security and privacy review and separate feature authorization are required before implementation.
- A proposed commission basis uses an eligible accepted repair quote labour/service subtotal, excluding parts, tax, discounts, and later refunded/credited amounts; applies an effective-dated rule; and snapshots calculation inputs. Formula, rounding, triggers, tax, currency, payout, and dispute rules remain open.
- A proposed lifecycle has pending, approved, paid-after-reconciliation, and reversal-by-linked-immutable-entry states. No such ledger or financial workflow exists in the current repository.

D-01 through D-20 are approved at Business Owner/Product Owner level as recorded in `OPEN-DECISIONS.md` and `PHASE-3B-DECISION-AND-APPROVAL-REGISTER.md`. The approvals establish business direction only; they do not create current capabilities or authorize implementation.

The approved directions include per-operation authorization against explicit PartnerMembership; originating-partner accountability and minimum-data handling; dispatcher-authorized technician transfer with reason/history; the approved warranty/dispute responsibility split; optional restricted guest tracking; and the approved commission basis/lifecycle and immutable adjustment approach. Exact rates, triggers, rounding, tax, payout cadence, dispute windows and thresholds still require Finance/Accounting and relevant operational approvals before financial implementation.

The approved integration principles preserve UNICOMMERCE authority over its commerce data and require a separately authorized, narrowly scoped API, idempotent writes, safe retries and reconciliation of unknown outcomes. No UNICOMMERCE owner/API authorization or integration capability is currently established. GHS is the approved initial operating-currency direction; provider selection and operational payout rules remain subject to Finance/Legal due diligence. Production infrastructure, hosting, residency, TLS, secrets, backups, recovery objectives, incident contacts, retention and monitoring remain subject to independent review and approval.

## 5. UNISATCOM / UNICOMMERCE separation and integration boundary

UNISATCOM is intended, subject to future approval, to own retailer/partner relationships, partner staff and technician management, repair submissions and job tracking, repair pricing and operational reporting, and partner-facing commission records. These are not current features.

UNICOMMERCE independently owns its product catalogue and pricing, inventory and suppliers, orders and payments, refunds, and fulfilment. The systems must not share databases, authentication stores, or secrets. UNISATCOM must not write UNICOMMERCE data directly, share tables, duplicate inventory/order ledgers, or treat a Partner ID as authentication.

Any future cross-system interaction requires separate authorization, a reviewed/versioned API contract, an approved security model, and confirmation by the UNICOMMERCE API owner that the relevant endpoint exists. Proposed safeguards include bounded timeouts, retries only for safe/idempotent operations, idempotency keys for writes, and reconciliation for unknown outcomes rather than blind retry. Required capabilities remain unverified; see `INTEGRATION-BOUNDARIES.md` and D-15/D-16. Do not modify the UNICOMMERCE repository.

## 6. Environment and operational gates

The current foundation is local/test only. Production configuration, deployment, credentials, migrations, external provider connections, and live data are not authorized. Any future environment proposal calls for isolated databases, credentials, keys, object storage, and provider accounts; least-privileged identities; verified TLS; secret-store configuration; encrypted backups; reviewed migrations; and defined recovery, retention, monitoring, and incident procedures before any production-readiness claim.

## 7. Unresolved decisions and approvals

D-01 through D-20 in `OPEN-DECISIONS.md` are approved at Business Owner/Product Owner level; the Business Owner confirms lawyer approval of the complete package. Independent Security, Finance/Accounting and Technical/Hosting reviews remain outstanding. The threat model, integration boundaries and Phase 2 conditions remain in force. This readiness review does not authorize operational Phase 3 implementation, live authentication/data, financial operations, UNICOMMERCE integration or production deployment. Those require completion of applicable reviews and separate explicit phase authorization.


## Phase 3.1 architecture decision addendum — 26 December 2026

The Business Owner selected a same-origin BFF topology for the Phase 3 browser portal. Browser requests use one UNISATCOM origin; the ingress/reverse proxy routes to the portal and BFF/API. The BFF owns server-managed sessions and enforces server-side session, membership and role checks on every protected request. Browser sessions use Secure, HttpOnly, host-only cookies with SameSite=Strict as the default, subject to documented compatibility review, and anti-forgery protection for state-changing requests. No cross-origin browser bearer-token architecture is selected. UNICOMMERCE remains separate; no shared cookies, identity, sessions, databases or secrets.

Phase 3 binary evidence uploads are deferred. Evidence uses structured metadata and out-of-band verification reference IDs only; no private object storage, file upload/download or scanning workflow is in Phase 3. This addendum supersedes earlier text describing the same-origin/cross-origin topology and cookie/bearer choice as undecided. See `PHASE-3.1-DETAILED-DESIGN-BASELINE.md` for controls and open reviewer conditions. This is a design decision, not deployed architecture.


## Phase 3.1 runtime and authorization precision

The same-origin BFF is the sole browser-facing application boundary for Phase 3. The session cookie is opaque, Secure, HttpOnly and host-only; SameSite=Strict is the default pending documented compatibility review. CSRF token and Origin/Referer validation are required for state-changing requests. The BFF must not cache authorization or membership state in memory: every protected request reads current server-side session, account, partner, membership and permission state. The revocation SLA is zero seconds for subsequent requests after the revocation transaction commits; a request already past its authorization check may be in flight, but the next protected request must fail closed.

Phase 3 evidence is metadata-only with opaque out-of-band verification reference IDs. Binary uploads, downloads, previews, public/static evidence URLs, object keys, object storage and malware scanning are excluded. The Phase 3 partner state machine has no Closed state or command. These are design decisions only; no BFF, session, business schema or operational workflow is implemented by this document.
