# Products.IntegrationTests

End-to-end integration tests that exercise the full HTTP pipeline — authentication, routing, serialisation, validation, persistence, and response formatting — against a real in-memory ASP.NET Core test server.

## Test Infrastructure

### `ProductsWebApplicationFactory`
Extends `WebApplicationFactory<Program>` to spin up the full application with an isolated **in-memory database**. The database name is generated once per factory instance (stored as a `private readonly` field), so:

- Tests within the same class **share** a database (enabling state to accumulate across tests)
- Different test classes get **separate** databases (ensuring full isolation)

### `AuthTokenHelper`
A static helper that posts to `/api/auth/token` and extracts the `Bearer` token for use in subsequent requests.

---

## Test Coverage

### `HealthControllerIntegrationTests` (2 tests)

| Test | Validates |
|------|-----------|
| `GetHealth_ShouldReturn200_WithoutAuthentication` | Anonymous access returns `200 OK` |
| `GetHealth_ShouldReturnHealthyStatus` | Response body contains `"Healthy"` |

### `ProductsControllerIntegrationTests` (7 tests)

| Test | Validates |
|------|-----------|
| `GetProducts_WithoutToken_ShouldReturn401` | Unauthenticated `GET` is rejected |
| `CreateProduct_WithoutToken_ShouldReturn401` | Unauthenticated `POST` is rejected |
| `CreateProduct_WithValidData_ShouldReturn201` | Valid product creation returns `201` with correct DTO |
| `CreateProduct_WithInvalidData_ShouldReturn400` | Empty name + negative price returns `400` |
| `GetProducts_AfterCreating_ShouldReturnAllProducts` | Products are persisted and retrievable |
| `GetProducts_FilterByColour_ShouldReturnOnlyMatchingProducts` | Colour filter returns only matching products |
| `GetProducts_FilterByNonExistentColour_ShouldReturnEmptyList` | Unknown colour returns empty array, not an error |

---

## Tools & Packages

| Package | Role |
|---------|------|
| `xUnit` | Test framework |
| `Microsoft.AspNetCore.Mvc.Testing` | In-process test server (`WebApplicationFactory`) |
| `Microsoft.EntityFrameworkCore.InMemory` | Isolated in-memory database per test class |
| `FluentAssertions` | Readable assertion syntax |

---

## Running

```bash
# From solution root
dotnet test tests/Products.IntegrationTests

# With output
dotnet test tests/Products.IntegrationTests --verbosity normal
```
