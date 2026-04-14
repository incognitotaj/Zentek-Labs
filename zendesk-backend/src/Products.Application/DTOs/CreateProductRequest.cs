namespace Products.Application.DTOs;

/// <summary>Payload for creating a new product.</summary>
/// <param name="Name">The display name of the product. Must not be empty.</param>
/// <param name="Description">A short description of the product. Must not be empty.</param>
/// <param name="Price">The price of the product. Must be greater than zero.</param>
/// <param name="Colour">The colour of the product. Must not be empty.</param>
public sealed record CreateProductRequest(
    string Name,
    string Description,
    decimal Price,
    string Colour
);
