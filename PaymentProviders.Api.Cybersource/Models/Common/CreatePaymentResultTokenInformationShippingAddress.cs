using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePaymentResultTokenInformationShippingAddress
{
    [JsonProperty("id")]
    public string? Id { get; set; }
}
