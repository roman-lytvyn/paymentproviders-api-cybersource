using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateCreditProcessingInformationBankTransferOptions
{
    [JsonProperty("customerMemo")]
    public string? CustomerMemo { get; set; }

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

    [JsonProperty("settlementMethod")]
    public string? SettlementMethod { get; set; }
}
