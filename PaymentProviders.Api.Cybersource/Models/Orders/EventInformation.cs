using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class EventInformation
{
    [JsonProperty("date")]
    public string? Date { get; set; }

    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("totalTickets")]
    public string? TotalTickets { get; set; }
}
