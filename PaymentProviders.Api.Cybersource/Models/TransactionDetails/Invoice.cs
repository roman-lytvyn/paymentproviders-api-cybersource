using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class Invoice
{
    [JsonProperty("number")]
    public string? Number { get; set; }

    [JsonProperty("barcodeNumber")]
    public string? BarcodeNumber { get; set; }

    [JsonProperty("expirationDate")]
    public string? ExpirationDate { get; set; }
}
