using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class OctCreatePaymentResultRecipientInformation
{
    [JsonProperty("card")]
    public RecipientInformationCard? Card { get; set; }
}
