using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class PayerAuthSetupProcessingInformation
{
    [JsonProperty("paymentSolution")]
    public string? PaymentSolution { get; set; }

    [JsonProperty("visaCheckoutId")]
    public string? VisaCheckoutId { get; set; }
}
