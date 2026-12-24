using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class GetPlanResponse
{
    [JsonProperty("_links")]
    public IncrementAuthResultLinks? Links { get; set; }

    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("submitTimeUtc")]
    public string? SubmitTimeUtc { get; set; }

    [JsonProperty("planInformation")]
    public PlanInformation? PlanInformation { get; set; }

    [JsonProperty("orderInformation")]
    public PlansOrderInformation? OrderInformation { get; set; }
}
