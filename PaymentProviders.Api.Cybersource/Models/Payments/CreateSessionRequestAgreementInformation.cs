using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateSessionRequestAgreementInformation
{
    [JsonProperty("indicator")]
    public string? Indicator { get; set; }

    [JsonProperty("description")]
    public string? Description { get; set; }
}
