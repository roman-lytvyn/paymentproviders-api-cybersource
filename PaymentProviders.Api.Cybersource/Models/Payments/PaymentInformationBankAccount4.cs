using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class PaymentInformationBankAccount4
{
    [JsonProperty("number")]
    public string? Number { get; set; }

    [JsonProperty("iban")]
    public string? Iban { get; set; }
}
