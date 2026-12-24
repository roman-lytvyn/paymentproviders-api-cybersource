using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class EmbeddedActions
{
    [JsonProperty("CAPTURE")]
    public CAPTURE? CAPTURE { get; set; }

    [JsonProperty("DECISION")]
    public DECISION? DECISION { get; set; }

    [JsonProperty("CONSUMER_AUTHENTICATION")]
    public CONSUMERAUTHENTICATION? CONSUMERAUTHENTICATION { get; set; }

    [JsonProperty("VALIDATE_CONSUMER_AUTHENTICATION")]
    public CONSUMERAUTHENTICATION? VALIDATECONSUMERAUTHENTICATION { get; set; }

    [JsonProperty("WATCHLIST_SCREENING")]
    public WATCHLISTSCREENING? WATCHLISTSCREENING { get; set; }

    [JsonProperty("TOKEN_CREATE")]
    public TOKENCREATE? TOKENCREATE { get; set; }

    [JsonProperty("TOKEN_UPDATE")]
    public TOKENUPDATE? TOKENUPDATE { get; set; }
}
