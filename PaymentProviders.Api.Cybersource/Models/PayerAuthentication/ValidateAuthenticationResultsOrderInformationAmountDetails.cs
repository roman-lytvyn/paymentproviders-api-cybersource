using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class ValidateAuthenticationResultsOrderInformationAmountDetails
{
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("totalAmount")]
    public string? TotalAmount { get; set; }
}
