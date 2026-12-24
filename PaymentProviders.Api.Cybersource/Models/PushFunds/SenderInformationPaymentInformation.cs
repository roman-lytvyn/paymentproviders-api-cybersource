using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class SenderInformationPaymentInformation
{
    [JsonProperty("card")]
    public SenderInformationPaymentInformationCard? Card { get; set; }
}
