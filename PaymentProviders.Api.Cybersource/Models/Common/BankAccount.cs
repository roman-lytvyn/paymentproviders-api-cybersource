using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class BankAccount
{
    [JsonProperty("correctedAccountNumber")]
    public string? CorrectedAccountNumber { get; set; }
}
