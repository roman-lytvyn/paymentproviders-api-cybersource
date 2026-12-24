using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class RefreshPaymentStatusResultPaymentInformationEWallet
{
    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("fundingSource")]
    public string? FundingSource { get; set; }
}
