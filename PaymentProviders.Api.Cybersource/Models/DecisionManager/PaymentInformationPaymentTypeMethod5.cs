using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class PaymentInformationPaymentTypeMethod5
{
    [JsonProperty("name")]
    public string? Name { get; set; }
}
