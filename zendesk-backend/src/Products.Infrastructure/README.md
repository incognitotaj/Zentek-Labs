# Products.Infrastructure — Infrastructure Layer

Implements the persistence contracts defined in `Products.Core`. All framework-specific and database concerns live here, keeping the domain and application layers clean.

## Contents

### Persistence

#### `ApplicationDbContext`
Entity Framework Core `DbContext` exposing a `Products` `DbSet`. Model configuration is applied via `IEntityTypeConfiguration` classes using the fluent API.

#### `ProductConfiguration`
EF Core entity configuration for `Product`:
- `Id` — primary key
- `Name` — required, max 200 characters
- `Description` — max 1 000 characters
- `Price` — required
- `Colour` — owned type (`OwnsOne`), stored as a single `Value` column, required, max 50 characters

The `Colour` value object is mapped using EF Core's **owned entity** (`OwnsOne`) feature, so it is persisted as columns on the `Products` table without a separate join.

#### `ProductRepository`
Implements `IProductRepository` using `ApplicationDbContext`:

| Method | Implementation |
|--------|---------------|
| `GetAllAsync` | `_context.Products.ToListAsync()` |
| `GetByColourAsync` | Case-insensitive `Where` filter on `Colour.Value` |
| `GetByIdAsync` | `FindAsync` by primary key |
| `AddAsync` | `_context.Products.AddAsync` |
| `SaveChangesAsync` | `_context.SaveChangesAsync` |

### Database

The current implementation uses **EF Core's In-Memory database** to keep the solution self-contained. Swapping to a real database (SQL Server, PostgreSQL, etc.) requires only:

1. Replace `UseInMemoryDatabase` with the appropriate provider call in `DependencyInjection.cs`
2. Add the corresponding EF Core provider NuGet package
3. Run `dotnet ef migrations add InitialCreate`

### Dependency Registration

`DependencyInjection.AddInfrastructure(IServiceCollection, IConfiguration)` registers:
- `ApplicationDbContext` with `UseInMemoryDatabase("ProductsDb")`
- `IProductRepository` → `ProductRepository` (scoped)

## Dependencies

| Package | Purpose |
|---------|---------|
| `Microsoft.EntityFrameworkCore.InMemory` | In-memory database provider |
| `Microsoft.Extensions.Configuration.Abstractions` | `IConfiguration` access |

| Project | Purpose |
|---------|---------|
| `Products.Core` | `IProductRepository`, `Product` entity |
| `Products.Application` | Application DI registration |
