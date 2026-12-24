using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class IncrementAuthOrderInformationAmountDetails
{
    [JsonProperty("additionalAmount")]
    public string? AdditionalAmount { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }
}
