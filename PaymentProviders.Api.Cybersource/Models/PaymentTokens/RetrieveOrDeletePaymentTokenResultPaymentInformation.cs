using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class RetrieveOrDeletePaymentTokenResultPaymentInformation
{
    [JsonProperty("tokenizedPaymentMethod")]
    public RetrieveOrDeletePaymentTokenResultPaymentInformationTokenizedPaymentMethod? TokenizedPaymentMethod { get; set; }

    [JsonProperty("eWallet")]
    public RetrieveOrDeletePaymentTokenResultPaymentInformationEWallet? EWallet { get; set; }
}
