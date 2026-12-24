using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePullFundsRefundOrderInformation
{
    [JsonProperty("amountDetails")]
    public CreatePullFundsRefundOrderInformationAmountDetails? AmountDetails { get; set; }
}
