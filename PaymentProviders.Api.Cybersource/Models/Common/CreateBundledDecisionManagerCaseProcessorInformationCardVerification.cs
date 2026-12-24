using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateBundledDecisionManagerCaseProcessorInformationCardVerification
{
    [JsonProperty("resultCode")]
    public string? ResultCode { get; set; }
}
