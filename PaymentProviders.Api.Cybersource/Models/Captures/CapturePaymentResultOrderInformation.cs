using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CapturePaymentResultOrderInformation
{
    [JsonProperty("amountDetails")]
    public CapturePaymentResultOrderInformationAmountDetails? AmountDetails { get; set; }

    [JsonProperty("invoiceDetails")]
    public CapturePaymentResultOrderInformationInvoiceDetails? InvoiceDetails { get; set; }
}
