using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateOrderPaymentInformation
{
    [JsonProperty("paymentType")]
    public CreateOrderPaymentInformationPaymentType? PaymentType { get; set; }

    [JsonProperty("tokenizedPaymentMethod")]
    public CreateOrderPaymentInformationTokenizedPaymentMethod? TokenizedPaymentMethod { get; set; }

    [JsonProperty("industryType")]
    public string? IndustryType { get; set; }

    [JsonProperty("eWallet")]
    public CreateOrderPaymentInformationEWallet? EWallet { get; set; }
}
