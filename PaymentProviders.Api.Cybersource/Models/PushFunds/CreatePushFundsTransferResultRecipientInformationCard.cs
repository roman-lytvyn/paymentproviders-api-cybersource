using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePushFundsTransferResultRecipientInformationCard
{
    [JsonProperty("balance")]
    public string? Balance { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }
}
