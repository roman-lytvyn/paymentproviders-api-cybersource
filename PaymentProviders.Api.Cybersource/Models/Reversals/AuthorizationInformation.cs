using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class AuthorizationInformation
{
    [JsonProperty("approvalCode")]
    public string? ApprovalCode { get; set; }

    [JsonProperty("reasonCode")]
    public string? ReasonCode { get; set; }

    [JsonProperty("reversalSubmitted")]
    public string? ReversalSubmitted { get; set; }
}
