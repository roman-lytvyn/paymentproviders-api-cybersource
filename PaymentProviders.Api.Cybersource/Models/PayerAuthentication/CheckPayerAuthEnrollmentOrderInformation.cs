using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CheckPayerAuthEnrollmentOrderInformation
{
    [JsonProperty("amountDetails")]
    public CheckPayerAuthEnrollmentOrderInformationAmountDetails? AmountDetails { get; set; }

    [JsonProperty("preOrder")]
    public string? PreOrder { get; set; }

    [JsonProperty("preOrderDate")]
    public string? PreOrderDate { get; set; }

    [JsonProperty("reordered")]
    public bool? Reordered { get; set; }

    [JsonProperty("shipTo")]
    public CheckPayerAuthEnrollmentOrderInformationShipTo? ShipTo { get; set; }

    [JsonProperty("lineItems")]
    public List<CheckPayerAuthEnrollmentOrderInformationLineItems>? LineItems { get; set; }

    [JsonProperty("billTo")]
    public CheckPayerAuthEnrollmentOrderInformationBillTo? BillTo { get; set; }

    [JsonProperty("totalOffersCount")]
    public string? TotalOffersCount { get; set; }
}
