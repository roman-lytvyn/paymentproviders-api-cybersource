using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class ProcessorInformation
{
    [JsonProperty("preApprovalToken")]
    public string? PreApprovalToken { get; set; }

    [JsonProperty("authorizationOptions")]
    public ProcessorInformationAuthorizationOptions? AuthorizationOptions { get; set; }

    [JsonProperty("reversal")]
    public Reversal? Reversal { get; set; }

    [JsonProperty("network")]
    public Network? Network { get; set; }

    [JsonProperty("authApprovalToken")]
    public string? AuthApprovalToken { get; set; }

    [JsonProperty("supplementaryTransactionData")]
    public string? SupplementaryTransactionData { get; set; }

    [JsonProperty("responseSourceCode")]
    public string? ResponseSourceCode { get; set; }

    [JsonProperty("cedpVerifiedIndicator")]
    public string? CedpVerifiedIndicator { get; set; }

    [JsonProperty("feeProgramIndicator")]
    public string? FeeProgramIndicator { get; set; }
}
