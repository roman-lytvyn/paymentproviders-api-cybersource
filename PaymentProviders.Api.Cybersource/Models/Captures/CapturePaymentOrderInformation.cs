using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CapturePaymentOrderInformation
{
    [JsonProperty("amountDetails")]
    public CapturePaymentOrderInformationAmountDetails? AmountDetails { get; set; }

    [JsonProperty("billTo")]
    public CapturePaymentOrderInformationBillTo? BillTo { get; set; }

    [JsonProperty("shipTo")]
    public CapturePaymentOrderInformationShipTo? ShipTo { get; set; }

    [JsonProperty("lineItems")]
    public List<CapturePaymentOrderInformationLineItems>? LineItems { get; set; }

    [JsonProperty("invoiceDetails")]
    public CapturePaymentOrderInformationInvoiceDetails? InvoiceDetails { get; set; }

    [JsonProperty("shippingDetails")]
    public OrderInformationShippingDetails? ShippingDetails { get; set; }
}
