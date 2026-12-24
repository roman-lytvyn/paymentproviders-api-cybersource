using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class AuthReversalProcessingInformation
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

    [JsonProperty("issuer")]
    public IssuerInformation? Issuer { get; set; }

    [JsonProperty("actionList")]
    public List<string>? ActionList { get; set; }

    [JsonProperty("transactionTypeIndicator")]
    public string? TransactionTypeIndicator { get; set; }
}
