using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class TransactionSummariesPaymentInformationCard
{
    [JsonProperty("suffix")]
    public string? Suffix { get; set; }

    [JsonProperty("prefix")]
    public string? Prefix { get; set; }

    [JsonProperty("type")]
    public string? Type { get; set; }
}
