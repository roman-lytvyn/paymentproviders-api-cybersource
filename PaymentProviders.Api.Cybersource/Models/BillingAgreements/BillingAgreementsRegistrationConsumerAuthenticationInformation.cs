using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class BillingAgreementsRegistrationConsumerAuthenticationInformation
{
    [JsonProperty("authenticationTransactionContextId")]
    public string? AuthenticationTransactionContextId { get; set; }

    [JsonProperty("cavv")]
    public string? Cavv { get; set; }

    [JsonProperty("transactionToken")]
    public string? TransactionToken { get; set; }

    [JsonProperty("xid")]
    public string? Xid { get; set; }
}
