using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class PaymentInformationCard
{
    [JsonProperty("sourceAccountType")]
    public string? SourceAccountType { get; set; }

    [JsonProperty("sourceAccountTypeDetails")]
    public string? SourceAccountTypeDetails { get; set; }
}
