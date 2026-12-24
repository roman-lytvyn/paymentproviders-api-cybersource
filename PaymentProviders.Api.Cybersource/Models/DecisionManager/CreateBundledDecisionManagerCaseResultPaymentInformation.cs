using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateBundledDecisionManagerCaseResultPaymentInformation
{
    [JsonProperty("binCountry")]
    public string? BinCountry { get; set; }

    [JsonProperty("accountType")]
    public string? AccountType { get; set; }

    [JsonProperty("issuer")]
    public string? Issuer { get; set; }

    [JsonProperty("scheme")]
    public string? Scheme { get; set; }

    [JsonProperty("bin")]
    public string? Bin { get; set; }
}
