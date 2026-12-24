using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class OctCreatePaymentAggregatorInformation
{
    [JsonProperty("aggregatorId")]
    public string? AggregatorId { get; set; }

    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("independentSalesOrganizationID")]
    public string? IndependentSalesOrganizationID { get; set; }

    [JsonProperty("subMerchant")]
    public OctCreatePaymentAggregatorInformationSubMerchant? SubMerchant { get; set; }

    [JsonProperty("streetAddress")]
    public string? StreetAddress { get; set; }

    [JsonProperty("city")]
    public string? City { get; set; }

    [JsonProperty("state")]
    public string? State { get; set; }

    [JsonProperty("postalCode")]
    public string? PostalCode { get; set; }

    [JsonProperty("country")]
    public string? Country { get; set; }
}
