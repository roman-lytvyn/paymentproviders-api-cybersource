using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateOrderRequestResultProcessingInformation
{
    [JsonProperty("intentsId")]
    public string? IntentsId { get; set; }
}
