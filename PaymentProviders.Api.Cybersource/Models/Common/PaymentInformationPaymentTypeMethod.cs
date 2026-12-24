using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class PaymentInformationPaymentTypeMethod
{
    [JsonProperty("name")]
    public string? Name { get; set; }
}
