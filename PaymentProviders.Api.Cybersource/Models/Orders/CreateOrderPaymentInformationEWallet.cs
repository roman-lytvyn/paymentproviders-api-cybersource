using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateOrderPaymentInformationEWallet
{
    [JsonProperty("accountId")]
    public string? AccountId { get; set; }
}
