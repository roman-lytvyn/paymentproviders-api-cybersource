using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class RefreshPaymentStatusResultPaymentInformationPaymentType
{
    [JsonProperty("method")]
    public PaymentInformationPaymentTypeMethod2? Method { get; set; }
}
