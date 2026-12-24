using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class RefundPaymentPointOfSaleInformationEmv
{
    [JsonProperty("tags")]
    public string? Tags { get; set; }

    [JsonProperty("fallback")]
    public bool? Fallback { get; set; }
}
