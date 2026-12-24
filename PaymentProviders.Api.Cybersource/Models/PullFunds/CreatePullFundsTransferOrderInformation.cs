using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePullFundsTransferOrderInformation
{
    [JsonProperty("amountDetails")]
    public CreatePullFundsTransferOrderInformationAmountDetails? AmountDetails { get; set; }

    [JsonProperty("isCryptoCurrencyPurchase")]
    public string? IsCryptoCurrencyPurchase { get; set; }
}
