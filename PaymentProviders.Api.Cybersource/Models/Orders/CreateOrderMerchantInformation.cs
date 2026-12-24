using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateOrderMerchantInformation
{
    [JsonProperty("merchantDescriptor")]
    public CreateOrderMerchantInformationMerchantDescriptor? MerchantDescriptor { get; set; }

    [JsonProperty("cancelUrl")]
    public string? CancelUrl { get; set; }

    [JsonProperty("successUrl")]
    public string? SuccessUrl { get; set; }
}
