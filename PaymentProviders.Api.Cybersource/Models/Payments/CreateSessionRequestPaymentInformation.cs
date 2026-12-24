using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateSessionRequestPaymentInformation
{
    [JsonProperty("card")]
    public CreateSessionRequestPaymentInformationCard? Card { get; set; }

    [JsonProperty("bank")]
    public CreateSessionRequestPaymentInformationBank? Bank { get; set; }

    [JsonProperty("eWallet")]
    public CreateSessionRequestPaymentInformationEWallet? EWallet { get; set; }

    [JsonProperty("options")]
    public PaymentInformationOptions? Options { get; set; }

    [JsonProperty("paymentType")]
    public PaymentType? PaymentType { get; set; }
}
