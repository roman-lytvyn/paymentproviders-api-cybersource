using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateBundledDecisionManagerCaseResultOrderInformationAmountDetails
{
    [JsonProperty("currency")]
    public string? Currency { get; set; }
}
