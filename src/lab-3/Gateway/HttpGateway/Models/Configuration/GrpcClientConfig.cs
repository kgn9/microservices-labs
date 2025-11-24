namespace HttpGateway.Models.Configuration;

public record class GrpcClientConfig
{
    public string Address { get; set; } = string.Empty;

    public string ProcessingServiceAddress { get; set; } = string.Empty;
}
