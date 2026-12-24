using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class AuthorizationOptions
{
    [JsonProperty("authType")]
    public string? AuthType { get; set; }

    [JsonProperty("panReturnIndicator")]
    public string? PanReturnIndicator { get; set; }

    [JsonProperty("verbalAuthCode")]
    public string? VerbalAuthCode { get; set; }

    [JsonProperty("verbalAuthTransactionId")]
    public string? VerbalAuthTransactionId { get; set; }

    [JsonProperty("authIndicator")]
    public string? AuthIndicator { get; set; }

    [JsonProperty("partialAuthIndicator")]
    public bool? PartialAuthIndicator { get; set; }

    [JsonProperty("extendAuthIndicator")]
    public string? ExtendAuthIndicator { get; set; }

    [JsonProperty("balanceInquiry")]
    public bool? BalanceInquiry { get; set; }

    [JsonProperty("ignoreAvsResult")]
    public bool? IgnoreAvsResult { get; set; }

    [JsonProperty("declineAvsFlags")]
    public List<string>? DeclineAvsFlags { get; set; }

    [JsonProperty("declineAniFlags")]
    public List<string>? DeclineAniFlags { get; set; }

    [JsonProperty("ignoreCvResult")]
    public bool? IgnoreCvResult { get; set; }

    [JsonProperty("initiator")]
    public Initiator? Initiator { get; set; }

    [JsonProperty("billPayment")]
    public bool? BillPayment { get; set; }

    [JsonProperty("billPaymentType")]
    public string? BillPaymentType { get; set; }

    [JsonProperty("redemptionInquiry")]
    public bool? RedemptionInquiry { get; set; }

    [JsonProperty("transportationMode")]
    public string? TransportationMode { get; set; }

    [JsonProperty("aggregatedAuthIndicator")]
    public string? AggregatedAuthIndicator { get; set; }

    [JsonProperty("debtRecoveryIndicator")]
    public string? DebtRecoveryIndicator { get; set; }

    [JsonProperty("deferredAuthIndicator")]
    public bool? DeferredAuthIndicator { get; set; }

    [JsonProperty("cashAdvanceIndicator")]
    public bool? CashAdvanceIndicator { get; set; }

    [JsonProperty("splitPaymentTransaction")]
    public bool? SplitPaymentTransaction { get; set; }

    [JsonProperty("cardVerificationIndicator")]
    public bool? CardVerificationIndicator { get; set; }

    [JsonProperty("transactionMode")]
    public string? TransactionMode { get; set; }

    [JsonProperty("aftIndicator")]
    public bool? AftIndicator { get; set; }

    [JsonProperty("serviceType")]
    public string? ServiceType { get; set; }

    [JsonProperty("balanceUpdate")]
    public bool? BalanceUpdate { get; set; }

    [JsonProperty("moneyLoad")]
    public bool? MoneyLoad { get; set; }
}
