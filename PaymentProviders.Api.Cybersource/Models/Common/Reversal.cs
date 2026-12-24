using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class Reversal
{
    [JsonProperty("preApprovalToken")]
    public string? PreApprovalToken { get; set; }

    [JsonProperty("network")]
    public Network? Network { get; set; }
}
