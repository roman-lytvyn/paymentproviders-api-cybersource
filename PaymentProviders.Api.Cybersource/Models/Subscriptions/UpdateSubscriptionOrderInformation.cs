using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class UpdateSubscriptionOrderInformation
{
    [JsonProperty("amountDetails")]
    public UpdateSubscriptionOrderInformationAmountDetails? AmountDetails { get; set; }
}
