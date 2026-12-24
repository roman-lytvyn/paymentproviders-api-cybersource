using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class TransactionSummariesPointOfSaleInformation
{
    [JsonProperty("terminalId")]
    public string? TerminalId { get; set; }

    [JsonProperty("terminalSerialNumber")]
    public string? TerminalSerialNumber { get; set; }

    [JsonProperty("deviceId")]
    public string? DeviceId { get; set; }

    [JsonProperty("partner")]
    public PointOfSaleInformationPartner? Partner { get; set; }

    [JsonProperty("emv")]
    public AuthReversalResultPointOfSaleInformationEmv? Emv { get; set; }
}
