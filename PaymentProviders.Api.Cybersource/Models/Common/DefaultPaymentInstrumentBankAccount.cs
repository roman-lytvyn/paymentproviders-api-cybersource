using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class DefaultPaymentInstrumentBankAccount
{
    [JsonProperty("type")]
    public string? Type { get; set; }
}
