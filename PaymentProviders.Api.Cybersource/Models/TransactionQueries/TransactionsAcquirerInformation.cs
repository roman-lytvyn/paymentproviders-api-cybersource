using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class TransactionsAcquirerInformation
{
    [JsonProperty("acquirerBin")]
    public string? AcquirerBin { get; set; }
}
