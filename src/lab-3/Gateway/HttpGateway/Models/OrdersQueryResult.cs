namespace HttpGateway.Models;

public record class OrdersQueryResult(IEnumerable<OrderDto> Orders);
