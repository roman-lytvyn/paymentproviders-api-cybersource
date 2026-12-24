using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class GetTransactionResultTravelInformation
{
    [JsonProperty("transit")]
    public GetTransactionResultTravelInformationTransit? Transit { get; set; }
}
