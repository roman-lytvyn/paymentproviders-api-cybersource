using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class UpdateOrderMerchantInformationMerchantDescriptor
{
    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("email")]
    public string? Email { get; set; }
}
