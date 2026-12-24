using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateFxRatesResponse
{
    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("submitTimeStampUtc")]
    public string? SubmitTimeStampUtc { get; set; }

    [JsonProperty("orderInformation")]
    public CreateFxRatesResultOrderInformation? OrderInformation { get; set; }

    [JsonProperty("errorInformation")]
    public CreateFxRatesResultErrorInformation? ErrorInformation { get; set; }

    [JsonProperty("processorInformation")]
    public CreateFxRatesResultProcessorInformation? ProcessorInformation { get; set; }

    [JsonProperty("processingInformation")]
    public CreateFxRatesResultProcessingInformation? ProcessingInformation { get; set; }
}
