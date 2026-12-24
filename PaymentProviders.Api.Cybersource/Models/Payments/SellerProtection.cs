using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class SellerProtection
{
    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("eligibility")]
    public string? Eligibility { get; set; }

    [JsonProperty("disputeCategories")]
    public List<string>? DisputeCategories { get; set; }

    [JsonProperty("eligibilityType")]
    public string? EligibilityType { get; set; }
}
