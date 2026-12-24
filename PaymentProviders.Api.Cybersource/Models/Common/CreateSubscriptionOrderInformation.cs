using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateSubscriptionOrderInformation
{
    [JsonProperty("amountDetails")]
    public SubscriptionsOrderInformationAmountDetails? AmountDetails { get; set; }
}
