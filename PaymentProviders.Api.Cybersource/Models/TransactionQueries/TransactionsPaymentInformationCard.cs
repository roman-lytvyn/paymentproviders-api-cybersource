using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class TransactionsPaymentInformationCard
{
    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("productType")]
    public string? ProductType { get; set; }
}
