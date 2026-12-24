using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CapturePaymentResultOrderInformationInvoiceDetails
{
    [JsonProperty("level3TransmissionStatus")]
    public string? Level3TransmissionStatus { get; set; }
}
