using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class ProcessorInformationAuthorizationOptions
{
    [JsonProperty("panReturnIndicator")]
    public string? PanReturnIndicator { get; set; }
}
