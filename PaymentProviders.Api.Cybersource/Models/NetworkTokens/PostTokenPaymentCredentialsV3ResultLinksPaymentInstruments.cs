using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class PostTokenPaymentCredentialsV3ResultLinksPaymentInstruments
{
    [JsonProperty("href")]
    public string? Href { get; set; }
}
