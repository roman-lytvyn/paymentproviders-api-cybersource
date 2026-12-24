using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateOfferPaymentInformationCard
{
    [JsonProperty("number")]
    public string? Number { get; set; }
}
