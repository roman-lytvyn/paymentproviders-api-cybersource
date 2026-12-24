using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class AddNegativePaymentInformationCard
{
    [JsonProperty("number")]
    public string? Number { get; set; }

    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("bin")]
    public string? Bin { get; set; }
}
