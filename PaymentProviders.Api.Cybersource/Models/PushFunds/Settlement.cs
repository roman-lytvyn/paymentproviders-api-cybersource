using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class Settlement
{
    [JsonProperty("responsibilityFlag")]
    public bool? ResponsibilityFlag { get; set; }

    [JsonProperty("serviceFlag")]
    public string? ServiceFlag { get; set; }
}
