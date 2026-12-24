using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class GetTransactionResultOrderInformation
{
    [JsonProperty("billTo")]
    public GetTransactionResultOrderInformationBillTo? BillTo { get; set; }

    [JsonProperty("shipTo")]
    public GetTransactionResultOrderInformationShipTo? ShipTo { get; set; }

    [JsonProperty("lineItems")]
    public List<GetTransactionResultOrderInformationLineItems>? LineItems { get; set; }

    [JsonProperty("amountDetails")]
    public GetTransactionResultOrderInformationAmountDetails? AmountDetails { get; set; }

    [JsonProperty("shippingDetails")]
    public GetTransactionResultOrderInformationShippingDetails? ShippingDetails { get; set; }

    [JsonProperty("invoiceDetails")]
    public GetTransactionResultOrderInformationInvoiceDetails? InvoiceDetails { get; set; }
}
