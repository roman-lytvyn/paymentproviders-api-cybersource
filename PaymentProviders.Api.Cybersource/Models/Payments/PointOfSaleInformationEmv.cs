using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class PointOfSaleInformationEmv
{
    [JsonProperty("tags")]
    public string? Tags { get; set; }

    [JsonProperty("chipValidationType")]
    public string? ChipValidationType { get; set; }

    [JsonProperty("chipValidationResult")]
    public string? ChipValidationResult { get; set; }
}
