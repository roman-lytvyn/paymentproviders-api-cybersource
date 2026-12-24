using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CustomerInformationCompany
{
    [JsonProperty("name")]
    public string? Name { get; set; }
}
