using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class InvoicesOrderInformation
{
    [JsonProperty("amountDetails")]
    public InvoicesOrderInformationAmountDetails? AmountDetails { get; set; }
}
