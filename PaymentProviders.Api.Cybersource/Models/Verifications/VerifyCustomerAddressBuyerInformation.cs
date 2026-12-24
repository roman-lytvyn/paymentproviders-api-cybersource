using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class VerifyCustomerAddressBuyerInformation
{
    [JsonProperty("merchantCustomerId")]
    public string? MerchantCustomerId { get; set; }
}
