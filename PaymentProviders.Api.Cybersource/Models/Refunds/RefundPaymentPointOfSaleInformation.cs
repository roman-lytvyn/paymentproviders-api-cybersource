using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class RefundPaymentPointOfSaleInformation
{
    [JsonProperty("emv")]
    public RefundPaymentPointOfSaleInformationEmv? Emv { get; set; }

    [JsonProperty("terminalCategory")]
    public string? TerminalCategory { get; set; }
}
