using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class ActionDecisionManagerCaseResultEmbedded
{
    [JsonProperty("capture")]
    public ApiCapture? Capture { get; set; }

    [JsonProperty("reversal")]
    public EmbeddedReversal? Reversal { get; set; }
}
