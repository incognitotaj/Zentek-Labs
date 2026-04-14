# Products.API — Presentation Layer

ASP.NET Core 8 Web API. Handles HTTP concerns: routing, serialisation, authentication, and error formatting. Delegates all business logic to the Application layer via MediatR.

## Endpoints

### Anonymous

#### `GET /api/health`
Returns `200 OK` — no authentication required. Used for liveness/readiness probes.

```json
{
  "status": "Healthy",
  "timestamp": "2026-04-14T21:00:00Z"
}
```

#### `POST /api/auth/token`
Issues a JWT. Accepts any non-empty username and password in this demonstration implementation.

**Request:**
```json
{
  "username": "alice",
  "password": "secret"
}
```

**Response `200 OK`:**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
}
```

---

### Secured (JWT Bearer required)

All secured endpoints require the header:
```
Authorization: Bearer <token>
```

#### `POST /api/products`
Creates a new product.

**Request body:**
```json
{
  "name": "Wireless Mouse",
  "description": "Ergonomic wireless mouse",
  "price": 29.99,
  "colour": "Black"
}
```

**Response `201 Created`:**
```json
{
  "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "name": "Wireless Mouse",
  "description": "Ergonomic wireless mouse",
  "price": 29.99,
  "colour": "Black",
  "createdAt": "2026-04-14T21:00:00Z"
}
```

**Response `400 Bad Request`** (validation failure):
```json
{
  "message": "Validation failed.",
  "errors": ["Product name is required.", "Price cannot be negative."]
}
```

**Response `401 Unauthorized`** — missing or invalid JWT.

#### `GET /api/products`
Returns all products as a JSON array.

**Response `200 OK`:**
```json
[
  {
    "id": "...",
    "name": "Wireless Mouse",
    "description": "...",
    "price": 29.99,
    "colour": "Black",
    "createdAt": "..."
  }
]
```

#### `GET /api/products?colour=Black`
Returns only products matching the given colour (case-insensitive).

**Response `200 OK`** — same shape as above, filtered.

---

## Authentication

JWT Bearer authentication is configured in `Program.cs`. Settings are read from `appsettings.json`:

```json
"JwtSettings": {
  "Issuer": "products-api",
  "Audience": "products-api-clients",
  "SecretKey": "super-secret-key-that-is-at-least-32-chars-long!",
  "ExpiryMinutes": 60
}
```

> **Production note:** Store `SecretKey` in an environment variable or a secrets manager. Never commit real keys to source control.

---

## Middleware

### `ExceptionHandlingMiddleware`
Global exception handler that converts exceptions to structured JSON responses:

| Exception | HTTP Status | Behaviour |
|-----------|-------------|-----------|
| `DomainException` | `400 Bad Request` | Returns the domain message |
| Any other `Exception` | `500 Internal Server Error` | Returns a generic message; logs the full exception |

---

## Project Structure

```
Products.API/
├── Controllers/
│   ├── AuthController.cs          # POST /api/auth/token
│   ├── HealthController.cs        # GET  /api/health
│   └── ProductsController.cs      # GET/POST /api/products
├── Authentication/
│   ├── JwtSettings.cs             # Options model
│   └── TokenService.cs            # JWT generation
├── Middleware/
│   └── ExceptionHandlingMiddleware.cs
├── appsettings.json
└── Program.cs
```

## Dependencies

| Package | Purpose |
|---------|---------|
| `Microsoft.AspNetCore.Authentication.JwtBearer` | JWT Bearer authentication |

| Project | Purpose |
|---------|---------|
| `Products.Application` | Commands, queries, DTOs |
| `Products.Infrastructure` | Service registration |
