using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class ConsumerAuthenticationInformation
{
    [JsonProperty("cavv")]
    public string? Cavv { get; set; }

    [JsonProperty("transactionFlowIndicator")]
    public string? TransactionFlowIndicator { get; set; }

    [JsonProperty("cavvAlgorithm")]
    public string? CavvAlgorithm { get; set; }

    [JsonProperty("eciRaw")]
    public string? EciRaw { get; set; }

    [JsonProperty("paresStatus")]
    public string? ParesStatus { get; set; }

    [JsonProperty("veresEnrolled")]
    public string? VeresEnrolled { get; set; }

    [JsonProperty("xid")]
    public string? Xid { get; set; }

    [JsonProperty("ucafCollectionIndicator")]
    public string? UcafCollectionIndicator { get; set; }

    [JsonProperty("ucafAuthenticationData")]
    public string? UcafAuthenticationData { get; set; }

    [JsonProperty("strongAuthentication")]
    public StrongAuthentication? StrongAuthentication { get; set; }

    [JsonProperty("directoryServerTransactionId")]
    public string? DirectoryServerTransactionId { get; set; }

    [JsonProperty("paSpecificationVersion")]
    public string? PaSpecificationVersion { get; set; }

    [JsonProperty("authenticationType")]
    public string? AuthenticationType { get; set; }

    [JsonProperty("responseAccessToken")]
    public string? ResponseAccessToken { get; set; }

    [JsonProperty("acsTransactionId")]
    public string? AcsTransactionId { get; set; }

    [JsonProperty("acsWindowSize")]
    public string? AcsWindowSize { get; set; }

    [JsonProperty("alternateAuthenticationData")]
    public string? AlternateAuthenticationData { get; set; }

    [JsonProperty("alternateAuthenticationDate")]
    public string? AlternateAuthenticationDate { get; set; }

    [JsonProperty("alternateAuthenticationMethod")]
    public string? AlternateAuthenticationMethod { get; set; }

    [JsonProperty("authenticationDate")]
    public string? AuthenticationDate { get; set; }

    [JsonProperty("authenticationTransactionId")]
    public string? AuthenticationTransactionId { get; set; }

    [JsonProperty("challengeCancelCode")]
    public string? ChallengeCancelCode { get; set; }

    [JsonProperty("challengeCode")]
    public string? ChallengeCode { get; set; }

    [JsonProperty("challengeStatus")]
    public string? ChallengeStatus { get; set; }

    [JsonProperty("customerCardAlias")]
    public string? CustomerCardAlias { get; set; }

    [JsonProperty("decoupledAuthenticationIndicator")]
    public string? DecoupledAuthenticationIndicator { get; set; }

    [JsonProperty("decoupledAuthenticationMaxTime")]
    public string? DecoupledAuthenticationMaxTime { get; set; }

    [JsonProperty("defaultCard")]
    public bool? DefaultCard { get; set; }

    [JsonProperty("deviceChannel")]
    public string? DeviceChannel { get; set; }

    [JsonProperty("installmentTotalCount")]
    public long? InstallmentTotalCount { get; set; }

    [JsonProperty("merchantFraudRate")]
    public string? MerchantFraudRate { get; set; }

    [JsonProperty("marketingOptIn")]
    public bool? MarketingOptIn { get; set; }

    [JsonProperty("marketingSource")]
    public string? MarketingSource { get; set; }

    [JsonProperty("mcc")]
    public string? Mcc { get; set; }

    [JsonProperty("merchantScore")]
    public long? MerchantScore { get; set; }

    [JsonProperty("messageCategory")]
    public string? MessageCategory { get; set; }

    [JsonProperty("networkScore")]
    public string? NetworkScore { get; set; }

    [JsonProperty("npaCode")]
    public string? NpaCode { get; set; }

    [JsonProperty("overridePaymentMethod")]
    public string? OverridePaymentMethod { get; set; }

    [JsonProperty("overrideCountryCode")]
    public string? OverrideCountryCode { get; set; }

    [JsonProperty("priorAuthenticationData")]
    public string? PriorAuthenticationData { get; set; }

    [JsonProperty("priorAuthenticationMethod")]
    public string? PriorAuthenticationMethod { get; set; }

    [JsonProperty("priorAuthenticationReferenceId")]
    public string? PriorAuthenticationReferenceId { get; set; }

    [JsonProperty("priorAuthenticationTime")]
    public string? PriorAuthenticationTime { get; set; }

    [JsonProperty("productCode")]
    public string? ProductCode { get; set; }

    [JsonProperty("returnUrl")]
    public string? ReturnUrl { get; set; }

    [JsonProperty("requestorId")]
    public string? RequestorId { get; set; }

    [JsonProperty("requestorInitiatedAuthenticationIndicator")]
    public string? RequestorInitiatedAuthenticationIndicator { get; set; }

    [JsonProperty("requestorName")]
    public string? RequestorName { get; set; }

    [JsonProperty("referenceId")]
    public string? ReferenceId { get; set; }

    [JsonProperty("sdkMaxTimeout")]
    public string? SdkMaxTimeout { get; set; }

    [JsonProperty("secureCorporatePaymentIndicator")]
    public string? SecureCorporatePaymentIndicator { get; set; }

    [JsonProperty("transactionMode")]
    public string? TransactionMode { get; set; }

    [JsonProperty("whiteListStatus")]
    public string? WhiteListStatus { get; set; }

    [JsonProperty("authenticationBrand")]
    public string? AuthenticationBrand { get; set; }

    [JsonProperty("effectiveAuthenticationType")]
    public string? EffectiveAuthenticationType { get; set; }

    [JsonProperty("signedParesStatusReason")]
    public string? SignedParesStatusReason { get; set; }

    [JsonProperty("signedPares")]
    public string? SignedPares { get; set; }

    [JsonProperty("acsReferenceNumber")]
    public string? AcsReferenceNumber { get; set; }

    [JsonProperty("dsReferenceNumber")]
    public string? DsReferenceNumber { get; set; }

    [JsonProperty("scoreRequest")]
    public long? ScoreRequest { get; set; }
}
