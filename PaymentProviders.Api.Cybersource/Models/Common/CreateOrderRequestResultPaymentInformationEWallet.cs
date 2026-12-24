using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateOrderRequestResultPaymentInformationEWallet
{
    [JsonProperty("accountId")]
    public string? AccountId { get; set; }

    [JsonProperty("fundingSource")]
    public string? FundingSource { get; set; }

    [JsonProperty("fundingSourceSale")]
    public string? FundingSourceSale { get; set; }

    [JsonProperty("userName")]
    public string? UserName { get; set; }
}
