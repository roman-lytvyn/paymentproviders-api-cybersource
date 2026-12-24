using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class TokenInformationShippingAddress
{
    [JsonProperty("default")]
    public bool? Default { get; set; }
}
