using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class VoidPaymentOrderInformation
{
    [JsonProperty("amountDetails")]
    public ReversalInformationAmountDetails? AmountDetails { get; set; }
}
