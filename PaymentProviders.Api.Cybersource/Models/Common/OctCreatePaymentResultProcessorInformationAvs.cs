using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class OctCreatePaymentResultProcessorInformationAvs
{
    [JsonProperty("code")]
    public string? Code { get; set; }
}
