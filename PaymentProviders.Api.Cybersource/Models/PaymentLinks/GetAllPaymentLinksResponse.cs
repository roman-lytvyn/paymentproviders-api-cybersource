using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class GetAllPaymentLinksResponse
{
    [JsonProperty("_links")]
    public GetPlansResultLinks? Links { get; set; }

    [JsonProperty("submitTimeUtc")]
    public string? SubmitTimeUtc { get; set; }

    [JsonProperty("totalLinks")]
    public long? TotalLinks { get; set; }

    [JsonProperty("links")]
    public List<GetAllPaymentLinksResultLinks>? LinksValue { get; set; }
}
