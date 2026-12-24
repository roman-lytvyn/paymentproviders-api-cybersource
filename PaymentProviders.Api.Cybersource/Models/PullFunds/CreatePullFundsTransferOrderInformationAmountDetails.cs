using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePullFundsTransferOrderInformationAmountDetails
{
    [JsonProperty("totalAmount")]
    public string? TotalAmount { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("serviceFee")]
    public string? ServiceFee { get; set; }

    [JsonProperty("foreignExchangeFee")]
    public string? ForeignExchangeFee { get; set; }

    [JsonProperty("surcharge")]
    public OctSurcharge? Surcharge { get; set; }
}
