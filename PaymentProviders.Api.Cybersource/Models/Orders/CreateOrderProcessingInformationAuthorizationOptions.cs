using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateOrderProcessingInformationAuthorizationOptions
{
    [JsonProperty("authType")]
    public string? AuthType { get; set; }
}
