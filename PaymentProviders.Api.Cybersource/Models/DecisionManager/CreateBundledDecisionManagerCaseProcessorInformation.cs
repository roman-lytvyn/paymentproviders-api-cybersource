using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateBundledDecisionManagerCaseProcessorInformation
{
    [JsonProperty("avs")]
    public CreateBundledDecisionManagerCaseProcessorInformationAvs? Avs { get; set; }

    [JsonProperty("cardVerification")]
    public CreateBundledDecisionManagerCaseProcessorInformationCardVerification? CardVerification { get; set; }
}
