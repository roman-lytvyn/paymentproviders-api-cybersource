using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class PostTokenPaymentCredentialsV3Response
{
    [JsonProperty("_links")]
    public PostTokenPaymentCredentialsV3ResultLinks? Links { get; set; }

    [JsonProperty("card")]
    public PostTokenPaymentCredentialsV3ResultCard? Card { get; set; }

    [JsonProperty("tokenizedCard")]
    public PostTokenPaymentCredentialsV3ResultTokenizedCard? TokenizedCard { get; set; }
}
