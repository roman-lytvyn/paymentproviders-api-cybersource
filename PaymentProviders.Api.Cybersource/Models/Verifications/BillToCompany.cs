using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class BillToCompany
{
    [JsonProperty("name")]
    public string? Name { get; set; }
}
