using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePaymentLinkResultPurchaseInformation
{
    [JsonProperty("purchaseNumber")]
    public string? PurchaseNumber { get; set; }

    [JsonProperty("transactionReferenceNumber")]
    public string? TransactionReferenceNumber { get; set; }

    [JsonProperty("expirationDate")]
    public string? ExpirationDate { get; set; }

    [JsonProperty("expirationAmount")]
    public string? ExpirationAmount { get; set; }

    [JsonProperty("expirationQuantity")]
    public string? ExpirationQuantity { get; set; }

    [JsonProperty("createdDate")]
    public string? CreatedDate { get; set; }

    [JsonProperty("paymentLink")]
    public string? PaymentLink { get; set; }
}
