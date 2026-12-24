using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class TransactionSummariesTravelInformation
{
    [JsonProperty("transit")]
    public TransactionSummariesTravelInformationTransit? Transit { get; set; }
}
