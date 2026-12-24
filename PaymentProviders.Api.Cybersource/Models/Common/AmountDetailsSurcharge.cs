using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class AmountDetailsSurcharge
{
    [JsonProperty("amount")]
    public string? Amount { get; set; }
}
