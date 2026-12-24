using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class PaymentInformationBank
{
    [JsonProperty("account")]
    public BankAccount? Account { get; set; }

    [JsonProperty("correctedRoutingNumber")]
    public string? CorrectedRoutingNumber { get; set; }
}
