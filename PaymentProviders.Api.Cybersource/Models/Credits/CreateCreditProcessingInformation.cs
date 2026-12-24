using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateCreditProcessingInformation
{
    [JsonProperty("actionList")]
    public List<string>? ActionList { get; set; }

    [JsonProperty("actionTokenTypes")]
    public List<string>? ActionTokenTypes { get; set; }

    [JsonProperty("commerceIndicator")]
    public string? CommerceIndicator { get; set; }

    [JsonProperty("processorId")]
    public string? ProcessorId { get; set; }

    [JsonProperty("paymentSolution")]
    public string? PaymentSolution { get; set; }

    [JsonProperty("reconciliationId")]
    public string? ReconciliationId { get; set; }

    [JsonProperty("linkId")]
    public string? LinkId { get; set; }

    [JsonProperty("reportGroup")]
    public string? ReportGroup { get; set; }

    [JsonProperty("visaCheckoutId")]
    public string? VisaCheckoutId { get; set; }

    [JsonProperty("purchaseLevel")]
    public string? PurchaseLevel { get; set; }

    [JsonProperty("industryDataType")]
    public string? IndustryDataType { get; set; }

    [JsonProperty("walletType")]
    public string? WalletType { get; set; }

    [JsonProperty("nationalNetDomesticData")]
    public string? NationalNetDomesticData { get; set; }

    [JsonProperty("networkRoutingOrder")]
    public string? NetworkRoutingOrder { get; set; }

    [JsonProperty("recurringOptions")]
    public ProcessingInformationRecurringOptions? RecurringOptions { get; set; }

    [JsonProperty("bankTransferOptions")]
    public CreateCreditProcessingInformationBankTransferOptions? BankTransferOptions { get; set; }

    [JsonProperty("purchaseOptions")]
    public CreateCreditProcessingInformationPurchaseOptions? PurchaseOptions { get; set; }

    [JsonProperty("electronicBenefitsTransfer")]
    public ProcessingInformationElectronicBenefitsTransfer? ElectronicBenefitsTransfer { get; set; }

    [JsonProperty("loanOptions")]
    public LoanOptions? LoanOptions { get; set; }

    [JsonProperty("japanPaymentOptions")]
    public CreateCreditProcessingInformationJapanPaymentOptions? JapanPaymentOptions { get; set; }

    [JsonProperty("refundOptions")]
    public ProcessingInformationRefundOptions? RefundOptions { get; set; }

    [JsonProperty("merchantVerificationValue")]
    public string? MerchantVerificationValue { get; set; }

    [JsonProperty("transactionTypeIndicator")]
    public string? TransactionTypeIndicator { get; set; }
}
