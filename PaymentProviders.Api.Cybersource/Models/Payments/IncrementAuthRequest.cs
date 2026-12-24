using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class IncrementAuthRequest
{
    [JsonProperty("clientReferenceInformation")]
    public IncrementAuthClientReferenceInformation? ClientReferenceInformation { get; set; }

    [JsonProperty("processingInformation")]
    public IncrementAuthProcessingInformation? ProcessingInformation { get; set; }

    [JsonProperty("orderInformation")]
    public IncrementAuthOrderInformation? OrderInformation { get; set; }

    [JsonProperty("merchantInformation")]
    public IncrementAuthMerchantInformation? MerchantInformation { get; set; }

    [JsonProperty("travelInformation")]
    public IncrementAuthTravelInformation? TravelInformation { get; set; }
}
