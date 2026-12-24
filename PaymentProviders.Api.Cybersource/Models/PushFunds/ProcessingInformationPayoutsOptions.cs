using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class ProcessingInformationPayoutsOptions
{
    [JsonProperty("sourceCurrency")]
    public string? SourceCurrency { get; set; }

    [JsonProperty("destinationCurrency")]
    public string? DestinationCurrency { get; set; }

    [JsonProperty("sourceAmount")]
    public string? SourceAmount { get; set; }

    [JsonProperty("retrievalReferenceNumber")]
    public string? RetrievalReferenceNumber { get; set; }

    [JsonProperty("accountFundingReferenceId")]
    public string? AccountFundingReferenceId { get; set; }
}
