using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePushFundsTransferProcessingInformation
{
    [JsonProperty("businessApplicationId")]
    public string? BusinessApplicationId { get; set; }

    [JsonProperty("payoutsOptions")]
    public ProcessingInformationPayoutsOptions? PayoutsOptions { get; set; }

    [JsonProperty("feeProgramId")]
    public string? FeeProgramId { get; set; }

    [JsonProperty("networkPartnerId")]
    public string? NetworkPartnerId { get; set; }

    [JsonProperty("transactionTypeIndicator")]
    public string? TransactionTypeIndicator { get; set; }

    [JsonProperty("interchangeRateDesignator")]
    public string? InterchangeRateDesignator { get; set; }

    [JsonProperty("processingCode")]
    public string? ProcessingCode { get; set; }

    [JsonProperty("sharingGroupCode")]
    public string? SharingGroupCode { get; set; }

    [JsonProperty("purposeOfPayment")]
    public string? PurposeOfPayment { get; set; }

    [JsonProperty("reconciliationId")]
    public string? ReconciliationId { get; set; }

    [JsonProperty("accountVerificationCode")]
    public List<string>? AccountVerificationCode { get; set; }
}
