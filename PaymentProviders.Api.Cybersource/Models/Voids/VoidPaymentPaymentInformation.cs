using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class VoidPaymentPaymentInformation
{
    [JsonProperty("paymentType")]
    public RefundPaymentPaymentInformationPaymentType? PaymentType { get; set; }
}
