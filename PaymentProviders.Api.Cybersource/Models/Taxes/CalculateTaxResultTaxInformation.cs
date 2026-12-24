using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CalculateTaxResultTaxInformation
{
    [JsonProperty("commitIndicator")]
    public bool? CommitIndicator { get; set; }

    [JsonProperty("refundIndicator")]
    public bool? RefundIndicator { get; set; }
}
