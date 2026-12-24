using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateSessionRequestProcessingInformation
{
    [JsonProperty("sessionType")]
    public string? SessionType { get; set; }

    [JsonProperty("paymentFlowMode")]
    public string? PaymentFlowMode { get; set; }

    [JsonProperty("actionList")]
    public List<string>? ActionList { get; set; }
}
