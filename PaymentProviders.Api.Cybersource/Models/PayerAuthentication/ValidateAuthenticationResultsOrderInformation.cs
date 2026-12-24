using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class ValidateAuthenticationResultsOrderInformation
{
    [JsonProperty("amountDetails")]
    public ValidateAuthenticationResultsOrderInformationAmountDetails? AmountDetails { get; set; }
}
