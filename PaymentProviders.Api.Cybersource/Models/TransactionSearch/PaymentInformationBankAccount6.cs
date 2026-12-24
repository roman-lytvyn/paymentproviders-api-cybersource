using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class PaymentInformationBankAccount6
{
    [JsonProperty("suffix")]
    public string? Suffix { get; set; }

    [JsonProperty("prefix")]
    public string? Prefix { get; set; }
}
