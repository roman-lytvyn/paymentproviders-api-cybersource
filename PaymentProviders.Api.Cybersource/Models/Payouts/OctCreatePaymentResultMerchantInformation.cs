using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class OctCreatePaymentResultMerchantInformation
{
    [JsonProperty("merchantDescriptor")]
    public OrderInformationMerchantDescriptor? MerchantDescriptor { get; set; }
}
