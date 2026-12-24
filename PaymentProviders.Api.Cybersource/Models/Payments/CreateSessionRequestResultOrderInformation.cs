using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateSessionRequestResultOrderInformation
{
    [JsonProperty("amountDetails")]
    public CreateSessionRequestResultOrderInformationAmountDetails? AmountDetails { get; set; }
}
