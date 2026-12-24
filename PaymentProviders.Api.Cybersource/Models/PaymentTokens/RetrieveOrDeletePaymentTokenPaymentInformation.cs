using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class RetrieveOrDeletePaymentTokenPaymentInformation
{
    [JsonProperty("paymentType")]
    public RefreshPaymentStatusPaymentInformationPaymentType? PaymentType { get; set; }

    [JsonProperty("tokenizedPaymentMethod")]
    public TokenizedPaymentMethod? TokenizedPaymentMethod { get; set; }
}
