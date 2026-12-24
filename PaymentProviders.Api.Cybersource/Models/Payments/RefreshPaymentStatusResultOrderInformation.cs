using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class RefreshPaymentStatusResultOrderInformation
{
    [JsonProperty("referenceId")]
    public string? ReferenceId { get; set; }

    [JsonProperty("description")]
    public string? Description { get; set; }

    [JsonProperty("customId")]
    public string? CustomId { get; set; }

    [JsonProperty("merchantDescriptor")]
    public OrderInformationMerchantDescriptor? MerchantDescriptor { get; set; }

    [JsonProperty("billTo")]
    public RefreshPaymentStatusResultOrderInformationBillTo? BillTo { get; set; }

    [JsonProperty("shipTo")]
    public RefreshPaymentStatusResultOrderInformationShipTo? ShipTo { get; set; }

    [JsonProperty("amountDetails")]
    public RefreshPaymentStatusResultOrderInformationAmountDetails? AmountDetails { get; set; }
}
