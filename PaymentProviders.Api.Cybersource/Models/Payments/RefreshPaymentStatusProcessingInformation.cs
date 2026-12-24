using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class RefreshPaymentStatusProcessingInformation
{
    [JsonProperty("actionList")]
    public List<string>? ActionList { get; set; }
}
