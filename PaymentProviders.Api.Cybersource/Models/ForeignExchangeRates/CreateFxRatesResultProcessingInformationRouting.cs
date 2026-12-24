using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateFxRatesResultProcessingInformationRouting
{
    [JsonProperty("network")]
    public string? Network { get; set; }
}
