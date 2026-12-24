using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePlanRequest
{
    [JsonProperty("planInformation")]
    public CreatePlanPlanInformation? PlanInformation { get; set; }

    [JsonProperty("orderInformation")]
    public CreatePlanOrderInformation? OrderInformation { get; set; }
}
