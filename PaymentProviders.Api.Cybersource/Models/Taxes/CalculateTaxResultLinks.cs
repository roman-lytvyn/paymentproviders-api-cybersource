using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CalculateTaxResultLinks
{
    [JsonProperty("void")]
    public Self? Void { get; set; }
}
