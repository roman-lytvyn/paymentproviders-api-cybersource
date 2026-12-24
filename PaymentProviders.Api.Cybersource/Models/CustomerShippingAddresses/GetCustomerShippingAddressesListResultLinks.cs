using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class GetCustomerShippingAddressesListResultLinks
{
    [JsonProperty("self")]
    public GetCustomerShippingAddressesListResultLinksSelf? Self { get; set; }

    [JsonProperty("first")]
    public LinksFirst? First { get; set; }

    [JsonProperty("prev")]
    public LinksPrev? Prev { get; set; }

    [JsonProperty("next")]
    public LinksNext? Next { get; set; }

    [JsonProperty("last")]
    public LinksLast? Last { get; set; }
}
