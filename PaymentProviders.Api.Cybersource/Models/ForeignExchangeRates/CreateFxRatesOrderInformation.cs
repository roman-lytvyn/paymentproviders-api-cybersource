using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateFxRatesOrderInformation
{
    [JsonProperty("amountDetails")]
    public CreateFxRatesOrderInformationAmountDetails? AmountDetails { get; set; }
}
