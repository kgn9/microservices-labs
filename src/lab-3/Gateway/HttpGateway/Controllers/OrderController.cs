using HttpGateway.Clients;
using HttpGateway.Models.Entities;
using HttpGateway.Models.HistoryItems;
using HttpGateway.Models.QueryResults;
using Microsoft.AspNetCore.Mvc;

namespace HttpGateway.Controllers;

[ApiController]
[Route("api/orders")]
public class OrderController : ControllerBase
{
    private readonly OrderClient _orderClient;
    private readonly ILogger<OrderController> _logger;

    public OrderController(OrderClient orderClient, ILogger<OrderController> logger)
    {
        _orderClient = orderClient;
        _logger = logger;
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<OrderDto>> AddOrderAsync(
        [FromBody] OrderDto orderDto)
    {
        orderDto = await _orderClient.CreateOrderAsync(orderDto);

        return Ok(orderDto);
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<OrdersQueryResult>> QueryOrdersAsync(
        [FromQuery] int pageSize)
    {
        IAsyncEnumerable<OrderDto> dtos = _orderClient.QueryOrdersAsync(pageSize);

        return Ok(new OrdersQueryResult(await dtos.ToArrayAsync()));
    }

    [HttpPost("/{orderId}")]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> AddItemAsync(
        [FromRoute] long orderId,
        [FromQuery] long productId)
    {
        await _orderClient.AddItemAsync(orderId, productId);

        return Ok();
    }

    [HttpDelete("/{orderId}")]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> RemoveItemAsync(
        [FromRoute] long orderId,
        [FromQuery] long productId)
    {
        await _orderClient.RemoveItemAsync(orderId, productId);

        return Ok();
    }

    [HttpPut]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> UpdateOrderStateAsync(
        [FromBody] UpdateOrderStateDto dto)
    {
        await _orderClient.UpdateOrderStateAsync(dto.OrderId, dto.NewState);

        return Ok();
    }

    [HttpGet("/{orderId}/history")]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<HistoryQueryResult>> QueryOrderHistoryAsync(
        [FromRoute] long orderId,
        [FromQuery] int pageSize)
    {
        IAsyncEnumerable<IHistoryItemDto> items = _orderClient.QueryOrderHistoryAsync(orderId, pageSize);

        return Ok(new HistoryQueryResult(await items.ToArrayAsync()));
    }

    [HttpGet("message")]
    public ActionResult<string> TestMessage([FromQuery] string message)
    {
        _logger.LogInformation("TestMessage called");

        return Ok(_orderClient.TestMessage(message));
    }
}
