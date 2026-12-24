using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CapturePaymentProcessorInformation
{
    [JsonProperty("network")]
    public Network? Network { get; set; }

    [JsonProperty("responseSourceCode")]
    public string? ResponseSourceCode { get; set; }

    [JsonProperty("supplementaryTransactionData")]
    public string? SupplementaryTransactionData { get; set; }

    [JsonProperty("cedpVerifiedIndicator")]
    public string? CedpVerifiedIndicator { get; set; }
}
