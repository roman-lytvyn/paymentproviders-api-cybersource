using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class EventTypes
{
    [JsonProperty("eventName")]
    public string? EventName { get; set; }

    [JsonProperty("displayName")]
    public string? DisplayName { get; set; }

    [JsonProperty("frequency")]
    public long? Frequency { get; set; }

    [JsonProperty("timeSensitivity")]
    public bool? TimeSensitivity { get; set; }

    [JsonProperty("payloadEncryption")]
    public bool? PayloadEncryption { get; set; }
}
