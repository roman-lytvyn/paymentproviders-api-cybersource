using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CapturePaymentProcessingInformation
{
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

    [JsonProperty("digitalServiceIndicator")]
    public string? DigitalServiceIndicator { get; set; }

    [JsonProperty("issuer")]
    public IssuerInformation? Issuer { get; set; }

    [JsonProperty("authorizationOptions")]
    public CapturePaymentProcessingInformationAuthorizationOptions? AuthorizationOptions { get; set; }

    [JsonProperty("captureOptions")]
    public CapturePaymentProcessingInformationCaptureOptions? CaptureOptions { get; set; }

    [JsonProperty("loanOptions")]
    public LoanOptions? LoanOptions { get; set; }

    [JsonProperty("payByPointsIndicator")]
    public bool? PayByPointsIndicator { get; set; }

    [JsonProperty("actionList")]
    public List<string>? ActionList { get; set; }

    [JsonProperty("japanPaymentOptions")]
    public ProcessingInformationJapanPaymentOptions? JapanPaymentOptions { get; set; }
}
