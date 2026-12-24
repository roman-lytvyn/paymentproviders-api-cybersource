using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class GetCustomerShippingAddressesListResultEmbedded
{
    [JsonProperty("shippingAddresses")]
    public List<TokenizeTokenInformationShippingAddress>? ShippingAddresses { get; set; }
}
