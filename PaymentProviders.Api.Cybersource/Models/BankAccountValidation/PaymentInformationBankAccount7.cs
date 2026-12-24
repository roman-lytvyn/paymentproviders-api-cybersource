using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class PaymentInformationBankAccount7
{
    [JsonProperty("number")]
    public string? Number { get; set; }
}
