using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class GetAllInvoicesResponse
{
    [JsonProperty("_links")]
    public GetAllInvoicesResultLinks? Links { get; set; }

    [JsonProperty("submitTimeUtc")]
    public string? SubmitTimeUtc { get; set; }

    [JsonProperty("totalInvoices")]
    public long? TotalInvoices { get; set; }

    [JsonProperty("invoices")]
    public List<Invoices>? Invoices { get; set; }
}
