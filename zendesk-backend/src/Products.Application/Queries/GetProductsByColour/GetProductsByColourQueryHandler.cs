using MediatR;
using Products.Application.DTOs;
using Products.Core.Interfaces;

namespace Products.Application.Queries.GetProductsByColour;

public sealed class GetProductsByColourQueryHandler
    : IRequestHandler<GetProductsByColourQuery, IEnumerable<ProductDto>>
{
    private readonly IProductRepository _repository;

    public GetProductsByColourQueryHandler(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<ProductDto>> Handle(
        GetProductsByColourQuery request,
        CancellationToken cancellationToken)
    {
        var products = await _repository.GetByColourAsync(request.Colour, cancellationToken);

        return products.Select(p => new ProductDto(
            p.Id, p.Name, p.Description, p.Price, p.Colour.Value, p.CreatedAt));
    }
}
