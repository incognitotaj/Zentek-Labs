# Products.Core — Domain Layer

The innermost layer of the DDD onion. Contains **pure domain logic** with zero dependencies on frameworks, databases, or external libraries.

## Contents

### Entities

#### `Product` (Aggregate Root)
The central domain object. All state changes are enforced through the static factory method — the default constructor is private to prevent invalid instances.

```csharp
var product = Product.Create("Wireless Mouse", "Ergonomic design", 29.99m, "Black");
```

**Domain rules enforced at creation:**
- Name is required and must not exceed 200 characters
- Price cannot be negative
- Colour must be a valid, non-empty string (≤ 50 characters)

### Value Objects

#### `Colour`
An immutable value object wrapping a colour string. Two `Colour` instances are equal when their values match case-insensitively (`"Red"` == `"red"`).

```csharp
var colour = Colour.Create("Red");
```

### Domain Events

| Event | Raised When |
|-------|-------------|
| `ProductCreatedEvent` | A `Product` is successfully created |

Events are accumulated on the aggregate and can be cleared after being dispatched:

```csharp
var events = product.GetDomainEvents();
product.ClearDomainEvents();
```

### Interfaces

#### `IProductRepository`
The repository contract. Defined here in the domain layer so the domain has no knowledge of how persistence is implemented.

```csharp
Task<IEnumerable<Product>> GetAllAsync(CancellationToken ct);
Task<IEnumerable<Product>> GetByColourAsync(string colour, CancellationToken ct);
Task<Product?> GetByIdAsync(Guid id, CancellationToken ct);
Task AddAsync(Product product, CancellationToken ct);
Task SaveChangesAsync(CancellationToken ct);
```

### Exceptions

#### `DomainException`
Thrown when a domain invariant is violated. The API layer maps this to a `400 Bad Request` response.

## Dependencies

None — this project has no NuGet or project references.
