# Local Development Setup

Foundation-only setup. No PostgreSQL service is launched automatically. Do not use real customer, retailer, payout, production or UNICOMMERCE data/credentials.

## Prerequisites

- .NET SDK 10.0.405 selected by root `global.json`.
- Node.js compatible with the pinned toolchain; the observed local runtime is Node v26.13.1, npm 11.20.0.
- Docker Desktop only if explicitly opting into a local PostgreSQL service.

## Backend

From repo root:

```powershell
dotnet restore backend/UniSatCom.Retailer.sln
dotnet build backend/UniSatCom.Retailer.sln
dotnet test backend/tests/UniSatCom.Retailer.UnitTests/UniSatCom.Retailer.UnitTests.csproj
dotnet test backend/tests/UniSatCom.Retailer.IntegrationTests/UniSatCom.Retailer.IntegrationTests.csproj
```

The HTTP launch profile is Development-only, listens on loopback and includes a synthetic password placeholder rejected by connection validation. Replace it locally only; never commit a real credential. `/health/live` and `/api/v1/system/status` do not contact a database. `/health/ready` intentionally attempts to connect to the configured dedicated loopback development/test PostgreSQL. Do not call readiness until the optional local DB is running and config is valid.

## Frontend

```powershell
cd frontend
npm ci
npm test
npm run build
npm run dev
```

The portal is an inactive layout/status preview. It has no auth, real data, API calls, partner management, repair actions or financial functions. On Windows Playwright uses installed Microsoft Edge; CI installs Chromium. The API proxy is off unless the developer explicitly sets `UNISATCOM_API_PROXY_TARGET` to a local UNISATCOM API origin. Never set it to UNICOMMERCE.

## Optional local Development PostgreSQL

Before starting any container, inspect existing container names, networks, volumes and loopback ports 55433/55434. If occupied, stop and ask the operator; do not remove, rename or overwrite existing resources. `deploy/docker/compose.dev.yml` has an opt-in `database` profile with loopback-only port 55433 and a project-named volume. Choose a fresh private password using `UNISATCOM_DEV_DB_PASSWORD`; do not store it in tracked files. Compose does not initialize migrations or app data.

The separate `deploy/docker/compose.test.yml` uses loopback port 55434 and `tmpfs`; use only for a dedicated disposable test run. It does not mount Development data. Set `UNISATCOM_TEST_POSTGRES_CONNECTION` only for that ephemeral service; the readiness test validates loopback/database/port before opening a connection. Do not share the test service with other work.

No persistent local Development database was started and no migrations or seed data exist. A separately named ephemeral test PostgreSQL service was started and removed solely to verify readiness. The `scripts/Start-Local.ps1` helper requires an explicit `-StartDatabase` switch and private shell password, checks the project-named container/port, waits for readiness, and passes the connection only to the API process. It does not write credentials to a file and was not run.
