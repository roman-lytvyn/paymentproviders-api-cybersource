using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class PaymentAccountInformation
{
    [JsonProperty("card")]
    public PaymentAccountInformationCard? Card { get; set; }

    [JsonProperty("tokenizedCard")]
    public PaymentAccountInformationTokenizedCard? TokenizedCard { get; set; }
}
