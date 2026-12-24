using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateCreditSenderInformation
{
    [JsonProperty("firstName")]
    public string? FirstName { get; set; }

    [JsonProperty("lastName")]
    public string? LastName { get; set; }

    [JsonProperty("address1")]
    public string? Address1 { get; set; }

    [JsonProperty("locality")]
    public string? Locality { get; set; }

    [JsonProperty("countryCode")]
    public string? CountryCode { get; set; }

    [JsonProperty("administrativeArea")]
    public string? AdministrativeArea { get; set; }

    [JsonProperty("account")]
    public CreateCreditSenderInformationAccount? Account { get; set; }
}
