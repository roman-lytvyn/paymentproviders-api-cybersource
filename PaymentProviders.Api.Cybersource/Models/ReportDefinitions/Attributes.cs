using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class Attributes
{
    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("description")]
    public string? Description { get; set; }

    [JsonProperty("filterType")]
    public string? FilterType { get; set; }

    [JsonProperty("default")]
    public bool? Default { get; set; }

    [JsonProperty("required")]
    public bool? Required { get; set; }

    [JsonProperty("supportedType")]
    public string? SupportedType { get; set; }
}
