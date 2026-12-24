using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateOrderBuyerInformation
{
    [JsonProperty("language")]
    public string? Language { get; set; }
}
