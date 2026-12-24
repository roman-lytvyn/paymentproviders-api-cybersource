using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class TransactionSummariesRiskInformation
{
    [JsonProperty("providers")]
    public Providers? Providers { get; set; }
}
