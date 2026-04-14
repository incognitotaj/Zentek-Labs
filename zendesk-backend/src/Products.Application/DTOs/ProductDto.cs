namespace Products.Application.DTOs;

/// <summary>Represents a product returned by the API.</summary>
/// <param name="Id">The unique identifier of the product.</param>
/// <param name="Name">The display name of the product.</param>
/// <param name="Description">A short description of the product.</param>
/// <param name="Price">The price of the product (two decimal places).</param>
/// <param name="Colour">The colour of the product.</param>
/// <param name="CreatedAt">UTC timestamp when the product was created.</param>
public sealed record ProductDto(
    Guid Id,
    string Name,
    string Description,
    decimal Price,
    string Colour,
    DateTime CreatedAt
);
