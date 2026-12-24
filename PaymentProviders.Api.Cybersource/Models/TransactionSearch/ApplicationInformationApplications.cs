using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class ApplicationInformationApplications
{
    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("reasonCode")]
    public string? ReasonCode { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("reason")]
    public string? Reason { get; set; }

    [JsonProperty("rCode")]
    public string? RCode { get; set; }

    [JsonProperty("rFlag")]
    public string? RFlag { get; set; }

    [JsonProperty("reconciliationId")]
    public string? ReconciliationId { get; set; }

    [JsonProperty("rMessage")]
    public string? RMessage { get; set; }

    [JsonProperty("returnCode")]
    public long? ReturnCode { get; set; }
}
