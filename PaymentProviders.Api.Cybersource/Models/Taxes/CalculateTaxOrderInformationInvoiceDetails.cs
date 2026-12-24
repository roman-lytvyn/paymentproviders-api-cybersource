using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CalculateTaxOrderInformationInvoiceDetails
{
    [JsonProperty("invoiceDate")]
    public string? InvoiceDate { get; set; }
}
