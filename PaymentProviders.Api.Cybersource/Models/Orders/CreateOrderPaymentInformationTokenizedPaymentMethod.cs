using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateOrderPaymentInformationTokenizedPaymentMethod
{
    [JsonProperty("description")]
    public string? Description { get; set; }

    [JsonProperty("usagePattern")]
    public string? UsagePattern { get; set; }

    [JsonProperty("usageType")]
    public string? UsageType { get; set; }

    [JsonProperty("allowMultipleTokens")]
    public string? AllowMultipleTokens { get; set; }
}
