using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CustomerAccountPreviousOrder
{
    [JsonProperty("date")]
    public string? Date { get; set; }
}
