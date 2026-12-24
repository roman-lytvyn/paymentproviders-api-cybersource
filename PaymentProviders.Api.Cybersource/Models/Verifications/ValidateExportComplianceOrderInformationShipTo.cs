using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class ValidateExportComplianceOrderInformationShipTo
{
    [JsonProperty("country")]
    public string? Country { get; set; }

    [JsonProperty("firstName")]
    public string? FirstName { get; set; }

    [JsonProperty("lastName")]
    public string? LastName { get; set; }
}
