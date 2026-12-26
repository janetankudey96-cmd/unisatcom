# UNISATCOM — Retailer & Mobile Repair Partner Network

UNISATCOM is a separate retailer and mobile-repair partner system from UNICOMMERCE. The current repository is only a local/test technical foundation, not an operational retailer or repair portal. It contains a React portal shell, a small ASP.NET Core API providing health and system-status endpoints, and an optional local/test PostgreSQL readiness check. Operational business workflows and UNICOMMERCE integration remain unimplemented and unauthorized.

> **Project status: Phase 2 foundation closed with conditions. Phase 3 is not authorized.**
>
> This repository supports only the reversible Phase 2 technical foundation and this documentation reconciliation. A roadmap entry or architecture recommendation is not implementation authorization.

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

Current authorization covers only the reversible Phase 2 technical foundation and this documentation reconciliation. The following remain unauthorized: live authentication/authorization; real customer or retailer data; operational retailer registration; repair submissions and job management; technician assignment workflows; commission calculations and financial ledgers; payouts, payments, and refunds; external APIs and UNICOMMERCE integration; production database migrations; production deployment; and production credentials or external service connections.

| Phase | Intended direction | Status |
|---|---|---|
| Phase 1 | Architecture and security planning | Completed |
| Phase 2 | Reversible technical foundation | Closed with conditions |
| Phase 3 | Partner and retailer management | Not Authorized |
| Phase 4 | Repair workflow and technician management | Not Authorized |
| Phase 5 | Commission and financial reporting | Not Authorized |
| Phase 6 | Approved UNICOMMERCE API integration | Not Authorized |
| Phase 7 | Production readiness and deployment | Not Authorized |

A roadmap entry, recommendation, or proposal is not implementation authorization. Review `docs/architecture/OPEN-DECISIONS.md` and the other architecture records; do not infer approval from recommendations. D-01 through D-20 remain Open. Preserve the existing threat model, integration boundaries, security decisions, and Phase 2 conditions. No Phase 3 work may begin without separate explicit authorization.

## Security and contribution boundaries

- Never commit secrets, credentials, private keys, or real customer or retailer information.
- Do not connect development environments to production services.
- Do not use UNICOMMERCE credentials or endpoints from this repository.
- Keep the two systems' databases, authentication stores, and secrets separate.
- Do not treat architecture proposals as approved decisions or authorization.
