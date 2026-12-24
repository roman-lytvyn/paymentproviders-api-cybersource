using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class GetAccountInfoProcessingInformation
{
    [JsonProperty("binSource")]
    public string? BinSource { get; set; }

    [JsonProperty("payoutOptions")]
    public PayoutOptions? PayoutOptions { get; set; }
}
