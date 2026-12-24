using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePullFundsTransferRecipientInformationPersonalIdentification
{
    [JsonProperty("issuingCountry")]
    public string? IssuingCountry { get; set; }

    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("personalIdType")]
    public string? PersonalIdType { get; set; }
}
