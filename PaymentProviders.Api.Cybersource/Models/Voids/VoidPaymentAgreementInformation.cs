using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class VoidPaymentAgreementInformation
{
    [JsonProperty("agreementId")]
    public string? AgreementId { get; set; }
}
