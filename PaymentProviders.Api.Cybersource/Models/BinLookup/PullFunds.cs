using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class PullFunds
{
    [JsonProperty("domesticParticipant")]
    public string? DomesticParticipant { get; set; }

    [JsonProperty("crossBorderParticipant")]
    public string? CrossBorderParticipant { get; set; }
}
