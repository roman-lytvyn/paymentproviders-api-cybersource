using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateOrderOrderInformation
{
    [JsonProperty("amountDetails")]
    public CreateOrderOrderInformationAmountDetails? AmountDetails { get; set; }

    [JsonProperty("billTo")]
    public CreateOrderOrderInformationBillTo? BillTo { get; set; }

    [JsonProperty("shipTo")]
    public CreateOrderOrderInformationShipTo? ShipTo { get; set; }

    [JsonProperty("lineItems")]
    public List<CreateOrderOrderInformationLineItems>? LineItems { get; set; }

    [JsonProperty("invoiceDetails")]
    public BillingAgreementsRegistrationOrderInformationInvoiceDetails? InvoiceDetails { get; set; }
}
