using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Products.Application.Commands.CreateProduct;
using Products.Application.DTOs;
using Products.Application.Queries.GetAllProducts;
using Products.Application.Queries.GetProductsByColour;

namespace Products.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class ProductsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProductsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Returns all products. Optionally filter by colour using the ?colour= query parameter.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ProductDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? colour,
        CancellationToken cancellationToken)
    {
        IEnumerable<ProductDto> products = string.IsNullOrWhiteSpace(colour)
            ? await _mediator.Send(new GetAllProductsQuery(), cancellationToken)
            : await _mediator.Send(new GetProductsByColourQuery(colour), cancellationToken);

        return Ok(products);
    }

    /// <summary>
    /// Creates a new product.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ProductDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(
        [FromBody] CreateProductRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var command = new CreateProductCommand(
                request.Name,
                request.Description,
                request.Price,
                request.Colour);

            var product = await _mediator.Send(command, cancellationToken);

            return CreatedAtAction(nameof(GetAll), new { }, product);
        }
        catch (ValidationException ex)
        {
            return BadRequest(new
            {
                Message = "Validation failed.",
                Errors = ex.Errors.Select(e => e.ErrorMessage)
            });
        }
    }
}
