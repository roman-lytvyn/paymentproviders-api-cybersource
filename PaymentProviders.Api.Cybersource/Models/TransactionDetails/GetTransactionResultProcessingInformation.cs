using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class GetTransactionResultProcessingInformation
{
    [JsonProperty("binSource")]
    public string? BinSource { get; set; }

    [JsonProperty("industryDataType")]
    public string? IndustryDataType { get; set; }

    [JsonProperty("paymentSolution")]
    public string? PaymentSolution { get; set; }

    [JsonProperty("commerceIndicator")]
    public string? CommerceIndicator { get; set; }

    [JsonProperty("commerceIndicatorLabel")]
    public string? CommerceIndicatorLabel { get; set; }

    [JsonProperty("businessApplicationId")]
    public string? BusinessApplicationId { get; set; }

    [JsonProperty("authorizationOptions")]
    public GetTransactionResultProcessingInformationAuthorizationOptions? AuthorizationOptions { get; set; }

    [JsonProperty("bankTransferOptions")]
    public GetTransactionResultProcessingInformationBankTransferOptions? BankTransferOptions { get; set; }

    [JsonProperty("captureOptions")]
    public GetTransactionResultProcessingInformationCaptureOptions? CaptureOptions { get; set; }

    [JsonProperty("reconciliationId")]
    public string? ReconciliationId { get; set; }

    [JsonProperty("japanPaymentOptions")]
    public GetTransactionResultProcessingInformationJapanPaymentOptions? JapanPaymentOptions { get; set; }

    [JsonProperty("validationLevel")]
    public long? ValidationLevel { get; set; }
}
