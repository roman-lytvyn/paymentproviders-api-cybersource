using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class PaymentInformationBankAccount3
{
    [JsonProperty("number")]
    public string? Number { get; set; }
}
