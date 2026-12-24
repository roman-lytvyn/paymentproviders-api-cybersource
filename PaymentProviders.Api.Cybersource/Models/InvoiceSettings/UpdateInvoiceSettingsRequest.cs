using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class UpdateInvoiceSettingsRequest
{
    [JsonProperty("invoiceSettingsInformation")]
    public UpdateInvoiceSettingsInvoiceSettingsInformation? InvoiceSettingsInformation { get; set; }
}
