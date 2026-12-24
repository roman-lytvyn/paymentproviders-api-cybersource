using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePaymentResultPointOfSaleInformation
{
    [JsonProperty("emv")]
    public PointOfSaleInformationEmv? Emv { get; set; }

    [JsonProperty("amexCapnData")]
    public string? AmexCapnData { get; set; }

    [JsonProperty("terminalId")]
    public string? TerminalId { get; set; }

    [JsonProperty("freeText")]
    public string? FreeText { get; set; }
}
