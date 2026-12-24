using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class GetAllPaymentLinksResultLinks
{
    [JsonProperty("_links")]
    public GetPlansResultLinks? Links { get; set; }

    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("createdDate")]
    public string? CreatedDate { get; set; }

    [JsonProperty("processingInformation")]
    public LinksProcessingInformation? ProcessingInformation { get; set; }

    [JsonProperty("purchaseInformation")]
    public PurchaseInformation? PurchaseInformation { get; set; }

    [JsonProperty("orderInformation")]
    public LinksOrderInformation? OrderInformation { get; set; }
}
