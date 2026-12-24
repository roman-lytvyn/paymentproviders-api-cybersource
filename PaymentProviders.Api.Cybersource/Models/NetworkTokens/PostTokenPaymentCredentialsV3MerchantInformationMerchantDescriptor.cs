using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class PostTokenPaymentCredentialsV3MerchantInformationMerchantDescriptor
{
    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("url")]
    public string? Url { get; set; }
}
