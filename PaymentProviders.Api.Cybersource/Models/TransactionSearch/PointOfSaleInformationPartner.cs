using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class PointOfSaleInformationPartner
{
    [JsonProperty("originalTransactionId")]
    public string? OriginalTransactionId { get; set; }
}
