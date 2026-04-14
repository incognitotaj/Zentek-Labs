# Products.Application — Application Layer

Orchestrates use cases using the **CQRS** pattern via **MediatR**. This layer contains no domain logic and no infrastructure concerns — it coordinates between the two.

## Contents

### Commands (Writes)

| Command | Handler | Description |
|---------|---------|-------------|
| `CreateProductCommand` | `CreateProductCommandHandler` | Creates a new product and persists it |

### Queries (Reads)

| Query | Handler | Returns |
|-------|---------|---------|
| `GetAllProductsQuery` | `GetAllProductsQueryHandler` | All products as `IEnumerable<ProductDto>` |
| `GetProductsByColourQuery` | `GetProductsByColourQueryHandler` | Products matching a given colour |

### DTOs

| Type | Purpose |
|------|---------|
| `ProductDto` | Read model returned by queries and the create command |
| `CreateProductRequest` | Input model for the create endpoint |

### Validation

`CreateProductCommandValidator` (FluentValidation) enforces:

| Field | Rules |
|-------|-------|
| `Name` | Required, max 200 characters |
| `Description` | Max 1 000 characters |
| `Price` | ≥ 0 |
| `Colour` | Required, max 50 characters |

### Pipeline Behaviour

`ValidationBehaviour<TRequest, TResponse>` is a MediatR pipeline behaviour that runs all registered validators before the handler is invoked. If validation fails, a `FluentValidation.ValidationException` is thrown — the controller layer catches this and returns `400 Bad Request`.

```
Request → ValidationBehaviour → Handler → Response
```

## Dependencies

| Package | Purpose |
|---------|---------|
| `MediatR` | CQRS mediator pipeline |
| `FluentValidation.DependencyInjectionExtensions` | Command validation |

| Project | Purpose |
|---------|---------|
| `Products.Core` | Domain entities, interfaces, exceptions |
