using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class BankAccountValidationRequestTokenInformation
{
    [JsonProperty("jti")]
    public string? Jti { get; set; }

    [JsonProperty("transientTokenJwt")]
    public string? TransientTokenJwt { get; set; }
}
