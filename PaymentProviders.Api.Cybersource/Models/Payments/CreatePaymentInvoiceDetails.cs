using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePaymentInvoiceDetails
{
    [JsonProperty("barcodeNumber")]
    public string? BarcodeNumber { get; set; }
}
