using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateSessionRequestOrderInformationBillTo
{
    [JsonProperty("name")]
    public string? Name { get; set; }
}
