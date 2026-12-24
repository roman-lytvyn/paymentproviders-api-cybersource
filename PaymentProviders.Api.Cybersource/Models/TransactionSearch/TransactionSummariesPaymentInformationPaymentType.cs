using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class TransactionSummariesPaymentInformationPaymentType
{
    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("method")]
    public string? Method { get; set; }
}
