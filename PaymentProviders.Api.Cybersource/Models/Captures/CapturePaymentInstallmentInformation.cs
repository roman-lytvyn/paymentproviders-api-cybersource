using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CapturePaymentInstallmentInformation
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

    [JsonProperty("firstInstallmentAmount")]
    public string? FirstInstallmentAmount { get; set; }

    [JsonProperty("invoiceData")]
    public string? InvoiceData { get; set; }

    [JsonProperty("paymentType")]
    public string? PaymentType { get; set; }

    [JsonProperty("additionalCosts")]
    public string? AdditionalCosts { get; set; }

    [JsonProperty("additionalCostsPercentage")]
    public string? AdditionalCostsPercentage { get; set; }

    [JsonProperty("amountFunded")]
    public string? AmountFunded { get; set; }

    [JsonProperty("amountRequestedPercentage")]
    public string? AmountRequestedPercentage { get; set; }

    [JsonProperty("annualFinancingCost")]
    public string? AnnualFinancingCost { get; set; }

    [JsonProperty("annualInterestRate")]
    public string? AnnualInterestRate { get; set; }

    [JsonProperty("expenses")]
    public string? Expenses { get; set; }

    [JsonProperty("expensesPercentage")]
    public string? ExpensesPercentage { get; set; }

    [JsonProperty("fees")]
    public string? Fees { get; set; }

    [JsonProperty("feesPercentage")]
    public string? FeesPercentage { get; set; }

    [JsonProperty("insurance")]
    public string? Insurance { get; set; }

    [JsonProperty("insurancePercentage")]
    public string? InsurancePercentage { get; set; }

    [JsonProperty("monthlyInterestRate")]
    public string? MonthlyInterestRate { get; set; }

    [JsonProperty("taxes")]
    public string? Taxes { get; set; }

    [JsonProperty("taxesPercentage")]
    public string? TaxesPercentage { get; set; }
}
