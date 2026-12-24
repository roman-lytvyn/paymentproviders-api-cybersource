using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class BankTransferOptions
{
    [JsonProperty("declineAvsFlags")]
    public string? DeclineAvsFlags { get; set; }

    [JsonProperty("secCode")]
    public string? SecCode { get; set; }

    [JsonProperty("terminalCity")]
    public string? TerminalCity { get; set; }

    [JsonProperty("terminalState")]
    public string? TerminalState { get; set; }

    [JsonProperty("effectiveDate")]
    public string? EffectiveDate { get; set; }

    [JsonProperty("partialPaymentId")]
    public string? PartialPaymentId { get; set; }

    [JsonProperty("customerMemo")]
    public string? CustomerMemo { get; set; }

    [JsonProperty("paymentCategoryCode")]
    public string? PaymentCategoryCode { get; set; }

    [JsonProperty("settlementMethod")]
    public string? SettlementMethod { get; set; }

    [JsonProperty("fraudScreeningLevel")]
    public string? FraudScreeningLevel { get; set; }

    [JsonProperty("customerPresent")]
    public string? CustomerPresent { get; set; }
}
