using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class GetCustomerShippingAddressesListResponse
{
    [JsonProperty("_links")]
    public GetCustomerShippingAddressesListResultLinks? Links { get; set; }

    [JsonProperty("offset")]
    public long? Offset { get; set; }

    [JsonProperty("limit")]
    public long? Limit { get; set; }

    [JsonProperty("count")]
    public long? Count { get; set; }

    [JsonProperty("total")]
    public long? Total { get; set; }

    [JsonProperty("_embedded")]
    public GetCustomerShippingAddressesListResultEmbedded? Embedded { get; set; }
}
