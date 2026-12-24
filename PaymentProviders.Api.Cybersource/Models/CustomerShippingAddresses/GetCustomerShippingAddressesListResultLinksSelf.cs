using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class GetCustomerShippingAddressesListResultLinksSelf
{
    [JsonProperty("href")]
    public string? Href { get; set; }
}
