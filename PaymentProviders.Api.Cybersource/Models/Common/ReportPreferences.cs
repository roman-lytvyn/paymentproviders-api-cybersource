using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class ReportPreferences
{
    [JsonProperty("signedAmounts")]
    public bool? SignedAmounts { get; set; }

    [JsonProperty("fieldNameConvention")]
    public string? FieldNameConvention { get; set; }
}
