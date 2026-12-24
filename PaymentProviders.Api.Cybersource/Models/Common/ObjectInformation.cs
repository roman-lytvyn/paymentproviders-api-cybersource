using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class ObjectInformation
{
    [JsonProperty("title")]
    public string? Title { get; set; }

    [JsonProperty("comment")]
    public string? Comment { get; set; }
}
