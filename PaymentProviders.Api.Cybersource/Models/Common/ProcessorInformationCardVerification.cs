using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class ProcessorInformationCardVerification
{
    [JsonProperty("resultCode")]
    public string? ResultCode { get; set; }

    [JsonProperty("resultCodeRaw")]
    public string? ResultCodeRaw { get; set; }
}
