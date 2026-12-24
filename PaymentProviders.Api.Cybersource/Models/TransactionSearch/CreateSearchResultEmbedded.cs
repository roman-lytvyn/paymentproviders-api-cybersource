using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateSearchResultEmbedded
{
    [JsonProperty("transactionSummaries")]
    public List<TransactionSummaries>? TransactionSummaries { get; set; }
}
