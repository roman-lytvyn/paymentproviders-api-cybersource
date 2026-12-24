using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateFxRatesResultOrderInformation
{
    [JsonProperty("amountDetails")]
    public CreateFxRatesResultOrderInformationAmountDetails? AmountDetails { get; set; }
}
