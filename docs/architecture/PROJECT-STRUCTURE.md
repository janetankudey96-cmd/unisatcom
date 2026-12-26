# Project Structure

**Status:** Phase 2 foundation. Business modules are placeholders and inactive.

```text
UNISATCOM-Retailer-Network/
├── .github/workflows/              # Backend/frontend CI
├── backend/
│   ├── UniSatCom.Retailer.sln      # Supported .NET solution
│   ├── src/
│   │   ├── UniSatCom.Retailer.Api/            # Diagnostics, status, configuration validation
│   │   ├── UniSatCom.Retailer.Domain/         # Empty domain boundary; no business entities
│   │   ├── UniSatCom.Retailer.Application/   # Empty application boundary
│   │   └── UniSatCom.Retailer.Infrastructure/# Empty EF context, PostgreSQL options/readiness
│   └── tests/
│       ├── UniSatCom.Retailer.UnitTests/       # Configuration validation
│       └── UniSatCom.Retailer.IntegrationTests/ # API diagnostics + opt-in DB readiness
├── frontend/
│   ├── package.json, package-lock.json, tsconfig*.json
│   ├── Dockerfile                  # Static portal recipe; not deployed
│   ├── src/app/                    # Inactive navigation/status shell
│   ├── src/components/             # Reserved component boundary
│   ├── src/features/               # Inactive partner/repair/reports/account placeholders
│   ├── src/services/               # Reserved API adapter boundary; no API calls
│   ├── src/hooks/, src/styles/
│   └── tests/                      # Placeholder Playwright checks
├── deploy/docker/                  # Optional dev/test-only DB examples
├── deploy/nginx.conf               # Static frontend container server config
├── backend/Dockerfile              # Backend build/runtime recipe; not deployed
├── frontend/Dockerfile             # Static portal build recipe; not deployed
├── docs/architecture/              # Proposals, decisions and status reports
├── scripts/                        # Start-Local.ps1; explicit opt-in DB/API helper
├── .env.example                    # Synthetic development/test connection examples only
├── .gitignore
├── global.json                     # Pins .NET SDK 10.0.405 with patch roll-forward
├── Directory.Build.props
├── UniSatCom.Retailer.sln           # Extra empty root solution retained from initial template pass
└── (use backend/UniSatCom.Retailer.sln for builds)
```

The supported solution is `backend/UniSatCom.Retailer.sln`. The root `UniSatCom.Retailer.sln` is an extra empty artifact from the first scaffold attempt and is intentionally retained; it is not used by CI or commands. No DbSets, business entities or migrations are created.
