using HttpGateway.Clients;
using HttpGateway.Models.Entities;
using HttpGateway.Models.Queries;
using HttpGateway.Models.QueryResults;
using Microsoft.AspNetCore.Mvc;

namespace HttpGateway.Controllers;

[ApiController]
[Route("api/products")]
public class ProductController : ControllerBase
{
    private readonly ProductClient _productClient;

    public ProductController(ProductClient productClient)
    {
        _productClient = productClient;
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ProductResponse>> AddProduct(
        [FromBody] ProductDto productDto,
        CancellationToken cancellationToken)
    {
        ProductResponse response = await _productClient.CreateProductAsync(productDto, cancellationToken);

        return Ok(response);
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ProductsQueryResult>> QueryProductsAsync(
        [FromQuery] ProductQuery query,
        CancellationToken cancellationToken)
    {
        IAsyncEnumerable<ProductResponse> dtos = _productClient.QueryProductsAsync(query, cancellationToken);

        return Ok(new ProductsQueryResult(await dtos.ToArrayAsync(cancellationToken: cancellationToken)));
    }
}
