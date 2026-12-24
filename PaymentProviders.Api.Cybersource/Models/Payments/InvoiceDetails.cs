using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class InvoiceDetails
{
    [JsonProperty("invoiceNumber")]
    public string? InvoiceNumber { get; set; }

    [JsonProperty("barcodeNumber")]
    public string? BarcodeNumber { get; set; }

    [JsonProperty("expirationDate")]
    public string? ExpirationDate { get; set; }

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

    [JsonProperty("merchandiseCode")]
    public long? MerchandiseCode { get; set; }

    [JsonProperty("transactionAdviceAddendum")]
    public List<TransactionAdviceAddendum>? TransactionAdviceAddendum { get; set; }

    [JsonProperty("referenceDataCode")]
    public string? ReferenceDataCode { get; set; }

    [JsonProperty("referenceDataNumber")]
    public string? ReferenceDataNumber { get; set; }

    [JsonProperty("salesSlipNumber")]
    public long? SalesSlipNumber { get; set; }

    [JsonProperty("invoiceDate")]
    public string? InvoiceDate { get; set; }

    [JsonProperty("costCenter")]
    public string? CostCenter { get; set; }

    [JsonProperty("issuerMessage")]
    public string? IssuerMessage { get; set; }

    [JsonProperty("productDescription")]
    public string? ProductDescription { get; set; }
}
