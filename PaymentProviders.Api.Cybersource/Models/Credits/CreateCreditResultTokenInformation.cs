using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateCreditResultTokenInformation
{
    [JsonProperty("thirdPartyToken")]
    public TokenInformationThirdPartyToken? ThirdPartyToken { get; set; }
}
