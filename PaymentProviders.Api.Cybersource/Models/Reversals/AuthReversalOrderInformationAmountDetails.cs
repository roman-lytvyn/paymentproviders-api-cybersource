using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class AuthReversalOrderInformationAmountDetails
{
    [JsonProperty("serviceFeeAmount")]
    public string? ServiceFeeAmount { get; set; }
}
