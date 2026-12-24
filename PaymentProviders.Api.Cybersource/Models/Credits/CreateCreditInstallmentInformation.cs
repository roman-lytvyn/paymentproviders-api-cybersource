using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateCreditInstallmentInformation
{
    [JsonProperty("planType")]
    public string? PlanType { get; set; }
}
