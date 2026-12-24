using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class OrderInformationInvoiceDetails
{
    [JsonProperty("level3TransmissionStatus")]
    public string? Level3TransmissionStatus { get; set; }

    [JsonProperty("salesSlipNumber")]
    public long? SalesSlipNumber { get; set; }
}
