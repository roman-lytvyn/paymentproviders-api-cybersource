using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CheckPayerAuthEnrollmentRiskInformationBuyerHistory
{
    [JsonProperty("customerAccount")]
    public RiskInformationBuyerHistoryCustomerAccount? CustomerAccount { get; set; }

    [JsonProperty("accountHistory")]
    public AccountHistory? AccountHistory { get; set; }

    [JsonProperty("accountPurchases")]
    public long? AccountPurchases { get; set; }

    [JsonProperty("addCardAttempts")]
    public long? AddCardAttempts { get; set; }

    [JsonProperty("priorSuspiciousActivity")]
    public bool? PriorSuspiciousActivity { get; set; }

    [JsonProperty("paymentAccountHistory")]
    public string? PaymentAccountHistory { get; set; }

    [JsonProperty("paymentAccountDate")]
    public long? PaymentAccountDate { get; set; }

    [JsonProperty("transactionCountDay")]
    public long? TransactionCountDay { get; set; }

    [JsonProperty("transactionCountYear")]
    public long? TransactionCountYear { get; set; }
}
