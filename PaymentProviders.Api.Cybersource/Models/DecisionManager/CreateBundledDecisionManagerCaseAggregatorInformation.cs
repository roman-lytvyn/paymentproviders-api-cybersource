using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateBundledDecisionManagerCaseAggregatorInformation
{
    [JsonProperty("serviceProvidername")]
    public string? ServiceProvidername { get; set; }
}
