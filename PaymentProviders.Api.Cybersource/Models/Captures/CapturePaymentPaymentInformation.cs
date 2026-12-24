using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CapturePaymentPaymentInformation
{
    [JsonProperty("customer")]
    public Customer? Customer { get; set; }

    [JsonProperty("card")]
    public PaymentInformationCard? Card { get; set; }

    [JsonProperty("paymentType")]
    public CapturePaymentPaymentInformationPaymentType? PaymentType { get; set; }
}
