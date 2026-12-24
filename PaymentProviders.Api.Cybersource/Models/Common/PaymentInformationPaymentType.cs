using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class PaymentInformationPaymentType
{
    [JsonProperty("method")]
    public PaymentTypeMethod? Method { get; set; }
}
