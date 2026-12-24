using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateQueryApiResultLinksSelf
{
    [JsonProperty("method")]
    public string? Method { get; set; }

    [JsonProperty("href")]
    public string? Href { get; set; }
}
