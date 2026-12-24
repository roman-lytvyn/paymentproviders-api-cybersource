using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateFxRatesRequest
{
    [JsonProperty("acquirerInformation")]
    public CreateFxRatesAcquirerInformation? AcquirerInformation { get; set; }

    [JsonProperty("orderInformation")]
    public CreateFxRatesOrderInformation? OrderInformation { get; set; }

    [JsonProperty("processingInformation")]
    public CreateFxRatesProcessingInformation? ProcessingInformation { get; set; }

    [JsonProperty("clientReferenceInformation")]
    public CreateFxRatesClientReferenceInformation? ClientReferenceInformation { get; set; }
}
