# Products API

A .NET 8 Web API built with **Domain-Driven Design (DDD)** and **CQRS** for managing a product catalogue. Features JWT authentication, colour-based filtering, comprehensive unit and integration tests.

---

## Table of Contents

- [Architecture](#architecture)
- [Microservices Architecture](#microservices-architecture)
- [Solution Structure](#solution-structure)
- [Prerequisites](#prerequisites)
- [Getting Started](#getting-started)
- [API Endpoints](#api-endpoints)
- [Authentication](#authentication)
- [Running Tests](#running-tests)
- [Design Decisions](#design-decisions)
- [Project Layers](#project-layers)

---

## Architecture

The solution follows **Domain-Driven Design (DDD)** with four clearly separated layers and the **CQRS** pattern (via MediatR):

```
┌─────────────────────────────────────────┐
│              Products.API               │  ← HTTP / Controllers / Auth
├─────────────────────────────────────────┤
│          Products.Application           │  ← Commands / Queries / Handlers
├─────────────────────────────────────────┤
│            Products.Core                │  ← Domain Entities / Value Objects
├─────────────────────────────────────────┤
│         Products.Infrastructure         │  ← EF Core / Repositories
└─────────────────────────────────────────┘
```

**Dependency rule:** each layer only depends on the layer directly below it. `Products.Core` has zero external dependencies.

---

## Microservices Architecture

The Products Service is designed to slot naturally into a broader **event-driven microservices** system. The domain event infrastructure already present (`ProductCreatedEvent`, `DomainEvent`, `GetDomainEvents()`) provides the hook for publishing to a message broker once an outbox or dispatcher is wired in.

The diagram below shows one possible topology alongside an Orders Service, a Payments Service, and a Notification Service, all communicating asynchronously through a shared message broker.

```mermaid
flowchart TD
    Client(["Client / Browser"])
    GW["API Gateway\n─────────────────\nRouting · Rate limiting\nCentral JWT validation"]

    subgraph PS ["Products Service  ·  this solution"]
        direction TB
        PSAPI["Products.API\nGET /api/products\nPOST /api/products"]
        PSApp["Products.Application\nCQRS  ·  MediatR  ·  Validation"]
        PSCore["Products.Core\nProduct aggregate  ·  Colour VO\nProductCreatedEvent"]
        PSInfra["Products.Infrastructure\nEF Core  ·  IProductRepository"]
        PSAPI --> PSApp --> PSCore --> PSInfra
    end

    subgraph OS ["Orders Service"]
        OSAPI["Orders.API\nPOST /api/orders\nGET  /api/orders/{id}"]
    end

    subgraph PAY ["Payments Service"]
        PAYAPI["Payments.API\nPOST /api/payments\nGET  /api/payments/{id}"]
    end

    NS["Notification Service\ne-mail · push · SMS"]

    MB[("Message Broker\nRabbitMQ · Azure Service Bus\nor similar")]

    %% Synchronous REST paths (solid arrows)
    Client -->|HTTPS| GW
    GW -->|REST| PSAPI
    GW -->|REST| OSAPI
    GW -->|REST| PAYAPI

    %% Async event paths (dashed arrows)
    PSCore -.->|"product.created"| MB
    OSAPI  -.->|"order.created"| MB
    PAYAPI -.->|"payment.processed\npayment.failed"| MB

    MB -.->|"product.created\n(sync local read model)"| OSAPI
    MB -.->|"order.created\n(initiate payment)"| PAYAPI
    MB -.->|"payment.processed / failed\n(update order status)"| OSAPI
    MB -.->|"payment.processed / failed\n(send confirmation)"| NS
```

### Event flow walkthrough

| Event | Producer | Consumers | Purpose |
|-------|----------|-----------|---------|
| `product.created` | Products Service | Orders Service | Keeps a local product read-model in Orders so order line-items can be resolved without a synchronous call back to Products |
| `order.created` | Orders Service | Payments Service | Triggers payment processing for the new order |
| `payment.processed` | Payments Service | Orders Service, Notification Service | Marks the order as paid; sends a confirmation to the customer |
| `payment.failed` | Payments Service | Orders Service, Notification Service | Rolls the order back to a pending state; notifies the customer |

### What needs wiring for production

The Products Service already raises `ProductCreatedEvent` inside the aggregate. To publish that event to the broker, two small additions are needed:

1. **Outbox or dispatcher** — after `ProductRepository.AddAsync` commits, iterate `product.GetDomainEvents()`, publish each to the broker (e.g. via MassTransit or a custom `IDomainEventDispatcher`), then call `product.ClearDomainEvents()`.
2. **Message broker registration** — add a MassTransit (or equivalent) registration in `Products.Infrastructure/DependencyInjection.cs` pointing at RabbitMQ or Azure Service Bus.

Everything else (the aggregate, the events, the repository abstraction) is already in place.

---

## Solution Structure

```
zendesk-backend/
├── Products.slnx
├── src/
│   ├── Products.API/
│   │   ├── Controllers/
│   │   │   ├── AuthController.cs          # JWT token issuance
│   │   │   ├── HealthController.cs        # Anonymous health check
│   │   │   └── ProductsController.cs      # Product CRUD (secured)
│   │   ├── Authentication/
│   │   │   ├── JwtSettings.cs
│   │   │   └── TokenService.cs
│   │   ├── Middleware/
│   │   │   └── ExceptionHandlingMiddleware.cs
│   │   ├── appsettings.json
│   │   └── Program.cs
│   │
│   ├── Products.Core/
│   │   ├── Entities/
│   │   │   └── Product.cs                 # Aggregate root
│   │   ├── ValueObjects/
│   │   │   └── Colour.cs                  # Immutable value object
│   │   ├── Events/
│   │   │   ├── DomainEvent.cs
│   │   │   └── ProductCreatedEvent.cs
│   │   ├── Interfaces/
│   │   │   └── IProductRepository.cs
│   │   └── Exceptions/
│   │       └── DomainException.cs
│   │
│   ├── Products.Application/
│   │   ├── Commands/CreateProduct/
│   │   │   ├── CreateProductCommand.cs
│   │   │   └── CreateProductCommandHandler.cs
│   │   ├── Queries/
│   │   │   ├── GetAllProducts/
│   │   │   │   ├── GetAllProductsQuery.cs
│   │   │   │   └── GetAllProductsQueryHandler.cs
│   │   │   └── GetProductsByColour/
│   │   │       ├── GetProductsByColourQuery.cs
│   │   │       └── GetProductsByColourQueryHandler.cs
│   │   ├── Behaviours/
│   │   │   └── ValidationBehaviour.cs     # MediatR pipeline validation
│   │   ├── DTOs/
│   │   │   ├── ProductDto.cs
│   │   │   └── CreateProductRequest.cs
│   │   ├── Validators/
│   │   │   └── CreateProductCommandValidator.cs
│   │   └── DependencyInjection.cs
│   │
│   └── Products.Infrastructure/
│       ├── Persistence/
│       │   ├── ApplicationDbContext.cs
│       │   ├── Configurations/
│       │   │   └── ProductConfiguration.cs  # EF Core fluent config
│       │   └── Repositories/
│       │       └── ProductRepository.cs
│       └── DependencyInjection.cs
│
└── tests/
    ├── Products.UnitTests/
    │   ├── Domain/
    │   │   ├── ColourTests.cs
    │   │   └── ProductTests.cs
    │   └── Application/
    │       ├── CreateProductCommandHandlerTests.cs
    │       ├── GetAllProductsQueryHandlerTests.cs
    │       ├── GetProductsByColourQueryHandlerTests.cs
    │       └── ValidationBehaviourTests.cs
    └── Products.IntegrationTests/
        ├── Controllers/
        │   ├── HealthControllerIntegrationTests.cs
        │   └── ProductsControllerIntegrationTests.cs
        └── Helpers/
            ├── ProductsWebApplicationFactory.cs
            └── AuthTokenHelper.cs
```

---

## Prerequisites

| Tool | Version |
|------|---------|
| [.NET SDK](https://dotnet.microsoft.com/download) | 8.0 or later |

Verify your installation:

```bash
dotnet --version
```

---

## Getting Started

### 1. Clone / open the workspace

```bash
cd "zendesk-backend"
```

### 2. Restore dependencies

```bash
dotnet restore
```

### 3. Run the API

```bash
dotnet run --project src/Products.API
```

The API starts on `http://localhost:5000` (HTTP) by default.

### 4. Verify the health check (no auth required)

```bash
curl http://localhost:5000/api/health
# {"status":"Healthy","timestamp":"2026-04-14T..."}
```

---

## API Endpoints

### Anonymous

| Method | Path | Description |
|--------|------|-------------|
| `GET` | `/api/health` | Health check — returns `200 OK` with status and timestamp |
| `POST` | `/api/auth/token` | Issues a JWT for use with secured endpoints |

### Secured (JWT Bearer required)

| Method | Path | Description |
|--------|------|-------------|
| `POST` | `/api/products` | Create a new product |
| `GET` | `/api/products` | Retrieve all products |
| `GET` | `/api/products?colour=Red` | Retrieve all products of a specific colour |

---

## Authentication

The API uses **JWT Bearer** authentication. To access secured endpoints:

### Step 1 — Obtain a token

```http
POST /api/auth/token
Content-Type: application/json

{
  "username": "any-username",
  "password": "any-password"
}
```

**Response:**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6..."
}
```

> **Note:** In this demonstration implementation, any non-empty username and password is accepted. A production system would validate credentials against an identity store (e.g. ASP.NET Core Identity).

### Step 2 — Use the token

Include the token as a `Bearer` header on all secured requests:

```http
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6...
```

---

## API Usage Examples

### Create a product

```http
POST /api/products
Authorization: Bearer <token>
Content-Type: application/json

{
  "name": "Wireless Mouse",
  "description": "Ergonomic wireless mouse with long battery life",
  "price": 29.99,
  "colour": "Black"
}
```

**Response `201 Created`:**
```json
{
  "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "name": "Wireless Mouse",
  "description": "Ergonomic wireless mouse with long battery life",
  "price": 29.99,
  "colour": "Black",
  "createdAt": "2026-04-14T21:00:00Z"
}
```

### Get all products

```http
GET /api/products
Authorization: Bearer <token>
```

### Filter products by colour

```http
GET /api/products?colour=Black
Authorization: Bearer <token>
```

Returns only products where `colour` matches (case-insensitive).

### Validation errors `400 Bad Request`

Sending an invalid payload returns structured validation errors:

```json
{
  "message": "Validation failed.",
  "errors": [
    "Product name is required.",
    "Price cannot be negative.",
    "Colour is required."
  ]
}
```

---

## Configuration

JWT settings live in `src/Products.API/appsettings.json`:

```json
{
  "JwtSettings": {
    "Issuer": "products-api",
    "Audience": "products-api-clients",
    "SecretKey": "super-secret-key-that-is-at-least-32-chars-long!",
    "ExpiryMinutes": 60
  }
}
```

> **Security:** Replace `SecretKey` with a strong secret (≥ 32 characters) stored in environment variables or a secrets manager in production. Never commit real secrets to source control.

---

## Running Tests

### Run all tests

```bash
dotnet test
```

### Run only unit tests

```bash
dotnet test tests/Products.UnitTests
```

### Run only integration tests

```bash
dotnet test tests/Products.IntegrationTests
```

### Run with detailed output

```bash
dotnet test --verbosity normal
```

### Expected results

```
Total tests: 39
     Passed: 39
```

| Suite | Tests | Covers |
|-------|-------|--------|
| **Unit** | 30 | `Colour` value object, `Product` aggregate, command handlers, query handlers, validation pipeline |
| **Integration** | 9 | Health endpoint, JWT auth, product creation, list retrieval, colour filtering, unauthorised access |

---

## Design Decisions

### Domain-Driven Design
- **`Product`** is the aggregate root — all state changes happen through its factory method (`Product.Create`), ensuring invariants are always enforced.
- **`Colour`** is modelled as a value object with case-insensitive equality, preventing invalid states at construction time rather than at the controller boundary.
- **Domain events** (`ProductCreatedEvent`) are raised within the aggregate and cleared after persistence, supporting future event-driven extensions.

### CQRS with MediatR
Commands (writes) and queries (reads) are fully separated. The `ValidationBehaviour` pipeline ensures every command is validated before its handler is invoked — keeping handlers clean and focused.

### JWT Authentication
JWT Bearer tokens provide stateless authentication suitable for REST APIs. The `AuthController` acts as a minimal token endpoint; in a real system this would integrate with an identity provider.

### EF Core In-Memory Database
The in-memory provider is used to keep the solution self-contained with no external infrastructure dependencies. The repository abstraction (`IProductRepository`) means swapping to SQL Server, PostgreSQL, or another store requires only a change in `Products.Infrastructure`.

### Integration Test Isolation
Each `WebApplicationFactory` instance gets a uniquely named in-memory database (stored as an instance field), ensuring test classes are fully isolated from one another even when running in parallel.
