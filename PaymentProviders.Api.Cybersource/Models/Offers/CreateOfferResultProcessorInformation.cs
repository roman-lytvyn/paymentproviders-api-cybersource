using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateOfferResultProcessorInformation
{
    [JsonProperty("responseCode")]
    public string? ResponseCode { get; set; }
}
