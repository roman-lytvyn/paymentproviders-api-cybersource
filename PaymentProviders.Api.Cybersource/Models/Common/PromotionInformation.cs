using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class PromotionInformation
{
    [JsonProperty("additionalCode")]
    public string? AdditionalCode { get; set; }

    [JsonProperty("code")]
    public string? Code { get; set; }
}
