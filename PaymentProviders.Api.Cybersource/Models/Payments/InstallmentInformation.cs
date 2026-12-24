using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class InstallmentInformation
{
    [JsonProperty("amount")]
    public string? Amount { get; set; }

    [JsonProperty("frequency")]
    public string? Frequency { get; set; }

    [JsonProperty("planType")]
    public string? PlanType { get; set; }

    [JsonProperty("sequence")]
    public long? Sequence { get; set; }

    [JsonProperty("totalAmount")]
    public string? TotalAmount { get; set; }

    [JsonProperty("totalCount")]
    public long? TotalCount { get; set; }

    [JsonProperty("firstInstallmentDate")]
    public string? FirstInstallmentDate { get; set; }

    [JsonProperty("invoiceData")]
    public string? InvoiceData { get; set; }

    [JsonProperty("paymentType")]
    public string? PaymentType { get; set; }

    [JsonProperty("eligibilityInquiry")]
    public string? EligibilityInquiry { get; set; }

    [JsonProperty("gracePeriodDuration")]
    public string? GracePeriodDuration { get; set; }

    [JsonProperty("gracePeriodDurationType")]
    public string? GracePeriodDurationType { get; set; }

    [JsonProperty("firstInstallmentAmount")]
    public string? FirstInstallmentAmount { get; set; }

    [JsonProperty("validationIndicator")]
    public string? ValidationIndicator { get; set; }

    [JsonProperty("identifier")]
    public string? Identifier { get; set; }

    [JsonProperty("annualInterestRate")]
    public string? AnnualInterestRate { get; set; }

    [JsonProperty("interestIndicator")]
    public string? InterestIndicator { get; set; }

    [JsonProperty("isGovernmentPlan")]
    public bool? IsGovernmentPlan { get; set; }
}
