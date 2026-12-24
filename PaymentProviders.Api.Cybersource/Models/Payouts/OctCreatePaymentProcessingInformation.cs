using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class OctCreatePaymentProcessingInformation
{
    [JsonProperty("businessApplicationId")]
    public string? BusinessApplicationId { get; set; }

    [JsonProperty("networkRoutingOrder")]
    public string? NetworkRoutingOrder { get; set; }

    [JsonProperty("commerceIndicator")]
    public string? CommerceIndicator { get; set; }

    [JsonProperty("reconciliationId")]
    public string? ReconciliationId { get; set; }

    [JsonProperty("payoutsOptions")]
    public PayoutsOptions? PayoutsOptions { get; set; }

    [JsonProperty("transactionReason")]
    public string? TransactionReason { get; set; }

    [JsonProperty("purposeOfPayment")]
    public string? PurposeOfPayment { get; set; }

    [JsonProperty("fundingOptions")]
    public FundingOptions? FundingOptions { get; set; }

    [JsonProperty("languageCode")]
    public string? LanguageCode { get; set; }

    [JsonProperty("purchaseOptions")]
    public OctCreatePaymentProcessingInformationPurchaseOptions? PurchaseOptions { get; set; }

    [JsonProperty("accountVerificationCode")]
    public List<string>? AccountVerificationCode { get; set; }
}
