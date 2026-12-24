using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class BillingAgreementsRegistrationPaymentInformationBank
{
    [JsonProperty("account")]
    public PaymentInformationBankAccount3? Account { get; set; }

    [JsonProperty("iban")]
    public string? Iban { get; set; }

    [JsonProperty("swiftCode")]
    public string? SwiftCode { get; set; }

    [JsonProperty("scheme")]
    public string? Scheme { get; set; }

    [JsonProperty("accountAlias")]
    public BankAccountAlias? AccountAlias { get; set; }
}
