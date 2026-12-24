using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateOrderResultProcessorInformation
{
    [JsonProperty("transactionId")]
    public string? TransactionId { get; set; }

    [JsonProperty("networkTransactionId")]
    public string? NetworkTransactionId { get; set; }

    [JsonProperty("paymentUrl")]
    public string? PaymentUrl { get; set; }
}
