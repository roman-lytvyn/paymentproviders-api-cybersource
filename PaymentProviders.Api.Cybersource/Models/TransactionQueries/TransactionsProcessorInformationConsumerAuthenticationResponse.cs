using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class TransactionsProcessorInformationConsumerAuthenticationResponse
{
    [JsonProperty("code")]
    public string? Code { get; set; }
}
