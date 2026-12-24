using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class RefundPaymentProcessingInformation
{
    [JsonProperty("actionList")]
    public List<string>? ActionList { get; set; }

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

    [JsonProperty("recurringOptions")]
    public ProcessingInformationRecurringOptions? RecurringOptions { get; set; }

    [JsonProperty("industryDataType")]
    public string? IndustryDataType { get; set; }

    [JsonProperty("paymentType")]
    public string? PaymentType { get; set; }

    [JsonProperty("refundOptions")]
    public RefundOptions? RefundOptions { get; set; }

    [JsonProperty("transactionTypeIndicator")]
    public string? TransactionTypeIndicator { get; set; }

    [JsonProperty("merchantVerificationValue")]
    public string? MerchantVerificationValue { get; set; }
}
