using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class GetTransactionResultLinks
{
    [JsonProperty("self")]
    public Self? Self { get; set; }

    [JsonProperty("relatedTransactions")]
    public List<Self>? RelatedTransactions { get; set; }
}
