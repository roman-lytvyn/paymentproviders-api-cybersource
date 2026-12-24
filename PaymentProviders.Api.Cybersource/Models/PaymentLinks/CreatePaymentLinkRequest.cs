using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePaymentLinkRequest
{
    [JsonProperty("clientReferenceInformation")]
    public CreateInvoiceClientReferenceInformation? ClientReferenceInformation { get; set; }

    [JsonProperty("processingInformation")]
    public CreatePaymentLinkProcessingInformation? ProcessingInformation { get; set; }

    [JsonProperty("purchaseInformation")]
    public CreatePaymentLinkPurchaseInformation? PurchaseInformation { get; set; }

    [JsonProperty("orderInformation")]
    public CreatePaymentLinkOrderInformation? OrderInformation { get; set; }

    [JsonProperty("merchantDefinedFieldValues")]
    public List<MerchantDefinedFieldValues>? MerchantDefinedFieldValues { get; set; }
}
