using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateSessionRequestResultPaymentInformation
{
    [JsonProperty("eWallet")]
    public CreateSessionRequestResultPaymentInformationEWallet? EWallet { get; set; }
}
