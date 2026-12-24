using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class TransactionsProcessingInformation
{
    [JsonProperty("businessApplicationId")]
    public string? BusinessApplicationId { get; set; }

    [JsonProperty("commerceIndicator")]
    public string? CommerceIndicator { get; set; }

    [JsonProperty("payoutsOptions")]
    public TransactionsProcessingInformationPayoutsOptions? PayoutsOptions { get; set; }

    [JsonProperty("reconciliationId")]
    public string? ReconciliationId { get; set; }
}
