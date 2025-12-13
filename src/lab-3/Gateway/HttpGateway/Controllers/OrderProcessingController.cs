using HttpGateway.Clients;
using HttpGateway.Models.Entities;
using Microsoft.AspNetCore.Mvc;

namespace HttpGateway.Controllers;

[ApiController]
[Route("api/orders/processing")]
public class OrderProcessingController : ControllerBase
{
    private readonly OrderProcessingClient _processingClient;

    public OrderProcessingController(OrderProcessingClient processingClient)
    {
        _processingClient = processingClient;
    }

    [HttpPost("approve")]
    public async Task<ActionResult> ApproveOrder(
        [FromBody] ApproveOrderDto approveOrderDto,
        CancellationToken cancellationToken)
    {
        await _processingClient.ApproveOrder(approveOrderDto, cancellationToken);

        return Ok();
    }

    [HttpPost("packing")]
    public async Task<ActionResult> StartOrderPacking(
        [FromBody] StartOrderPackingDto dto,
        CancellationToken cancellationToken)
    {
        await _processingClient.StartOrderPacking(dto, cancellationToken);

        return Ok();
    }

    [HttpPut("packing")]
    public async Task<ActionResult> FinishOrderPacking(
        [FromBody] FinishOrderPackingDto dto,
        CancellationToken cancellationToken)
    {
        await _processingClient.FinishOrderPacking(dto, cancellationToken);

        return Ok();
    }

    [HttpPost("delivery")]
    public async Task<ActionResult> StartOrderDelivery(
        [FromBody] StartOrderDeliveryDto dto,
        CancellationToken cancellationToken)
    {
        await _processingClient.StartOrderDelivery(dto, cancellationToken);

        return Ok();
    }

    [HttpPut("delivery")]
    public async Task<ActionResult> FinishOrderDelivery(
        [FromBody] FinishOrderDeliveryDto dto,
        CancellationToken cancellationToken)
    {
        await _processingClient.FinishOrderDelivery(dto, cancellationToken);

        return Ok();
    }
}
