using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class GetTransactionResultProcessingInformationAuthorizationOptions
{
    [JsonProperty("authType")]
    public string? AuthType { get; set; }

    [JsonProperty("authIndicator")]
    public string? AuthIndicator { get; set; }

    [JsonProperty("extendAuthIndicator")]
    public string? ExtendAuthIndicator { get; set; }

    [JsonProperty("cardVerificationIndicator")]
    public bool? CardVerificationIndicator { get; set; }

    [JsonProperty("aftIndicator")]
    public bool? AftIndicator { get; set; }

    [JsonProperty("initiator")]
    public ProcessingInformationAuthorizationOptionsInitiator3? Initiator { get; set; }
}
