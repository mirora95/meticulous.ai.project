# Meticulous ERP Demo

A production-quality demo application for evaluating **[Meticulous AI](https://www.meticulous.ai/)** visual
regression testing with **.NET 10**, **ASP.NET Core Blazor** (Interactive Server), **MudBlazor**,
**Entity Framework Core**, and **PostgreSQL**.

It is a small ERP-style app (Dashboard, Customers, Products, Orders) that demonstrates a complete
workflow: local development → GitHub → automatic deploy to [Render](https://render.com/) → Meticulous AI
visual regression tests recorded against the running app.

---

## Features

- 🔐 **Authentication** – simple cookie-based demo login (`admin` / `admin123`)
- 📊 **Dashboard** – live counts, revenue, recent orders, orders-by-status
- 👥 **Customers**, 📦 **Products**, 🧾 **Orders** – full create / edit / delete
- 🔎 **Search**, 📄 **server-side pagination**, ✅ **validation**, 💬 **dialogs**, 🔔 **snackbars**
- 📱 **Responsive, modern UI** with light/dark theme
- 🧪 **Stable `data-testid` attributes** on every important element (for Meticulous & Playwright)
- 🗄️ **PostgreSQL** database created and **seeded automatically** (20 customers, 30 products, 15 orders)
- ❤️ **Health endpoint** at `/health` (includes a database probe)
- 🧯 **Global exception handling** and structured logging
- 🎥 **Meticulous recorder** injected only when enabled (Testing), disabled in Production

## Tech stack

| Area | Choice |
|------|--------|
| Framework | .NET 10 / ASP.NET Core Blazor Web App |
| Render mode | Interactive Server |
| UI | MudBlazor + Blazicons (Material icons) |
| Data | Entity Framework Core 10 + PostgreSQL (Npgsql) |
| Architecture | Clean Architecture, Repository pattern, Dependency Injection |
| Tests | xUnit (SQLite in-memory, isolated from the runtime PostgreSQL provider) |
| Container | Docker + docker-compose |
| CI | GitHub Actions (build/test) |
| Hosting | [Render](https://render.com/) |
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
├── .github/workflows/                 # ci.yml (build, test)
├── Dockerfile
├── docker-compose.yml
├── render.yaml                        # Render Blueprint (web service definition)
└── README.md
```

The dependency direction is strictly inward: `Web → Infrastructure → Application → Domain`.

---

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- A local **PostgreSQL** instance (or run one via `docker compose up db`)
- (Optional) [Docker](https://www.docker.com/) for containerised runs
- (Optional) A [Render](https://render.com/) account and a [Meticulous](https://app.meticulous.ai/) account for the full deploy flow

Works on **Windows, macOS and Linux**.

## Run locally

```bash
# 1. Clone
git clone https://github.com/mirora95/meticulous.ai.project.git
cd meticulous.ai.project

# 2. Start a local PostgreSQL instance (skip if you already have one)
docker compose up -d db

# 3. Restore, build and test
dotnet restore MeticulousErp.slnx
dotnet build MeticulousErp.slnx -c Release /p:TreatWarningsAsErrors=true
dotnet test MeticulousErp.slnx -c Release

# 4. Run the web app
dotnet run --project src/MeticulousErp.Web
```

Then open the printed URL (e.g. `https://localhost:7241` or `http://localhost:5216`) and sign in with:

| Username | Password |
|----------|----------|
| `admin`  | `admin123` |

The PostgreSQL schema is created and seeded automatically on first run. The default local connection
string (`appsettings.json`) targets `Host=localhost;Port=5432;Database=meticulous_erp;Username=postgres;Password=postgres`
— override it via `ConnectionStrings__DefaultConnection` if your local database differs.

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
Meticulous recorder is enabled. `docker-compose.yml` also starts a PostgreSQL container (`db`) with a named
volume (`erp-db-data`) that persists the database, and a container health check probes `/health`.

---

## Configuration

Settings are layered per environment via `appsettings.json` + `appsettings.{Environment}.json` and can be
overridden with environment variables (double-underscore syntax, e.g. `Meticulous__Enabled=true`).

| Setting | Purpose |
|---------|---------|
| `ConnectionStrings:DefaultConnection` | PostgreSQL connection string |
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
health check and by the `track-staging-deployment.yml` workflow to confirm the Render staging service is
back up after a deploy.

## Testing

```bash
dotnet test MeticulousErp.slnx -c Release
```

Unit tests cover the service layer, repositories, the data seeder and paging guard rails against an
in-memory SQLite database.

---

## Deploying to Render

This is the full flow the repository is set up for. Steps 4–7 are one-time setup.

### 1. Clone

```bash
git clone https://github.com/mirora95/meticulous.ai.project.git
cd meticulous.ai.project
```

### 2. Run locally

```bash
docker compose up -d db
dotnet run --project src/MeticulousErp.Web
```

Sign in with `admin` / `admin123` and click through Customers, Products and Orders.

### 3. Push to GitHub

```bash
git remote add origin https://github.com/mirora95/meticulous.ai.project.git
git push -u origin main
```

The **CI** workflow (`.github/workflows/ci.yml`) runs immediately: restore → build (warnings as errors)
→ test → publish artifact.

### 4. Create a PostgreSQL database on Render

In the Render dashboard: **New → PostgreSQL**. Note the **Internal Database URL** once it's provisioned
— you'll paste it into the web service's environment variables in the next step.

### 5. Create the web service

In the Render dashboard: **New → Blueprint**, point it at this repository (Render will pick up
`render.yaml` and provision the `meticulous-erp-demo` Docker web service automatically). Alternatively,
use **New → Web Service** and select **Docker** as the runtime manually.

Then, in the service's **Environment** tab, set:

| Key | Value |
|-----|-------|
| `ConnectionStrings__DefaultConnection` | The Postgres connection string from step 4, converted to Npgsql format: `Host=<host>;Port=5432;Database=<db>;Username=<user>;Password=<password>;SSL Mode=Require;Trust Server Certificate=true` |
| `Meticulous__ProjectId` | Your Meticulous project id (optional, see step 6) |
| `Meticulous__Enabled` | `true` if you want the recorder active on this service |

Render auto-deploys on every push to `main` once connected — no GitHub Actions deploy step is required.

The staging service for this project is deployed at <https://meticulous-ai-project.onrender.com/>.
`.github/workflows/track-staging-deployment.yml` runs on every push to `main`: it waits for that URL's
`/health` endpoint to come back up, then records the push as a GitHub Deployment against a `staging`
environment (via the job's `environment: {name, url}`). This gives the commit/PR a "View deployment" link
and populates the repo's **Environments** tab with staging's deployment history — Render still does the
actual deploying; this workflow only observes and records it. Note it confirms *a* healthy deployment, not
necessarily that the exact pushed commit is live yet (Render doesn't expose deploy-status per commit
without its own API), so treat the recorded timestamp as approximate.

### 6. Create a Meticulous project

Sign in at <https://app.meticulous.ai/>, create a project, and copy its **Project ID** and an **API token**.
Set `Meticulous__ProjectId` as an environment variable on the Render service (or in `appsettings.Testing.json`
for a Testing-environment deploy) and set `Meticulous__Enabled=true` there.

### 7. Record sessions and run visual regression tests

Browse the deployed service (sign in, create/edit customers, products and orders) so Meticulous can record
baseline sessions. From there, follow Meticulous's own docs to replay those sessions against future deploys
— e.g. via the [`alwaysmeticulous/report-diffs-action`](https://github.com/alwaysmeticulous/report-diffs-action)
GitHub Action pointed at your Render service URL, run manually or on a schedule/webhook of your choosing.

> Render's PR Preview Environments (available on some plans) can give each pull request its own URL
> (exposed to the app via the `RENDER_EXTERNAL_URL` environment variable) if you want per-PR visual
> regression checks — wiring that into a GitHub Action is a natural next step but isn't included here.

---

## GitHub Actions workflows

| Workflow | Trigger | What it does |
|----------|---------|--------------|
| `ci.yml` | push / PR to `main` | Restore, build (warnings as errors), test, publish artifact |
| `track-staging-deployment.yml` | push to `main` | Waits for the Render staging service to become healthy, then records the deployment against the `staging` GitHub Environment |

Deployment itself is handled by Render (auto-deploy on push to `main`), not GitHub Actions.

## Notes & disclaimers

- **Demo authentication only.** Credentials come from configuration and the login/logout endpoints skip
  antiforgery for simplicity. Replace with ASP.NET Core Identity (or an external IdP) for real use.
- **PostgreSQL** is the runtime database. The schema is created via `EnsureCreated()`; there are no EF
  migrations. Unit tests use an isolated in-memory SQLite database for speed — this has no bearing on the
  production provider.
- Seed data is **deterministic** so that Meticulous visual snapshots stay reproducible across runs.
- No secrets are stored in source — runtime credentials (including the database connection string) come
  from environment variables set directly in the hosting provider's dashboard.

## License

Provided as-is for demonstration and evaluation purposes.
