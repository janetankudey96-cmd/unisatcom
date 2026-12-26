# UNISATCOM Retailer Partner Network

Independent foundation for the retailer and mobile-phone repair partner portal. This repository is separate from UNICOMMERCE. It does not share its database, authentication, secrets, deployment, catalog authority, order authority, inventory, payments, or refunds.

## Current foundation status

- Backend target: ASP.NET Core on .NET 10, modular solution under `backend/`.
- Frontend target: React 19 and Vite under `frontend/`.
- PostgreSQL: configuration and isolated local/test topology are being prepared; no database is automatically started and no business schema is installed.
- Business features (registration, partner records, repairs, authentication, commissions, payouts, customer records and UNICOMMERCE integration) are intentionally disabled/not implemented.
- Architecture decisions remain open. See `docs/architecture/OPEN-DECISIONS.md` before expanding scope.

## Local prerequisites

Use the pinned .NET 10 SDK in `global.json` and Node.js compatible with the pinned Vite/toolchain. Tool/package versions are recorded in `backend/**/*.csproj` and `frontend/package.json`; the frontend lockfile is authoritative for `npm ci`.

## Backend

From the repository root:

```powershell
dotnet restore backend/UniSatCom.Retailer.sln
dotnet build backend/UniSatCom.Retailer.sln
dotnet test backend/UniSatCom.Retailer.sln
```

The API only supports Development and Testing environments. Readiness may contact the configured dedicated loopback database. Do not set production or UNICOMMERCE credentials. Run the API without a database only for liveness/status, after supplying valid safe development configuration. No live authentication or business endpoints are exposed.

## Frontend

```powershell
cd frontend
npm ci
npm test
npm run build
npm run dev
```

The portal is layout-only and labels business areas inactive. On Windows the Playwright project uses installed Microsoft Edge; CI installs Chromium. The optional API proxy is off unless `UNISATCOM_API_PROXY_TARGET` is set deliberately to the local UNISATCOM API. Never point it at UNICOMMERCE.

## Local PostgreSQL (optional; not auto-started)

The Compose example in `deploy/docker/compose.dev.yml` contains isolated loopback-only development and disposable-test services. No containers are started by this repository automatically. Before opting in, set a new local-only development password in the shell and start only the `database` profile. The test profile uses an ephemeral filesystem and a separate port/database. Never use real customer data or production/UNICOMMERCE credentials. Check current containers and ports before starting services.

Example commands are intentionally omitted until the local database lifecycle/password method has been reviewed. Environment placeholders in `.env.example` are not usable credentials.

## Decisions and safety

- Git is initialized locally on `main`; no commit or remote is configured.
- No application data, migrations, live identity, payments, external orders, or deployments are authorized by this foundation.
- Review architecture documents and approvals in `docs/architecture/`.
- Never add real credentials, customer data, retailer information or payment details to source control or tests.
