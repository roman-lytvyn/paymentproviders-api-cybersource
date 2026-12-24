using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateCreditResultProcessingInformationBankTransferOptions
{
    [JsonProperty("settlementMethod")]
    public string? SettlementMethod { get; set; }
}
