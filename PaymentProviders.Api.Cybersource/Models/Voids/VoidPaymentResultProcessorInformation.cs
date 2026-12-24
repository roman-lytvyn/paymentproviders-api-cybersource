using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class VoidPaymentResultProcessorInformation
{
    [JsonProperty("responseCode")]
    public string? ResponseCode { get; set; }

    [JsonProperty("responseDetails")]
    public string? ResponseDetails { get; set; }

    [JsonProperty("transactionId")]
    public string? TransactionId { get; set; }
}
