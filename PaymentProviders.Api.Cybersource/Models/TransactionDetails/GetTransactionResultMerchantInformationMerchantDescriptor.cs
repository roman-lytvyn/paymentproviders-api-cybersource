using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class GetTransactionResultMerchantInformationMerchantDescriptor
{
    [JsonProperty("name")]
    public string? Name { get; set; }
}
