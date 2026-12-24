using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class UpdatePaymentLinkProcessingInformation
{
    [JsonProperty("linkType")]
    public string? LinkType { get; set; }

    [JsonProperty("requestPhone")]
    public bool? RequestPhone { get; set; }

    [JsonProperty("requestShipping")]
    public bool? RequestShipping { get; set; }
}
