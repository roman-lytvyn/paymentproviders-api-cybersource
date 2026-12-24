using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class AgreementInformation
{
    [JsonProperty("agreementId")]
    public string? AgreementId { get; set; }

    [JsonProperty("id")]
    public string? Id { get; set; }
}
