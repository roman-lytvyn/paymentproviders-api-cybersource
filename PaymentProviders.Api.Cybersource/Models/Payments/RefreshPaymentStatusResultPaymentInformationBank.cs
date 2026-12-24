using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class RefreshPaymentStatusResultPaymentInformationBank
{
    [JsonProperty("account")]
    public PaymentInformationBankAccount2? Account { get; set; }
}
