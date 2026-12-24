using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePaymentResultConsumerAuthenticationInformation
{
    [JsonProperty("accessToken")]
    public string? AccessToken { get; set; }

    [JsonProperty("acsRenderingType")]
    public string? AcsRenderingType { get; set; }

    [JsonProperty("acsTransactionId")]
    public string? AcsTransactionId { get; set; }

    [JsonProperty("acsUrl")]
    public string? AcsUrl { get; set; }

    [JsonProperty("authenticationPath")]
    public string? AuthenticationPath { get; set; }

    [JsonProperty("authorizationPayload")]
    public string? AuthorizationPayload { get; set; }

    [JsonProperty("authenticationTransactionId")]
    public string? AuthenticationTransactionId { get; set; }

    [JsonProperty("cardholderMessage")]
    public string? CardholderMessage { get; set; }

    [JsonProperty("cavv")]
    public string? Cavv { get; set; }

    [JsonProperty("cavvAlgorithm")]
    public string? CavvAlgorithm { get; set; }

    [JsonProperty("challengeCancelCode")]
    public string? ChallengeCancelCode { get; set; }

    [JsonProperty("challengeRequired")]
    public string? ChallengeRequired { get; set; }

    [JsonProperty("decoupledAuthenticationIndicator")]
    public string? DecoupledAuthenticationIndicator { get; set; }

    [JsonProperty("directoryServerErrorCode")]
    public string? DirectoryServerErrorCode { get; set; }

    [JsonProperty("directoryServerErrorDescription")]
    public string? DirectoryServerErrorDescription { get; set; }

    [JsonProperty("ecommerceIndicator")]
    public string? EcommerceIndicator { get; set; }

    [JsonProperty("eci")]
    public string? Eci { get; set; }

    [JsonProperty("eciRaw")]
    public string? EciRaw { get; set; }

    [JsonProperty("effectiveAuthenticationType")]
    public string? EffectiveAuthenticationType { get; set; }

    [JsonProperty("ivr")]
    public Ivr? Ivr { get; set; }

    [JsonProperty("strongAuthentication")]
    public ConsumerAuthenticationInformationStrongAuthentication? StrongAuthentication { get; set; }

    [JsonProperty("networkScore")]
    public string? NetworkScore { get; set; }

    [JsonProperty("pareq")]
    public string? Pareq { get; set; }

    [JsonProperty("paresStatus")]
    public string? ParesStatus { get; set; }

    [JsonProperty("proofXml")]
    public string? ProofXml { get; set; }

    [JsonProperty("proxyPan")]
    public string? ProxyPan { get; set; }

    [JsonProperty("sdkTransactionId")]
    public string? SdkTransactionId { get; set; }

    [JsonProperty("signedParesStatusReason")]
    public string? SignedParesStatusReason { get; set; }

    [JsonProperty("specificationVersion")]
    public string? SpecificationVersion { get; set; }

    [JsonProperty("stepUpUrl")]
    public string? StepUpUrl { get; set; }

    [JsonProperty("threeDSServerTransactionId")]
    public string? ThreeDSServerTransactionId { get; set; }

    [JsonProperty("ucafAuthenticationData")]
    public string? UcafAuthenticationData { get; set; }

    [JsonProperty("ucafCollectionIndicator")]
    public string? UcafCollectionIndicator { get; set; }

    [JsonProperty("veresEnrolled")]
    public string? VeresEnrolled { get; set; }

    [JsonProperty("whiteListStatusSource")]
    public string? WhiteListStatusSource { get; set; }

    [JsonProperty("xid")]
    public string? Xid { get; set; }

    [JsonProperty("directoryServerTransactionId")]
    public string? DirectoryServerTransactionId { get; set; }

    [JsonProperty("dataQualityIndicator")]
    public string? DataQualityIndicator { get; set; }

    [JsonProperty("authenticationResult")]
    public string? AuthenticationResult { get; set; }

    [JsonProperty("authenticationStatusMsg")]
    public string? AuthenticationStatusMsg { get; set; }

    [JsonProperty("indicator")]
    public string? Indicator { get; set; }

    [JsonProperty("interactionCounter")]
    public string? InteractionCounter { get; set; }

    [JsonProperty("whiteListStatus")]
    public string? WhiteListStatus { get; set; }

    [JsonProperty("token")]
    public string? Token { get; set; }

    [JsonProperty("acsReferenceNumber")]
    public string? AcsReferenceNumber { get; set; }

    [JsonProperty("acsOperatorID")]
    public string? AcsOperatorID { get; set; }

    [JsonProperty("idciScore")]
    public long? IdciScore { get; set; }

    [JsonProperty("idciDecision")]
    public string? IdciDecision { get; set; }

    [JsonProperty("idciReasonCode1")]
    public string? IdciReasonCode1 { get; set; }

    [JsonProperty("idciReasonCode2")]
    public string? IdciReasonCode2 { get; set; }
}
