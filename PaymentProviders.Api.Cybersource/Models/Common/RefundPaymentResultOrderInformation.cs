using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class RefundPaymentResultOrderInformation
{
    [JsonProperty("amountDetails")]
    public RefundPaymentResultOrderInformationAmountDetails? AmountDetails { get; set; }

    [JsonProperty("invoiceDetails")]
    public CapturePaymentResultOrderInformationInvoiceDetails? InvoiceDetails { get; set; }
}
