using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class IncrementAuthResultOrderInformationInvoiceDetails
{
    [JsonProperty("productId")]
    public string? ProductId { get; set; }
}
