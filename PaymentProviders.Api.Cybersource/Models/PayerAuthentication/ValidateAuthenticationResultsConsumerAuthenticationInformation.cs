using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class ValidateAuthenticationResultsConsumerAuthenticationInformation
{
    [JsonProperty("authenticationTransactionId")]
    public string? AuthenticationTransactionId { get; set; }

    [JsonProperty("authenticationTransactionContext")]
    public string? AuthenticationTransactionContext { get; set; }

    [JsonProperty("otpToken")]
    public string? OtpToken { get; set; }

    [JsonProperty("responseAccessToken")]
    public string? ResponseAccessToken { get; set; }

    [JsonProperty("signedParesStatusReason")]
    public string? SignedParesStatusReason { get; set; }

    [JsonProperty("signedPares")]
    public string? SignedPares { get; set; }

    [JsonProperty("whiteListStatus")]
    public string? WhiteListStatus { get; set; }

    [JsonProperty("credentialEncrypted")]
    public string? CredentialEncrypted { get; set; }
}
