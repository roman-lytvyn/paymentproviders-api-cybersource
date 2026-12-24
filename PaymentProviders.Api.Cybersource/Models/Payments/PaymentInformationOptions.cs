using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class PaymentInformationOptions
{
    [JsonProperty("id")]
    public string? Id { get; set; }
}
