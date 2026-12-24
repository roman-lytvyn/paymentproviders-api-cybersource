using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateSubscriptionProcessingInformation
{
    [JsonProperty("commerceIndicator")]
    public string? CommerceIndicator { get; set; }

    [JsonProperty("authorizationOptions")]
    public CreateSubscriptionProcessingInformationAuthorizationOptions? AuthorizationOptions { get; set; }
}
