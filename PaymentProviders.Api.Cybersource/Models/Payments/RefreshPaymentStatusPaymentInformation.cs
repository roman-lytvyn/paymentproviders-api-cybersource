using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class RefreshPaymentStatusPaymentInformation
{
    [JsonProperty("customer")]
    public PaymentInformationCustomer? Customer { get; set; }

    [JsonProperty("paymentType")]
    public RefreshPaymentStatusPaymentInformationPaymentType? PaymentType { get; set; }
}
