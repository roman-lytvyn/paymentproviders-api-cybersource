using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePushFundsTransferResultOrderInformation
{
    [JsonProperty("amountDetails")]
    public CreatePushFundsTransferResultOrderInformationAmountDetails? AmountDetails { get; set; }
}
