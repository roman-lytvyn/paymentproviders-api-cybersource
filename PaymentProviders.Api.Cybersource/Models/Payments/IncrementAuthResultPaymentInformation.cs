using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class IncrementAuthResultPaymentInformation
{
    [JsonProperty("accountFeatures")]
    public PaymentInformationAccountFeatures? AccountFeatures { get; set; }
}
