using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class AddNegativeOrderInformationLineItems
{
    [JsonProperty("unitPrice")]
    public string? UnitPrice { get; set; }
}
