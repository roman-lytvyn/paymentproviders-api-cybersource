using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateOrderRequestOrderInformation
{
    [JsonProperty("amountDetails")]
    public Order? AmountDetails { get; set; }
}
