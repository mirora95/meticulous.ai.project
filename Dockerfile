# syntax=docker/dockerfile:1

# ---- Build stage ----
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy project files first to maximise NuGet layer caching.
COPY MeticulousErp.slnx ./
COPY src/MeticulousErp.Domain/MeticulousErp.Domain.csproj src/MeticulousErp.Domain/
COPY src/MeticulousErp.Application/MeticulousErp.Application.csproj src/MeticulousErp.Application/
COPY src/MeticulousErp.Infrastructure/MeticulousErp.Infrastructure.csproj src/MeticulousErp.Infrastructure/
COPY src/MeticulousErp.Web/MeticulousErp.Web.csproj src/MeticulousErp.Web/
COPY tests/MeticulousErp.Tests/MeticulousErp.Tests.csproj tests/MeticulousErp.Tests/
RUN dotnet restore src/MeticulousErp.Web/MeticulousErp.Web.csproj

# Copy the remaining sources and publish a self-contained framework-dependent build.
COPY . .
RUN dotnet publish src/MeticulousErp.Web/MeticulousErp.Web.csproj \
    -c Release -o /app/publish --no-restore /p:UseAppHost=false

# ---- Runtime stage ----
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

# curl is used by the container health check.
RUN apt-get update \
    && apt-get install -y --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/*

COPY --from=build /app/publish ./

# Writable directory for the SQLite database (owned by the non-root app user).
RUN mkdir -p /app/data && chown -R app:app /app/data

ENV ASPNETCORE_URLS=http://+:8080 \
    ASPNETCORE_ENVIRONMENT=Production \
    ConnectionStrings__DefaultConnection="Data Source=/app/data/erp-demo.db"

EXPOSE 8080
USER app

HEALTHCHECK --interval=30s --timeout=5s --start-period=20s --retries=3 \
    CMD curl -fsS http://localhost:8080/health || exit 1

ENTRYPOINT ["dotnet", "MeticulousErp.Web.dll"]
