using MediatR;
using Products.Application.DTOs;

namespace Products.Application.Commands.CreateProduct;

public sealed record CreateProductCommand(
    string Name,
    string Description,
    decimal Price,
    string Colour
) : IRequest<ProductDto>;
