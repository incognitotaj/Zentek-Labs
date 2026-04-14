# Products.UnitTests

Unit tests for the domain layer and application layer. All tests are fully isolated — no database, no HTTP stack, no I/O.

## Test Coverage

### Domain — `Products.Core`

#### `ColourTests` (5 tests)
| Test | Validates |
|------|-----------|
| `Create_WithValidValue_ShouldSucceed` | Accepted values including padded whitespace |
| `Create_WithEmptyValue_ShouldThrowDomainException` | Null, empty, and whitespace-only inputs rejected |
| `Create_WithValueExceeding50Chars_ShouldThrowDomainException` | Max-length enforcement |
| `Equals_ShouldBeCaseInsensitive` | `"Red"` equals `"red"` with matching hash codes |
| `Equals_DifferentColours_ShouldNotBeEqual` | Value inequality |

#### `ProductTests` (8 tests)
| Test | Validates |
|------|-----------|
| `Create_WithValidData_ShouldCreateProduct` | All fields populated correctly |
| `Create_ShouldRaiseProductCreatedEvent` | Domain event raised with correct data |
| `Create_WithEmptyName_ShouldThrowDomainException` | Null, empty, whitespace names rejected |
| `Create_WithNameExceeding200Chars_ShouldThrowDomainException` | Name max-length |
| `Create_WithNegativePrice_ShouldThrowDomainException` | Negative prices rejected |
| `Create_WithZeroPrice_ShouldSucceed` | Zero price is valid (free products) |
| `ClearDomainEvents_ShouldRemoveAllEvents` | Event clearing |
| `Create_TrimsWhitespaceFromName` | Leading/trailing whitespace stripped |

---

### Application — `Products.Application`

#### `CreateProductCommandHandlerTests` (2 tests)
| Test | Validates |
|------|-----------|
| `Handle_WithValidCommand_ShouldReturnProductDto` | Correct DTO fields returned |
| `Handle_ShouldCallRepositoryAddAndSave` | Repository `AddAsync` and `SaveChangesAsync` both called once |

#### `GetAllProductsQueryHandlerTests` (3 tests)
| Test | Validates |
|------|-----------|
| `Handle_ShouldReturnAllProducts` | All repository results mapped to DTOs |
| `Handle_WithNoProducts_ShouldReturnEmptyList` | Empty list handled gracefully |
| `Handle_ShouldMapProductFieldsCorrectly` | All DTO fields mapped accurately |

#### `GetProductsByColourQueryHandlerTests` (3 tests)
| Test | Validates |
|------|-----------|
| `Handle_ShouldReturnProductsMatchingColour` | Correct filtered results returned |
| `Handle_ShouldPassColourToRepository` | Correct colour string passed to repository |
| `Handle_WhenNoProductsMatchColour_ShouldReturnEmptyList` | Empty result handled |

#### `ValidationBehaviourTests` (3 tests)
| Test | Validates |
|------|-----------|
| `Handle_WithValidCommand_ShouldCallNext` | Next handler invoked on success |
| `Handle_WithInvalidCommand_ShouldThrowValidationException` | Exception thrown on failure |
| `Handle_WithNoValidators_ShouldCallNext` | Bypasses validation when none registered |

---

## Tools & Packages

| Package | Role |
|---------|------|
| `xUnit` | Test framework |
| `Moq` | Repository mocking |
| `FluentAssertions` | Readable assertion syntax |

## Running

```bash
# From solution root
dotnet test tests/Products.UnitTests

# With output
dotnet test tests/Products.UnitTests --verbosity normal
```
