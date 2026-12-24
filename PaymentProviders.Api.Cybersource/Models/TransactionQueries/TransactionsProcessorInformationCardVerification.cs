using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class TransactionsProcessorInformationCardVerification
{
    [JsonProperty("resultCode")]
    public string? ResultCode { get; set; }
}
