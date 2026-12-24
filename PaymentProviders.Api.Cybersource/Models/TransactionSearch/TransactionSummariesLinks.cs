using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class TransactionSummariesLinks
{
    [JsonProperty("transactionDetail")]
    public Self? TransactionDetail { get; set; }
}
