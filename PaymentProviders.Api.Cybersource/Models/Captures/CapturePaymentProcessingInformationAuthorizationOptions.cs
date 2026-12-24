using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CapturePaymentProcessingInformationAuthorizationOptions
{
    [JsonProperty("authType")]
    public string? AuthType { get; set; }

    [JsonProperty("verbalAuthCode")]
    public string? VerbalAuthCode { get; set; }

    [JsonProperty("verbalAuthTransactionId")]
    public string? VerbalAuthTransactionId { get; set; }
}
