namespace HttpGateway.Models.HistoryItems;

public record class HistoryOrderCreatedDto(string CreateBy) : IHistoryItemDto;
