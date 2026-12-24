using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class AuthReversalOrderInformation
{
    [JsonProperty("amountDetails")]
    public AuthReversalOrderInformationAmountDetails? AmountDetails { get; set; }

    [JsonProperty("lineItems")]
    public List<OrderInformationLineItems>? LineItems { get; set; }
}
