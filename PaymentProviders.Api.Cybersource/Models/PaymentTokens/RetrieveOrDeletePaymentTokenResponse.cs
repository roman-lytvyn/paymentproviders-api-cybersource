using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class RetrieveOrDeletePaymentTokenResponse
{
    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("paymentInformation")]
    public RetrieveOrDeletePaymentTokenResultPaymentInformation? PaymentInformation { get; set; }

    [JsonProperty("orderInformation")]
    public RetrieveOrDeletePaymentTokenResultOrderInformation? OrderInformation { get; set; }
}
