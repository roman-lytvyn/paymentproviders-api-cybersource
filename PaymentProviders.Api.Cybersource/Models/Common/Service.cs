using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class Service
{
    [JsonProperty("categoryCode")]
    public string? CategoryCode { get; set; }

    [JsonProperty("subCategoryCode")]
    public string? SubCategoryCode { get; set; }

    [JsonProperty("feeAmount")]
    public string? FeeAmount { get; set; }

    [JsonProperty("feeCode")]
    public string? FeeCode { get; set; }
}
