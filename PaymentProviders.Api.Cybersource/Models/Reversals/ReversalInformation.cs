using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class ReversalInformation
{
    [JsonProperty("amountDetails")]
    public ReversalInformationAmountDetails? AmountDetails { get; set; }

    [JsonProperty("reason")]
    public string? Reason { get; set; }
}
