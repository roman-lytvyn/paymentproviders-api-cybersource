using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class TokenInformationPaymentInstrument
{
    [JsonProperty("default")]
    public bool? Default { get; set; }
}
