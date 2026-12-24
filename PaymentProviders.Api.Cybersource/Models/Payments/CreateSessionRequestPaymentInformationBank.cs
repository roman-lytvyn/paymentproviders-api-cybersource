using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateSessionRequestPaymentInformationBank
{
    [JsonProperty("swiftCode")]
    public string? SwiftCode { get; set; }

    [JsonProperty("account")]
    public PaymentInformationBankAccount4? Account { get; set; }
}
