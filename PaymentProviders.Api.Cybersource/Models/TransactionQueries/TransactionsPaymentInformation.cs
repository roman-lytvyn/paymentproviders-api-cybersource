using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class TransactionsPaymentInformation
{
    [JsonProperty("suffix")]
    public string? Suffix { get; set; }

    [JsonProperty("prefix")]
    public string? Prefix { get; set; }

    [JsonProperty("card")]
    public TransactionsPaymentInformationCard? Card { get; set; }
}
