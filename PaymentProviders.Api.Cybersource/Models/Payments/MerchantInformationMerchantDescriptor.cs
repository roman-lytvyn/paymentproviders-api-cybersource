using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class MerchantInformationMerchantDescriptor
{
    [JsonProperty("storeId")]
    public string? StoreId { get; set; }

    [JsonProperty("storeName")]
    public string? StoreName { get; set; }
}
