using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class PostTokenizedCardRequest
{
    [JsonProperty("accountReferenceId")]
    public string? AccountReferenceId { get; set; }

    [JsonProperty("consumerId")]
    public string? ConsumerId { get; set; }

    [JsonProperty("createPanInstrumentIdentifier")]
    public bool? CreatePanInstrumentIdentifier { get; set; }

    [JsonProperty("source")]
    public string? Source { get; set; }

    [JsonProperty("card")]
    public PostTokenizedCardCard? Card { get; set; }

    [JsonProperty("passcode")]
    public Passcode? Passcode { get; set; }

    [JsonProperty("billTo")]
    public PostTokenizedCardBillTo? BillTo { get; set; }
}
