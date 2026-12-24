using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateOrderRequestPaymentInformation
{
    [JsonProperty("paymentType")]
    public PaymentInformationPaymentType? PaymentType { get; set; }

    [JsonProperty("eWallet")]
    public CreateOrderRequestPaymentInformationEWallet? EWallet { get; set; }
}
