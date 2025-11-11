using HttpGateway.Clients;
using HttpGateway.Models.Entities;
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
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ProductDto>> AddProduct(
        [FromBody] ProductDto productDto)
    {
        productDto = await _productClient.CreateProductAsync(productDto);

        return Ok(productDto);
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ProductsQueryResult>> QueryProductsAsync([FromQuery] int pageSize)
    {
        IAsyncEnumerable<ProductDto> dtos = _productClient.QueryProductsAsync(pageSize);

        return Ok(new ProductsQueryResult(await dtos.ToArrayAsync()));
    }
}
