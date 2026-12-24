using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class BillingAgreementsDeRegistrationResultPaymentInformationEWallet
{
    [JsonProperty("accountId")]
    public string? AccountId { get; set; }
}
