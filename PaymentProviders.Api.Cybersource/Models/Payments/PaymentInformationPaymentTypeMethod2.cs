using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class PaymentInformationPaymentTypeMethod2
{
    [JsonProperty("type")]
    public string? Type { get; set; }
}
