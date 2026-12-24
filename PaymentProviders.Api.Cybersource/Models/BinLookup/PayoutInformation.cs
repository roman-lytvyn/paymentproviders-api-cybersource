using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class PayoutInformation
{
    [JsonProperty("pushFunds")]
    public PushFunds? PushFunds { get; set; }

    [JsonProperty("pullFunds")]
    public PullFunds? PullFunds { get; set; }

    [JsonProperty("geoRestrictionIndicator")]
    public string? GeoRestrictionIndicator { get; set; }
}
