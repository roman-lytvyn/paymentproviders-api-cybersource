using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class ProcessorInformationCustomer
{
    [JsonProperty("personalIdResult")]
    public string? PersonalIdResult { get; set; }
}
