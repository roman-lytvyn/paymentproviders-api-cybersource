using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateOrderRequestResultPaymentInformation
{
    [JsonProperty("eWallet")]
    public CreateOrderRequestResultPaymentInformationEWallet? EWallet { get; set; }
}
