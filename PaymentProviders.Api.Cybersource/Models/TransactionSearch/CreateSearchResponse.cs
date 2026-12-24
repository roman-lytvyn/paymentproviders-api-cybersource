using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateSearchResponse
{
    [JsonProperty("searchId")]
    public string? SearchId { get; set; }

    [JsonProperty("save")]
    public bool? Save { get; set; }

    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("timezone")]
    public string? Timezone { get; set; }

    [JsonProperty("query")]
    public string? Query { get; set; }

    [JsonProperty("offset")]
    public long? Offset { get; set; }

    [JsonProperty("limit")]
    public long? Limit { get; set; }

    [JsonProperty("sort")]
    public string? Sort { get; set; }

    [JsonProperty("count")]
    public long? Count { get; set; }

    [JsonProperty("totalCount")]
    public long? TotalCount { get; set; }

    [JsonProperty("submitTimeUtc")]
    public string? SubmitTimeUtc { get; set; }

    [JsonProperty("_embedded")]
    public CreateSearchResultEmbedded? Embedded { get; set; }

    [JsonProperty("_links")]
    public IncrementAuthResultLinks? Links { get; set; }
}
