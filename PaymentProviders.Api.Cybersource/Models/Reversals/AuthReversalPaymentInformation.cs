using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class AuthReversalPaymentInformation
{
    [JsonProperty("paymentType")]
    public PaymentInformationPaymentType? PaymentType { get; set; }

    [JsonProperty("merchantLimitedAcceptanceIndicator")]
    public string? MerchantLimitedAcceptanceIndicator { get; set; }
}
