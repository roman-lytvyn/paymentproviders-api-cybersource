using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateBundledDecisionManagerCaseProcessingInformationAuthorizationOptions
{
    [JsonProperty("aftIndicator")]
    public bool? AftIndicator { get; set; }
}
