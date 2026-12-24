using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class PostTokenPaymentCredentialsV3ResultLinksCustomer
{
    [JsonProperty("href")]
    public string? Href { get; set; }
}
