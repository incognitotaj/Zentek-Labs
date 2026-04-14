# ZenDesk Labs — Products Catalogue

A full-stack product catalogue application built as a demonstration of modern software engineering practices. The backend follows **Domain-Driven Design (DDD)** and **CQRS**, while the frontend is a clean **Angular** SPA with Angular Material.

---

## Table of Contents

- [Repository Layout](#repository-layout)
- [Stack](#stack)
- [Architecture Overview](#architecture-overview)
- [Quick Start](#quick-start)
- [Features](#features)
- [Running Tests](#running-tests)
- [Further Reading](#further-reading)
- [Author](#author)

---

## Repository Layout

```
ZenDesk Labs/
├── zendesk-backend/     # .NET 8 Web API  →  see zendesk-backend/README.md
└── zendesk-frontend/    # Angular 21 SPA  →  see zendesk-frontend/README.md
```

| Sub-project                                       | README                                                   |
| ------------------------------------------------- | -------------------------------------------------------- |
| `zendesk-backend` — .NET 8 API (DDD · CQRS · JWT) | [zendesk-backend/README.md](zendesk-backend/README.md)   |
| `zendesk-frontend` — Angular 21 SPA               | [zendesk-frontend/README.md](zendesk-frontend/README.md) |

---

## Stack

| Layer    | Technology                                |
| -------- | ----------------------------------------- |
| Frontend | Angular 21 · Angular Material · RxJS      |
| Backend  | .NET 8 · ASP.NET Core · MediatR · EF Core |
| Auth     | JWT Bearer tokens                         |
| Testing  | xUnit · Vitest · WebApplicationFactory    |

---

## Architecture Overview

```
┌──────────────────────────────────┐
│   Angular SPA  (port 4200)       │  ← Auth · Products list · Colour filter
└────────────────┬─────────────────┘
                 │  REST / JWT
┌────────────────▼─────────────────┐
│   Products.API  (port 5000)      │  ← JWT token issuance · Product CRUD
├──────────────────────────────────┤
│   Products.Application           │  ← CQRS commands & queries (MediatR)
├──────────────────────────────────┤
│   Products.Core                  │  ← Domain entities · Value objects · Events
├──────────────────────────────────┤
│   Products.Infrastructure        │  ← EF Core · Repository · In-memory DB
└──────────────────────────────────┘
```

---

## Quick Start

### Prerequisites

| Tool                                              | Version                       |
| ------------------------------------------------- | ----------------------------- |
| [.NET SDK](https://dotnet.microsoft.com/download) | 8.0+                          |
| [Node.js](https://nodejs.org/)                    | 18+                           |
| [Angular CLI](https://angular.dev/tools/cli)      | 21+ (`npm i -g @angular/cli`) |

### 1 — Start the backend

```bash
cd zendesk-backend
dotnet restore
dotnet run --project src/Products.API
# API available at http://localhost:5000
```

> Full backend setup, environment config, and API reference: [zendesk-backend/README.md](zendesk-backend/README.md)

### 2 — Start the frontend

```bash
cd zendesk-frontend
npm install
ng serve
# App available at http://localhost:4200
```

> Full frontend setup, proxy config, and CLI reference: [zendesk-frontend/README.md](zendesk-frontend/README.md)

The frontend is pre-configured to proxy `/api` requests to `http://localhost:5000`, so no CORS config is needed in development.

---

## Features

- **JWT authentication** — obtain a token via `POST /api/auth/token` (any non-empty credentials in demo mode)
- **Product creation** — name, description, price, and colour
- **Product listing** — paginated view of all products
- **Colour filtering** — filter the catalogue by colour
- **Validation** — structured error responses for invalid payloads
- **Health check** — unauthenticated `GET /api/health` endpoint

---

## Running Tests

### Backend

```bash
cd zendesk-backend
dotnet test                                  # all 39 tests
dotnet test tests/Products.UnitTests         # 30 unit tests
dotnet test tests/Products.IntegrationTests  # 9 integration tests
```

### Frontend

```bash
cd zendesk-frontend
ng test
```

---

## Further Reading

### [zendesk-backend/README.md](zendesk-backend/README.md)

Full backend documentation including:

- Layered DDD architecture diagram
- CQRS command / query breakdown
- All API endpoints with request & response examples
- JWT authentication flow
- Microservices topology and event flow
- EF Core configuration and design decisions
- Unit and integration test coverage details

### [zendesk-frontend/README.md](zendesk-frontend/README.md)

Full frontend documentation including:

- Feature module structure (`core` / `features` / `shared`)
- Angular Material component usage
- Proxy configuration for local development
- Build and test commands

---

## Author

**Salman Taj**  
Senior .NET Architect | Senior Technical Lead  
Lahore, Pakistan · Remote / Hybrid

- **Cell:** +92-330-8451234
- **Email:** [salman1277@gmail.com](mailto:salman1277@gmail.com)
