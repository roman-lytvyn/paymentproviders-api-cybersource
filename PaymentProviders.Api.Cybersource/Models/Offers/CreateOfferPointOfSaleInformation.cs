using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateOfferPointOfSaleInformation
{
    [JsonProperty("terminalId")]
    public string? TerminalId { get; set; }

    [JsonProperty("entryMode")]
    public string? EntryMode { get; set; }
}
