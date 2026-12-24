using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class SubscriptionsClientReferenceInformation
{
    [JsonProperty("code")]
    public string? Code { get; set; }
}
