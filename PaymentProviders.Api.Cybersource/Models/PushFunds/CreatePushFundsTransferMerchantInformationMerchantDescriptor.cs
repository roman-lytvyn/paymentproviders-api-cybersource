using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePushFundsTransferMerchantInformationMerchantDescriptor
{
    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("locality")]
    public string? Locality { get; set; }

    [JsonProperty("country")]
    public string? Country { get; set; }

    [JsonProperty("administrativeArea")]
    public string? AdministrativeArea { get; set; }

    [JsonProperty("postalCode")]
    public string? PostalCode { get; set; }

    [JsonProperty("contact")]
    public string? Contact { get; set; }

    [JsonProperty("address1")]
    public string? Address1 { get; set; }
}
