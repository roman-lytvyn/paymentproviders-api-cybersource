using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class EWallet
{
    [JsonProperty("accountId")]
    public string? AccountId { get; set; }

    [JsonProperty("fundingSource")]
    public string? FundingSource { get; set; }
}
