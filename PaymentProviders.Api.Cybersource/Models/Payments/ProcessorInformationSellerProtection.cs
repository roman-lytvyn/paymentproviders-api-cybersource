using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class ProcessorInformationSellerProtection
{
    [JsonProperty("eligibilty")]
    public string? Eligibilty { get; set; }

    [JsonProperty("type")]
    public string? Type { get; set; }
}
