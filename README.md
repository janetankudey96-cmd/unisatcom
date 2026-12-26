# UNISATCOM — Retailer & Mobile Repair Partner Network

UNISATCOM is a separate retailer and mobile-repair partner system from UNICOMMERCE. The current repository is only a local/test technical foundation, not an operational retailer or repair portal. It contains a React portal shell, a small ASP.NET Core API providing health and system-status endpoints, and an optional local/test PostgreSQL readiness check. Operational business workflows and UNICOMMERCE integration remain unimplemented and unauthorized.

> **Project status: Phase 2 foundation closed with conditions. Phase 3 decision planning approved; operational implementation remains gated.**
>
> The Business Owner/Product Owner has approved D-01 through D-20, and the Business Owner confirms that the lawyer approved the full decision package, including USC-DPP-2026-001. These approvals authorize documentation reconciliation and continued gated planning; they do not authorize live workflows, financial operations, external integrations, or production deployment.

## Technology stack

| Area | Technology |
|---|---|
| Frontend | TypeScript, React 19, Vite |
| Backend | C#, ASP.NET Core, .NET 10 |
| Data access/provider | Entity Framework Core, Npgsql |
| Optional local/test database | PostgreSQL |
| Frontend tests | Vitest |
| Browser tests | Playwright |
| Backend tests | xUnit |
| API documentation | Development-only OpenAPI |

The repository pins its .NET SDK in `global.json`; frontend package versions are declared in `frontend/package.json` and locked by `frontend/package-lock.json`.

## Repository structure

```text
UNISATCOM
├── frontend/                     React and TypeScript portal shell
├── backend/
│   ├── src/
│   │   ├── UniSatCom.Retailer.Api/
│   │   ├── UniSatCom.Retailer.Application/
│   │   ├── UniSatCom.Retailer.Domain/
│   │   └── UniSatCom.Retailer.Infrastructure/
│   └── tests/
│       ├── UniSatCom.Retailer.UnitTests/
│       └── UniSatCom.Retailer.IntegrationTests/
├── deploy/docker/                Optional local/test PostgreSQL Compose files
├── docs/architecture/            Architecture, security, testing, and decision records
├── scripts/
└── .github/workflows/            Backend and frontend CI workflows
```

## Current architecture and implementation

The backend is split into API, Application, Domain, and Infrastructure projects. The API references Application and Infrastructure; Application references Domain; Infrastructure references Application and Domain. These are project boundaries and do not mean business modules or workflows are implemented.

The frontend is a layout-only React portal shell. Its navigation is local UI state and its business-area screens are inactive placeholders. The API exposes only foundation endpoints:

| Endpoint | Current purpose |
|---|---|
| `GET /health/live` | Reports API process liveness. |
| `GET /health/ready` | Reports readiness and checks configured local/test PostgreSQL connectivity. |
| `GET /api/v1/system/status` | Reports application environment and that business features are disabled. |

When a local/test PostgreSQL connection is configured, the readiness check opens that connection and runs `SELECT 1`. The database is opt-in and is not automatically started. OpenAPI is mapped only in Development. No business schema or production database is installed/configured by this foundation.

## Explicitly not implemented or authorized

| Capability | Status |
|---|---|
| Authentication and authorization | Not implemented |
| Retailer registration and management | Not implemented |
| Repair intake, job tracking, and management | Not implemented |
| Technician management and assignment | Not implemented |
| Commission calculations and financial ledgers | Not implemented |
| Payouts, payment processing, and refunds | Not implemented |
| UNICOMMERCE integration or external APIs | Not implemented |
| Production database migrations and deployment | Not authorized |

Real customer or retailer data, production credentials, and external service connections are outside the current authorization. Do not connect development environments to production services.

## UNISATCOM and UNICOMMERCE boundary

UNISATCOM is intended to own retailer and partner relationships, partner staff and technician management, repair submissions and job tracking, repair pricing and operational reporting, and partner-facing commission records. These are future responsibilities, not current capabilities.

UNICOMMERCE independently owns its product catalogue and pricing, inventory and suppliers, orders and payments, refunds, and fulfilment. The systems must not share databases, authentication stores, or secrets. Any future integration requires separate approval, an approved API contract, and an approved security model. Do not modify the UNICOMMERCE repository.

## Local development and testing overview

Prerequisites are the pinned .NET SDK, Node.js/npm compatible with the frontend toolchain, and Git. Docker Desktop is needed only when deliberately opting into the optional PostgreSQL test infrastructure. Example environment files contain placeholders, not usable credentials.

From the repository root, backend restore, build, and tests use:

```powershell
dotnet restore backend/UniSatCom.Retailer.sln
dotnet build backend/UniSatCom.Retailer.sln --configuration Release
dotnet test backend/UniSatCom.Retailer.sln --configuration Release
```

Frontend development and checks use:

```powershell
cd frontend
npm ci
npm test
npm run build
npm run dev
```

The API accepts Development and Testing environments only. Supply safe, local-only configuration; readiness contacts PostgreSQL when configured. Database-dependent integration tests require the isolated test database and its test connection configuration. The Compose examples do not start automatically; follow the reviewed local database procedure before opting in. Never use real customer data or production/UNICOMMERCE credentials. On Windows, Playwright uses installed Microsoft Edge; CI installs Chromium. The optional Vite API proxy is disabled unless `UNISATCOM_API_PROXY_TARGET` is deliberately set to the local UNISATCOM API.

## Authorization and roadmap

Current authorization covers the reversible Phase 2 technical foundation, approved Phase 3 decision planning, and this documentation reconciliation. D-01 through D-20 have Business Owner/Product Owner approval; the Business Owner confirms lawyer approval of the complete package. Independent security, finance/accounting, and technical/hosting reviews remain outstanding where applicable. The following remain unauthorized pending the applicable reviews and separate phase-specific authorization: live authentication/authorization; real customer or retailer data; operational retailer registration; repair submissions and job management; technician assignment workflows; commission calculations that create payment obligations and financial ledgers; payouts, payments, and refunds; external APIs and UNICOMMERCE integration; production database migrations; production deployment; and production credentials or external service connections.

| Phase | Intended direction | Status |
|---|---|---|
| Phase 1 | Architecture and security planning | Completed |
| Phase 2 | Reversible technical foundation | Closed with conditions |
| Phase 3 | Partner and retailer management | Phase 3C readiness review in progress; implementation gated |
| Phase 4 | Repair workflow and technician management | Not Authorized |
| Phase 5 | Commission and financial reporting | Not Authorized |
| Phase 6 | Approved UNICOMMERCE API integration | Not Authorized |
| Phase 7 | Production readiness and deployment | Not Authorized |

A roadmap entry, recommendation, or proposal is not implementation authorization. Review `docs/architecture/OPEN-DECISIONS.md` and `docs/architecture/PHASE-3B-DECISION-AND-APPROVAL-REGISTER.md`. D-01 through D-20 are approved at Business Owner/Product Owner level; the Business Owner confirms lawyer approval of the full package. Security, finance/accounting, and technical/hosting sign-offs remain outstanding. Preserve the existing threat model, integration boundaries, security decisions, and Phase 2 conditions. No gated operational Phase 3 work may begin without the applicable independent reviews and separate explicit phase authorization.

## Security and contribution boundaries

- Never commit secrets, credentials, private keys, or real customer or retailer information.
- Do not connect development environments to production services.
- Do not use UNICOMMERCE credentials or endpoints from this repository.
- Keep the two systems' databases, authentication stores, and secrets separate.
- Do not treat architecture proposals as approved decisions or authorization.


## Decision approvals and current gates

The Business Owner, acting as sole proprietor and Product Owner, approved D-01 through D-20. The Business Owner has also confirmed that their lawyer approved the full decision package, including the Data Protection & Customer Privacy Policy (USC-DPP-2026-001). The lawyer's written approval evidence must be retained in the project records; this repository update records the owner's confirmation and does not independently verify a lawyer's signature.

Independent security, finance/accounting, and technical/hosting reviews remain outstanding where applicable. Any UNICOMMERCE integration also requires separate authorization from the relevant UNICOMMERCE owner/API authority. Sole proprietorship does not remove these independent review requirements.

The approvals do not authorize live customer/device data, production authentication, operational repair or retailer workflows, financial transactions, payouts/refunds, external integrations, production migrations, or deployment. See the Phase 3B decision and approval register for the detailed approval matrix and boundaries.
