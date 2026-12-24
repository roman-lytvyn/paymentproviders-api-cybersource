using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class PlansOrderInformation
{
    [JsonProperty("amountDetails")]
    public PlansOrderInformationAmountDetails? AmountDetails { get; set; }
}
