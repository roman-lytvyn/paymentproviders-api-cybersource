using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class ProcessingInformationAuthorizationOptions
{
    [JsonProperty("serviceType")]
    public string? ServiceType { get; set; }
}
