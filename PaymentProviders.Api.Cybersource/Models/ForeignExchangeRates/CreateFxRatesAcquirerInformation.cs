using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateFxRatesAcquirerInformation
{
    [JsonProperty("acquirerBin")]
    public string? AcquirerBin { get; set; }
}
