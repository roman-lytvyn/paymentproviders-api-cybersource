using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class Invoices
{
    [JsonProperty("_links")]
    public GetAllInvoicesResultLinks? Links { get; set; }

    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("createdDate")]
    public string? CreatedDate { get; set; }

    [JsonProperty("customerInformation")]
    public CustomerInformation? CustomerInformation { get; set; }

    [JsonProperty("invoiceInformation")]
    public InvoiceInformation? InvoiceInformation { get; set; }

    [JsonProperty("orderInformation")]
    public InvoicesOrderInformation? OrderInformation { get; set; }
}
