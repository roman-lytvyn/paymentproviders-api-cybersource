using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class UpdatePaymentLinkResponse
{
    [JsonProperty("_links")]
    public SubscriptionsIdPaymentsPutResultLinks? Links { get; set; }

    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("submitTimeUtc")]
    public string? SubmitTimeUtc { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("processingInformation")]
    public CreatePaymentLinkProcessingInformation? ProcessingInformation { get; set; }

    [JsonProperty("purchaseInformation")]
    public CreatePaymentLinkResultPurchaseInformation? PurchaseInformation { get; set; }

    [JsonProperty("orderInformation")]
    public CreatePaymentLinkResultOrderInformation? OrderInformation { get; set; }

    [JsonProperty("merchantDefinedFieldValuesWithDefinition")]
    public List<MerchantDefinedFieldValuesWithDefinition>? MerchantDefinedFieldValuesWithDefinition { get; set; }
}
