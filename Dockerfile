# =============================================================================
# Multi-stage Dockerfile — produces two distinct runtime images from a single
# build context. docker-compose selects the correct target per service.
#
# Build targets:
#   runtime-api        → CQRS.MarketTelemetry.Api (ASP.NET Core)
#   runtime-simulator  → CQRS.MarketTelemetry.Simulator (Worker Service)
# =============================================================================

# Stage 1: Restore
# Copies only .csproj files first to maximise layer caching.
# This layer is rebuilt only when project dependencies change.
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS restore
WORKDIR /src

COPY CQRS.MarketTelemetry.sln ./
COPY src/CQRS.MarketTelemetry.Domain/CQRS.MarketTelemetry.Domain.csproj \
     src/CQRS.MarketTelemetry.Domain/
COPY src/CQRS.MarketTelemetry.Application/CQRS.MarketTelemetry.Application.csproj \
     src/CQRS.MarketTelemetry.Application/
COPY src/CQRS.MarketTelemetry.Infrastructure/CQRS.MarketTelemetry.Infrastructure.csproj \
     src/CQRS.MarketTelemetry.Infrastructure/
COPY src/CQRS.MarketTelemetry.Api/CQRS.MarketTelemetry.Api.csproj \
     src/CQRS.MarketTelemetry.Api/
COPY src/CQRS.MarketTelemetry.Simulator/CQRS.MarketTelemetry.Simulator.csproj \
     src/CQRS.MarketTelemetry.Simulator/

RUN dotnet restore

# Stage 2: Build — API
FROM restore AS build-api
COPY . .
RUN dotnet publish src/CQRS.MarketTelemetry.Api/CQRS.MarketTelemetry.Api.csproj \
    --configuration Release \
    --no-restore \
    --output /app/publish/api

# Stage 3: Build — Simulator
FROM restore AS build-simulator
COPY . .
RUN dotnet publish src/CQRS.MarketTelemetry.Simulator/CQRS.MarketTelemetry.Simulator.csproj \
    --configuration Release \
    --no-restore \
    --output /app/publish/simulator

# Stage 4: Runtime — API
# Uses aspnet (not sdk) to keep the image small.
# Runs as a non-root user for security.
FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine AS runtime-api
WORKDIR /app

RUN addgroup -S appgroup && adduser -S appuser -G appgroup

# Certificate directory for HTTPS (volume-mounted at runtime)
RUN mkdir -p /https && chown appuser:appgroup /https

COPY --from=build-api --chown=appuser:appgroup /app/publish/api .

USER appuser

# Ports: 8080 = HTTP, 8443 = HTTPS
EXPOSE 8080 8443

ENTRYPOINT ["dotnet", "CQRS.MarketTelemetry.Api.dll"]

# Stage 5: Runtime — Simulator
FROM mcr.microsoft.com/dotnet/runtime:10.0-alpine AS runtime-simulator
WORKDIR /app

RUN addgroup -S appgroup && adduser -S appuser -G appgroup

COPY --from=build-simulator --chown=appuser:appgroup /app/publish/simulator .

USER appuser

ENTRYPOINT ["dotnet", "CQRS.MarketTelemetry.Simulator.dll"]
