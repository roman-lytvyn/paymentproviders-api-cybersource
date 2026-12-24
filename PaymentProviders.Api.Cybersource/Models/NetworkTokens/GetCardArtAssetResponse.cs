using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class GetCardArtAssetResponse
{
    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("provider")]
    public string? Provider { get; set; }

    [JsonProperty("content")]
    public List<Content>? Content { get; set; }
}
