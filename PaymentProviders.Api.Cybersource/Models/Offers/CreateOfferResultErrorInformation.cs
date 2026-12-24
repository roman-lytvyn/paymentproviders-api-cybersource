using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateOfferResultErrorInformation
{
    [JsonProperty("reason")]
    public string? Reason { get; set; }

    [JsonProperty("message")]
    public string? Message { get; set; }
}
