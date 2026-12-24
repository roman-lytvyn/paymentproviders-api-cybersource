using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateOrderRequestResultProcessorInformation
{
    [JsonProperty("sellerProtection")]
    public ProcessorInformationSellerProtection? SellerProtection { get; set; }

    [JsonProperty("avs")]
    public ProcessorInformationAvs? Avs { get; set; }

    [JsonProperty("transactionId")]
    public string? TransactionId { get; set; }

    [JsonProperty("responseDetails")]
    public string? ResponseDetails { get; set; }
}
