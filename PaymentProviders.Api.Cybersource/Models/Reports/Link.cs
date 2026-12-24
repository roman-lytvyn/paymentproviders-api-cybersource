using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class Link
{
    [JsonProperty("reportDownload")]
    public ReportDownload? ReportDownload { get; set; }
}
