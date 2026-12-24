using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class UpdatePlanRequest
{
    [JsonProperty("planInformation")]
    public UpdatePlanPlanInformation? PlanInformation { get; set; }

    [JsonProperty("processingInformation")]
    public UpdatePlanProcessingInformation? ProcessingInformation { get; set; }

    [JsonProperty("orderInformation")]
    public PlansOrderInformation? OrderInformation { get; set; }
}
