using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateSessionRequestOrderInformation
{
    [JsonProperty("billTo")]
    public CreateSessionRequestOrderInformationBillTo? BillTo { get; set; }

    [JsonProperty("shipTo")]
    public CreateSessionRequestOrderInformationShipTo? ShipTo { get; set; }

    [JsonProperty("amountDetails")]
    public CreateSessionRequestOrderInformationAmountDetails? AmountDetails { get; set; }

    [JsonProperty("lineItems")]
    public List<CreateSessionRequestOrderInformationLineItems>? LineItems { get; set; }

    [JsonProperty("invoiceDetails")]
    public CreateSessionRequestOrderInformationInvoiceDetails? InvoiceDetails { get; set; }

    [JsonProperty("shippingDetails")]
    public CreateOrderRequestResultOrderInformationShippingDetails? ShippingDetails { get; set; }
}
