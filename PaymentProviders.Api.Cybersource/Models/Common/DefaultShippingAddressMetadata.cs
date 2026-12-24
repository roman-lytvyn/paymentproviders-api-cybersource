using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class DefaultShippingAddressMetadata
{
    [JsonProperty("creator")]
    public string? Creator { get; set; }
}
