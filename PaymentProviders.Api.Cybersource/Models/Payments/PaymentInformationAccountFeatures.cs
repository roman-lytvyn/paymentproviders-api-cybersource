using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class PaymentInformationAccountFeatures
{
    [JsonProperty("category")]
    public string? Category { get; set; }
}
