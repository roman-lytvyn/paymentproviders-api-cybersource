using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CustomerInformation
{
    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("merchantCustomerId")]
    public string? MerchantCustomerId { get; set; }
}
