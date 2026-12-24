using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class ValidateAuthenticationResultsResultConsumerAuthenticationInformation
{
    [JsonProperty("acsRenderingType")]
    public string? AcsRenderingType { get; set; }

    [JsonProperty("acsReferenceNumber")]
    public string? AcsReferenceNumber { get; set; }

    [JsonProperty("acsTransactionId")]
    public string? AcsTransactionId { get; set; }

    [JsonProperty("acsOperatorID")]
    public string? AcsOperatorID { get; set; }

    [JsonProperty("authenticationResult")]
    public string? AuthenticationResult { get; set; }

    [JsonProperty("authenticationType")]
    public string? AuthenticationType { get; set; }

    [JsonProperty("authenticationStatusMsg")]
    public string? AuthenticationStatusMsg { get; set; }

    [JsonProperty("authenticationTransactionId")]
    public string? AuthenticationTransactionId { get; set; }

    [JsonProperty("authenticationTransactionContextId")]
    public string? AuthenticationTransactionContextId { get; set; }

    [JsonProperty("transactionToken")]
    public string? TransactionToken { get; set; }

    [JsonProperty("authorizationPayload")]
    public string? AuthorizationPayload { get; set; }

    [JsonProperty("cavv")]
    public string? Cavv { get; set; }

    [JsonProperty("cavvAlgorithm")]
    public string? CavvAlgorithm { get; set; }

    [JsonProperty("challengeCancelCode")]
    public string? ChallengeCancelCode { get; set; }

    [JsonProperty("directoryServerErrorCode")]
    public string? DirectoryServerErrorCode { get; set; }

    [JsonProperty("directoryServerErrorDescription")]
    public string? DirectoryServerErrorDescription { get; set; }

    [JsonProperty("effectiveAuthenticationType")]
    public string? EffectiveAuthenticationType { get; set; }

    [JsonProperty("indicator")]
    public string? Indicator { get; set; }

    [JsonProperty("interactionCounter")]
    public string? InteractionCounter { get; set; }

    [JsonProperty("eci")]
    public string? Eci { get; set; }

    [JsonProperty("eciRaw")]
    public string? EciRaw { get; set; }

    [JsonProperty("paresStatus")]
    public string? ParesStatus { get; set; }

    [JsonProperty("sdkTransactionId")]
    public string? SdkTransactionId { get; set; }

    [JsonProperty("specificationVersion")]
    public string? SpecificationVersion { get; set; }

    [JsonProperty("threeDSServerTransactionId")]
    public string? ThreeDSServerTransactionId { get; set; }

    [JsonProperty("ucafAuthenticationData")]
    public string? UcafAuthenticationData { get; set; }

    [JsonProperty("ucafCollectionIndicator")]
    public string? UcafCollectionIndicator { get; set; }

    [JsonProperty("whiteListStatus")]
    public string? WhiteListStatus { get; set; }

    [JsonProperty("whiteListStatusSource")]
    public string? WhiteListStatusSource { get; set; }

    [JsonProperty("xid")]
    public string? Xid { get; set; }

    [JsonProperty("directoryServerTransactionId")]
    public string? DirectoryServerTransactionId { get; set; }
}
