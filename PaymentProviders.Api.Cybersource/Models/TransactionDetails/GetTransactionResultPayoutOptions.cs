using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class GetTransactionResultPayoutOptions
{
    [JsonProperty("payoutInquiry")]
    public string? PayoutInquiry { get; set; }
}
