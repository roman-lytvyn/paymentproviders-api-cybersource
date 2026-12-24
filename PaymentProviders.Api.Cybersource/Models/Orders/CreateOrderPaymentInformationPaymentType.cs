using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateOrderPaymentInformationPaymentType
{
    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("method")]
    public PaymentInformationPaymentTypeMethod4? Method { get; set; }
}
