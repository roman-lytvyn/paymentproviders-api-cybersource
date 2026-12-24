using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CapturePaymentAggregatorInformation
{
    [JsonProperty("aggregatorId")]
    public string? AggregatorId { get; set; }

    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("subMerchant")]
    public AggregatorInformationSubMerchant? SubMerchant { get; set; }
}
