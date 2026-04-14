namespace Products.Core.Events;

public sealed record ProductCreatedEvent(Guid ProductId, string Name) : DomainEvent;
