using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class Room
{
    [JsonProperty("dailyRate")]
    public string? DailyRate { get; set; }

    [JsonProperty("numberOfNights")]
    public long? NumberOfNights { get; set; }
}
