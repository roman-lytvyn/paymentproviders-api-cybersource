using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class RefundPaymentPaymentInformationPaymentType
{
    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("subTypeName")]
    public string? SubTypeName { get; set; }

    [JsonProperty("method")]
    public PaymentInformationPaymentTypeMethod? Method { get; set; }
}
