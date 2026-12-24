using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class RefreshPaymentStatusResultPaymentInformation
{
    [JsonProperty("paymentType")]
    public RefreshPaymentStatusResultPaymentInformationPaymentType? PaymentType { get; set; }

    [JsonProperty("eWallet")]
    public RefreshPaymentStatusResultPaymentInformationEWallet? EWallet { get; set; }

    [JsonProperty("customer")]
    public PaymentInformationCustomer? Customer { get; set; }

    [JsonProperty("bank")]
    public RefreshPaymentStatusResultPaymentInformationBank? Bank { get; set; }
}
