using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePaymentResultProcessingInformation
{
    [JsonProperty("bankTransferOptions")]
    public ProcessingInformationBankTransferOptions? BankTransferOptions { get; set; }

    [JsonProperty("paymentSolution")]
    public string? PaymentSolution { get; set; }

    [JsonProperty("enhancedDataEnabled")]
    public bool? EnhancedDataEnabled { get; set; }

    [JsonProperty("digitalServiceIndicator")]
    public string? DigitalServiceIndicator { get; set; }

    [JsonProperty("captureOptions")]
    public ProcessingInformationCaptureOptions? CaptureOptions { get; set; }

    [JsonProperty("authorizationOptions")]
    public ProcessingInformationAuthorizationOptions? AuthorizationOptions { get; set; }

    [JsonProperty("purchaseOptions")]
    public ProcessingInformationPurchaseOptions? PurchaseOptions { get; set; }
}
