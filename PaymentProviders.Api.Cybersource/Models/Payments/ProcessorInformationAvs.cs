using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class ProcessorInformationAvs
{
    [JsonProperty("codeRaw")]
    public string? CodeRaw { get; set; }
}
