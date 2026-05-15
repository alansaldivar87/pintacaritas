# Pintacaritas

Plataforma de carrito + descubrimiento de eventos para pintacaritas. Monolito modular en .NET 9 + SPA React.

## Estado

Sprint 0 (scaffold) en marcha. Ver [plan completo](https://github.com/) — *TBD link* — para alcance del POC.

## Stack

- **Backend**: .NET 9, ASP.NET Core Minimal APIs, EF Core 9, MediatR, FluentValidation, Reqnroll (BDD), xUnit + NSubstitute + FluentAssertions.
- **Frontend**: React + Vite + TypeScript, Tailwind + shadcn/ui, TanStack Query, Zustand, MSW, Vitest, Playwright.
- **DB**: PostgreSQL 16 (Testcontainers en tests).
- **Integraciones**: Stripe.NET (test mode), OpenRouter (typed `HttpClient` + Polly), Leaflet + OpenStreetMap.
- **Observabilidad**: Serilog → Seq local.

## Prerrequisitos

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) (corriendo)
- [Node 20+](https://nodejs.org/)
- (Opcional) [Stripe CLI](https://stripe.com/docs/stripe-cli) para webhooks locales

## Setup

```powershell
# Levantar dependencias (Postgres + Seq)
docker compose up -d

# Backend
dotnet restore
dotnet build
dotnet test

# Frontend (cuando exista web/)
cd web
npm install
npm run dev
```

API en `http://localhost:5000`, SPA en `http://localhost:5173`, Seq en `http://localhost:5341`.

## Estructura

```
src/
├── BuildingBlocks/       # SharedKernel, Abstractions, Infrastructure.Common
├── Modules/              # Catalog, Cart, Orders, Payments, Events, Quotes, AI
└── Hosts/Pintacaritas.WebApi/

tests/
├── *.UnitTests/          # TDD: Domain + Application
├── *.IntegrationTests/   # WebApplicationFactory + Testcontainers
├── Pintacaritas.Acceptance/  # Reqnroll BDD
└── Pintacaritas.Architecture.Tests/  # NetArchTest boundaries

web/                      # React SPA
```

## Convenciones

- Idioma de código: **inglés**. Strings de UI: **es-MX** (tuteo).
- TDD para Domain/Application. BDD (Reqnroll) para flujos de usuario.
- Umbrales de cobertura: Domain ≥90%, Application ≥85%, Infrastructure ≥60%. CI bloquea si bajan.
- `Directory.Packages.props` es la única fuente de versiones NuGet (CPM).
- Boundaries forzados por `Pintacaritas.Architecture.Tests` (NetArchTest).
- Sin EF Core / Polly / AspNetCore en `*.Domain`.
- Comunicación entre módulos: solo via MediatR notifications (swappable a MassTransit + RabbitMQ).
