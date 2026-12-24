using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePullFundsReversalReversalInformationAmountDetails
{
    [JsonProperty("totalAmount")]
    public string? TotalAmount { get; set; }
}
