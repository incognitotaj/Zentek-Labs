using Products.Core.Events;
using Products.Core.Exceptions;
using Products.Core.ValueObjects;

namespace Products.Core.Entities;

public class Product
{
    private readonly List<DomainEvent> _domainEvents = [];

    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public decimal Price { get; private set; }
    public Colour Colour { get; private set; } = null!;
    public DateTime CreatedAt { get; private set; }

    private Product() { }

    public static Product Create(string name, string description, decimal price, string colour)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Product name cannot be empty.");

        if (name.Length > 200)
            throw new DomainException("Product name must not exceed 200 characters.");

        if (price < 0)
            throw new DomainException("Product price cannot be negative.");

        var product = new Product
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Description = description?.Trim() ?? string.Empty,
            Price = price,
            Colour = Colour.Create(colour),
            CreatedAt = DateTime.UtcNow
        };

        product._domainEvents.Add(new ProductCreatedEvent(product.Id, product.Name));

        return product;
    }

    public IReadOnlyCollection<DomainEvent> GetDomainEvents() => _domainEvents.AsReadOnly();

    public void ClearDomainEvents() => _domainEvents.Clear();
}
