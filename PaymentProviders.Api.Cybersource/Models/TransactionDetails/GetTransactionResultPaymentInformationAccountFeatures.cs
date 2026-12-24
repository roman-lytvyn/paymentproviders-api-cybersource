using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class GetTransactionResultPaymentInformationAccountFeatures
{
    [JsonProperty("balanceAmount")]
    public string? BalanceAmount { get; set; }

    [JsonProperty("previousBalanceAmount")]
    public string? PreviousBalanceAmount { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }
}
