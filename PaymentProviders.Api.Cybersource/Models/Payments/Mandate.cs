using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class Mandate
{
    [JsonProperty("clearingDate")]
    public string? ClearingDate { get; set; }
}
