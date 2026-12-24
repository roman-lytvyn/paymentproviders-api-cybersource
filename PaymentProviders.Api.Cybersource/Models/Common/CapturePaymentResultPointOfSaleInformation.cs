using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CapturePaymentResultPointOfSaleInformation
{
    [JsonProperty("terminalId")]
    public string? TerminalId { get; set; }

    [JsonProperty("encryptedKeyId")]
    public string? EncryptedKeyId { get; set; }
}
