using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateFxRatesResultProcessingInformation
{
    [JsonProperty("routing")]
    public CreateFxRatesResultProcessingInformationRouting? Routing { get; set; }
}
