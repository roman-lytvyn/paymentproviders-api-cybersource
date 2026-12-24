using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class OctCreatePaymentResultOrderInformation
{
    [JsonProperty("amountDetails")]
    public OctCreatePaymentResultOrderInformationAmountDetails? AmountDetails { get; set; }
}
