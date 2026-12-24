using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class OrderInformationAmountDetailsSurcharge
{
    [JsonProperty("amount")]
    public string? Amount { get; set; }

    [JsonProperty("description")]
    public string? Description { get; set; }
}
