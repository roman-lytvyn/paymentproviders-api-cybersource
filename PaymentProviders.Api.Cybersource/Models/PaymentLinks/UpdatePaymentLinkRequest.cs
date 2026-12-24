using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class UpdatePaymentLinkRequest
{
    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("clientReferenceInformation")]
    public CreateInvoiceClientReferenceInformation? ClientReferenceInformation { get; set; }

    [JsonProperty("processingInformation")]
    public UpdatePaymentLinkProcessingInformation? ProcessingInformation { get; set; }

    [JsonProperty("purchaseInformation")]
    public UpdatePaymentLinkPurchaseInformation? PurchaseInformation { get; set; }

    [JsonProperty("orderInformation")]
    public UpdatePaymentLinkOrderInformation? OrderInformation { get; set; }

    [JsonProperty("merchantDefinedFieldValues")]
    public List<MerchantDefinedFieldValues>? MerchantDefinedFieldValues { get; set; }
}
