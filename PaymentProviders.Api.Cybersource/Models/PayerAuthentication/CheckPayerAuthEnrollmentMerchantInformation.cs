using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CheckPayerAuthEnrollmentMerchantInformation
{
    [JsonProperty("merchantDescriptor")]
    public CreateBundledDecisionManagerCaseMerchantInformationMerchantDescriptor? MerchantDescriptor { get; set; }

    [JsonProperty("merchantName")]
    public string? MerchantName { get; set; }
}
