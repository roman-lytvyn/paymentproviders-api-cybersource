using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class UpdateOrderResponse
{
    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("processorInformation")]
    public CreateOrderResultProcessorInformation? ProcessorInformation { get; set; }
}
