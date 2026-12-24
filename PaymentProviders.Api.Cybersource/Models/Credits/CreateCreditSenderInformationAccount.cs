using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateCreditSenderInformationAccount
{
    [JsonProperty("number")]
    public string? Number { get; set; }

    [JsonProperty("fundsSource")]
    public string? FundsSource { get; set; }
}
