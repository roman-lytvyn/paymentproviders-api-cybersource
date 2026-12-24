using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePullFundsTransferResponse
{
    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("submitTimeUtc")]
    public string? SubmitTimeUtc { get; set; }

    [JsonProperty("orderInformation")]
    public CreatePullFundsTransferResultOrderInformation? OrderInformation { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("errorInformation")]
    public CreatePullFundsTransferResultErrorInformation? ErrorInformation { get; set; }

    [JsonProperty("processorInformation")]
    public CreatePullFundsTransferResultProcessorInformation? ProcessorInformation { get; set; }

    [JsonProperty("_links")]
    public CreatePullFundsTransferResultLinks? Links { get; set; }
}
