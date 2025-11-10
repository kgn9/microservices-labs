namespace HttpGateway.Models;

public record class HistoryOrderCreatedDto(string CreateBy) : IHistoryItemDto;
