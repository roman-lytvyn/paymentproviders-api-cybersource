using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CalculateTaxOrderInformation
{
    [JsonProperty("amountDetails")]
    public CreateBundledDecisionManagerCaseResultOrderInformationAmountDetails? AmountDetails { get; set; }

    [JsonProperty("billTo")]
    public CalculateTaxOrderInformationBillTo? BillTo { get; set; }

    [JsonProperty("shippingDetails")]
    public CalculateTaxOrderInformationShippingDetails? ShippingDetails { get; set; }

    [JsonProperty("shipTo")]
    public CalculateTaxOrderInformationShipTo? ShipTo { get; set; }

    [JsonProperty("lineItems")]
    public List<CalculateTaxOrderInformationLineItems>? LineItems { get; set; }

    [JsonProperty("invoiceDetails")]
    public CalculateTaxOrderInformationInvoiceDetails? InvoiceDetails { get; set; }

    [JsonProperty("orderAcceptance")]
    public OrderAcceptance? OrderAcceptance { get; set; }

    [JsonProperty("orderOrigin")]
    public OrderOrigin? OrderOrigin { get; set; }
}
