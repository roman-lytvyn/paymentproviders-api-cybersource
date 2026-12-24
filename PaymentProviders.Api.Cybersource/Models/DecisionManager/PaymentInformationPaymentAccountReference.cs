using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class PaymentInformationPaymentAccountReference
{
    [JsonProperty("id")]
    public string? Id { get; set; }
}
