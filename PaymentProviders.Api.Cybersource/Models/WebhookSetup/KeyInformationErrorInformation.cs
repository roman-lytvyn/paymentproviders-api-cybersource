using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class KeyInformationErrorInformation
{
    [JsonProperty("reason")]
    public string? Reason { get; set; }

    [JsonProperty("details")]
    public List<KeyInformationErrorInformationDetails>? Details { get; set; }
}
