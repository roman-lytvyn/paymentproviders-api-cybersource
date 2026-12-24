using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class PlanInformation
{
    [JsonProperty("code")]
    public string? Code { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("description")]
    public string? Description { get; set; }

    [JsonProperty("billingPeriod")]
    public BillingPeriod? BillingPeriod { get; set; }

    [JsonProperty("billingCycles")]
    public BillingCycles? BillingCycles { get; set; }
}
