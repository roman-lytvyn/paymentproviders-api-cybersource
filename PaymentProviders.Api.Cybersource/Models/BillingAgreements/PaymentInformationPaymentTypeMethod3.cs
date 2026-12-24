using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class PaymentInformationPaymentTypeMethod3
{
    [JsonProperty("name")]
    public string? Name { get; set; }
}
