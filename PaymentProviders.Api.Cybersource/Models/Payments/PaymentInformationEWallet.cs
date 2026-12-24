using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class PaymentInformationEWallet
{
    [JsonProperty("fundingSource")]
    public string? FundingSource { get; set; }

    [JsonProperty("accountId")]
    public string? AccountId { get; set; }
}
