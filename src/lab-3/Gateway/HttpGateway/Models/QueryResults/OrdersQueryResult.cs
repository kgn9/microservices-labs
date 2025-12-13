using HttpGateway.Models.Entities;

namespace HttpGateway.Models.QueryResults;

public record class OrdersQueryResult(IEnumerable<OrderResponse> Orders);
