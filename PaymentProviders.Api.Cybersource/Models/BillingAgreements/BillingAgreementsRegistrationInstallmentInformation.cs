using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class BillingAgreementsRegistrationInstallmentInformation
{
    [JsonProperty("alertPreference")]
    public string? AlertPreference { get; set; }

    [JsonProperty("firstInstallmentDate")]
    public string? FirstInstallmentDate { get; set; }

    [JsonProperty("identifier")]
    public string? Identifier { get; set; }

    [JsonProperty("lastInstallmentDate")]
    public string? LastInstallmentDate { get; set; }

    [JsonProperty("maxAmount")]
    public string? MaxAmount { get; set; }

    [JsonProperty("minAmount")]
    public string? MinAmount { get; set; }

    [JsonProperty("paymentType")]
    public string? PaymentType { get; set; }

    [JsonProperty("preferredDay")]
    public string? PreferredDay { get; set; }

    [JsonProperty("sequence")]
    public long? Sequence { get; set; }
}
