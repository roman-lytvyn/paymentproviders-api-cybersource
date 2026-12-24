using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class LinksProcessingInformation
{
    [JsonProperty("linkType")]
    public string? LinkType { get; set; }
}
