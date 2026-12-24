using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class ValidateAuthenticationResultsRequest
{
    [JsonProperty("clientReferenceInformation")]
    public CreateBundledDecisionManagerCaseClientReferenceInformation? ClientReferenceInformation { get; set; }

    [JsonProperty("processingInformation")]
    public PayerAuthSetupProcessingInformation? ProcessingInformation { get; set; }

    [JsonProperty("orderInformation")]
    public ValidateAuthenticationResultsOrderInformation? OrderInformation { get; set; }

    [JsonProperty("paymentInformation")]
    public ValidateAuthenticationResultsPaymentInformation? PaymentInformation { get; set; }

    [JsonProperty("consumerAuthenticationInformation")]
    public ValidateAuthenticationResultsConsumerAuthenticationInformation? ConsumerAuthenticationInformation { get; set; }

    [JsonProperty("deviceInformation")]
    public ValidateAuthenticationResultsDeviceInformation? DeviceInformation { get; set; }

    [JsonProperty("tokenInformation")]
    public CreateBundledDecisionManagerCaseTokenInformation? TokenInformation { get; set; }
}
