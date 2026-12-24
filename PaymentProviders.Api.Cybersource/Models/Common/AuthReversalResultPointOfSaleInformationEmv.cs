using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class AuthReversalResultPointOfSaleInformationEmv
{
    [JsonProperty("tags")]
    public string? Tags { get; set; }
}
