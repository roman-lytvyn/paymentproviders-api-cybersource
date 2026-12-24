using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class PostTokenPaymentCredentialsV3MerchantInformation
{
    [JsonProperty("merchantDescriptor")]
    public PostTokenPaymentCredentialsV3MerchantInformationMerchantDescriptor? MerchantDescriptor { get; set; }
}
