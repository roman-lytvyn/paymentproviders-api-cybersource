using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class TransactionsOrderInformation
{
    [JsonProperty("amountDetails")]
    public TransactionsOrderInformationAmountDetails? AmountDetails { get; set; }
}
