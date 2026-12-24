using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class MerchantAdvice
{
    [JsonProperty("code")]
    public string? Code { get; set; }

    [JsonProperty("codeRaw")]
    public string? CodeRaw { get; set; }

    [JsonProperty("nameMatch")]
    public string? NameMatch { get; set; }
}
