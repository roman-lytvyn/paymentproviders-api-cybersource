using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePaymentResultMerchantInformation
{
    [JsonProperty("merchantName")]
    public string? MerchantName { get; set; }

    [JsonProperty("merchantDescriptor")]
    public MerchantInformationMerchantDescriptor? MerchantDescriptor { get; set; }

    [JsonProperty("categoryCode")]
    public string? CategoryCode { get; set; }

    [JsonProperty("returnUrl")]
    public string? ReturnUrl { get; set; }
}
