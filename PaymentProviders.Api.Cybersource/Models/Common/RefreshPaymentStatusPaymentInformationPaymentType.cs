using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class RefreshPaymentStatusPaymentInformationPaymentType
{
    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("method")]
    public PaymentInformationPaymentTypeMethod? Method { get; set; }
}
