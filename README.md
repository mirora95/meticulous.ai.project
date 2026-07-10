# Meticulous ERP Demo

A production-quality demo application for evaluating **[Meticulous AI](https://www.meticulous.ai/)** visual
regression testing with **.NET 10**, **ASP.NET Core Blazor** (Interactive Server), **MudBlazor**,
**Entity Framework Core**, and **SQLite**.

It is a small ERP-style app (Dashboard, Customers, Products, Orders) that demonstrates a complete
CI/CD workflow: local development → GitHub → automatic deploy to a test environment → per-PR preview
deployments → Meticulous AI visual regression tests on every pull request with pass/fail status checks.

---

## Features

- 🔐 **Authentication** – simple cookie-based demo login (`admin` / `admin123`)
- 📊 **Dashboard** – live counts, revenue, recent orders, orders-by-status
- 👥 **Customers**, 📦 **Products**, 🧾 **Orders** – full create / edit / delete
- 🔎 **Search**, 📄 **server-side pagination**, ✅ **validation**, 💬 **dialogs**, 🔔 **snackbars**
- 📱 **Responsive, modern UI** with light/dark theme
- 🧪 **Stable `data-testid` attributes** on every important element (for Meticulous & Playwright)
- 🗄️ **SQLite** database created and **seeded automatically** (20 customers, 30 products, 15 orders)
- ❤️ **Health endpoint** at `/health` (includes a database probe)
- 🧯 **Global exception handling** and structured logging
- 🎥 **Meticulous recorder** injected only when enabled (Testing), disabled in Production

## Tech stack

| Area | Choice |
|------|--------|
| Framework | .NET 10 / ASP.NET Core Blazor Web App |
| Render mode | Interactive Server |
| UI | MudBlazor + Blazicons (Material icons) |
| Data | Entity Framework Core 10 + SQLite |
| Architecture | Clean Architecture, Repository pattern, Dependency Injection |
| Tests | xUnit (SQLite in-memory) |
| Container | Docker + docker-compose |
| CI/CD | GitHub Actions |
| Visual regression | Meticulous AI |

## Solution structure

```
MeticulousErp.slnx
├── src/
│   ├── MeticulousErp.Domain          # Entities, enums, base types (no dependencies)
│   ├── MeticulousErp.Application      # Interfaces, services, DTOs, paging (depends on Domain)
│   ├── MeticulousErp.Infrastructure   # EF Core DbContext, repositories, seeding
│   └── MeticulousErp.Web              # Blazor Web App, MudBlazor UI, auth, Meticulous, health
├── tests/
│   └── MeticulousErp.Tests            # xUnit unit tests
├── .github/workflows/                 # ci.yml, deploy-test.yml, pr-preview.yml
├── Dockerfile
├── docker-compose.yml
└── README.md
```

The dependency direction is strictly inward: `Web → Infrastructure → Application → Domain`.

---

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- (Optional) [Docker](https://www.docker.com/) for containerised runs
- (Optional) An [Azure](https://portal.azure.com/) account and a [Meticulous](https://app.meticulous.ai/) account for the full CI/CD flow

Works on **Windows, macOS and Linux**.

## Run locally

```bash
# 1. Clone
git clone https://github.com/<your-org>/meticulous-erp-demo.git
cd meticulous-erp-demo

# 2. Restore, build and test
dotnet restore MeticulousErp.slnx
dotnet build MeticulousErp.slnx -c Release /p:TreatWarningsAsErrors=true
dotnet test MeticulousErp.slnx -c Release

# 3. Run the web app
dotnet run --project src/MeticulousErp.Web
```

Then open the printed URL (e.g. `https://localhost:7241` or `http://localhost:5216`) and sign in with:

| Username | Password |
|----------|----------|
| `admin`  | `admin123` |

The SQLite database (`erp-demo.db`) is created and seeded automatically on first run.

### Run with the Meticulous recorder enabled (Testing environment)

```bash
dotnet run --project src/MeticulousErp.Web --launch-profile Testing
# or
ASPNETCORE_ENVIRONMENT=Testing dotnet run --project src/MeticulousErp.Web
```

## Run with Docker

```bash
# Provide your Meticulous project id so the recorder activates (optional).
export METICULOUS_PROJECT_ID="your-project-id"

docker compose up --build
```

The app is exposed on <http://localhost:8080>. The container runs in the **Testing** environment, so the
Meticulous recorder is enabled. A named volume (`erp-data`) persists the SQLite database, and a container
health check probes `/health`.

---

## Configuration

Settings are layered per environment via `appsettings.json` + `appsettings.{Environment}.json` and can be
overridden with environment variables (double-underscore syntax, e.g. `Meticulous__Enabled=true`).

| Setting | Purpose |
|---------|---------|
| `ConnectionStrings:DefaultConnection` | SQLite connection string |
| `DemoAuth:Username` / `DemoAuth:Password` | Demo login credentials |
| `Meticulous:Enabled` | Whether to inject the recorder snippet |
| `Meticulous:ProjectId` | Meticulous project id (recording token) |
| `Meticulous:ScriptUrl` | Recorder script URL (configurable) |

### Meticulous per environment

| Environment | `Meticulous:Enabled` | Recorder loaded? |
|-------------|----------------------|------------------|
| Development | `false` | No |
| **Testing** | `true` | **Yes** (records real user sessions) |
| Production  | `false` | No |

The recorder is injected by the `MeticulousRecorder` component (in `App.razor`'s `<head>`) **only when**
`Meticulous:Enabled` is `true` **and** a `ProjectId` is configured. In Production the recorder is always off
and the snippet's `data-is-production-environment` flag is set accordingly.

> Set your real project id in `appsettings.Testing.json` (replace `REPLACE_WITH_YOUR_METICULOUS_PROJECT_ID`)
> or supply it via the `Meticulous__ProjectId` environment variable / GitHub secret.

---

## Health endpoint

`GET /health` returns `200 Healthy` when the app and its database are reachable. It is used by the Docker
health check and by the PR preview workflow before Meticulous runs.

## Testing

```bash
dotnet test MeticulousErp.slnx -c Release
```

Unit tests cover the service layer, repositories, the data seeder and paging guard rails against an
in-memory SQLite database.

---

## End-to-end CI/CD + Meticulous workflow

This is the full flow the repository demonstrates. Steps 4–8 are one-time setup; steps 9–13 happen
automatically on every pull request.

### 1. Clone

```bash
git clone https://github.com/<your-org>/meticulous-erp-demo.git
cd meticulous-erp-demo
```

### 2. Run locally

```bash
dotnet run --project src/MeticulousErp.Web
```

Sign in with `admin` / `admin123` and click through Customers, Products and Orders.

### 3. Push to GitHub

```bash
git remote add origin https://github.com/<your-org>/meticulous-erp-demo.git
git push -u origin main
```

The **CI** workflow (`.github/workflows/ci.yml`) runs immediately: restore → build (warnings as errors)
→ test → publish artifact.

### 4. Create an Azure App Service

Create a Linux App Service (Standard **S1** tier or higher — deployment slots are required for PR
previews) running the **.NET 10** stack:

```bash
az group create --name meticulous-erp-rg --location westeurope
az appservice plan create --name meticulous-erp-plan --resource-group meticulous-erp-rg --sku S1 --is-linux
az webapp create --name meticulous-erp-demo --resource-group meticulous-erp-rg \
  --plan meticulous-erp-plan --runtime "DOTNETCORE:10.0"

# Run the test environment as "Testing" so the Meticulous recorder is enabled there.
az webapp config appsettings set --name meticulous-erp-demo --resource-group meticulous-erp-rg \
  --settings ASPNETCORE_ENVIRONMENT=Testing
```

> Update `AZURE_WEBAPP_NAME` in `deploy-test.yml` and `pr-preview.yml` to match your app name.

### 5. Configure GitHub secrets

In **Settings → Secrets and variables → Actions**, add:

| Secret | Used by | How to get it |
|--------|---------|---------------|
| `AZURE_WEBAPP_PUBLISH_PROFILE` | Deploy Test | Azure Portal → App Service → *Get publish profile* |
| `AZURE_CREDENTIALS` | PR Preview | `az ad sp create-for-rbac --sdk-auth --role contributor --scopes /subscriptions/<sub>/resourceGroups/meticulous-erp-rg` |
| `AZURE_RESOURCE_GROUP` | PR Preview | e.g. `meticulous-erp-rg` |
| `METICULOUS_API_TOKEN` | PR Preview (Meticulous step) | Meticulous → Settings → API tokens |
| `METICULOUS_PROJECT_ID` | PR Preview (recorder) | Meticulous project settings |

### 6. Deploy automatically

Every push to `main` triggers **Deploy Test** (`.github/workflows/deploy-test.yml`), which builds, tests
and deploys to your Azure App Service test environment.

### 7. Create a Meticulous project

Sign in at <https://app.meticulous.ai/>, create a project, and copy its **Project ID** and an **API token**.
Put the project id in `appsettings.Testing.json` (or the `METICULOUS_PROJECT_ID` secret) and the token in
the `METICULOUS_API_TOKEN` secret.

### 8. Add the recorder

Already done — the `MeticulousRecorder` component injects the snippet when `Meticulous:Enabled` is `true`.
Deploy the **Testing** environment (the Azure test app and every PR preview run as `Testing`) so the
recorder is live.

### 9. Record first user sessions

Browse the deployed **Testing** environment (sign in, create/edit customers, products and orders). The
recorder captures these sessions. Meticulous uses them as the baseline for future visual comparisons.

### 10. Create a pull request

```bash
git checkout -b my-change
# make a change
git commit -am "My change"
git push -u origin my-change
# open a PR against main on GitHub
```

### 11. GitHub automatically deploys a preview

The **PR Preview** workflow (`.github/workflows/pr-preview.yml`) builds the branch, creates an isolated
Azure deployment slot `pr-<number>`, deploys to it, and comments the **preview URL** on the PR.

### 12. Meticulous automatically runs visual regression tests

Once the preview is healthy, the workflow runs
[`alwaysmeticulous/report-diffs-action`](https://github.com/alwaysmeticulous/report-diffs-action) against
the preview URL. Meticulous replays the recorded sessions and compares screenshots to the baseline.

### 13. The PR receives a pass/fail status

Meticulous posts a **status check** on the pull request: ✅ pass when there are no visual regressions,
❌ fail (with a link to the visual diffs) when it detects changes to review. When the PR is closed, the
preview slot is torn down automatically.

---

## GitHub Actions workflows

| Workflow | Trigger | What it does |
|----------|---------|--------------|
| `ci.yml` | push / PR to `main` | Restore, build (warnings as errors), test, publish artifact |
| `deploy-test.yml` | push to `main` | Build, test, deploy to Azure App Service (test) |
| `pr-preview.yml` | pull request | Build, deploy preview slot, output preview URL, run Meticulous, tear down on close |

## Notes & disclaimers

- **Demo authentication only.** Credentials come from configuration and the login/logout endpoints skip
  antiforgery for simplicity. Replace with ASP.NET Core Identity (or an external IdP) for real use.
- **SQLite** is used for zero-configuration demoing. The schema is created via
  `EnsureCreated()`; there are no EF migrations.
- Seed data is **deterministic** so that Meticulous visual snapshots stay reproducible across runs.
- No secrets are stored in source — runtime credentials come from configuration/environment variables.

## License

Provided as-is for demonstration and evaluation purposes.
