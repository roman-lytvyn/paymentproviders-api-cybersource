using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePullFundsTransferResultOrderInformation
{
    [JsonProperty("amountDetails")]
    public CreatePullFundsTransferResultOrderInformationAmountDetails? AmountDetails { get; set; }
}
