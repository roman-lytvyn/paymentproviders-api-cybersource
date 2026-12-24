using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class Sepa
{
    [JsonProperty("directDebit")]
    public SepaDirectDebit? DirectDebit { get; set; }
}
