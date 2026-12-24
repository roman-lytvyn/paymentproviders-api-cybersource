using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class TokenizeRequest
{
    [JsonProperty("processingInformation")]
    public TokenizeProcessingInformation? ProcessingInformation { get; set; }

    [JsonProperty("tokenInformation")]
    public TokenizeTokenInformation? TokenInformation { get; set; }
}
