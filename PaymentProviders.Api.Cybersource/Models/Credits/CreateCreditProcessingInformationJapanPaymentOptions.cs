using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateCreditProcessingInformationJapanPaymentOptions
{
    [JsonProperty("paymentMethod")]
    public string? PaymentMethod { get; set; }

    [JsonProperty("installments")]
    public string? Installments { get; set; }
}
