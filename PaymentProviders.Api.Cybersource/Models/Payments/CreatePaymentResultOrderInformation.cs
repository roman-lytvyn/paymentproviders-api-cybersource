using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePaymentResultOrderInformation
{
    [JsonProperty("amountDetails")]
    public OrderInformationAmountDetails? AmountDetails { get; set; }

    [JsonProperty("invoiceDetails")]
    public OrderInformationInvoiceDetails? InvoiceDetails { get; set; }

    [JsonProperty("rewardPointsDetails")]
    public RewardPointsDetails? RewardPointsDetails { get; set; }

    [JsonProperty("billTo")]
    public OrderInformationBillTo? BillTo { get; set; }

    [JsonProperty("shipTo")]
    public OrderInformationShipTo? ShipTo { get; set; }
}
