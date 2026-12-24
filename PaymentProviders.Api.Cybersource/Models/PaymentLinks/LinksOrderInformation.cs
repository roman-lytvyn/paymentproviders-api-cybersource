using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class LinksOrderInformation
{
    [JsonProperty("amountDetails")]
    public LinksOrderInformationAmountDetails? AmountDetails { get; set; }

    [JsonProperty("lineItems")]
    public List<LinksOrderInformationLineItems>? LineItems { get; set; }
}
