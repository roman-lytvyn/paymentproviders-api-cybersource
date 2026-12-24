using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateBundledDecisionManagerCaseResultOrderInformation
{
    [JsonProperty("amountDetails")]
    public CreateBundledDecisionManagerCaseResultOrderInformationAmountDetails? AmountDetails { get; set; }
}
