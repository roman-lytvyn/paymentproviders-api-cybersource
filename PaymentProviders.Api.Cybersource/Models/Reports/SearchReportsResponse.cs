using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class SearchReportsResponse
{
    [JsonProperty("reportSearchResults")]
    public List<ReportSearchResults>? ReportSearchResults { get; set; }
}
