using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class RefreshPaymentStatusResultProcessorInformation
{
    [JsonProperty("transactionId")]
    public string? TransactionId { get; set; }

    [JsonProperty("tradeNumber")]
    public string? TradeNumber { get; set; }

    [JsonProperty("rawResponse")]
    public string? RawResponse { get; set; }

    [JsonProperty("rawResponseLocal")]
    public string? RawResponseLocal { get; set; }

    [JsonProperty("responseDetails")]
    public string? ResponseDetails { get; set; }

    [JsonProperty("responseCode")]
    public string? ResponseCode { get; set; }

    [JsonProperty("sellerProtection")]
    public SellerProtection? SellerProtection { get; set; }

    [JsonProperty("paymentUrl")]
    public string? PaymentUrl { get; set; }

    [JsonProperty("avs")]
    public ProcessorInformationAvs? Avs { get; set; }
}
