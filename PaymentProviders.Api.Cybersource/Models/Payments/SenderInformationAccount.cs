using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class SenderInformationAccount
{
    [JsonProperty("number")]
    public string? Number { get; set; }

    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("fundsSource")]
    public string? FundsSource { get; set; }
}
