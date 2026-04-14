using MediatR;
using Products.Application.DTOs;

namespace Products.Application.Queries.GetAllProducts;

public sealed record GetAllProductsQuery : IRequest<IEnumerable<ProductDto>>;
