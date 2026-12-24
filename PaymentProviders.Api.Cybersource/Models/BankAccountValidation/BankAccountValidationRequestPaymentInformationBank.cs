using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class BankAccountValidationRequestPaymentInformationBank
{
    [JsonProperty("routingNumber")]
    public string? RoutingNumber { get; set; }

    [JsonProperty("account")]
    public PaymentInformationBankAccount7? Account { get; set; }
}
