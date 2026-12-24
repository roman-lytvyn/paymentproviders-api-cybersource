using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class BuyerInformationLoyalty
{
    [JsonProperty("accountNumber")]
    public string? AccountNumber { get; set; }

    [JsonProperty("level")]
    public string? Level { get; set; }
}
