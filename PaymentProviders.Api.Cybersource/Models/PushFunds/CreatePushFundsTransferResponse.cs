using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePushFundsTransferResponse
{
    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("submitTimeUtc")]
    public string? SubmitTimeUtc { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("reconciliationId")]
    public string? ReconciliationId { get; set; }

    [JsonProperty("clientReferenceInformation")]
    public CreatePushFundsTransferResultClientReferenceInformation? ClientReferenceInformation { get; set; }

    [JsonProperty("recipientInformation")]
    public CreatePushFundsTransferResultRecipientInformation? RecipientInformation { get; set; }

    [JsonProperty("merchantInformation")]
    public CreatePushFundsTransferResultMerchantInformation? MerchantInformation { get; set; }

    [JsonProperty("errorInformation")]
    public CreatePushFundsTransferResultErrorInformation? ErrorInformation { get; set; }

    [JsonProperty("processorInformation")]
    public CreatePushFundsTransferResultProcessorInformation? ProcessorInformation { get; set; }

    [JsonProperty("orderInformation")]
    public CreatePushFundsTransferResultOrderInformation? OrderInformation { get; set; }

    [JsonProperty("paymentInformation")]
    public CreatePushFundsTransferResultPaymentInformation? PaymentInformation { get; set; }

    [JsonProperty("processingInformation")]
    public CreatePushFundsTransferResultProcessingInformation? ProcessingInformation { get; set; }

    [JsonProperty("issuerInformation")]
    public CreatePushFundsTransferResultIssuerInformation? IssuerInformation { get; set; }

    [JsonProperty("_links")]
    public CreatePushFundsTransferResultLinks? Links { get; set; }
}
