using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateOfferResultClientReferenceInformation
{
    [JsonProperty("code")]
    public string? Code { get; set; }
}
