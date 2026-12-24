using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class ResponseInsights
{
    [JsonProperty("category")]
    public string? Category { get; set; }

    [JsonProperty("categoryCode")]
    public string? CategoryCode { get; set; }

    [JsonProperty("processorRawName")]
    public string? ProcessorRawName { get; set; }
}
