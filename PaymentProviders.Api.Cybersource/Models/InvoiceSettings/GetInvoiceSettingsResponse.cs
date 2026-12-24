using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class GetInvoiceSettingsResponse
{
    [JsonProperty("submitTimeUtc")]
    public string? SubmitTimeUtc { get; set; }

    [JsonProperty("invoiceSettingsInformation")]
    public InvoiceSettingsInformation? InvoiceSettingsInformation { get; set; }

    [JsonProperty("merchantInformation")]
    public GetInvoiceSettingsResultMerchantInformation? MerchantInformation { get; set; }
}
