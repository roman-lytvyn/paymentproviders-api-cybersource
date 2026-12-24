using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateSubscriptionSubscriptionInformation
{
    [JsonProperty("code")]
    public string? Code { get; set; }

    [JsonProperty("planId")]
    public string? PlanId { get; set; }

    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("startDate")]
    public string? StartDate { get; set; }

    [JsonProperty("originalTransactionId")]
    public string? OriginalTransactionId { get; set; }

    [JsonProperty("originalTransactionAuthorizedAmount")]
    public string? OriginalTransactionAuthorizedAmount { get; set; }
}
