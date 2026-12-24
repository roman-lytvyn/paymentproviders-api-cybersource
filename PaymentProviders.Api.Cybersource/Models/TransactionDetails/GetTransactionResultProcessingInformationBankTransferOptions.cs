using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class GetTransactionResultProcessingInformationBankTransferOptions
{
    [JsonProperty("secCode")]
    public string? SecCode { get; set; }
}
