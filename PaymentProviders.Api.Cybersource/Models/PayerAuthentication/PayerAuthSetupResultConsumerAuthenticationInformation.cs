using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class PayerAuthSetupResultConsumerAuthenticationInformation
{
    [JsonProperty("accessToken")]
    public string? AccessToken { get; set; }

    [JsonProperty("referenceId")]
    public string? ReferenceId { get; set; }

    [JsonProperty("deviceDataCollectionUrl")]
    public string? DeviceDataCollectionUrl { get; set; }
}
