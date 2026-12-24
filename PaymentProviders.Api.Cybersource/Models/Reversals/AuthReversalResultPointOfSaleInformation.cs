using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class AuthReversalResultPointOfSaleInformation
{
    [JsonProperty("emv")]
    public AuthReversalResultPointOfSaleInformationEmv? Emv { get; set; }
}
