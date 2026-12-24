using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateSessionRequestMerchantInformation
{
    [JsonProperty("merchantDescriptor")]
    public MerchantDescriptor? MerchantDescriptor { get; set; }

    [JsonProperty("cancelUrl")]
    public string? CancelUrl { get; set; }

    [JsonProperty("successUrl")]
    public string? SuccessUrl { get; set; }

    [JsonProperty("failureUrl")]
    public string? FailureUrl { get; set; }

    [JsonProperty("noteToBuyer")]
    public string? NoteToBuyer { get; set; }
}
