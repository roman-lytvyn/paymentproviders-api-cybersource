using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class IncrementAuthResultOrderInformation
{
    [JsonProperty("amountDetails")]
    public OrderInformationAmountDetails? AmountDetails { get; set; }

    [JsonProperty("invoiceDetails")]
    public IncrementAuthResultOrderInformationInvoiceDetails? InvoiceDetails { get; set; }
}
