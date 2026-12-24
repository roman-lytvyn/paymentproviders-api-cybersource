using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class AddNegativeRiskInformation
{
    [JsonProperty("markingDetails")]
    public MarkingDetails? MarkingDetails { get; set; }
}
