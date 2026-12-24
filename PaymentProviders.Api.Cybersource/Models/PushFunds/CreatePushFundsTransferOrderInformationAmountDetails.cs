using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePushFundsTransferOrderInformationAmountDetails
{
    [JsonProperty("totalAmount")]
    public string? TotalAmount { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("sourceCurrency")]
    public string? SourceCurrency { get; set; }

    [JsonProperty("destinationCurrency")]
    public string? DestinationCurrency { get; set; }

    [JsonProperty("surcharge")]
    public OctSurcharge? Surcharge { get; set; }
}
