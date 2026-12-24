using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class RefreshPaymentStatusResultIssuerInformation
{
    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("code")]
    public string? Code { get; set; }
}
