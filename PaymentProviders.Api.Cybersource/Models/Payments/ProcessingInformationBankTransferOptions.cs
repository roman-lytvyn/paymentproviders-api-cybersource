using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class ProcessingInformationBankTransferOptions
{
    [JsonProperty("settlementMethod")]
    public string? SettlementMethod { get; set; }

    [JsonProperty("fraudScreeningLevel")]
    public string? FraudScreeningLevel { get; set; }
}
