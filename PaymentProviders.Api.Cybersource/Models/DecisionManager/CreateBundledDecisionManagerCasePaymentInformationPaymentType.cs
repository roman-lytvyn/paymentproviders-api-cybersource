using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateBundledDecisionManagerCasePaymentInformationPaymentType
{
    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("method")]
    public PaymentInformationPaymentTypeMethod5? Method { get; set; }
}
