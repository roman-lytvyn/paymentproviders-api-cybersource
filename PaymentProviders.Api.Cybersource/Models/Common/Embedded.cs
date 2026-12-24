using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class Embedded
{
    [JsonProperty("binLookup")]
    public BinLookup? BinLookup { get; set; }
}
