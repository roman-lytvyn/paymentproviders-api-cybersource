using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateBundledDecisionManagerCaseMerchantInformation
{
    [JsonProperty("categoryCode")]
    public string? CategoryCode { get; set; }

    [JsonProperty("merchantDescriptor")]
    public CreateBundledDecisionManagerCaseMerchantInformationMerchantDescriptor? MerchantDescriptor { get; set; }

    [JsonProperty("merchantName")]
    public string? MerchantName { get; set; }
}
