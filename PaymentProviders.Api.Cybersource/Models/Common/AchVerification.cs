using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class AchVerification
{
    [JsonProperty("resultCode")]
    public string? ResultCode { get; set; }

    [JsonProperty("resultCodeRaw")]
    public string? ResultCodeRaw { get; set; }
}
