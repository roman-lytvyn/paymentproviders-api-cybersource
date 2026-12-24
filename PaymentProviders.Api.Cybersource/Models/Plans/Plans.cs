using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class Plans
{
    [JsonProperty("_links")]
    public IncrementAuthResultLinks? Links { get; set; }

    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("planInformation")]
    public PlanInformation? PlanInformation { get; set; }

    [JsonProperty("orderInformation")]
    public PlansOrderInformation? OrderInformation { get; set; }
}
