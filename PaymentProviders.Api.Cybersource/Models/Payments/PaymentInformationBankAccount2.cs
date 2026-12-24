using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class PaymentInformationBankAccount2
{
    [JsonProperty("ibanSuffix")]
    public string? IbanSuffix { get; set; }
}
