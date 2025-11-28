using HttpGateway.Clients;
using HttpGateway.Models.Entities;
using HttpGateway.Models.HistoryItems;
using HttpGateway.Models.Queries;
using HttpGateway.Models.QueryResults;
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
    public async Task<ActionResult<OrderResponse>> AddOrderAsync(
        [FromBody] OrderDto orderRequest,
        CancellationToken cancellationToken)
    {
        OrderResponse response = await _orderClient.CreateOrderAsync(orderRequest, cancellationToken);

        return Ok(response);
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<OrdersQueryResult>> QueryOrdersAsync(
        [FromQuery] OrderQuery query,
        CancellationToken cancellationToken)
    {
        IAsyncEnumerable<OrderResponse> responses = _orderClient.QueryOrdersAsync(query, cancellationToken);

        return Ok(new OrdersQueryResult(await responses.ToArrayAsync()));
    }

    [HttpPost("{orderId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> AddItemAsync(
        [FromRoute] long orderId,
        [FromQuery] long productId,
        [FromQuery] int quantity,
        CancellationToken cancellationToken)
    {
        await _orderClient.AddItemAsync(orderId, productId, quantity, cancellationToken);

        return Ok();
    }

    [HttpDelete("{orderId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> RemoveItemAsync(
        [FromRoute] long orderId,
        [FromQuery] long productId,
        CancellationToken cancellationToken)
    {
        await _orderClient.RemoveItemAsync(orderId, productId, cancellationToken);

        return Ok();
    }

    [HttpPut]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> UpdateOrderStateAsync(
        [FromBody] UpdateOrderStateDto dto,
        CancellationToken cancellationToken)
    {
        await _orderClient.UpdateOrderStateAsync(dto.OrderId, dto.NewState, cancellationToken);

        return Ok();
    }

    [HttpGet("{orderId}/history")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IEnumerable<HistoryItem>>> QueryOrderHistoryAsync(
        [FromRoute] long orderId,
        [FromQuery] HistoryItemQuery query,
        CancellationToken cancellationToken)
    {
        IAsyncEnumerable<HistoryItem> items = _orderClient.QueryOrderHistoryAsync(orderId, query, cancellationToken);

        return Ok(await items.ToArrayAsync());
    }
}
