# UNISATCOM — Phase 2 Foundation Plan

**Status:** Proposed technical plan only. No projects, packages, migrations, containers, databases, or Git repository are created by this document. Architecture/business gate decisions remain Open; do not activate authentication, tenant, data collection or infrastructure behaviors until approvals are recorded.

## 1. Repository structure proposal

One independently deployable modular-monolith repository. Separate deployable frontend/API artifacts, with explicit shared contracts only where needed. No UNICOMMERCE project references or shared runtime libraries.

```text
UNISATCOM-Retailer-Network/
  UNISATCOM.sln
  Directory.Build.props
  global.json                         # SDK pin only after approved SDK/version selection
  src/
    UNISATCOM.Api/                    # ASP.NET Core composition root, HTTP DTOs/endpoints, OpenAPI
    UNISATCOM.Domain/                 # domain types/rules/events; no EF/HTTP dependencies
    UNISATCOM.Application/            # use cases, ports, validation, authorization contracts
    UNISATCOM.Infrastructure/         # EF Core/PostgreSQL, identity adapters, storage, integrations
  tests/
    UNISATCOM.Domain.Tests/           # xUnit business-rule tests
    UNISATCOM.Application.Tests/      # use-case, authorization and port-mock tests
    UNISATCOM.Infrastructure.Tests/   # persistence/config/integration adapter tests
    UNISATCOM.Api.IntegrationTests/   # isolated disposable PostgreSQL/API tests
  web/
    retailer-portal/                  # React 19/Vite app, API client, accessible UI
  docs/
    architecture/                     # reviewed architecture and decision records
  deploy/                             # environment-specific deployment templates only after selection
```

Naming remains a maintainer decision. Keep controllers/endpoints thin. Dependency direction: API → Application + Infrastructure composition; Application → Domain and ports; Infrastructure implements ports and depends on Application/Domain. Domain must not depend on EF Core, ASP.NET, or remote clients. Avoid separate microservices in initial release.

## 2. React 19 frontend structure proposal

```text
web/retailer-portal/src/
  app/             # router, providers, app shell
  api/             # typed HTTP client, DTOs, problem-details parsing
  auth/            # login/session UI only after D-17 approval
  components/      # accessible shared controls and layout
  features/
    partner/       # later Phase 3
    repairs/       # later Phase 4
    finance/       # later Phase 5
  hooks/
  styles/
  test/            # UI test helpers/mocks
```

Use API-driven state, safe text rendering, accessible forms/keyboard/focus behavior, server authorization as authoritative, responsive layouts and no financial balance calculations treated as authoritative in browser. Do not create fake business screens during this foundation stage unless explicitly required as a design prototype.

## 3. PostgreSQL and EF Core proposal

- One UNISATCOM-owned PostgreSQL database per environment; no shared UNICOMMERCE DB/schema. Avoid cross-database credentials.
- Separate local, CI disposable, staging and production instances/credentials. CI may use a disposable service container; local setup requires explicit operator approval before creating any database container.
- Use EF Core migrations owned by Infrastructure and reviewed in source control. No auto-migrate on production startup. Apply to disposable test DB in CI; staged/production migrations require backup/restore plan, compatibility/rollback strategy and explicit authorization.
- Use Npgsql provider version compatible with chosen .NET/EF Core target; verify and pin versions when implementation is authorized, do not assume versions here.
- Enforce constraints/indexes for unique IDs, partner membership, idempotency, money/currency, dates and concurrency. Use optimistic concurrency for mutable lifecycle state.
- Never run tests against a developer’s real or Development database; integration test fixture must require and validate a disposable endpoint/database and fail closed otherwise.

## 4. Environment and configuration

Environment classes: Development, Testing, Staging, Production. Each has separate DB, identity/session keys, object storage, notification settings, logging sinks and integration credentials. Use environment variables only for non-secret local convenience; production secrets from approved secret manager. Do not add secrets to appsettings, frontend `VITE_` variables, checked-in env files or logs.

Configuration categories to validate on startup (not secret values in reports):

- Environment and allowed hosts/origins; HTTPS requirements in staging/prod.
- Database connection exists, target is environment-appropriate, TLS verification policy, no placeholder values.
- Identity issuer/audience/session/cookie/key-ring configuration after D-17 selection.
- Object-storage private bucket/container and upload limits/scanning dependencies after provider selection.
- Notification provider endpoint/credential presence after provider selection.
- UNICOMMERCE integration configuration must be disabled/absent until D-15/D-16 approval; reject placeholder or unexpected destination configuration.
- Logging, health, data-protection keys, backup and telemetry configuration appropriate to each environment.

Local secrets should use a developer-private mechanism selected by maintainers. Do not copy production secrets to developers or CI.

## 5. Logging, audit and monitoring foundation

- Structured logs with UTC timestamp, trace ID, environment, service version, operation and sanitized outcome.
- Redact passwords, tokens, cookies, authorization headers, payment/payout credentials, reset links, customer content and raw integration payloads.
- Audit is a distinct append-only business/security record (actor, scope, action, target, reason, outcome, UTC time, correlation) and is not replaced by ordinary logs.
- Add liveness/readiness endpoints; readiness checks dependencies safely without disclosing credentials or schema details.
- Define metrics for HTTP errors/latency, auth throttles, DB pool/errors, upload scan failures, outbox backlog, integration outcomes and reconciliation variance.
- Provider, retention, alert delivery, SIEM and operational owner remain decisions; no telemetry vendor assumed.

## 6. Authentication foundation (blocked on D-17 approval)

Before coding auth, approve same-origin BFF/cookie versus bearer architecture, identity provider, account lifecycle, MFA, support access and portal/API topology. Proposed security baseline: framework-supported password hashing, verified account/recovery, rate limiting/lockout, revocable sessions, short-lived credentials, staff/finance MFA and secure secret/key management. Never share identity cookies, JWT signing keys or accounts with UNICOMMERCE. Implement auth integration tests before business modules. Do not scaffold a temporary insecure auth scheme as a placeholder.

## 7. Authorization foundation

Design authorization contracts after D-01/D-02 approval:

- Scope every partner resource to an active `PartnerMembership` from authenticated principal.
- Support multiple memberships with explicit selected context; server revalidates on each operation.
- Define permission policies independently from UI routes; endpoints/use cases perform object-level authorization.
- Technician access checks active job assignment and allowed action; partner owner cannot grant platform staff/finance roles.
- Separate partner approval, pricing changes, finance adjustments, payout creation/approval and technical administration.
- Audit privileged grants, membership changes, cross-scope denials on sensitive resources, approvals and financial operations.
- Add cross-tenant/role matrix tests in the foundation before partner workflows ship.

Role names and details in the security model remain proposals pending business/security approval.

## 8. Automated testing

- xUnit Domain/Application tests, deterministic clocks and decimal/currency boundary tests.
- Infrastructure tests for configuration validation, persistence mappings, migration model consistency and adapter retry/idempotency behavior.
- API integration tests run only with isolated disposable PostgreSQL; DB URL guard restricts host/database and prevents accidental production/local-data access.
- Playwright covers anonymous/login/session, partner isolation, responsive/accessibility smoke and later business workflows; mock external APIs in normal CI.
- Contract tests use confirmed schemas only. UNICOMMERCE sandbox tests are a later gated phase, never use production credentials.
- CI checks formatting, build, tests, dependency/secret scanning, migration checks and frontend bundle; fail closed on missing required tests/config.
- Do not report checks passed until run on the actual scaffold.

## 9. Local development setup proposal

Document prerequisites and safe commands only after scaffold/provider decisions. Use a developer-selected .NET SDK and supported Node LTS/compatible runtime after verifying official compatibility at implementation time; use pinned lockfiles and `npm ci` in CI. Use a disposable local DB only with explicit opt-in, unique container/volume names and safe teardown instructions; never remove unrelated containers/data. Provide sample configuration with unmistakable placeholders, `.gitignore`, HTTPS development configuration if cookie auth selected, and seeded synthetic data only. No production/customer data in local environments.

## 10. Git initialization

The current directory has no `.git` metadata. Do not initialize without explicit authorization. Once authorized, initialize only in `C:\Users\unisat\Documents\UNISATCOM-Retailer-Network`, select default branch/remote/ownership/license with maintainer input, verify root and ignore rules, and commit only after explicit approval. Do not add or alter the separate UNICOMMERCE repo or history.

## 11. Environment/tool compatibility observed (read-only)

At this plan's preparation, `dotnet` is available with SDKs `10.0.405` and `11.0.100`; active `dotnet --version` reported `11.0.100`. `node --version` reported `v26.13.1`; `npm --version` reported `11.20.0`; Docker client/server reported `29.10.2`. No `psql` or `postgres` executable was found in PATH. The UNISATCOM directory has no solution or package manifest, so no framework/package compatibility or build is confirmed. Before Phase 2, select/pin the approved .NET 10 SDK and verify Node version compatibility for React/Vite/Playwright and the supported local tooling. Do not install packages until authorized.

## 12. Foundation exit gate

Proceed only after the exact approvers record D-01/D-02, D-06 and D-17 outcomes (or explicitly approve reversible designs that disable affected functions), repository/Git initialization authorization, hosting/env/DB test-isolation constraints, and data/security ownership. Then implement scaffold/CI only. Do not implement partner/repair/commission/UNICOMMERCE modules until their phase-specific decisions are approved.
