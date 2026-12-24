using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class TransactionSummariesPaymentInformationBank
{
    [JsonProperty("account")]
    public PaymentInformationBankAccount6? Account { get; set; }
}
