using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class ErrorInformationDetails
{
    [JsonProperty("reason")]
    public string? Reason { get; set; }
}
