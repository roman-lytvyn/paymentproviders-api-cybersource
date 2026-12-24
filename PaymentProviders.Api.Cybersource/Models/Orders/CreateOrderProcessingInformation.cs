using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateOrderProcessingInformation
{
    [JsonProperty("processingInstruction")]
    public string? ProcessingInstruction { get; set; }

    [JsonProperty("authorizationOptions")]
    public CreateOrderProcessingInformationAuthorizationOptions? AuthorizationOptions { get; set; }

    [JsonProperty("actionList")]
    public List<string>? ActionList { get; set; }

    [JsonProperty("highRiskTransactionFlag")]
    public string? HighRiskTransactionFlag { get; set; }

    [JsonProperty("transactionRetry")]
    public string? TransactionRetry { get; set; }

    [JsonProperty("lastOneHrTransactionCount")]
    public string? LastOneHrTransactionCount { get; set; }

    [JsonProperty("lastOneDayTransactionCount")]
    public string? LastOneDayTransactionCount { get; set; }

    [JsonProperty("lastThreeMonthsTxnCount")]
    public string? LastThreeMonthsTxnCount { get; set; }

    [JsonProperty("totalTransactionCount")]
    public string? TotalTransactionCount { get; set; }

    [JsonProperty("pinVerification")]
    public string? PinVerification { get; set; }

    [JsonProperty("faceIdVerification")]
    public string? FaceIdVerification { get; set; }

    [JsonProperty("userPassedVerification")]
    public string? UserPassedVerification { get; set; }

    [JsonProperty("ipAddress")]
    public string? IpAddress { get; set; }

    [JsonProperty("transactionDate")]
    public string? TransactionDate { get; set; }

    [JsonProperty("tangible")]
    public string? Tangible { get; set; }
}
