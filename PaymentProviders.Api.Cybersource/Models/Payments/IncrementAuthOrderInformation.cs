using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class IncrementAuthOrderInformation
{
    [JsonProperty("amountDetails")]
    public IncrementAuthOrderInformationAmountDetails? AmountDetails { get; set; }
}
