using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class Emv
{
    [JsonProperty("tags")]
    public string? Tags { get; set; }

    [JsonProperty("cardholderVerificationMethodUsed")]
    public long? CardholderVerificationMethodUsed { get; set; }

    [JsonProperty("cardSequenceNumber")]
    public string? CardSequenceNumber { get; set; }

    [JsonProperty("fallback")]
    public bool? Fallback { get; set; }

    [JsonProperty("fallbackCondition")]
    public long? FallbackCondition { get; set; }

    [JsonProperty("isRepeat")]
    public bool? IsRepeat { get; set; }
}
