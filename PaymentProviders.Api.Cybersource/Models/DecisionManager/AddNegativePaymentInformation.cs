using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class AddNegativePaymentInformation
{
    [JsonProperty("card")]
    public AddNegativePaymentInformationCard? Card { get; set; }

    [JsonProperty("bank")]
    public AddNegativePaymentInformationBank? Bank { get; set; }
}
