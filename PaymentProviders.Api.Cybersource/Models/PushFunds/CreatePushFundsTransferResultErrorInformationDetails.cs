using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePushFundsTransferResultErrorInformationDetails
{
    [JsonProperty("field")]
    public string? Field { get; set; }

    [JsonProperty("reason")]
    public string? Reason { get; set; }
}
