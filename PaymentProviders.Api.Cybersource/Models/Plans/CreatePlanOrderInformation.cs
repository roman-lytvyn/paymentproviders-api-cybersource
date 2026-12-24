using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePlanOrderInformation
{
    [JsonProperty("amountDetails")]
    public CreatePlanOrderInformationAmountDetails? AmountDetails { get; set; }
}
