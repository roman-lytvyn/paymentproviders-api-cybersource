using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class Morphing
{
    [JsonProperty("count")]
    public long? Count { get; set; }

    [JsonProperty("fieldName")]
    public string? FieldName { get; set; }

    [JsonProperty("informationCode")]
    public string? InformationCode { get; set; }
}
