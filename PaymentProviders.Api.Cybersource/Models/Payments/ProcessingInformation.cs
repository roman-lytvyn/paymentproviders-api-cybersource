using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class ProcessingInformation
{
    [JsonProperty("actionList")]
    public List<string>? ActionList { get; set; }

    [JsonProperty("enableEscrowOption")]
    public bool? EnableEscrowOption { get; set; }

    [JsonProperty("actionTokenTypes")]
    public List<string>? ActionTokenTypes { get; set; }

    [JsonProperty("binSource")]
    public string? BinSource { get; set; }

    [JsonProperty("capture")]
    public bool? Capture { get; set; }

    [JsonProperty("processorId")]
    public string? ProcessorId { get; set; }

    [JsonProperty("businessApplicationId")]
    public string? BusinessApplicationId { get; set; }

    [JsonProperty("commerceIndicator")]
    public string? CommerceIndicator { get; set; }

    [JsonProperty("commerceIndicatorLabel")]
    public string? CommerceIndicatorLabel { get; set; }

    [JsonProperty("paymentSolution")]
    public string? PaymentSolution { get; set; }

    [JsonProperty("reconciliationId")]
    public string? ReconciliationId { get; set; }

    [JsonProperty("linkId")]
    public string? LinkId { get; set; }

    [JsonProperty("purchaseLevel")]
    public string? PurchaseLevel { get; set; }

    [JsonProperty("transactionTimeout")]
    public long? TransactionTimeout { get; set; }

    [JsonProperty("intentsId")]
    public string? IntentsId { get; set; }

    [JsonProperty("reportGroup")]
    public string? ReportGroup { get; set; }

    [JsonProperty("visaCheckoutId")]
    public string? VisaCheckoutId { get; set; }

    [JsonProperty("industryDataType")]
    public string? IndustryDataType { get; set; }

    [JsonProperty("authorizationOptions")]
    public AuthorizationOptions? AuthorizationOptions { get; set; }

    [JsonProperty("cardVerification")]
    public CardVerification? CardVerification { get; set; }

    [JsonProperty("captureOptions")]
    public CaptureOptions? CaptureOptions { get; set; }

    [JsonProperty("recurringOptions")]
    public RecurringOptions? RecurringOptions { get; set; }

    [JsonProperty("bankTransferOptions")]
    public BankTransferOptions? BankTransferOptions { get; set; }

    [JsonProperty("purchaseOptions")]
    public PurchaseOptions? PurchaseOptions { get; set; }

    [JsonProperty("electronicBenefitsTransfer")]
    public ElectronicBenefitsTransfer? ElectronicBenefitsTransfer { get; set; }

    [JsonProperty("loanOptions")]
    public LoanOptions? LoanOptions { get; set; }

    [JsonProperty("walletType")]
    public string? WalletType { get; set; }

    [JsonProperty("nationalNetDomesticData")]
    public string? NationalNetDomesticData { get; set; }

    [JsonProperty("merchantVerificationValue")]
    public string? MerchantVerificationValue { get; set; }

    [JsonProperty("japanPaymentOptions")]
    public JapanPaymentOptions? JapanPaymentOptions { get; set; }

    [JsonProperty("mobileRemotePaymentType")]
    public string? MobileRemotePaymentType { get; set; }

    [JsonProperty("extendedCreditTotalCount")]
    public string? ExtendedCreditTotalCount { get; set; }

    [JsonProperty("networkRoutingOrder")]
    public string? NetworkRoutingOrder { get; set; }

    [JsonProperty("payByPointsIndicator")]
    public bool? PayByPointsIndicator { get; set; }

    [JsonProperty("timeout")]
    public long? Timeout { get; set; }

    [JsonProperty("isReturnAuthRecordEnabled")]
    public bool? IsReturnAuthRecordEnabled { get; set; }

    [JsonProperty("networkPartnerId")]
    public string? NetworkPartnerId { get; set; }

    [JsonProperty("paymentType")]
    public string? PaymentType { get; set; }

    [JsonProperty("enablerId")]
    public string? EnablerId { get; set; }

    [JsonProperty("processingInstruction")]
    public string? ProcessingInstruction { get; set; }

    [JsonProperty("transactionTypeIndicator")]
    public string? TransactionTypeIndicator { get; set; }

    [JsonProperty("purposeOfPayment")]
    public string? PurposeOfPayment { get; set; }

    [JsonProperty("languageCode")]
    public string? LanguageCode { get; set; }

    [JsonProperty("originalPaymentId")]
    public string? OriginalPaymentId { get; set; }

    [JsonProperty("amexIndirectModelType")]
    public string? AmexIndirectModelType { get; set; }

    [JsonProperty("walletTransactionIntent")]
    public decimal? WalletTransactionIntent { get; set; }

    [JsonProperty("destinationType")]
    public decimal? DestinationType { get; set; }

    [JsonProperty("programIndicators")]
    public ProgramIndicators? ProgramIndicators { get; set; }

    [JsonProperty("inquiryType")]
    public string? InquiryType { get; set; }

    [JsonProperty("preAuthStatus")]
    public string? PreAuthStatus { get; set; }

    [JsonProperty("preAuthResponseCode")]
    public string? PreAuthResponseCode { get; set; }
}
