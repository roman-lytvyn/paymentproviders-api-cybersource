using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class RefreshPaymentStatusAgreementInformation
{
    [JsonProperty("agreementId")]
    public string? AgreementId { get; set; }
}
