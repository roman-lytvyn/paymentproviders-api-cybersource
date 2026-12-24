using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CapturePaymentOrderInformationInvoiceDetails
{
    [JsonProperty("purchaseOrderNumber")]
    public string? PurchaseOrderNumber { get; set; }

    [JsonProperty("purchaseOrderDate")]
    public string? PurchaseOrderDate { get; set; }

    [JsonProperty("purchaseContactName")]
    public string? PurchaseContactName { get; set; }

    [JsonProperty("taxable")]
    public bool? Taxable { get; set; }

    [JsonProperty("vatInvoiceReferenceNumber")]
    public string? VatInvoiceReferenceNumber { get; set; }

    [JsonProperty("commodityCode")]
    public string? CommodityCode { get; set; }

    [JsonProperty("transactionAdviceAddendum")]
    public List<TransactionAdviceAddendum>? TransactionAdviceAddendum { get; set; }
}
