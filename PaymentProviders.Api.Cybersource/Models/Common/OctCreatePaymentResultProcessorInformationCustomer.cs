using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class OctCreatePaymentResultProcessorInformationCustomer
{
    [JsonProperty("personalIdResult")]
    public string? PersonalIdResult { get; set; }
}
