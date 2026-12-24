using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class KeyInformationErrorInformationDetails
{
    [JsonProperty("field")]
    public string? Field { get; set; }

    [JsonProperty("reason")]
    public string? Reason { get; set; }
}
