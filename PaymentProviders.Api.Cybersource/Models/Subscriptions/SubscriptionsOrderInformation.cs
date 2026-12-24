using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class SubscriptionsOrderInformation
{
    [JsonProperty("amountDetails")]
    public SubscriptionsOrderInformationAmountDetails? AmountDetails { get; set; }

    [JsonProperty("billTo")]
    public SubscriptionsOrderInformationBillTo? BillTo { get; set; }
}
