using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class MitVoidProcessingInformation
{
    [JsonProperty("paymentId")]
    public string? PaymentId { get; set; }
}
