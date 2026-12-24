using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class TokenAuthenticationInformation
{
    [JsonProperty("authenticatedIdentities")]
    public List<AuthenticatedIdentities>? AuthenticatedIdentities { get; set; }
}
