using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePushFundsTransferResultMerchantInformationMerchantDescriptor
{
    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("locality")]
    public string? Locality { get; set; }

    [JsonProperty("country")]
    public string? Country { get; set; }
}
