using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class UpdateOrderMerchantInformation
{
    [JsonProperty("merchantDescriptor")]
    public UpdateOrderMerchantInformationMerchantDescriptor? MerchantDescriptor { get; set; }
}
