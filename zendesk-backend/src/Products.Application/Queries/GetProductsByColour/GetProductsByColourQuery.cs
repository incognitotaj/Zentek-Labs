using MediatR;
using Products.Application.DTOs;

namespace Products.Application.Queries.GetProductsByColour;

public sealed record GetProductsByColourQuery(string Colour) : IRequest<IEnumerable<ProductDto>>;
