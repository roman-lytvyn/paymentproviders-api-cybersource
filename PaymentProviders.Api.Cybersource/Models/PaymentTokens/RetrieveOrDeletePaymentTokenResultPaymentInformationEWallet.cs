using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class RetrieveOrDeletePaymentTokenResultPaymentInformationEWallet
{
    [JsonProperty("accountId")]
    public string? AccountId { get; set; }
}
