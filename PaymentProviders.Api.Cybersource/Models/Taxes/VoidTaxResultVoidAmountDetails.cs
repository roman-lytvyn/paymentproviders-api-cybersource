using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class VoidTaxResultVoidAmountDetails
{
    [JsonProperty("voidAmount")]
    public string? VoidAmount { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }
}
