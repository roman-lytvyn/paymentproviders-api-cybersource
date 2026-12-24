using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class TransactionSummariesProcessingInformation
{
    [JsonProperty("paymentSolution")]
    public string? PaymentSolution { get; set; }

    [JsonProperty("businessApplicationId")]
    public string? BusinessApplicationId { get; set; }

    [JsonProperty("commerceIndicator")]
    public string? CommerceIndicator { get; set; }

    [JsonProperty("commerceIndicatorLabel")]
    public string? CommerceIndicatorLabel { get; set; }
}
