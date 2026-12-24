using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateOrderSenderInformationAccount
{
    [JsonProperty("number")]
    public string? Number { get; set; }
}
