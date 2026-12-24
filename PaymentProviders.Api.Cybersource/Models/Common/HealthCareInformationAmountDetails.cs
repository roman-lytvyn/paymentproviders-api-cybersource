using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class HealthCareInformationAmountDetails
{
    [JsonProperty("amountType")]
    public string? AmountType { get; set; }

    [JsonProperty("amount")]
    public string? Amount { get; set; }
}
