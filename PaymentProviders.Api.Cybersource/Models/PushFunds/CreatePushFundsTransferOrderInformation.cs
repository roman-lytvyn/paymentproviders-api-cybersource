using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePushFundsTransferOrderInformation
{
    [JsonProperty("amountDetails")]
    public CreatePushFundsTransferOrderInformationAmountDetails? AmountDetails { get; set; }
}
