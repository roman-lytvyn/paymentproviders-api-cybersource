using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class SenderInformationPersonalIdentification
{
    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("personalIdType")]
    public string? PersonalIdType { get; set; }

    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("issuingCountry")]
    public string? IssuingCountry { get; set; }
}
