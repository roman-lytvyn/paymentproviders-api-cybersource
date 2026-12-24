using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePullFundsTransferResultOrderInformationAmountDetails
{
    [JsonProperty("totalAmount")]
    public string? TotalAmount { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }
}
