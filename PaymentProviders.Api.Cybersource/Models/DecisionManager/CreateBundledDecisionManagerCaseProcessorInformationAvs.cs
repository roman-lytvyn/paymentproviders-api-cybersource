using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateBundledDecisionManagerCaseProcessorInformationAvs
{
    [JsonProperty("code")]
    public string? Code { get; set; }
}
