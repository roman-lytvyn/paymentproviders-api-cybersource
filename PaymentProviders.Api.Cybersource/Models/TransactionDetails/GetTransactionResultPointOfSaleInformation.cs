using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class GetTransactionResultPointOfSaleInformation
{
    [JsonProperty("terminalId")]
    public string? TerminalId { get; set; }

    [JsonProperty("entryMode")]
    public string? EntryMode { get; set; }

    [JsonProperty("terminalCapability")]
    public long? TerminalCapability { get; set; }

    [JsonProperty("cardholderVerificationMethodUsed")]
    public long? CardholderVerificationMethodUsed { get; set; }

    [JsonProperty("emv")]
    public AuthReversalResultPointOfSaleInformationEmv? Emv { get; set; }
}
