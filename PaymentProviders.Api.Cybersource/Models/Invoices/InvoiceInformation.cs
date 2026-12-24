using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class InvoiceInformation
{
    [JsonProperty("dueDate")]
    public string? DueDate { get; set; }

    [JsonProperty("expirationDate")]
    public string? ExpirationDate { get; set; }
}
