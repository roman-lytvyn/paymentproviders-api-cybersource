using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateSessionRequestResultProcessorInformation
{
    [JsonProperty("transactionId")]
    public string? TransactionId { get; set; }

    [JsonProperty("paymentUrl")]
    public string? PaymentUrl { get; set; }

    [JsonProperty("responseDetails")]
    public string? ResponseDetails { get; set; }

    [JsonProperty("token")]
    public string? Token { get; set; }

    [JsonProperty("responseCode")]
    public string? ResponseCode { get; set; }
}
