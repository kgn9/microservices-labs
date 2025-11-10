using HttpGateway.Clients;
using HttpGateway.Models;
using Microsoft.AspNetCore.Mvc;

namespace HttpGateway.Controllers;

[ApiController]
[Route("api/orders")]
public class OrderController : ControllerBase
{
    private readonly OrderClient _orderClient;

    public OrderController(OrderClient orderClient)
    {
        _orderClient = orderClient;
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<OrderDto>> AddOrderAsync(
        [FromBody] OrderDto orderDto)
    {
        orderDto = await _orderClient.CreateOrderAsync(orderDto);

        return Ok(orderDto);
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public ActionResult<OrdersQueryResult> QueryOrdersAsync(
        [FromQuery] int pageSize)
    {
        IAsyncEnumerable<OrderDto> dtos = _orderClient.QueryOrdersAsync(pageSize);

        return Ok(new OrdersQueryResult(dtos.ToBlockingEnumerable()));
    }

    [HttpPost("/{orderId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> AddItemAsync(
        [FromRoute] long orderId,
        [FromQuery] long productId)
    {
        await _orderClient.AddItemAsync(orderId, productId);

        return Ok();
    }

    [HttpDelete("/{orderId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> RemoveItemAsync(
        [FromRoute] long orderId,
        [FromQuery] long productId)
    {
        await _orderClient.RemoveItemAsync(orderId, productId);

        return Ok();
    }

    [HttpPut]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> UpdateOrderStateAsync(
        [FromBody] UpdateOrderStateDto dto)
    {
        await _orderClient.UpdateOrderStateAsync(dto.OrderId, dto.NewState);

        return Ok();
    }

    [HttpGet("/{orderId}/history")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public ActionResult<HistoryQueryResult> QueryOrderHistoryAsync(
        [FromRoute] long orderId,
        [FromQuery] int pageSize)
    {
        IAsyncEnumerable<IHistoryItemDto> items = _orderClient.QueryOrderHistoryAsync(orderId, pageSize);

        return Ok(new HistoryQueryResult(items.ToBlockingEnumerable()));
    }
}
