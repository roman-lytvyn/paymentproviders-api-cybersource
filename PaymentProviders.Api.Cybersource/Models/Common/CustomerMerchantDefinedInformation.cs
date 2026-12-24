using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CustomerMerchantDefinedInformation
{
    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("value")]
    public string? Value { get; set; }
}
