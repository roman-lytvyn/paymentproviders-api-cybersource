using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateOfferPaymentInformation
{
    [JsonProperty("card")]
    public CreateOfferPaymentInformationCard? Card { get; set; }
}
