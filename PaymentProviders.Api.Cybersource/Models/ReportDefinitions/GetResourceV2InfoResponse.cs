using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class GetResourceV2InfoResponse
{
    [JsonProperty("reportDefinitions")]
    public List<ReportDefinitions>? ReportDefinitions { get; set; }
}
