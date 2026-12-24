using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateBundledDecisionManagerCaseOrderInformation
{
    [JsonProperty("amountDetails")]
    public CreateBundledDecisionManagerCaseOrderInformationAmountDetails? AmountDetails { get; set; }

    [JsonProperty("preOrder")]
    public string? PreOrder { get; set; }

    [JsonProperty("preOrderDate")]
    public string? PreOrderDate { get; set; }

    [JsonProperty("cutoffDateTime")]
    public string? CutoffDateTime { get; set; }

    [JsonProperty("reordered")]
    public bool? Reordered { get; set; }

    [JsonProperty("shippingDetails")]
    public CreateBundledDecisionManagerCaseOrderInformationShippingDetails? ShippingDetails { get; set; }

    [JsonProperty("shipTo")]
    public CreateBundledDecisionManagerCaseOrderInformationShipTo? ShipTo { get; set; }

    [JsonProperty("returnsAccepted")]
    public bool? ReturnsAccepted { get; set; }

    [JsonProperty("lineItems")]
    public List<CreateBundledDecisionManagerCaseOrderInformationLineItems>? LineItems { get; set; }

    [JsonProperty("billTo")]
    public CreateBundledDecisionManagerCaseOrderInformationBillTo? BillTo { get; set; }

    [JsonProperty("vouchers")]
    public List<OrderInformationVouchers>? Vouchers { get; set; }

    [JsonProperty("totalOffersCount")]
    public string? TotalOffersCount { get; set; }
}
