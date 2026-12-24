using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateInvoiceInvoiceInformation
{
    [JsonProperty("invoiceNumber")]
    public string? InvoiceNumber { get; set; }

    [JsonProperty("transactionReferenceNumber")]
    public string? TransactionReferenceNumber { get; set; }

    [JsonProperty("description")]
    public string? Description { get; set; }

    [JsonProperty("dueDate")]
    public string? DueDate { get; set; }

    [JsonProperty("expirationDate")]
    public string? ExpirationDate { get; set; }

    [JsonProperty("sendImmediately")]
    public bool? SendImmediately { get; set; }

    [JsonProperty("allowPartialPayments")]
    public bool? AllowPartialPayments { get; set; }

    [JsonProperty("deliveryMode")]
    public string? DeliveryMode { get; set; }
}
