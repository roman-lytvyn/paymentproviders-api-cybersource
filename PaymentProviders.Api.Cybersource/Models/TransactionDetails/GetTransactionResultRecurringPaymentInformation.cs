using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class GetTransactionResultRecurringPaymentInformation
{
    [JsonProperty("amountType")]
    public string? AmountType { get; set; }
}
