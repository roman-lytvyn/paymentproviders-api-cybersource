using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePullFundsRefundResponse
{
    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("submitTimeUtc")]
    public string? SubmitTimeUtc { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("errorInformation")]
    public CreatePullFundsReversalResultErrorInformation? ErrorInformation { get; set; }

    [JsonProperty("processorInformation")]
    public CreatePullFundsRefundResultProcessorInformation? ProcessorInformation { get; set; }

    [JsonProperty("_links")]
    public CreatePullFundsRefundResultLinks? Links { get; set; }
}
