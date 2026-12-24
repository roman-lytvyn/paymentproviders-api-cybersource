using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateFxRatesProcessingInformation
{
    [JsonProperty("transactionType")]
    public string? TransactionType { get; set; }

    [JsonProperty("clearingSystem")]
    public string? ClearingSystem { get; set; }

    [JsonProperty("transactionTypeIndicator")]
    public string? TransactionTypeIndicator { get; set; }

    [JsonProperty("routing")]
    public ProcessingInformationRouting? Routing { get; set; }
}
