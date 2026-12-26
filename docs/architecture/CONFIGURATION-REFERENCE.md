# Configuration Reference

**Status:** Development/Testing foundation only. Production environment is intentionally unsupported.

## API

| Key | Use | Validation |
|---|---|---|
| `ASPNETCORE_ENVIRONMENT` | `Development` / `Testing` | Any other environment, including Production, fails startup. |
| `ConnectionStrings__Development` | Optional dev PostgreSQL readiness/context | Loopback only; exact DB `unisatcom_dev`, port 55433, host/database/user/password required; known placeholders and synthetic example values rejected. |
| `ConnectionStrings__Testing` | Isolated PostgreSQL readiness test | Loopback only; exact DB `unisatcom_test`, port 55434, required credentials; known placeholders and synthetic example values rejected. |
| `Portal__AllowedOrigins__0` | Browser read-only status CORS | Exact HTTP(S) origin; HTTP only on loopback; no path/credentials/query/fragment or duplicates. |
| `Logging__LogLevel__Default` | Optional | Standard ASP.NET log level; structured JSON console provider. |

The launch profile contains a synthetic development password; `.env.example` contains placeholders. Known template markers are rejected by validation; arbitrary password strength/reuse cannot be inferred. Keep developer-selected values outside source control and replace the launch-profile sample locally before use. The API has no production connection string setting.

## Frontend

| Key | Use |
|---|---|
| `UNISATCOM_API_PROXY_TARGET` | Optional local proxy target for `/api`; unset by default and must point only to loopback UNISATCOM API if used. |

No secret-bearing frontend `VITE_` setting is defined. Do not add credentials to browser builds.

## Disabled configuration

No auth issuer, JWT signing key, cookie key ring, registration switch, partner/technician identity, customer profile, payout/MoMo/bank provider, payment API, UNICOMMERCE URL/token/webhook, production database or production host is configured. Do not invent or add these without later approved phase decisions.
