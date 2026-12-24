using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class GetFollowOnSubscriptionResultBuyerInformation
{
    [JsonProperty("merchantCustomerID")]
    public string? MerchantCustomerID { get; set; }

    [JsonProperty("email")]
    public string? Email { get; set; }
}
