using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePlanResultPlanInformation
{
    [JsonProperty("code")]
    public string? Code { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }
}
