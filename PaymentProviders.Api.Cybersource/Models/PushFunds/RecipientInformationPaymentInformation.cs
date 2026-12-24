using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class RecipientInformationPaymentInformation
{
    [JsonProperty("card")]
    public RecipientInformationPaymentInformationCard? Card { get; set; }
}
