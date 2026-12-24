using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePushFundsTransferSenderInformationAccount
{
    [JsonProperty("fundsSource")]
    public string? FundsSource { get; set; }

    [JsonProperty("number")]
    public string? Number { get; set; }
}
