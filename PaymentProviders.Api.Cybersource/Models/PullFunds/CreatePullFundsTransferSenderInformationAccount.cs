using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePullFundsTransferSenderInformationAccount
{
    [JsonProperty("fundsSource")]
    public string? FundsSource { get; set; }

    [JsonProperty("number")]
    public string? Number { get; set; }
}
