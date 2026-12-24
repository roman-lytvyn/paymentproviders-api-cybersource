using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePullFundsReversalReversalInformation
{
    [JsonProperty("amountDetails")]
    public CreatePullFundsReversalReversalInformationAmountDetails? AmountDetails { get; set; }
}
