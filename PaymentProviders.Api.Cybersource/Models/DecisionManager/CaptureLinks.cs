using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CaptureLinks
{
    [JsonProperty("self")]
    public CaptureLinksSelf? Self { get; set; }
}
