using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class InvoiceHistory
{
    [JsonProperty("event")]
    public string? Event { get; set; }

    [JsonProperty("date")]
    public string? Date { get; set; }

    [JsonProperty("transactionDetails")]
    public TransactionDetails? TransactionDetails { get; set; }
}
