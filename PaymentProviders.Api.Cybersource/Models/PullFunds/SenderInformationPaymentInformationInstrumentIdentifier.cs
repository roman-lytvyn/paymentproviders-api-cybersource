using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class SenderInformationPaymentInformationInstrumentIdentifier
{
    [JsonProperty("id")]
    public string? Id { get; set; }
}
