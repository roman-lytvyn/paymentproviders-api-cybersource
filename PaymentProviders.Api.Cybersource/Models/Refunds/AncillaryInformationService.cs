using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class AncillaryInformationService
{
    [JsonProperty("categoryCode")]
    public string? CategoryCode { get; set; }

    [JsonProperty("subCategoryCode")]
    public string? SubCategoryCode { get; set; }
}
