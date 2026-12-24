using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CapturePaymentPaymentInformationPaymentType
{
    [JsonProperty("method")]
    public PaymentInformationPaymentTypeMethod? Method { get; set; }
}
